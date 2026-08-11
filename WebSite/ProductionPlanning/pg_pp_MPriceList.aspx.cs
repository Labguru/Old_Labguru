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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MPriceList : System.Web.UI.Page
    {
        //*** Replace PP_MPriceList With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name 
        //*** Add Form related Message In Table. 

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MPriceList = 0;
        const byte pconstDataSet_Table_PriceListDetail = 0;

        const byte pconst_index_Activate = 1;
        const byte pconst_index_Cancel = 2;
        const byte pconst_index_Deactivate = 3;
        const byte pconst_index_Fresh = 4;
        const byte pconst_index_NewVersion = 5;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_PriceListDetailID = "PriceListDetailID";
        const string pconst_grdItemInformation_PriceListID = "PriceListID";
        const string pconst_grdItemInformation_ProductID = "ProductID#";
        const string pconst_grdItemInformation_ProductCode = "ProductCode";
        const string pconst_grdItemInformation_Product = "Product";
        const string pconst_grdItemInformation_MinimumQuantity = "MinimumQuantity";
        const string pconst_grdItemInformation_MaximumQuantity = "MaximumQuantity";
        const string pconst_grdItemInformation_UnitRate = "UnitRate";
        const string pconst_grdItemInformation_PricingFactor = "PricingFactor#";
        const string pconst_grdItemInformation_RoundTypeID = "RoundTypeID";
        const string pconst_grdItemInformation_ActualRate = "ActualRate";
        const string pconst_grdItemInformation_FixedRate = "FixedRate";
        const string pconst_grdItemInformation_MinimumRate = "MinimumRate";
        const string pconst_grdItemInformation_MaximumRate = "MaximumRate";
        const string pconst_grdItemInformation_DiscountPerCen = "DiscountPerCen";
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
        const int pconst_grdItemInformation_ColIndex_ProductID = 4;
        const int pconst_grdItemInformation_ColIndex_ProductCode = 5;
        const int pconst_grdItemInformation_ColIndex_Product = 6;
        const int pconst_grdItemInformation_ColIndex_MinimumQuantity = 7;
        const int pconst_grdItemInformation_ColIndex_MaximumQuantity = 8;
        const int pconst_grdItemInformation_ColIndex_UnitRate = 9;
        const int pconst_grdItemInformation_ColIndex_PricingFactor = 10;
        const int pconst_grdItemInformation_ColIndex_RoundTypeID = 11;
        const int pconst_grdItemInformation_ColIndex_ActualRate = 12;
        const int pconst_grdItemInformation_ColIndex_FixedRate = 13;
        const int pconst_grdItemInformation_ColIndex_MinimumRate = 14;
        const int pconst_grdItemInformation_ColIndex_MaximumRate = 15;
        const int pconst_grdItemInformation_ColIndex_DiscountPerCen = 16;
        const int pconst_grdItemInformation_ColIndex_Remark = 17;
        const int pconst_grdItemInformation_ColIndex_Remark1 = 18;
        const int pconst_grdItemInformation_ColIndex_CreatedBy = 19;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 20;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 21;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 22;

        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvPriceListType.ErrorMessage = (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvPriceListCode.ErrorMessage = (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEffectiveFrom.ErrorMessage = (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();

                rqfvReferencePriceList.ErrorMessage = (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvPriceListType_GetDetail.ErrorMessage = (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                ////$$$ If code generation setting is automatic.
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PP_MPriceList_DataSet"] == null ? null : (ViewState["PP_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_New_Operation_Button

        private void Set_New_Operation_Button()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());

                btnSave.Enabled = false;
                btnSaveAndAuthorize.Enabled = false;
                btnSearch.Enabled = false;
                btnLanguage.Enabled = false;
                btnClear.Enabled = false;
                btnRefresh.Enabled = false;
            }
            else
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    btnSearch.Enabled = false;
                    btnSaveAndAuthorize.Enabled = (Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) && Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]));
                    btnSave.Enabled = true;
                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Fresh)
                    {
                        foreach (RadComboBoxItem itm in cmbStatus.Items)
                        {
                            if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]);
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Cancel]["Hasprivilege"]);
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                            {
                                itm.Enabled = false;
                            }
                        }
                    }
                    else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                    {
                        foreach (RadComboBoxItem itm in cmbStatus.Items)
                        {
                            if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Deactivate]["Hasprivilege"]);
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Version]["Hasprivilege"]);
                            }
                        }
                    }
                    else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Canceled)
                    {
                        foreach (RadComboBoxItem itm in cmbStatus.Items)
                        {
                            if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                            {
                                itm.Enabled = false;
                            }
                        }
                    }
                    else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Deactivated)
                    {
                        foreach (RadComboBoxItem itm in cmbStatus.Items)
                        {
                            if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]);
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                            {
                                itm.Enabled = false;
                            }
                        }
                    }
                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        btnLanguage.Visible = false;
                    }
                    else
                    {
                        btnLanguage.Visible = true;
                    }
                }
                else
                {
                    foreach (RadComboBoxItem itm in cmbStatus.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                        {
                            itm.Enabled = Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]);
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                        {
                            itm.Enabled = false;
                        }
                    }

                    btnSaveAndAuthorize.Enabled = (Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) && Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]));
                    btnSave.Enabled = Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]);
                    btnSearch.Enabled = Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Search]["Hasprivilege"]);

                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        btnLanguage.Visible = false;
                    }
                    else
                    {
                        btnLanguage.Visible = true;
                    }
                }
            }
            Set_Navigate_Button();
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((Convert.ToByte(ViewState["StatusID"].ToString()) == (byte)BL_Common.Common.Enum_Common_Status.Fresh) && (cmbStatus.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString()))
                {
                    if (dtpEffectiveFrom.SelectedDate <= objLogin_Information.LoginFinYearStartingDate || dtpEffectiveFrom.SelectedDate > objLogin_Information.LoginFinYearEndingDate)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if ((Convert.ToByte(ViewState["StatusID"].ToString()) == (byte)BL_Common.Common.Enum_Common_Status.Activated) && (cmbStatus.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString()))
                {
                    if (Convert.ToDateTime(dtpEffectiveFrom.SelectedDate) < Convert.ToDateTime((ViewState["PP_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]))
                    {
                        ajxmngr.Alert((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    //if (BL_Common.Form_Common_Method.VersionWise_EffectiveFrom_EffectiveTo_Date_Crash(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, Convert.ToInt32(hdfParentPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceList.Value), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate), 0) == true)
                    //{
                    //    ajxmngr.Alert((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                }
                if ((Convert.ToByte(ViewState["StatusID"].ToString()) == (byte)BL_Common.Common.Enum_Common_Status.Fresh) && (cmbStatus.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString()))
                {
                    if (BL_Common.Form_Common_Method.VersionWise_EffectiveFrom_EffectiveTo_Date_Crash(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, Convert.ToInt32(hdfParentPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceList.Value), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate), Convert.ToInt32(ViewState["PriceListID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PriceListID"].ToString())) == true)
                    {
                        ajxmngr.Alert((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet Sql_MyDataSet = (ViewState["PP_MPriceListDetail"] as DataSet);

                //if ((ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Select("Delete = false and ActualRate <> 0").Length == 0)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Number_Slab_Information_With_Repeated_Column(ajxmngr, grdItemInformation, Sql_MyDataSet.Tables[0], pconst_grdItemInformation_ColIndex_MinimumQuantity, pconst_grdItemInformation_MinimumQuantity, pconst_grdItemInformation_ColIndex_MaximumQuantity, pconst_grdItemInformation_MaximumQuantity, pconst_grdItemInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, pconst_grdItemInformation_ColIndex_ProductID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                try
                {
                    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_FixedRate]) == false)
                        {
                            if ((Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MinimumRate]) > Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_ActualRate])) && (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MinimumRate]) != 0))
                            {
                                ajxmngr.Alert((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, i, pconst_grdItemInformation_MinimumRate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if ((Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MaximumRate]) < Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_ActualRate])) && (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MaximumRate]) != 0))
                            {
                                ajxmngr.Alert((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, i, pconst_grdItemInformation_MaximumRate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            else if ((Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MaximumRate]) == Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MinimumRate])) && (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_MaximumRate]) != 0))
                            {
                                ajxmngr.Alert((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, i, pconst_grdItemInformation_MinimumRate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Common.Const_Zero_Value_In_String_DataType, BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + i, "" + i));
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
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["PriceListID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListID"].ToString();
                txtPriceListCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtRemarks.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                cmbPriceListType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListTypeID"].ToString();
                cmbPriceListType.Enabled = false;

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                cmbVersionno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["Versionno"].ToString();

                cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                dtpEffectiveFrom.SelectedDate = (DateTime)(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);

                cmbCurrency.Enabled = false;

                btnGetDetail.Enabled = false;
                btnGetDetail_SearchCriteria.Enabled = false;

                ViewState["GetDetail_SearchCriteria"] = false;

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveTo"] == DBNull.Value)
                {
                    dtpEffectiveTo.SelectedDate = null;
                }
                else
                {
                    dtpEffectiveTo.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveTo"]);
                }

                hdfParentPriceList.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["ParentPriceListID"].ToString();
                //*** Screen wise changes

                //Grid New Code
                chkIsSaleOrder.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["IsSaleOrder"]);

                chkstandardprice.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["standardprice"]);
                chkIsFixed.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["IsFixed"]);

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PriceListID"]), false, false, false, false);
                //Grid New Code

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                if (BL_Common.Form_Common_Method.check_PP_mpricelist_IsFixed(Convert.ToInt32(ViewState["PriceListID"]),0,0,objLogin_Information.NullDate,false) == true)
                {
                    txtDescription.Enabled = false;
                    txtPriceListCode.Enabled = false;
                    imgbtnPriceList.Enabled = false;
                }
                else
                {
                    txtDescription.Enabled = true;
                    txtPriceListCode.Enabled = true;
                    imgbtnPriceList.Enabled = true;
                }
                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbVersionno.SelectedValue);
                    txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                    lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count.ToString();
                }
                if (cmbPriceListType.SelectedValue == ((byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Manufacturer_Purchase).ToString() ||
                cmbPriceListType.SelectedValue == ((byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale).ToString())
                {
                    grdItemInformation.Columns[5].HeaderText = "Item Code";
                    grdItemInformation.Columns[6].HeaderText = "Item";
                    //grdItemInformation.Rebind();
                }
                else
                {
                    grdItemInformation.Columns[5].HeaderText = "Product Code";
                    grdItemInformation.Columns[6].HeaderText = "Product";
                    //grdItemInformation.Rebind();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);

                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["StatusID"]));
                lnkbtnPriceList.Visible = true;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region CheckForRepeatedProductContstituent

        private void CheckForRepeatedProductContstituent(DataSet SQL_MyDataSet_New_Detail_Information)
        {
            DataSet SQL_MyDataSet_Old_Detail_Information = new DataSet();
            SQL_MyDataSet_Old_Detail_Information = (ViewState["PP_MPriceListDetail"] as DataSet);
            try
            {

                if (SQL_MyDataSet_Old_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < SQL_MyDataSet_Old_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        for (int j = 0; j < SQL_MyDataSet_New_Detail_Information.Tables[0].Rows.Count; j++)
                        {
                            if (SQL_MyDataSet_Old_Detail_Information.Tables[0].Rows[i][(pconst_grdItemInformation_ColIndex_ProductID)].ToString() == SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_ProductID].ToString())
                            {
                                SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_Delete] = true;
                            }
                        }
                    }
                    for (int i = 0; i < SQL_MyDataSet_New_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == true)
                        {
                            SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[i].Delete();
                        }
                    }
                    SQL_MyDataSet_New_Detail_Information.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Old_Detail_Information = null;
            }

        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varPriceListID, bool varFromClearScreen, bool varReferenceWise, bool varProductWise, bool varGetProductDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varGetProductDetail == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MPriceList_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varPriceListID, varReferenceWise, varProductWise, Convert.ToInt32(hdfProductCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductCategoryID.Value), Convert.ToInt32(hdfProductGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductGroupID.Value), Convert.ToDecimal(varReferenceWise ? ((txtPriceFactor.Text.Trim() == "" || txtPriceFactor.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType) ? "1" : txtPriceFactor.Text.Trim()) : BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToByte(varReferenceWise ? (cmbRoundOf.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType ? "1" : cmbRoundOf.SelectedValue) : BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    CheckForRepeatedProductContstituent(SQL_MyDataSet_Detail_Information);
                    (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    ViewState["PP_MPriceListDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    if (varPriceListID == 0 && varFromClearScreen == true)
                    {
                        SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                        ViewState["PP_MPriceListDetail"] = SQL_MyDataSet_Detail_Information.Copy();
                        ViewState["PP_MPriceListDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else if (varPriceListID == 0 && varFromClearScreen == false)
                    {
                        (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows.Clear();
                        ViewState["PP_MPriceListDetail_Original"] = (ViewState["PP_MPriceListDetail"] as DataSet).Copy();
                    }
                    else
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        //Grid New Code
                        //*** Screen wise changes for parameter
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MPriceList_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varPriceListID, varReferenceWise, varProductWise, Convert.ToInt32(hdfProductCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductCategoryID.Value), Convert.ToInt32(hdfProductGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductGroupID.Value), Convert.ToDecimal(varReferenceWise ? ((txtPriceFactor.Text.Trim() == "" || txtPriceFactor.Text.Trim() == BL_Common.Common.Const_Zero_Value_In_String_DataType) ? "1" : txtPriceFactor.Text.Trim()) : BL_Common.Common.Const_Zero_Value_In_String_DataType), Convert.ToByte(varReferenceWise ? (cmbRoundOf.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType ? "1" : cmbRoundOf.SelectedValue) : BL_Common.Common.Const_Zero_Value_In_String_DataType));
                        ViewState["PP_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
                        ViewState["PP_MPriceListDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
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


        protected void btnExport_Click(object sender, EventArgs e)
        {

            DataTable dt = new DataTable();
            (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Columns.RemoveAt(0);
            (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Columns.RemoveAt(6);
            dt = (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Copy();

            string FileName = "PriceList";

            string attachment = "attachment; filename=" + FileName + ".xls";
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

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varPriceListID, bool varFromPageLoad, bool varReferenceWise, bool varProductWise, bool varGetProductDetail)
        {
            try
            {
                if (Search_Detail_Information(varPriceListID, varFromPageLoad, varReferenceWise, varProductWise, varGetProductDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["PP_MPriceListDetail"];
                    grdItemInformation.VirtualItemCount = (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows.Count;
                    grdItemInformation.CurrentPageIndex = 0;
                    grdItemInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet = (DataSet)ViewState["PP_MPriceList_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListTypeID"] = cmbPriceListType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListID"] = ViewState["PriceListID"];

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["Code"] = txtPriceListCode.Text;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["Versionno"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = dtpEffectiveFrom.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text;
                if (dtpEffectiveTo.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = dtpEffectiveTo.SelectedDate;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["ParentPriceListID"] = Convert.ToInt32(hdfParentPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceList.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["IsSaleOrder"] = chkIsSaleOrder.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["standardprice"] = chkstandardprice.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["IsFixed"] = chkIsFixed.Checked;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MPriceList_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                //*** Screen wise changes
                cmbPriceListType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPriceListType.Enabled = true;
                txtRemarks.Text = "";
                txtPriceListCode.Text = "";
                txtDescription.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCurrency.Enabled = true;
                cmbVersionno.Items.Clear();
                cmbVersionno.SelectedValue = "";
                dtpEffectiveFrom.SelectedDate = null;
                dtpEffectiveTo.SelectedDate = null;

                hdfReferencePriceListID.Value = "";
                txtReferencePriceListCode.Text = "";
                txtReferencePriceList.Text = "";
                RadNumericPercentageGrowth.Text = "";

                txtPriceFactor.Text = "";

                cmbRoundOf.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbRoundOf1.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfParentPriceList.Value = "";
                chkIsSaleOrder.Checked = false;

                chkstandardprice.Checked = false;
                chkIsFixed.Checked = false;

                hdfProductCategoryID.Value = "";
                txtProductCategoryCode.Text = "";
                txtProductCategory.Text = "";

                hdfProductGroupID.Value = "";
                txtProductGroupCode.Text = "";
                txtProductGroup.Text = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lnkbtnPriceList.Visible = false;
                //Grid New Code
                ViewState["PriceListID"] = 0;
                ViewState["StatusID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["GetDetail_SearchCriteria"] = false;

                txtDescription.Enabled = true;
                txtPriceListCode.Enabled = true;
                imgbtnPriceList.Enabled = true;

                btnGetDetail.Enabled = true;
                btnGetDetail_SearchCriteria.Enabled = true;

                Set_Grid_Value_From_DataSet((int)ViewState["PriceListID"], false, false, false, false);

                if (cmbPriceListType.SelectedValue == ((byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Manufacturer_Purchase).ToString() ||
               cmbPriceListType.SelectedValue == ((byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale).ToString())
                {
                    grdItemInformation.Columns[5].HeaderText = "Item Code";
                    grdItemInformation.Columns[6].HeaderText = "Item";
                    grdItemInformation.Rebind();
                }
                else
                {
                    grdItemInformation.Columns[5].HeaderText = "Product Code";
                    grdItemInformation.Columns[6].HeaderText = "Product";
                    grdItemInformation.Rebind();
                }
                hdfSearchComponent.Value = "";
                //Grid New Code
                if ((bool)ViewState["AutomaticNumberingType"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                }

                ViewState["Detail_Info_Changed"] = false;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MPriceList_DataAdapter"] = null;
                ViewState["PP_MPriceList_DataSet"] = null;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRoundOf, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPriceListType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PriceListType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList), objLogin_Information.LoginLanguageID, true);//Neha
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRoundOf1, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpEffectiveFrom.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], 0, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPriceListCode, txtPriceListCode.ID, imgbtnPriceList.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtReferencePriceListCode, txtReferencePriceListCode.ID, imgbtnReferencePriceList.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory, txtProductCategoryCode, txtProductCategoryCode.ID, imgbtnProductCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup, txtProductGroupCode, txtProductGroupCode.ID, imgbtnProductGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, hlnkHelp);

        }

        #endregion

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MPriceList_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Fill_Combo();
                    cmbPriceListType.SelectedValue = "2";
                    Set_Validator_Error_Message();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["PriceListID"] = 0;

                    Set_Screen_Default_Information();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    ViewState["RecordWise_Max_Versionno"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    hdfParentPriceList.Value = "";
                    hdfReferencePriceListID.Value = "";

                    Set_Grid_Value_From_DataSet((int)ViewState["PriceListID"], true, false, false, false);
                    //Grid New Code
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["GetDetail_SearchCriteria"] = false;

                    //multilanguage
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);

                    Set_New_Operation_Button();

                    if (objLogin_Information.MultiLanguageSupported == false || objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = false;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Remark1].Visible = true;
                    }

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvPriceListCode.Enabled = false;
                            ViewState["AutomaticNumberingType"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingType"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                        }
                    }
                    if (cmbPriceListType.SelectedValue == ((byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale).ToString())
                    {
                        chkIsSaleOrder.Checked = false;
                        chkIsSaleOrder.Enabled = true;
                    }
                    else
                    {
                        chkIsSaleOrder.Checked = false;
                        chkIsSaleOrder.Enabled = false;
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(out string varPriceListCode, bool varFromAmendment, bool varFromAuthorized, out int varPriceListID)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            varPriceListCode = "";
            varPriceListID = 0;
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_ProductionPlanning.PP_MPriceList_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfParentPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceList.Value), Convert.ToByte(cmbStatus.SelectedValue), Convert.ToByte(cmbPriceListType.SelectedValue),
                     txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersionno.SelectedValue) + 1),
                     Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate),
                     objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, txtRemarks.Text, (bool)ViewState["AutomaticNumberingType"], (ViewState["PP_MPriceListDetail"] as DataSet),
                     ((Session[BL_Common.Common.Const_Languagewise_Data_Session] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session] as DataSet)), out varPriceListCode, out varPriceListID, varFromAmendment, varFromAuthorized, chkIsSaleOrder.Checked
                     , chkstandardprice.Checked, chkIsFixed.Checked);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_New_Operation_Button();
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control(true);
                        Set_New_Operation_Button();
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
            catch (Exception ex)
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_ProductionPlanning.PP_MPriceList_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfParentPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceList.Value), Convert.ToInt32(ViewState["PriceListID"]),
                   Convert.ToByte(cmbPriceListType.SelectedValue), txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate),
                   Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate),
                   objLogin_Information.LoginUserID, txtRemarks.Text, (bool)ViewState["AutomaticNumberingType"],
                   ((Session[BL_Common.Common.Const_Languagewise_Data_Session] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session] as DataSet)),
                   (ViewState["PP_MPriceListDetail"] as DataSet), varFromAuthorized, chkIsSaleOrder.Checked
                   , chkstandardprice.Checked, chkIsFixed.Checked);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_New_Operation_Button();
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                        Set_Control_Value_From_DataSet((ViewState["PP_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_New_Operation_Button();
                        //Grid New Code
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_New_Operation_Button();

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
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, Convert.ToInt32(ViewState["PriceListID"]), Convert.ToInt32(hdfParentPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceList.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), false, null, null) == 0)
            {
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_New_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        #region Activate_Record

        protected void Activate_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, Convert.ToInt32(ViewState["PriceListID"]), Convert.ToInt32(hdfParentPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceList.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), false, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activate_Sucessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_New_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
            }
        }

        #endregion

        #region Deactivate_Record

        protected void Deactivate_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, Convert.ToInt32(ViewState["PriceListID"]), Convert.ToInt32(hdfParentPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPriceList.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated), false, null, null) == 0)
            {
                //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_New_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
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
                    txtPriceListCode.Text != ((ViewState["PP_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Code"]).ToString() ||
                    txtDescription.Text != ((ViewState["PP_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Description"]).ToString() ||
                    cmbCurrency.SelectedValue != ((ViewState["PP_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CurrencyID"]).ToString()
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
            int varError_Number = 0;
            string varCode;
            try
            {
                if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                {
                    varError_Number = Insert_Record(out varCode, true, varFromAuthorized, out varPriceListID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["PriceListID"] = varPriceListID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((ViewState["PP_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_VersionSuccessfull]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_New_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_New_Operation_Button();
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert(ex.Message);
                }
                else
                {
                    ajxmngr.Alert(ex.Message);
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
            if (cmbVersionno.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["PP_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_New_Operation_Button();
            }
            else
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for parameter
                    //Commentd By Vaibhav,...
                    SearchResult = objWS_ProductionPlanning.PP_MPriceList_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0,
                      0, txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), 0, objLogin_Information.NullDate,
                      objLogin_Information.NullDate, true, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_New_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndAuthorize.Enabled = false;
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
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion

        #endregion

        #region btnSave_Click

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varPriceListID = 0;
                    int varError_Number = 0;
                    string varCode;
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(out varCode, false, false, out varPriceListID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Activated:
                            {
                                Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activate_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Deactivated:
                            {
                                Deactivate_Record();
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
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

        #endregion

        #region btnSaveAndAuthorize_Click

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varPriceListID = 0;
                    string varCode = "";
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(out varCode, false, true, out varPriceListID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertAndActivate_Sucessful]["Description"].ToString() + varCode;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertAndActivate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                            {
                                Amend_Record(true);
                            }
                            else
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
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
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MPriceList_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID, 0, 0, txtPriceListCode.Text.Trim(), "", 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate,
                        false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MPriceList_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbStatus.SelectedValue),
                         Convert.ToByte(cmbPriceListType.SelectedValue), txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(),
                         Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate),
                         Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate), false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MPriceList_DataSet"] = Sql_MyDataSet;
                    Session["PP_MPriceList_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["Versionno"]));
                    cmbPriceListType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListTypeID"].ToString();
                    //cmbPriceListType_SelectedIndexChanged(sender, e);
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_New_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }


        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Version_Combo(Convert.ToByte((ViewState["PP_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["PP_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                Set_New_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);

                Set_Version_Combo(Convert.ToByte((ViewState["PP_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["PP_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_New_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PP_MPriceList_DataSet"];

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;

                    Set_Version_Combo(Convert.ToByte((ViewState["PP_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                    Set_Control_Value_From_DataSet((ViewState["PP_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                    Set_New_Operation_Button();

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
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
                Set_New_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MPriceList_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MPriceList_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Version_Combo(Convert.ToByte((ViewState["PP_MPriceList_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MPriceList].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                        Set_Control_Value_From_DataSet((ViewState["PP_MPriceList_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_New_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MPriceList].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_New_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    cmbPriceListType.SelectedValue = "2";
                    Set_New_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                Sql_MyDataSet = null;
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
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["PP_MPriceListDetail"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }

                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["PP_MPriceListDetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            // grid js code

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdItemInformation_Product].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_MinimumQuantity].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdItemInformation_MinimumQuantity].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdItemInformation_MinimumQuantity].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdItemInformation_MaximumQuantity].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdItemInformation_MaximumQuantity].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdItemInformation_MaximumQuantity].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                // (item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).Enabled = false;
                (item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).Text = "1";

                (item[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox).SelectedValue = "1";
                if ((bool)((item[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).Checked))
                {
                    (item[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                }
                else
                {
                    (item[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                    (item[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                }

                if (cmbPriceListType.SelectedValue == ((byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale).ToString())
                {
                    (item[pconst_grdItemInformation_DiscountPerCen].Controls[0] as RadNumericTextBox).ReadOnly = false;
                }
                else
                {
                    (item[pconst_grdItemInformation_DiscountPerCen].Controls[0] as RadNumericTextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_DiscountPerCen].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
            }
            //New code---------
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdItemInformation_ProductCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                if (cmbPriceListType.SelectedValue == "2")
                {
                    (item[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                    (item[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }
                else
                {

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Product].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }

                (item[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox).Enabled = false;
                // BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation("*", (item[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox), (item[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox), (item[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox));
                (item[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).AutoPostBack = true;
                (item[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkFixedRate_CheckChanged);

                (item[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                (item[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox).TextChanged += new EventHandler(GetActualRate);

                //((e.Item as GridEditableItem)[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtRate_TextChanged);

                //((e.Item as GridEditableItem)[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtPricingFactor_TextChanged);

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForPriceList(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox));

            }
            //Below code has been added by vivek on 05-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if (Convert.ToBoolean((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            //End
        }

        //Grid New Code
        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (cmbPriceListType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Price List Type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriceListType);
                e.Canceled = true;
            }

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
                ViewState["PP_MPriceListDetail"] = null;
                ViewState["PP_MPriceListDetail"] = (ViewState["PP_MPriceListDetail_Original"] as DataSet).Copy();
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
                    if ((bool)ViewState["GetDetail_SearchCriteria"] == true)
                    {
                        e.Canceled = true;
                    }
                    if (grdItemInformation.EditItems.Count != 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MPriceListDetail"];
                ViewState["PP_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ProductID)
                {
                    ajxmngr.Alert((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_ProductCode);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_UnitRate)
                {
                    ajxmngr.Alert((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_UnitRate);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_PricingFactor)
                {
                    ajxmngr.Alert((ViewState["PP_MPriceList_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_PricingFactor);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        //multilanguage
        //Grid New Code

        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)//Check this
        {
            if (
            (Convert.ToInt32(DataSet_Row[pconst_grdItemInformation_ProductID.Remove(pconst_grdItemInformation_ProductID.Length - 1)]) != Convert.ToInt32((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_ProductID.Remove(pconst_grdItemInformation_ProductID.Length - 1)]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_MinimumQuantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_MinimumQuantity]) != Convert.ToDecimal((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MinimumQuantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MinimumQuantity]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_MaximumQuantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_MaximumQuantity]) != Convert.ToDecimal((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MaximumQuantity].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MaximumQuantity]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_UnitRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_UnitRate]) != Convert.ToDecimal((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_UnitRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_UnitRate]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_PricingFactor.Remove(pconst_grdItemInformation_PricingFactor.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_PricingFactor.Remove(pconst_grdItemInformation_PricingFactor.Length - 1)]) != Convert.ToDecimal((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_PricingFactor.Remove(pconst_grdItemInformation_PricingFactor.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_PricingFactor.Remove(pconst_grdItemInformation_PricingFactor.Length - 1)]))
            || (Convert.ToByte(DataSet_Row[pconst_grdItemInformation_RoundTypeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_RoundTypeID]) != Convert.ToByte((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_RoundTypeID].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_RoundTypeID]))
            || (Convert.ToBoolean(DataSet_Row[pconst_grdItemInformation_FixedRate]) != Convert.ToBoolean((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_FixedRate]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_MinimumRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_MinimumRate]) != Convert.ToDecimal((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MinimumRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MinimumRate]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_MaximumRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_MaximumRate]) != Convert.ToDecimal((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MaximumRate].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_MaximumRate]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdItemInformation_DiscountPerCen].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdItemInformation_DiscountPerCen]) != Convert.ToDecimal((ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_DiscountPerCen].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_DiscountPerCen]))
            || (DataSet_Row[pconst_grdItemInformation_Remark] != (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Remark])
            || (DataSet_Row[pconst_grdItemInformation_Remark1] != (ViewState["PP_MPriceListDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_PriceListDetail].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Remark1])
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
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MPriceListDetail"];
                    ViewState["PP_MPriceListDetail_Compare"] = (ViewState["PP_MPriceListDetail"] as DataSet).Copy();
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex];
                        //DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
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
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_PriceListDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["PP_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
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
                                ViewState["PP_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MPriceListDetail"];
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    ViewState["PP_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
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

            //if (Convert.ToString(cmbRoundType.SelectedValue) == "" || Convert.ToString(cmbRoundType.SelectedValue) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox));
            //}
            //else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox));
            }

        }


        //protected void btnUpdateAmount_Click(object sender, EventArgs e)
        //{
        //    if ((ViewState["PP_MPriceListDetail"] as DataSet) != null && (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows.Count > 0)
        //    {

        //        if (RadNumericPercentageGrowth.Text == "")
        //        {
        //            ajxmngr.Alert("Please Provide Percentage Growth(Greater than 0 and Less than or Equal to 100).");
        //            return;
        //        }

        //        byte varRoundTypeForUR = Convert.ToByte(cmbRoundOf1.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType ? "1" : cmbRoundOf1.SelectedValue);
        //        double FinalUnitRate = 0;

        //        for (int i = 0; i < (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows.Count; i++)
        //        {
        //            //****************************For Updating Unit Rate, Depending on cmbRoundOf1, Outside Grid Round of Combo
        //            FinalUnitRate = Convert.ToDouble((ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_UnitRate]);

        //            var UnitRate = FinalUnitRate;
        //            var newvalUnitRate = Math.Round(((Convert.ToDecimal(UnitRate) * Convert.ToDecimal(RadNumericPercentageGrowth.Value)) / 100), 2);

        //            switch (varRoundTypeForUR)
        //            {
        //                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Actual:
        //                    break;
        //                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Ceiling:
        //                    FinalUnitRate = Math.Ceiling(FinalUnitRate);
        //                    break;
        //                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Floor:
        //                    FinalUnitRate = Math.Floor(FinalUnitRate);
        //                    break;
        //                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Nearest:
        //                    FinalUnitRate = FinalUnitRate + Convert.ToDouble(0.5);
        //                    FinalUnitRate = Math.Floor(FinalUnitRate);
        //                    break;
        //            }
        //            (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_UnitRate] = FinalUnitRate;
        //            //******************************************************************

        //            //**************************calculate Actual Rate depending on new Unit rate(percentage + rounding off)
        //            var ActualRate = (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ActualRate];

        //            var newvalActualRate = Math.Round(((Convert.ToDecimal(ActualRate) * Convert.ToDecimal(RadNumericPercentageGrowth.Value)) / 100), 2);
        //            (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_UnitRate] = Math.Round(Convert.ToDecimal(UnitRate) + newvalUnitRate, 2);
        //            (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ActualRate] = Math.Round(Convert.ToDecimal(ActualRate) + newvalActualRate, 2);
        //            //************************************************************************************************


        //            //***************************For Updating Actual Rate, depending on cmbRoundOf, Grid Round of Combo
        //            decimal FinalActualRate = Convert.ToDecimal((ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ActualRate]);
        //            byte cmbRoundType = Convert.ToByte((ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_RoundTypeID]);

        //            //byte varRoundTypeForAR = Convert.ToByte(cmbRoundType == BL_Common.Common.Const_Zero_Value_In_String_DataType ? "1" : cmbRoundType);

        //            switch (cmbRoundType)
        //            {
        //                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Actual:
        //                    break;
        //                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Ceiling:
        //                    FinalActualRate = Math.Ceiling(FinalActualRate);
        //                    break;
        //                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Floor:
        //                    FinalActualRate = Math.Floor(FinalActualRate);
        //                    break;
        //                case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Nearest:
        //                    FinalActualRate = FinalActualRate + Convert.ToDecimal(0.5);
        //                    FinalActualRate = Math.Floor(FinalActualRate);
        //                    break;
        //            }
        //            (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ActualRate] = FinalActualRate;
        //            //****************************************************************
        //        }

        //        grdItemInformation.DataSource = (DataSet)ViewState["PP_MPriceListDetail"];
        //        grdItemInformation.VirtualItemCount = (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows.Count;
        //        grdItemInformation.Rebind();
        //    }
        //    else
        //    {
        //        ajxmngr.Alert("Please Search Price List Before Update Amount.");
        //    }
        //}

        protected void btnUpdateAmount_Click(object sender, EventArgs e)
        {
            if ((ViewState["PP_MPriceListDetail"] as DataSet) != null && (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows.Count > 0)
            {

                if (RadNumericPercentageGrowth.Text == "")
                {
                    ajxmngr.Alert("Please Provide % Growth(Greater than 0 and Less than or Equal to 100).");
                    return;
                }

                byte varRoundTypeForUR = Convert.ToByte(cmbRoundOf1.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType ? "1" : cmbRoundOf1.SelectedValue);
                decimal OldUnitRate = 0, PercentageGrowth = 0, NewUnitRate = 0, NewActualRate = 0;//, OldActualRate;

                for (int i = 0; i < (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    //****************************For Updating Unit Rate, Depending on cmbRoundOf1
                    OldUnitRate = Convert.ToDecimal((ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_UnitRate]);
                    PercentageGrowth = ((OldUnitRate * Convert.ToDecimal(RadNumericPercentageGrowth.Value)) / 100);

                    switch (varRoundTypeForUR)
                    {
                        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Actual:
                            NewUnitRate = OldUnitRate + PercentageGrowth;
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Ceiling:
                            NewUnitRate = Math.Ceiling(OldUnitRate + PercentageGrowth);
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Floor:
                            NewUnitRate = Math.Floor(OldUnitRate + PercentageGrowth);
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Nearest:
                            NewUnitRate = OldUnitRate + PercentageGrowth + Convert.ToDecimal(0.5);
                            NewUnitRate = Math.Floor(NewUnitRate);
                            break;
                    }
                    (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_UnitRate] = NewUnitRate;
                    //******************************************************************

                    //***************************For Updating Actual Rate, depending on cmbRoundOf
                    byte cmbRoundType = Convert.ToByte((ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_RoundTypeID]);
                    decimal PricingFactor = Convert.ToDecimal((ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i]["PricingFactor"]);

                    switch (cmbRoundType)
                    {
                        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Actual:
                            NewActualRate = NewUnitRate * PricingFactor;
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Ceiling:
                            NewActualRate = Math.Ceiling(NewUnitRate * PricingFactor);
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Floor:
                            NewActualRate = Math.Floor(NewUnitRate * PricingFactor);
                            break;
                        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Nearest:
                            NewActualRate = NewUnitRate * PricingFactor + Convert.ToDecimal(0.5);
                            break;
                    }
                    (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ActualRate] = NewActualRate;
                    //****************************************************************
                }

                grdItemInformation.DataSource = (DataSet)ViewState["PP_MPriceListDetail"];
                //grdItemInformation.VirtualItemCount = (ViewState["PP_MPriceListDetail"] as DataSet).Tables[0].Rows.Count;
                grdItemInformation.Rebind();
            }
            else
            {
                ajxmngr.Alert("Please Search Price List Before Update Amount.");
            }
        }


        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            if (cmbPriceListType.SelectedValue == "2")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ProductCode.ToString()), out My_DataRow);
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ProductCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, (sender as TextBox).Text, false, false, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Two));
            }

            ViewState["SearchComponentButtonClicked"] = false;
            (varGridEditableItem[pconst_grdItemInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdItemInformation_ProductID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox));
            }
        }

        protected void chkFixedRate_CheckChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((bool)((sender as CheckBox).Checked))
            {
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).Text = (varGridEditableItem[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox).Text;
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).Text = (varGridEditableItem[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox).Text;
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).Text = "0";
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
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfReferencePriceListID.Value), false, varReferenceWise, false, false);
            }
        }


        protected void btnGetDetail_SearchCriteria_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["GetDetail_SearchCriteria"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PriceListID"] == null ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PriceListID"]), false, false, true, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferencePriceListCode);
            }
        }

        protected void cmbPriceListType_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (e.Value == ((byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Manufacturer_Purchase).ToString() ||
                e.Value == ((byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale).ToString())
            {
                grdItemInformation.Columns[5].HeaderText = "Item Code";
                grdItemInformation.Columns[6].HeaderText = "Item";
                grdItemInformation.Rebind();
            }
            else
            {
                grdItemInformation.Columns[5].HeaderText = "Product Code";
                grdItemInformation.Columns[6].HeaderText = "Product";
                grdItemInformation.Rebind();
            }
            if (e.Value == ((byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale).ToString())
            {
                chkIsSaleOrder.Checked = false;
                chkIsSaleOrder.Enabled = true;
            }
            else
            {
                chkIsSaleOrder.Checked = false;
                chkIsSaleOrder.Enabled = false;
            }
        }

        protected void txtProductCategory_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory, txtProductCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCategoryCode.ID, out My_DataRow);
            hdfProductCategoryID.Value = My_DataRow["ID"].ToString();
            ViewState["ItemID"] = My_DataRow["ID"].ToString();
            txtProductCategoryCode.Text = My_DataRow["Code"].ToString();
            txtProductCategory.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
            }

        }

        protected void txtProductGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup, txtProductGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductGroupCode.ID, out My_DataRow);
            hdfProductGroupID.Value = My_DataRow["ID"].ToString();
            txtProductGroupCode.Text = My_DataRow["Code"].ToString();
            txtProductGroup.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail_SearchCriteria);
            }

        }

        protected void imgbtnProductCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductCategory_TextChanged(sender, e);
        }
        protected void imgbtnProductGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductGroupCode_TextChanged(sender, e);
        }

        protected void txtReferencePriceListCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
            (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtReferencePriceListCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferencePriceListCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToByte(cmbPriceListType.SelectedValue), "", txtReferencePriceListCode.Text, 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, false, true);
            ViewState["ImageButtonClicked"] = false;

            hdfReferencePriceListID.Value = My_DataRow["ID"].ToString();
            txtReferencePriceListCode.Text = My_DataRow["Code"].ToString();
            txtReferencePriceList.Text = My_DataRow["Description"].ToString();

            if (hdfReferencePriceListID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceFactor);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferencePriceListCode);
            }
        }

        protected void txtPriceListCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPriceListCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceListCode.ID, out My_DataRow, cmbPriceListType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPriceListType.SelectedValue);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() != "")
            {
                txtPriceListCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (e.OldValue == ((byte)BL_Common.Common.Enum_Common_Status.Activated).ToString() && e.Value == ((byte)BL_Common.Common.Enum_Common_Status.Versioned).ToString())
            {
                dtpEffectiveFrom.SelectedDate = null;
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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductCategory:
                                    {
                                        varControlArrayList.Add(hdfProductCategoryID);
                                        varControlArrayList.Add(txtProductCategoryCode);
                                        varControlArrayList.Add(txtProductCategory);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        if (hdfProductCategoryID.Value != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCategoryCode);
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductGroup:
                                    {
                                        varControlArrayList.Add(hdfProductGroupID);
                                        varControlArrayList.Add(txtProductGroupCode);
                                        varControlArrayList.Add(txtProductGroup);
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        if (hdfProductGroupID.Value != "")
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail_SearchCriteria);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductGroupCode);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ProductCode)
                                            {
                                                if (cmbPriceListType.SelectedValue == "2")
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Product].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                }
                                                else
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Product].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                }
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdItemInformation_ProductID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox));
                                                }
                                            }
                                            Session["grdItemInformation_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPriceListCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtPriceListCode);
                                            varControlArrayList.Add(txtDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtPriceListCode.Text != "" && txtDescription.Text != "")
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
                                            varControlArrayList.Add(hdfReferencePriceListID);
                                            varControlArrayList.Add(txtReferencePriceListCode);
                                            varControlArrayList.Add(txtReferencePriceList);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfReferencePriceListID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceFactor);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferencePriceListCode);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }

                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox), e);
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ProductCode].Controls[0] as TextBox), e);
                }
            }
        }
        protected void imgbtnPriceList_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPriceListCode_TextChanged(sender, e);
        }
        protected void imgbtnReferencePriceList_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferencePriceListCode_TextChanged(sender, e);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void lnkbtnPriceList_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_PriceList_AddAdditionalInformationwindow('" + Convert.ToInt32(ViewState["PriceListID"]) + "');", true);

        }

        protected void txtPricingFactor_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            (varGridEditableItem[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox).Text =
                Math.Round(
                Convert.ToDecimal((sender as RadNumericTextBox).Text == "" ? "0" : (sender as RadNumericTextBox).Text) *
                Convert.ToDecimal(
                (varGridEditableItem[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).Text == "" ? "1" :
                (varGridEditableItem[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).Text), 2).ToString();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox));
        }
        protected void txtRate_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

            if ((varGridEditableItem[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).Text = (sender as RadNumericTextBox).Text;
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).Text = (sender as RadNumericTextBox).Text;
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).ReadOnly = true;
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).ReadOnly = false;
                (varGridEditableItem[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox).Text = "0";
            }

            (varGridEditableItem[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox).Text =
                Math.Round(
                Convert.ToDecimal((sender as RadNumericTextBox).Text == "" ? "0" : (sender as RadNumericTextBox).Text) *
                Convert.ToDecimal(
                (varGridEditableItem[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).Text == "" ? "1" :
                (varGridEditableItem[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox).Text), 2).ToString();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox));
        }

        protected void lnkbtnBulkMappingPriceList_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_BulkMappingPriceList_window('" + Convert.ToInt32(ViewState["PriceListID"]) + "');", true);
        }

        protected void grdItemInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdItemInformation.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }
    }
}
