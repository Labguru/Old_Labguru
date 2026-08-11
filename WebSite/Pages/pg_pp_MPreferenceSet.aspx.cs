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

namespace DentaSoft.Pages
{
    public partial class pg_pp_MPreferenceSet : System.Web.UI.Page
    {

        //#region Varibles_Declaration

        //const byte pconstDataSet_Table_SD_MPriceList = 0;

        ////*** Changes required if module is different
        //WS_DentaSoft.WS_SalesDistribution objWS_SalesDistribution;

        //int pvarDataSet_RowCounter;
        //bool pvarScreenInEditMode;
        //bool pvarAutomaticNumberingType;

        ////Grid New Code
        ////*** Changes required grid column uniquename constants
        //const string pconst_grdItemInformation_Edit = "Edit";
        //const string pconst_grdItemInformation_Delete = "Delete";
        //const string pconst_grdItemInformation_ItemCode = "ItemCode#";
        //const string pconst_grdItemInformation_Item = "Item";
        //const string pconst_grdItemInformation_UOMCode = "UOMCode#";
        //const string pconst_grdItemInformation_UOM = "UOM";
        //const string pconst_grdItemInformation_MinimumQuantity = "MinimumQuantity";
        //const string pconst_grdItemInformation_MaximumQuantity = "MaximumQuantity";
        //const string pconst_grdItemInformation_BaseRate = "BaseRate#";
        //const string pconst_grdItemInformation_PricingFactor = "PricingFactor";
        //const string pconst_grdItemInformation_RoundTypeID = "RoundTypeID#";
        //const string pconst_grdItemInformation_ActualRate = "ActualRate#";
        //const string pconst_grdItemInformation_FixedRate  = "FixedRate";
        //const string pconst_grdItemInformation_MinimumRate = "MinimumRate";
        //const string pconst_grdItemInformation_MaximumRate = "MaximumRate";
        //const string pconst_grdItemInformation_Remark = "Remark";
        //const string pconst_grdItemInformation_Remark1 = "Remark1";
        //const string pconst_grdItemInformation_CreatedBy = "CreatedBy";
        //const string pconst_grdItemInformation_CreationDate = "CreationDate";
        //const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        //const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        //const string pconst_grdItemInformation_PriceListDetailID = "PriceListDetailID";
        //const string pconst_grdItemInformation_PriceListID = "PriceListID";
        //const string pconst_grdItemInformation_ItemID = "ItemID";
        //const string pconst_grdItemInformation_UOMID = "UOMID";

        ////*** Changes required grid column index constants
        //const int pconst_grdItemInformation_ColIndex_Edit = 0;
        //const int pconst_grdItemInformation_ColIndex_Delete = 1;
        //const int pconst_grdItemInformation_ColIndex_ItemCode = 2;
        //const int pconst_grdItemInformation_ColIndex_Item = 3;
        //const int pconst_grdItemInformation_ColIndex_UOMCode = 4;
        //const int pconst_grdItemInformation_ColIndex_UOM = 5;
        //const int pconst_grdItemInformation_ColIndex_MinimumQuantity = 6;
        //const int pconst_grdItemInformation_ColIndex_MaximumQuantity = 7;
        //const int pconst_grdItemInformation_ColIndex_BaseRate = 8;
        //const int pconst_grdItemInformation_ColIndex_PricingFactor = 9;
        //const int pconst_grdItemInformation_ColIndex_RoundTypeID = 10;
        //const int pconst_grdItemInformation_ColIndex_ActualRate = 11;
        //const int pconst_grdItemInformation_ColIndex_FixedRate = 12;
        //const int pconst_grdItemInformation_ColIndex_MinimumRate = 13;
        //const int pconst_grdItemInformation_ColIndex_MaximumRate = 14;
        //const int pconst_grdItemInformation_ColIndex_Remark = 15;
        //const int pconst_grdItemInformation_ColIndex_Remark1 = 16;
        //const int pconst_grdItemInformation_ColIndex_CreatedBy = 17;
        //const int pconst_grdItemInformation_ColIndex_CreationDate = 18;
        //const int pconst_grdItemInformation_ColIndex_ModifyBy = 19;
        //const int pconst_grdItemInformation_ColIndex_ModificationDate = 20;
        //const int pconst_grdItemInformation_ColIndex_PriceListDetailID = 21;
        //const int pconst_grdItemInformation_ColIndex_PriceListID = 22;
        //const int pconst_grdItemInformation_ColIndex_ItemID = 23;
        //const int pconst_grdItemInformation_ColIndex_UOMID = 24;
        ////Grid New Code

        //#endregion

        //#region Set_Validator_Message

        //private void Set_Validator_Error_Message()
        //{
        //    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
        //    try
        //    {
        //        SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["SD_MPriceList_Screen_Initial_Information_Session"];

        //        //*** Screen wise changes
        //        rqfvPriceListType.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
        //        rqfvPriceListCode.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
        //        rqfvDescription.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
        //        rqfvCurrency.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
        //        rqfvEffectiveFrom.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
        //        rqfvReferencePriceList.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
        //        rqfvPriceFactor.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
        //        rqfvRoundOf.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
        //        ////$$$ If code generation setting is automatic.
        //        //*** Screen wise changes
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString();
        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //    finally
        //    {
        //        SQL_MyScreenInitialInformation_DataSet = null;
        //    }
        //}

        //#endregion

        //#region Set_Navigate_Button

        //protected void Set_Navigate_Button()
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Navigate_Button((DataSet)Session["SD_MPriceList_DataSet"], (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString();

        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //}

        //#endregion

        //#region Saving_Validation

        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        //{
        //    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

        //    try
        //    {
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
        //        {
        //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
        //            grdItemInformation.Focus();
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }
        //        if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_MPriceListDetail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_PriceListDetailID, pconst_grdItemInformation_Delete, (bool)ViewState["ScreenInEditMode"], false) == false)
        //        {
        //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString();
        //            grdItemInformation.Focus();
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }
        //        if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdJobIssueForProcessing,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["SD_MPriceListDetail"] as DataSet).Tables[0], pconst_grdItemInformation_ColIndex_PriceListDetailID, pconst_grdItemInformation_ColIndex_Delete, false, pconst_grdItemInformation_ColIndex_ItemCode) == false)
        //        {
        //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString();
        //            grdItemInformation.Focus();
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }
        //        {
        //            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
        //            try
        //            {
        //                SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["SD_MPriceList_Screen_Initial_Information_Session"];
        //                DataSet Sql_MyDataSet = (Session["SD_MPriceListDetail"] as DataSet);
        //                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
        //                {
        //                    if (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i]["MaximumQuantity"]) < Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i]["MinimumQuantity"]))
        //                    {
        //                        lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + " " + (i + 1) + " " + SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
        //                        grdItemInformation.Focus();
        //                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //                    }
        //                    else if (!Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i]["FixedRate"]))
        //                    {
        //                        if (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i]["MinimumRate"]) > Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i]["ActualRate"]))
        //                        {
        //                            lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + " " + (i + 1) + " " + SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
        //                            grdItemInformation.Focus();
        //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //                        }
        //                        else if (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i]["MaximumRate"]) < Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i]["ActualRate"]))
        //                        {
        //                            lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + " " + (i + 1) + " " + SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
        //                            grdItemInformation.Focus();
        //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //                        }
        //                        else if (Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i]["MaximumRate"]) == Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[i]["MinimumRate"]))
        //                        {
        //                            lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString() + " " + (i + 1) + " " + SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
        //                            grdItemInformation.Focus();
        //                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //                        }
        //                    }
        //                }
        //            }
        //            catch 
        //            {
        //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
        //    }
        //    finally
        //    {
        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //}

        //#endregion

        //#region Set_Operation_Button

        //private void Set_Operation_Button()
        //{
        //    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (DataSet)Session["SD_MPriceList_Screen_Initial_Information_Session"], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton);
        //        Set_Navigate_Button();
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString();

        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //}

        //#endregion

        //#region Set_Control_Value_From_DataSet

        //private void Set_Control_Value_From_DataSet()
        //{
        //    DataSet Sql_MyDataSet = new DataSet();
        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["SD_MPriceList_DataSet"];
        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

        //        //*** Screen wise changes
        //        ViewState["PriceListID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListID"].ToString();
        //        cmbPriceListType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListTypeID"].ToString();
        //        cmbCurrency.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
        //        txtPriceListCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Code"].ToString();
        //        txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Description"].ToString();
        //        dtpEffectiveFrom.SelectedDate = (DateTime)(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);

        //        if ((Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveTo"]).ToString().Equals("1/1/1900 12:00:00 AM"))
        //        {
        //            dtpEffectiveTo.SelectedDate = null;
        //        }
        //        else
        //        {
        //            dtpEffectiveTo.SelectedDate = (DateTime)(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveTo"]);
        //        }
        //        //*** Screen wise changes

        //        //*** Screen wise changes

        //        //Grid New Code
        //        ViewState["SetReadOnlyColumn"] = true;
        //        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PriceListID"]), false, false);
        //        //Grid New Code

        //        lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
        //        lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
        //        lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
        //        lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

        //        txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
        //        lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count.ToString();
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();

        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //    finally
        //    {
        //        Sql_MyDataSet = null;
        //    }
        //}

        //#endregion


        //#region Search_Detail_Information //Grid New Code

        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varPriceListID, bool varFromClearScreen, bool varReferenceWise)
        //{
        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    try
        //    {
        //        if (varFromClearScreen == true)
        //        {
        //            (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows.Clear();
        //            Session["SD_MPriceListDetail_Original"] = (Session["SD_MPriceListDetail"] as DataSet).Copy();
        //        }
        //        else
        //        {
        //            objWS_SalesDistribution = new WS_DentaSoft.WS_SalesDistribution();

        //            //Grid New Code
        //            //*** Screen wise changes for parameter
        //            SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_MPriceList_Search_Detail_Information( BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varPriceListID, varReferenceWise, Convert.ToDecimal(varReferenceWise ? txtPriceFactor.Text.Trim():"0"), Convert.ToByte(cmbRoundOf.SelectedValue));

        //            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Set_Grid_Rows(SQL_MyDataSet_Detail_Information, SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count, false);

        //            Session["SD_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
        //            Session["SD_MPriceListDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        //#endregion

        //#region Set_Grid_Value_From_DataSet//Grid New Code

        //private void Set_Grid_Value_From_DataSet(int varPriceListID, bool varFromClearScreen,bool varReferenceWise)
        //{
        //    try
        //    {
        //        if (Search_Detail_Information(varPriceListID, varFromClearScreen, varReferenceWise) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            grdItemInformation.DataSource = (DataSet)Session["SD_MPriceListDetail"];
        //            grdItemInformation.VirtualItemCount = (Session["SD_MPriceListDetail"] as DataSet).Tables[0].Rows.Count;

        //            grdItemInformation.CurrentPageIndex = 0;
        //            grdItemInformation.DataBind();
        //        }
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //}

        //#endregion

        //#region Update_Into_DataSet

        //protected bool Update_Into_DataSet()
        //{
        //    bool varReturnVal = true;
        //    DataSet Sql_MyDataSet = new DataSet();
        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["SD_MPriceList_DataSet"];
        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

        //        //*** Screen wise changes
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListTypeID"] = cmbPriceListType.SelectedValue;
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Code"] = txtPriceListCode.Text;
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text;
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = dtpEffectiveFrom.SelectedDate;
        //        if (dtpEffectiveTo.SelectedDate == null)
        //        {
        //            Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = "1/1/1900 12:00:00 AM";
        //        }
        //        else
        //        {
        //            Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = dtpEffectiveTo.SelectedDate;
        //        }
        //        //*** Screen wise changes

        //        Sql_MyDataSet.AcceptChanges();
        //        Session["SD_MPriceList_DataSet"] = Sql_MyDataSet;
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString();
        //        Sql_MyCommonErrorMessage_DataSet = null;

        //        varReturnVal = false;
        //    }
        //    finally
        //    {
        //        Sql_MyDataSet = null;
        //    }

        //    return varReturnVal;
        //}

        //#endregion

        //#region Delete_From_DataSet

        //protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        //{
        //    bool varReturnVal = true;
        //    try
        //    {
        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter].Delete();
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();

        //        Sql_MyCommonErrorMessage_DataSet = null;

        //        varReturnVal = false;
        //    }
        //    return varReturnVal;
        //}

        //#endregion

        //#region Clear_Page_Control

        //private void Clear_Page_Control()
        //{
        //    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //    try
        //    {
        //        //*** Screen wise changes
        //        cmbPriceListType.ClearSelection();
        //        cmbPriceListType.Text = string.Empty;
        //        txtPriceListCode.Text = "";
        //        txtDescription.Text = "";
        //        cmbCurrency.ClearSelection();
        //        cmbCurrency.Text = string.Empty;
        //        dtpEffectiveFrom.Clear();
        //        dtpEffectiveTo.Clear();
        //        //*** Screen wise changes

        //        lblCreatedBy.Text = "";
        //        lblCreationDate.Text = "";
        //        lblModificationDate.Text = "";
        //        lblModifyBy.Text = "";

        //        lblRecord.Text = "";
        //        txtRecord.Text = "";

        //        //Grid New Code
        //        ViewState["PriceListID"] = 0;
        //        ViewState["SetReadOnlyColumn"] = true;

        //        Set_Grid_Value_From_DataSet((int)ViewState["PriceListID"], true,false);
        //        //Grid New Code


        //        if ((bool)ViewState["AutomaticNumberingType"] == true)
        //        {
        //            txtPriceListCode.ReadOnly = true;
        //            rqfvPriceListCode.Enabled = false;
        //        }
        //        cmbPriceListType.Focus();

        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

        //        pvarScreenInEditMode = false;
        //        ViewState["ScreenInEditMode"] = pvarScreenInEditMode;

        //        pvarDataSet_RowCounter = -1;
        //        ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

        //        Session["SD_MPriceList_DataAdapter"] = null;
        //        Session["SD_MPriceList_DataSet"] = null;

        //        //*** Screen wise changes set focus on first control of page.
        //        //$$$ If code generation setting is automatic.

        //    }
        //    catch
        //    {
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString();
        //    }
        //    finally
        //    {
        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //}

        //#endregion

        //protected void FillCombo()
        //{
        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRoundOf, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_roundtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPriceListType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_pricelisttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        //}

        protected void Page_Load(object sender, EventArgs e)
        {
            //if (!Page.IsPostBack)
            //{
            //    //objWS_SalesDistribution = new DentaSoft.WebRef_Admin.WS_Admin();
            //    objWS_SalesDistribution = new WS_DentaSoft.WS_SalesDistribution();
            //    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            //    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

            //    try
            //    {
            //        FillCombo();
            //        DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

            //        //*** Screen wise changes for softwaresubcomponent
            //        SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID);
            //        Session["SD_MPriceList_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

            //        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutoCodeIncrement].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutoCodeIncrement].Rows[0]["ManualNumberingtypeIsDefault"] == false))
            //        {
            //            pvarAutomaticNumberingType = true;
            //        }
            //        ViewState["AutomaticNumberingType"] = pvarAutomaticNumberingType;

            //        Set_Validator_Error_Message();

            //        pvarScreenInEditMode = false;
            //        ViewState["ScreenInEditMode"] = pvarScreenInEditMode;

            //        pvarDataSet_RowCounter = -1;
            //        ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

            //        //Grid New Code
            //        ViewState["PriceListID"] = 0;
            //        ViewState["SetReadOnlyColumn"] = true;
            //        Set_Grid_Value_From_DataSet((int)ViewState["PriceListID"], false,false);
            //        //Grid New Code

            //        //multilanguage
            //        if (objLogin_Information.MultiLanguageSupported == false)
            //        {
            //            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].Visible = false;

            //            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Bold = true;

            //        }
            //        else
            //        {
            //            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].HeaderStyle.Font.Bold = true;

            //            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Italic = true;
            //        }

            //        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Font.Bold = true;

            //        Set_Operation_Button();

            //        //*** Screen wise changes set focus on first control of page.
            //        //$$$ If code generation setting is automatic.
            //        if (pvarAutomaticNumberingType == true)
            //        {
            //            txtPriceListCode.ReadOnly = true;
            //            rqfvPriceListCode.Enabled = false;
            //        }

            //        cmbPriceListType.Focus();
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            //    }
            //    catch
            //    {
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        objWS_SalesDistribution = null;
            //        Sql_MyCommonErrorMessage_DataSet = null;
            //    }
            //}
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            ////Grid New Code
            //if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //{
            //    objWS_SalesDistribution = new WS_DentaSoft.WS_SalesDistribution();
            //    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

            //    string PriceListCode;
            //    int varError_Number = 0;

            //    try
            //    {
            //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

            //        //$$$ If Screen is in insert mode then inseert record
            //        if ((bool)ViewState["ScreenInEditMode"] == false)
            //        {
            //            //*** Screen wise changes for parameters
            //            varError_Number = objWS_SalesDistribution.SD_MPriceList_Insert(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbPriceListType.SelectedValue), Convert.ToInt16(cmbCurrency.SelectedValue), txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? "1/1/1900" : dtpEffectiveTo.SelectedDate.ToString()), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingType"], (Session["SD_MPriceListDetail"] as DataSet), out PriceListCode);

            //            //$$$ If insert into database is sucessful
            //            if (varError_Number == 0)
            //            {
            //                Clear_Page_Control();
            //                lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + PriceListCode;
            //            }
            //            //$$$ If insert into database is not sucessful
            //            else
            //            {
            //                //$$$ If Unique Key Violation 
            //                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
            //                {
            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
            //                }
            //                //$$$ If Other than Unique Key Violation 
            //                else
            //                {
            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
            //                }
            //            }
            //        }
            //        //$$$ If Screen is in edit mode then update record
            //        else
            //        {
            //            DataSet Sql_MyDataSet = new DataSet();
            //            Sql_MyDataSet = (DataSet)Session["SD_MPriceList_DataSet"];

            //            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            //            //*** Screen wise changes for parameters
            //            varError_Number = objWS_SalesDistribution.SD_MPriceList_Update(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList,(int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListID"], objLogin_Information.LoginLanguageID, Convert.ToByte(cmbPriceListType.SelectedValue), Convert.ToInt16(cmbCurrency.SelectedValue), txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? "1/1/1900" : dtpEffectiveTo.SelectedDate.ToString()), objLogin_Information.LoginUserID, (Session["SD_MPriceListDetail"] as DataSet));

            //            Sql_MyDataSet = null;

            //            //$$$ If update into database is sucessful
            //            if (varError_Number == 0)
            //            {
            //                //$$$ If insert into dataset is sucessful
            //                if (Update_Into_DataSet())
            //                {
            //                    //Grid New Code
            //                    //$$$ If update suceesful then search for detail information again.
            //                    Set_Grid_Value_From_DataSet((int)ViewState["PriceListID"], false,false);
            //                    //Grid New Code
            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
            //                }
            //                //$$$ If update into dataset is not sucessful
            //                else
            //                {
            //                    Clear_Page_Control();
            //                    Set_Operation_Button();

            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //                }
            //            }
            //            //$$$ If update into database is not sucessful
            //            else
            //            {
            //                //$$$ If Unique Key Violation 
            //                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
            //                {
            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
            //                }
            //                //$$$ If Other than Unique Key Violation 
            //                else
            //                {
            //                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //                }
            //            }
            //        }
            //    }
            //    catch
            //    {
            //        //$$$ If Screen is in insert mode
            //        if ((bool)ViewState["ScreenInEditMode"] == false)
            //        {
            //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
            //        }
            //        //$$$ If Screen is in edit mode
            //        else
            //        {
            //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //        }
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        objWS_SalesDistribution = null;
            //        Sql_MyCommonErrorMessage_DataSet = null;
            //    }
            //}
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //objWS_SalesDistribution = new WS_DentaSoft.WS_SalesDistribution();
            //SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            //DataSet Sql_MyDataSet = new DataSet();
            //DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            //try
            //{
            //    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

            //    //*** Screen wise changes for parameter
            //    Sql_MyDataSet = objWS_SalesDistribution.SD_MPriceList_Search(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, Convert.ToByte(cmbPriceListType.SelectedValue.Equals("") ? "0" : cmbPriceListType.SelectedValue), Convert.ToInt16(cmbCurrency.SelectedValue.Equals("") ? "0" : cmbCurrency.SelectedValue), txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? "1/1/1900" : dtpEffectiveFrom.SelectedDate.ToString()), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? "1/1/1900" : dtpEffectiveTo.SelectedDate.ToString()), false, out SQL_MyDataAdapter);

            //    //$$$ If in search system found records
            //    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
            //    {
            //        Session["SD_MPriceList_DataSet"] = Sql_MyDataSet;
            //        Session["SD_MPriceList_DataAdapter"] = SQL_MyDataAdapter;

            //        pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
            //        ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

            //        pvarScreenInEditMode = true;
            //        ViewState["ScreenInEditMode"] = pvarScreenInEditMode;

            //        Set_Control_Value_From_DataSet();
            //        Set_Operation_Button();

            //        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count.ToString() + " " + Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            //    }
            //    //$$$ If in search system not found record
            //    else
            //    {
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
            //    }
            //}
            //catch
            //{
            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString();
            //}
            //finally
            //{
            //    objWS_SalesDistribution = null;
            //    Sql_MyDataSet = null;
            //    Sql_MyCommonErrorMessage_DataSet = null;
            //    SQL_MyDataAdapter = null;
            //}
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ////objWS_SalesDistribution = new DentaSoft.WebRef_Admin.WS_Admin();
            //objWS_SalesDistribution = new WS_DentaSoft.WS_SalesDistribution();

            //int varError_Number = 0;

            //DataSet Sql_MyDataSet = new DataSet();
            //DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

            //try
            //{
            //    Sql_MyDataSet = (DataSet)Session["SD_MPriceList_DataSet"];
            //    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

            //    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            //    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count;

            //    int varDeletedPriceListID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows[pvarDataSet_RowCounter]["PriceListID"]; ;

            //    //$$$ If delete from dataset is successful
            //    if (Delete_From_DataSet(Sql_MyDataSet))
            //    {
            //        //*** Screen wise changes for parameter
            //        varError_Number = objWS_SalesDistribution.SD_MPriceList_Delete(varDeletedPriceListID);

            //        //$$$ If delete from database is successful
            //        if (varError_Number == 0)
            //        {
            //            Sql_MyDataSet.AcceptChanges();
            //            Session["SD_MPriceList_DataSet"] = Sql_MyDataSet;

            //            //$$$ If only one record was present and that was deleted suceessfully.
            //            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
            //            {
            //                Clear_Page_Control();
            //                Set_Operation_Button();
            //            }
            //            //$$$ If last record was deleted and that was deleted suceessfully.
            //            else if (varTotalCount == (pvarDataSet_RowCounter + 1))
            //            {
            //                ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
            //            }

            //            Set_Control_Value_From_DataSet();
            //            Set_Navigate_Button();

            //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
            //        }
            //        //$$$ If delete from database is not successful
            //        else
            //        {
            //            Sql_MyDataSet.RejectChanges();
            //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //        }
            //    }
            //    //$$$ If delete from dataset is not successful
            //    else
            //    {
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
            //    }
            //}
            //catch
            //{
            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
            //}
            //finally
            //{
            //    objWS_SalesDistribution = null;
            //    Sql_MyDataSet = null;
            //    Sql_MyCommonErrorMessage_DataSet = null;
            //}
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            //DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            //Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
            //try
            //{
            //    ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

            //    Set_Control_Value_From_DataSet();
            //    Set_Navigate_Button();

            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            //}
            //catch
            //{
            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            //}
            //finally
            //{
            //    Sql_MyCommonErrorMessage_DataSet = null;
            //}
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            //DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            //Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
            //try
            //{
            //    ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
            //    Set_Control_Value_From_DataSet();
            //    Set_Navigate_Button();

            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            //}
            //catch
            //{
            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            //}
            //finally
            //{
            //    Sql_MyCommonErrorMessage_DataSet = null;
            //}
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            //int varMoveToRecordCounter;
            //DataSet Sql_MyDataSet = new DataSet();
            //DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

            //try
            //{
            //    Sql_MyDataSet = (DataSet)Session["SD_MPriceList_DataSet"];
            //    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

            //    varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

            //    //$$$ If provided record count information valid.
            //    if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count) && ((varMoveToRecordCounter) >= 0))
            //    {
            //        ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
            //        Set_Control_Value_From_DataSet();
            //        Set_Navigate_Button();

            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
            //    }
            //    //$$$ If provided record count information is not valid.
            //    else
            //    {
            //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString();
            //    }
            //}
            //catch
            //{
            //    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
            //}
            //finally
            //{
            //    Sql_MyDataSet = null;
            //    Sql_MyCommonErrorMessage_DataSet = null;
            //}
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            //Clear_Page_Control();
            //Set_Operation_Button();
        }

        protected void btnExit_Click(object sender, EventArgs e)
        {
            Response.Redirect("pg_Exit.aspx");
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            ////$$$ If Screen in edit mode
            //if ((bool)ViewState["ScreenInEditMode"] == true)
            //{

            //    DataSet Sql_MyDataSet = new DataSet();
            //    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            //    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            //    try
            //    {
            //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
            //        SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_MPriceList_DataAdapter"];

            //        SQL_MyDataAdapter.Fill(Sql_MyDataSet);

            //        //$$$ If in search system found records
            //        if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
            //        {
            //            Session["SD_MPriceList_DataSet"] = Sql_MyDataSet;

            //            if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count)
            //            {
            //                pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
            //                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
            //            }
            //            Set_Control_Value_From_DataSet();
            //            Set_Operation_Button();

            //            lblMessage.Text = lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MPriceList].Rows.Count.ToString() + " " + Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
            //        }
            //        //$$$ If in search system not found records
            //        else
            //        {
            //            Clear_Page_Control();
            //            Set_Operation_Button();
            //            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
            //        }
            //    }
            //    catch
            //    {
            //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString();
            //    }
            //    finally
            //    {
            //        Sql_MyDataSet = null;
            //        Sql_MyCommonErrorMessage_DataSet = null;
            //        SQL_MyDataAdapter = null;
            //    }
            //}
            ////$$$ If Screen in insert mode
            //else
            //{
            //    Clear_Page_Control();
            //    Set_Operation_Button();
            //}
        }

        protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        {
        //    string sSearchText = string.Empty;
        //    string windowsize = string.Empty;
        //    //if (this.ddlHospitals.SelectedValue != GeneralConstants.SELECT)
        //    //{
        //    //    sSearchText = this.ddlHospitals.SelectedItem.Text;
        //    //}

        //    windowsize = "width=632,height=386";
        //    //BL_Common.Common.PopUpWindow(this, txtCode.Text, "1", sSearchText, windowsize, "YES", "NO");
        }

        //public DataTable GetDataTable(string query)
        //{
        //    String ConnString = ConfigurationManager.ConnectionStrings["DentaSoftConnectionString"].ConnectionString;
        //    SqlConnection conn = new SqlConnection(ConnString);
        //    SqlDataAdapter adapter = new SqlDataAdapter();
        //    adapter.SelectCommand = new SqlCommand(query, conn);

        //    DataTable myDataTable = new DataTable();

        //    conn.Open();
        //    try
        //    {
        //        adapter.Fill(myDataTable);
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }

        //    return myDataTable;
        //}

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            //if ((bool)ViewState["SetReadOnlyColumn"] == true)
            //{
            //    for (int i = 0; i < grdItemInformation.Items.Count; i++)
            //    {
            //        BL_Common.Form_Common_Method.Set_Edit_Delete_Column(grdItemInformation, (Session["SD_MPriceListDetail"] as DataSet), pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
            //    }
            //    ViewState["SetReadOnlyColumn"] = false;
            //}
        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.
        //protected void grdItemInformation_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        //{
        //    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //    if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
        //    {
        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
        //        e.Canceled = true;
        //        return;
        //    }

        //    ViewState["SetReadOnlyColumn"] = true;
        //    grdItemInformation.Rebind();
        //}

        //Grid New Code
        //protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        //{
        //    if (e.RebindReason == GridRebindReason.ExplicitRebind)
        //    {
        //        grdItemInformation.DataSource = (DataSet)Session["SD_MPriceListDetail"];
        //    }
        //}

        ////Grid New Code
        ////$$$ Sets edit grid row controls style property as per requirement.
        //protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        //{
        //    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //    {
        //        GridEditableItem item = (GridEditableItem)e.Item;
        //        TextBox txtItem = (TextBox)item[pconst_grdItemInformation_Item].Controls[0];
        //        TextBox txtUOM = (TextBox)item[pconst_grdItemInformation_UOM].Controls[0];

        //        TextBox txtItemCode = (TextBox)item[pconst_grdItemInformation_ItemCode].Controls[0];
        //        TextBox txtUOMCode = (TextBox)item[pconst_grdItemInformation_UOMCode].Controls[0];

        //        RadNumericTextBox txtMinimumQuantity = (RadNumericTextBox)item[pconst_grdItemInformation_MinimumQuantity].Controls[0];
        //        RadNumericTextBox txtMaximumQuantity = (RadNumericTextBox)item[pconst_grdItemInformation_MaximumQuantity].Controls[0];

        //        RadNumericTextBox txtBaseRate = (RadNumericTextBox)item[pconst_grdItemInformation_BaseRate].Controls[0];
        //        RadNumericTextBox txtPricingFactor= (RadNumericTextBox)item[pconst_grdItemInformation_PricingFactor].Controls[0];

        //        RadNumericTextBox txtMinimumRate = (RadNumericTextBox)item[pconst_grdItemInformation_MinimumRate].Controls[0];
        //        RadNumericTextBox txtActualRate= (RadNumericTextBox)item[pconst_grdItemInformation_ActualRate].Controls[0];
        //        txtActualRate.ReadOnly = true;
        //        RadNumericTextBox txtMaximumRate = (RadNumericTextBox)item[pconst_grdItemInformation_MaximumRate].Controls[0];

        //        RadComboBox cmbRoundTypeID = (RadComboBox)item[pconst_grdItemInformation_RoundTypeID].Controls[0];

        //        TextBox txtRemark= (TextBox)item[pconst_grdItemInformation_Remark].Controls[0];
        //        TextBox txtRemark1 = (TextBox)item[pconst_grdItemInformation_Remark1].Controls[0];

        //        txtItemCode.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_ItemCode].HeaderStyle.Width;

        //        txtItem.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_Item].HeaderStyle.Width;
        //        //multilanguage
        //        if (objLogin_Information.MultiLanguageSupported == true)
        //        {
        //            txtItem.ReadOnly = true;
        //            txtItem.BorderStyle = BorderStyle.None;
        //        }
        //        else
        //        {
        //            txtItem.Font.Bold = true;
        //        }

        //        txtUOMCode.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_UOMCode].HeaderStyle.Width;
        //        txtUOMCode.ReadOnly = true;
        //        txtUOMCode.BorderStyle = BorderStyle.None;

        //        txtUOM.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_UOM].HeaderStyle.Width;
        //        txtUOM.ReadOnly = true;
        //        txtUOM.BorderStyle = BorderStyle.None;

        //        txtMaximumQuantity.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_MaximumQuantity].HeaderStyle.Width;
        //        txtMinimumQuantity.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_MinimumQuantity].HeaderStyle.Width;
        //        txtBaseRate.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_BaseRate].HeaderStyle.Width;
        //        txtPricingFactor.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_PricingFactor].HeaderStyle.Width;
        //        txtMaximumRate.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_MaximumRate].HeaderStyle.Width;
        //        txtMinimumRate.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_MinimumRate].HeaderStyle.Width;

        //        cmbRoundTypeID.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_RoundTypeID].HeaderStyle.Width;


        //        //txtStorageLocationDescription.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_StorageLocationDescription].HeaderStyle.Width;
        //        //if (objLogin_Information.MultiLanguageSupported == true)
        //        //{
        //        //    txtStorageLocationDescription.ReadOnly = true;
        //        //    txtStorageLocationDescription.BorderStyle = BorderStyle.None;
        //        //}
        //        //else
        //        //{
        //        //    txtStorageLocationDescription.Font.Bold = true;
        //        //}


        //        txtRemark.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_Remark].HeaderStyle.Width;
        //        txtRemark1.Width = item.OwnerTableView.Columns[pconst_grdItemInformation_ColIndex_Remark1].HeaderStyle.Width;

        //    }
        //}

        ////Grid New Code
        ////$$$ binds dropdown columns combo with event.
        //protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        //{
        //    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //    {
        //        //multilanguage
        //        TextBox txtItem;
        //        if (objLogin_Information.MultiLanguageSupported == true)
        //        {
        //            txtItem = (e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox;
        //        }
        //        else
        //        {
        //            txtItem = (e.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox;
        //        }

        //        RadNumericTextBox txtBaseRate = (e.Item as GridEditableItem)[pconst_grdItemInformation_BaseRate].Controls[0] as RadNumericTextBox;
        //        RadNumericTextBox txtPricingFactor = (e.Item as GridEditableItem)[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox;
        //        RadComboBox cmbRoundType = (e.Item as GridEditableItem)[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox;
        //        RadNumericTextBox txtMaximumQuantity = (e.Item as GridEditableItem)[pconst_grdItemInformation_MaximumQuantity].Controls[0] as RadNumericTextBox;
        //        RadNumericTextBox txtMinimumQuantity = (e.Item as GridEditableItem)[pconst_grdItemInformation_MinimumQuantity].Controls[0] as RadNumericTextBox;
        //        CheckBox chkFixedRate = (e.Item as GridEditableItem)[pconst_grdItemInformation_FixedRate].Controls[0] as CheckBox;
        //        RadNumericTextBox txtMaximumRate = (e.Item as GridEditableItem)[pconst_grdItemInformation_MaximumRate].Controls[0] as RadNumericTextBox;
        //        RadNumericTextBox txtMinimumRate = (e.Item as GridEditableItem)[pconst_grdItemInformation_MinimumRate].Controls[0] as RadNumericTextBox;

        //        txtBaseRate.AutoPostBack = true;
        //        txtPricingFactor.AutoPostBack = true;
        //        cmbRoundType.AutoPostBack = true;

        //        txtBaseRate.TextChanged += new EventHandler(GetActualRate);
        //        txtPricingFactor.TextChanged += new EventHandler(GetActualRate);
        //        cmbRoundType.SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(GetActualRate); ;

        //        txtMaximumRate.AutoPostBack = true;
        //        txtMinimumRate.AutoPostBack = true;
        //        chkFixedRate.AutoPostBack = true;

        //        txtItem.AutoPostBack = true;
        //        txtItem.TextChanged += new EventHandler(txtItem_TextChanged);
        //    }
        //}

        ////Grid New Code
        //protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        //{
        //    //$$$ If New row or exiting row information confirmed by user
        //    if (
        //        (e.CommandName == RadGrid.PerformInsertCommandName)
        //        || (e.CommandName == RadGrid.UpdateCommandName)
        //        || (e.CommandName == RadGrid.DeleteCommandName)
        //       )
        //    {
        //        Update_Single_Row_In_Dataset(e);
        //    }
        //    else if (e.CommandName == RadGrid.RebindGridCommandName)
        //    {
        //        Session["SD_MPriceListDetail"] = null;
        //        Session["SD_MPriceListDetail"] = (Session["SD_MPriceListDetail_Original"] as DataSet).Copy();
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
        //        ViewState["SetReadOnlyColumn"] = true;

        //        if (e.CommandName == RadGrid.EditCommandName)
        //        {
        //            if (e.Item.OwnerTableView.IsItemInserted == true)
        //            {
        //                e.Canceled = true;
        //            }
        //        }

        //        if (e.CommandName == RadGrid.InitInsertCommandName)
        //        {
        //            if (grdItemInformation.EditItems.Count != 0)
        //            {
        //                e.Canceled = true;
        //            }
        //        }
        //    }
        //}

        ////Grid New Code
        //private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        //{
        //    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["SD_MPriceList_Screen_Initial_Information_Session"];
        //        if (varColumnUniqueName == pconst_grdItemInformation_ItemCode)
        //        {
        //            lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
        //        }
        //        if (varColumnUniqueName == pconst_grdItemInformation_BaseRate)
        //        {
        //            lblMessage.Text = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
        //        }
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //    finally
        //    {
        //        SQL_MyScreenInitialInformation_DataSet = null;
        //    }
        //}

        ////multilanguage
        ////Grid New Code
        //private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        //{
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    try
        //    {
        //        if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //        {
        //            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MPriceListDetail"];
        //            DataRow DataSet_Row = null;
        //            string varCompulsary_Column_UniqueName;

        //            if (e.Item.OwnerTableView.IsItemInserted)
        //            {
        //                DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
        //            }
        //            else
        //            {
        //                DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
        //            }

        //            BL_Common.Form_Common_Method.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, SQL_MyDataSet_Detail_Information, out varCompulsary_Column_UniqueName);

        //            if (varCompulsary_Column_UniqueName != "")
        //            {
        //                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
        //                e.Canceled = true;
        //            }
        //            else
        //            {
        //                if (e.Item.OwnerTableView.IsItemInserted)
        //                {
        //                    DataSet_Row[pconst_grdItemInformation_Delete] = false;
        //                    DataSet_Row[pconst_grdItemInformation_PriceListDetailID] = 0;
        //                    //DataSet_Row[pconst_grdItemInformation_ActualRate] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ActualRate].ToString();

        //                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

        //                    Session["SD_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
        //                    grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
        //                }
        //                else
        //                {
        //                    DataSet_Row[pconst_grdItemInformation_Edit] = true;
        //                    Session["SD_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
        //                }
        //            }
        //        }
        //        else
        //        {
        //            SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MPriceListDetail"];
        //            SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.CurrentPageIndex * grdItemInformation.PageSize) + e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.CurrentPageIndex * grdItemInformation.PageSize) + e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.CurrentPageIndex * grdItemInformation.PageSize) + e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
        //            Session["SD_MPriceListDetail"] = SQL_MyDataSet_Detail_Information;
        //        }
        //    }
        //    catch
        //    {
        //        DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
        //        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

        //        lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
        //        Sql_MyCommonErrorMessage_DataSet = null;
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Detail_Information = null;
        //    }
        //}

        ////multilanguage
        ////Grid New Code
        //protected void GetActualRate(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem;
        //    if (sender is RadNumericTextBox)
        //    {
        //        varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
        //    }
        //    else
        //    {
        //        varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
        //    }

        //    RadNumericTextBox txtBaseRate = varGridEditableItem[pconst_grdItemInformation_BaseRate].Controls[0] as RadNumericTextBox;
        //    RadNumericTextBox txtPricingFactor = varGridEditableItem[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox;
        //    RadNumericTextBox txtActualRate = varGridEditableItem[pconst_grdItemInformation_ActualRate].Controls[0] as RadNumericTextBox;
        //    RadComboBox cmbRoundType = varGridEditableItem[pconst_grdItemInformation_RoundTypeID].Controls[0] as RadComboBox;

        //    decimal varActualRate = (Convert.ToDecimal(txtBaseRate.Text.Trim().Equals("") ? "0" : txtBaseRate.Text.Trim()) * Convert.ToDecimal(txtPricingFactor.Text.Trim().Equals("") ? "1" : txtPricingFactor.Text.Trim()));
        //    byte varRoundType = Convert.ToByte(cmbRoundType.SelectedValue.Equals("") ? "1" : cmbRoundType.SelectedValue);
        //    switch (varRoundType)
        //    {
        //        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Actual:
        //            break;
        //        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Ceiling:
        //            varActualRate = Math.Ceiling(varActualRate);
        //            break;
        //        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Floor:
        //            varActualRate = Math.Floor(varActualRate);
        //            break;
        //        case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Nearest:
        //            varActualRate = varActualRate + Convert.ToDecimal(0.5);
        //            varActualRate = Math.Floor(varActualRate);
        //            break;
        //        //case (byte)BL_Common.Common.Enum_Auto_common_roundtype.Higher_Five_Paisa:
        //        //    varActualRate = 5;
        //        //    break;
        //    }
        //    txtActualRate.Text = varActualRate.ToString();
        //}

        //protected void txtItem_TextChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            
        //    TextBox txtItem = varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox;
        //    TextBox txtItemID = varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as TextBox;
        //    TextBox txtItemCode = varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox;

        //    TextBox txtUOMID = varGridEditableItem[pconst_grdItemInformation_UOMID].Controls[0] as TextBox;
        //    TextBox txtUOMCode = varGridEditableItem[pconst_grdItemInformation_UOMCode].Controls[0] as TextBox;
        //    TextBox txtUOM = varGridEditableItem[pconst_grdItemInformation_UOM].Controls[0] as TextBox;

        //    DataRow My_DataRow;
        //    if (objLogin_Information.MultiLanguageSupported == true)
        //    {
        //        if (txtItemCode.Text != "")
        //        {
        //            Search.Quick_Search(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtItemCode.Text.ToString(), out My_DataRow);

        //            txtItemID.Text = My_DataRow["ID"].ToString();
        //            txtItemCode.Text = My_DataRow["Code"].ToString();
        //            txtItem.Text = My_DataRow["Description"].ToString();

        //            txtUOMID.Text = My_DataRow["BaseUOMID"].ToString();
        //            txtUOMCode.Text = My_DataRow["BaseUOMCode"].ToString();
        //            txtUOM.Text = My_DataRow["BaseUOM"].ToString();
        //        }
        //        else
        //        {
        //            txtItemID.Text = "";
        //            txtItemCode.Text = "";
        //            txtItem.Text = "";

        //            txtUOMID.Text = "";
        //            txtUOMCode.Text = "";
        //            txtUOM.Text = "";
        //        }
        //    }
        //    else
        //    {
        //        if (txtItem.Text != "")
        //        {
        //            Search.Quick_Search(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtItem.Text.ToString(), out My_DataRow);
        //            txtItemID.Text = My_DataRow["ID"].ToString();
        //            txtItemCode.Text = My_DataRow["Code"].ToString();
        //            txtItem.Text = My_DataRow["Description"].ToString();

        //            txtUOMID.Text = My_DataRow["BaseUOMID"].ToString();
        //            txtUOMCode.Text = My_DataRow["BaseUOMCode"].ToString();
        //            txtUOM.Text = My_DataRow["BaseUOM"].ToString();
        //        }
        //        else
        //        {
        //            txtItemID.Text = "";
        //            txtItemCode.Text = "";
        //            txtItem.Text = "";

        //            txtUOMID.Text = "";
        //            txtUOMCode.Text = "";
        //            txtUOM.Text = "";
        //        }
        //    }
        //}
        ////multilanguage
        ////Grid New Code

        ////Grid New Code
        ////Grid New Code
        //private void Get_Description_From_Code(object sender, string varCode_Column_UniqueName, string varDescription_Column_UniqueName, string varID_Column_UniqueName, string varUOMCode_Column_UniqueName, string varUOMDescription_Column_UniqueName, string varUOMID_Column_UniqueName)
        //{
        //    GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
        //    TextBox txtDescription = varGridEditableItem[varDescription_Column_UniqueName].Controls[0] as TextBox;
        //    TextBox txtID = varGridEditableItem[varID_Column_UniqueName].Controls[0] as TextBox;

        //    if (varCode_Column_UniqueName == pconst_grdItemInformation_ItemCode || varCode_Column_UniqueName == pconst_grdItemInformation_Item)
        //    {

        //        if ((varGridEditableItem[varCode_Column_UniqueName].Controls[0] as TextBox).Text != "")
        //        {
        //            TextBox txtUOMID = varGridEditableItem[varUOMID_Column_UniqueName].Controls[0] as TextBox;
        //            TextBox txtUOMCode = varGridEditableItem[varUOMCode_Column_UniqueName].Controls[0] as TextBox;
        //            TextBox txtUOM = varGridEditableItem[varUOMDescription_Column_UniqueName].Controls[0] as TextBox;
        //            DataRow My_DataRow;
        //            Search.Quick_Search(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, (varGridEditableItem[varCode_Column_UniqueName].Controls[0] as TextBox).Text.ToString(), out My_DataRow);
        //            txtID.Text = My_DataRow["ID"].ToString();
        //            txtDescription.Text = My_DataRow["Description"].ToString();

        //            txtUOMID.Text = My_DataRow["BaseUOMID"].ToString();
        //            txtUOMCode.Text = My_DataRow["BaseUOMCode"].ToString();
        //            txtUOM.Text = My_DataRow["BaseUOM"].ToString();
        //        }
        //        else
        //        {
        //            txtID.Text = "";
        //            txtDescription.Text = "";

        //            TextBox txtUOMID = varGridEditableItem[varUOMID_Column_UniqueName].Controls[0] as TextBox;
        //            TextBox txtUOMCode = varGridEditableItem[varUOMCode_Column_UniqueName].Controls[0] as TextBox;
        //            TextBox txtUOM = varGridEditableItem[varUOMDescription_Column_UniqueName].Controls[0] as TextBox;

        //            txtUOMID.Text = "";
        //            txtUOMCode.Text = "";
        //            txtUOM.Text = "";
        //        }
        //    }
        //}

        //protected void dsRoundType_Init(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        dsRoundType.SelectCommand = "usp_list_auto_common_roundtype";
        //        dsRoundType.DataSourceMode = SqlDataSourceMode.DataReader;

        //        Parameter p1 = new Parameter("LoginLanguageID", TypeCode.Byte, objLogin_Information.LoginLanguageID.ToString());

        //        dsRoundType.SelectParameters.Add(p1);

        //        dsRoundType.SelectCommandType = SqlDataSourceCommandType.StoredProcedure;
        //        dsRoundType.ConnectionString = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //    }
        //    catch
        //    {
        //    }
        //}

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
        //    bool varReferenceWise = true;
        //    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfReferencePriceList.Value), false, varReferenceWise);
        }

        //protected void txtReferencePriceList_TextChanged(object sender, EventArgs e)
        //{
        //    if (!txtReferencePriceList.Text.Equals(""))
        //    {
        //        DataRow My_DataRow;
        //        Search.Quick_Search(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtReferencePriceList.Text.Trim(), out My_DataRow);
        //        hdfReferencePriceList.Value = My_DataRow["ID"].ToString();
        //        txtReferencePriceListDescription.Text = My_DataRow["Description"].ToString();

        //    }
        //    else
        //    {
        //        txtReferencePriceListDescription.Text = "";
        //        hdfReferencePriceList.Value = "";
        //    }
        //}
        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["DENTASOFTConnectionString"].ConnectionString;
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

        protected void grdPreferenceHeadingInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdPreferenceHeadingInformation.DataSource = GetDataTable("SELECT top 10 Discontinued AS [Default], Discontinued AS [NumberingType], ProductName AS [NumberingTypeDescription], ProductName AS [Prefix], productname AS [Suffix], Productname As [StartingFrom], productname as [LastGeneratedNo], productname as [effectivefrom], productname as [Effectiveto] FROM Table_1");
        }

        protected void grdPreferenceQuestions_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdPreferenceQuestions.DataSource = GetDataTable("SELECT top 10 Discontinued AS [Default], Discontinued AS [NumberingType], ProductName AS [NumberingTypeDescription], ProductName AS [Prefix], productname AS [Suffix], Productname As [StartingFrom], productname as [LastGeneratedNo], productname as [effectivefrom], productname as [Effectiveto] FROM Table_1");
        }

        protected void grdApplicableProductInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdApplicableProductInformation.DataSource = GetDataTable("SELECT Attribute as [InformationType], '' As [Description] FROM Table_3");
        }

        protected void grdQuestionChoices_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdQuestionChoices.DataSource = GetDataTable("SELECT Attribute as [InformationType], '' As [Description] FROM Table_2");
        }
    }
}