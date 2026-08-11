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

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItem_SalesInformation : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_MItem_SalesInfo = 0;
        const byte pconstDataSet_Table_MItem_SalesInfo_Detail = 0;
        const byte pconstDataSet_Table_fn_MM_mitem_sales_info_warehouse_detail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        int pvarDataSet_RowCounter;

        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_SalesOrganizationID = "SalesOrganizationID";
        const string pconst_grdItemInformation_DistributionChannelID = "DistributionChannelID";
        const string pconst_grdItemInformation_OrganizationUnitID = "OrganizationUnitID#";
        const string pconst_grdItemInformation_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdItemInformation_OrganizationUnit = "OrganizationUnit$";
        const string pconst_grdItemInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdItemInformation_Currency = "Currency";
        const string pconst_grdItemInformation_ParentPricelistID = "ParentPricelistID#";
        const string pconst_grdItemInformation_ParentPricelistCode = "ParentPricelistCode@";
        const string pconst_grdItemInformation_ParentPricelist = "ParentPricelist$";
        const string pconst_grdItemInformation_ParentPricelistIsFix = "PricelistIsFix";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_OrganizationUnitID_Old = "OrganizationUnitID_Old";
        const string pconst_grdItemInformation_ParentPricelistID_Old = "ParentPricelistID_Old";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_ItemID = 2;
        const int pconst_grdItemInformation_ColIndex_SalesOrganizationID = 3;
        const int pconst_grdItemInformation_ColIndex_DistributionChannelID = 4;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnitID = 5;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnitCode = 6;
        const int pconst_grdItemInformation_ColIndex_OrganizationUnit = 7;
        const int pconst_grdItemInformation_ColIndex_CurrencyID = 8;
        const int pconst_grdItemInformation_ColIndex_Currency = 9;
        const int pconst_grdItemInformation_ColIndex_ParentPricelistID = 10;
        const int pconst_grdItemInformation_ColIndex_ParentPricelistCode = 11;
        const int pconst_grdItemInformation_ColIndex_ParentPricelist = 12;
        const int pconst_grdItemInformation_ColIndex_PricelistIsFix = 13;
        const int pconst_grdItemInformation_ColIndex_Createdby = 14;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 15;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 16;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 17;

        const string pconst_grdWarehouseIteminfo_Edit = "Edit";
        const string pconst_grdWarehouseIteminfo_Delete = "Delete";
        const string pconst_grdWarehouseIteminfo_ItemID = "ItemID";
        const string pconst_grdWarehouseIteminfo_SalesOrganizationID = "SalesOrganizationID";
        const string pconst_grdWarehouseIteminfo_DistributionChannelID = "DistributionChannelID";
        const string pconst_grdWarehouseIteminfo_WarehouseID = "WarehouseID#";
        const string pconst_grdWarehouseIteminfo_WarehouseCode = "WarehouseCode@";
        const string pconst_grdWarehouseIteminfo_Warehouse = "Warehouse$";
        const string pconst_grdWarehouseIteminfo_CurrencyID = "CurrencyID";
        const string pconst_grdWarehouseIteminfo_Currency = "Currency";
        const string pconst_grdWarehouseIteminfo_ParentPricelistID = "ParentPricelistID#";
        const string pconst_grdWarehouseIteminfo_ParentPricelistCode = "ParentPricelistCode@";
        const string pconst_grdWarehouseIteminfo_ParentPricelist = "ParentPricelist$";
        const string pconst_grdWarehouseIteminfo_PricelistIsFix = "PricelistIsFix";
        const string pconst_grdWarehouseIteminfo_Createdby = "Createdby";
        const string pconst_grdWarehouseIteminfo_CreationDate = "CreationDate";
        const string pconst_grdWarehouseIteminfo_ModifyBy = "ModifyBy";
        const string pconst_grdWarehouseIteminfo_ModificationDate = "ModificationDate";
        const string pconst_grdWarehouseIteminfo_WarehouseID_Old = "WarehouseID_Old";
        const string pconst_grdWarehouseIteminfo_ParentPricelistID_Old = "ParentPricelistID_Old";

        const int pconst_grdWarehouseIteminfo_ColIndex_Edit = 0;
        const int pconst_grdWarehouseIteminfo_ColIndex_Delete = 1;
        const int pconst_grdWarehouseIteminfo_ColIndex_ItemID = 2;
        const int pconst_grdWarehouseIteminfo_ColIndex_SalesOrganizationID = 3;
        const int pconst_grdWarehouseIteminfo_ColIndex_DistributionChannelID = 4;
        const int pconst_grdWarehouseIteminfo_ColIndex_WarehouseID = 5;
        const int pconst_grdWarehouseIteminfo_ColIndex_WarehouseCode = 6;
        const int pconst_grdWarehouseIteminfo_ColIndex_Warehouse = 7;
        const int pconst_grdWarehouseIteminfo_ColIndex_CurrencyID = 8;
        const int pconst_grdWarehouseIteminfo_ColIndex_Currency = 9;
        const int pconst_grdWarehouseIteminfo_ColIndex_ParentPricelistID = 10;
        const int pconst_grdWarehouseIteminfo_ColIndex_ParentPricelistCode = 11;
        const int pconst_grdWarehouseIteminfo_ColIndex_ParentPricelist = 12;
        const int pconst_grdWarehouseIteminfo_ColIndex_PricelistIsFix = 13;
        const int pconst_grdWarehouseIteminfo_ColIndex_Createdby = 14;
        const int pconst_grdWarehouseIteminfo_ColIndex_CreationDate = 15;
        const int pconst_grdWarehouseIteminfo_ColIndex_ModifyBy = 16;
        const int pconst_grdWarehouseIteminfo_ColIndex_ModificationDate = 17;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvItemCode.ErrorMessage = (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSalesOrganizationCode.ErrorMessage = (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDistributionChannel.ErrorMessage = (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvBaseUnitOfMeasure.ErrorMessage = (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //rqfvSalesUnitOfMeasure.ErrorMessage = (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();

                rqfvFlatCommissionAmount.ErrorMessage = (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();
                //rqfvCommissionInPercent.ErrorMessage = (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();

                // rqfvMinDeliveryUnitCode.ErrorMessage = (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvCommisionGroup.ErrorMessage = (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                //rqfvVolumeRebateGroup.ErrorMessage = (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());

            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["MM_MItem_SalesInfo_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                ////*** Screen wise changes                

                hdfSalesOrganizationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                txtSalesOrganizationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                txtSalesOrganization.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();
                txtSalesOrganizationCode.ReadOnly = true;
                txtItemCode.ReadOnly = true;
                txtDistributionChannelCode.ReadOnly = true;
                imgbtnSalesOrganization.Enabled = false;
                imgbtnDistributionChannel.Enabled = false;
                hdfDistributionChannelID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DistributionChannelID"].ToString();
                txtDistributionChannelCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"].ToString();
                txtDistributionChannel.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DistributionChannel"].ToString();

                hdfSalesUnitOfMeasureID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesUOMID"].ToString();
                txtSalesUnitOfMeasureCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesUOMCode"].ToString();
                txtSalesUnitOfMeasureDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesUOM"].ToString();

                chkCashDiscount.Checked = Convert.ToBoolean((Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["CashDiscount"]));
                //txtMinOrderQuantity.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["MinimumOrderQuantity"].ToString();
                //txtMinDeliveryQuantity.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["MinimumDeliveryQuantity"].ToString();

                // hdfMinDeliveryUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DeliveryUOMID"].ToString();
                //txtMinDeliveryUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DeliveryUOMCode"].ToString();
                //txtMinDeliveryUnitDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DeliveryUOM"].ToString();

                /////
                optbtnCommissionInPercent.Checked = (bool)Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["IsCommissionOnPercentage"];

                if (optbtnCommissionInPercent.Checked == true)
                {
                    // rqfvCommissionInPercent is commnented coz as per new rermnt it will not be comp..
                    optbtnFlatCommissionAmount.Checked = false;
                    optbtnFlatCommissionAmount.Font.Bold = false;
                    txtFlatCommissionAmount.ReadOnly = true;
                    rqfvFlatCommissionAmount.Enabled = false;
                    txtFlatCommissionAmount.Text = "";

                    optbtnCommissionInPercent.Font.Bold = true;
                    //rqfvCommissionInPercent.Enabled = true;
                    txtCommissionInPercent.ReadOnly = false;
                    txtCommissionInPercent.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["CommissionPercentage"].ToString());
                }
                else
                {
                    optbtnFlatCommissionAmount.Checked = true;
                    optbtnFlatCommissionAmount.Font.Bold = true;
                    txtFlatCommissionAmount.ReadOnly = false;
                    rqfvFlatCommissionAmount.Enabled = true;
                    txtFlatCommissionAmount.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["FlatCommissionAmount"].ToString();

                    optbtnCommissionInPercent.Font.Bold = false;
                    //rqfvCommissionInPercent.Enabled = false;
                    txtCommissionInPercent.ReadOnly = true;
                    txtCommissionInPercent.Text = "";
                }


                hdfVolumeRebateGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["VolumeRebateGroupID"].ToString();
                txtVolumeRebateGroupCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["VolumeRebateGroupCode"].ToString();
                txtVolumeRebateGroupDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["VolumeRebateGroup"].ToString();
                ///////
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), false);
                ////*** Screen wise changes
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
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

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varItemID, int varSalesOrganizationID, int varDistributionChannelID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_WarehouseInformation = new DataSet();
            try
            {
                if (varFromClearScreen == true)
                {
                    (Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    Session["MM_MItem_SalesInfo_Detail_Original"] = (Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Copy();

                    (Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Tables[0].Rows.Clear();
                    Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset_Original"] = (Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Copy();

                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    ////*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MItem_SalesInformation_Search_Detail_Information(varItemID, varSalesOrganizationID, varDistributionChannelID);

                    SQL_MyDataSet_Detail_WarehouseInformation = objWS_MaterialManagement.MM_MItem_SalesInformation_Search_WarehouseDetail_Information(varItemID, varSalesOrganizationID, varDistributionChannelID);

                    Session["MM_MItem_SalesInfo_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_MItem_SalesInfo_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] = SQL_MyDataSet_Detail_WarehouseInformation;
                    Session["MM_MItem_SalesInfo_WarehouseDetail_Original"] = SQL_MyDataSet_Detail_WarehouseInformation.Copy();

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

        private void Set_Grid_Value_From_DataSet(int varItemID, int varSalesOrganizationID, int varDistributionChannelID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varItemID, varSalesOrganizationID, varDistributionChannelID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                    grdItemInformation.DataSource = (DataSet)Session["MM_MItem_SalesInfo_Detail_Dataset"];
                    grdItemInformation.DataBind();

                    BL_Common.Grid_Common_Function.Clear_Grid(grdWarehouseIteminfo);
                    grdWarehouseIteminfo.DataSource = (DataSet)Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"];
                    grdWarehouseIteminfo.DataBind();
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
                Sql_MyDataSet = (DataSet)Session["MM_MItem_SalesInfo_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                ////*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"] = hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"] = txtSalesOrganizationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesOrganization"] = txtSalesOrganization.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"] = hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DistributionChannel"] = txtDistributionChannelCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DistributionChannel"] = txtDistributionChannel.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesUOMID"] = hdfSalesUnitOfMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesUnitOfMeasureID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesUOMCode"] = txtSalesUnitOfMeasureCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesUOM"] = txtSalesUnitOfMeasureDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["CashDiscount"] = chkCashDiscount.Checked;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["MinimumOrderQuantity"] = txtMinOrderQuantity.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinOrderQuantity.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["MinimumDeliveryQuantity"] = txtMinDeliveryQuantity.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinDeliveryQuantity.Text.Trim();

                //Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DeliveryUOMID"] = hdfMinDeliveryUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMinDeliveryUnitID.Value;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DeliveryUOMCode"] = txtMinDeliveryUnitCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DeliveryUOM"] = txtMinDeliveryUnitDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["IsCommissionOnPercentage"] = optbtnCommissionInPercent.Checked;

                if (optbtnCommissionInPercent.Checked == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["FlatCommissionAmount"] = txtFlatCommissionAmount.Text.Trim();
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["CommissionPercentage"] = 0;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["FlatCommissionAmount"] = 0;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["CommissionPercentage"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtCommissionInPercent.Text.Trim());
                }

                /////                


                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["VolumeRebateGroupID"] = hdfVolumeRebateGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeRebateGroupID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["VolumeRebateGroupCode"] = txtVolumeRebateGroupCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["VolumeRebateGroup"] = txtVolumeRebateGroupDescription.Text.Trim();
                ///////


                ////*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["MM_MItem_SalesInfo_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter].Delete();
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

        private void Clear_Page_Control()
        {

            try
            {
                //*** Screen wise changes
                hdfSalesOrganizationID.Value = "";
                txtSalesOrganizationCode.Text = "";
                txtSalesOrganization.Text = "";
                txtSalesOrganizationCode.ReadOnly = false;
                txtItemCode.ReadOnly = false;
                txtDistributionChannelCode.ReadOnly = false;
                hdfDistributionChannelID.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                imgbtnSalesOrganization.Enabled = true;
                imgbtnDistributionChannel.Enabled = true;
                hdfSalesUnitOfMeasureID.Value = "";
                txtSalesUnitOfMeasureCode.Text = "";
                txtSalesUnitOfMeasureDescription.Text = "";

                optbtnCommissionInPercent.Checked = false;
                optbtnFlatCommissionAmount.Checked = true;
                txtFlatCommissionAmount.Text = "";
                txtCommissionInPercent.Text = "";

                chkCashDiscount.Checked = false;
                //txtMinOrderQuantity.Text = "";
                //txtMinDeliveryQuantity.Text = "";

                //hdfMinDeliveryUnitID.Value = "";
                //txtMinDeliveryUnitCode.Text = "";
                //txtMinDeliveryUnitDescription.Text = "";

                /////                


                txtVolumeRebateGroupCode.Text = "";
                txtVolumeRebateGroupDescription.Text = "";


                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["MM_MItem_SalesInfo_DataAdapter"] = null;
                Session["MM_MItem_SalesInfo_DataSet"] = null;


                Session["MM_MItem_SalesInfo_WarehouseDetail_DataSet"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), false);

                //*** Screen wise changes set focus on first control of page.
                // $$$ If code generation setting is automatic.
                Set_Focus_To_Next_Control(txtItemCode);

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
            finally
            {

            }
        }

        #endregion

        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtItemCode || sender == imgbtnItem)
            {
                if (txtItemCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                }
                else if (txtSalesOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (txtSalesUnitOfMeasureCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesUnitOfMeasureCode);
                }
                //else if (txtMinDeliveryUnitCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinDeliveryUnitCode);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtSalesOrganizationCode || sender == imgbtnSalesOrganization)
            {
                if (txtSalesOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (txtSalesUnitOfMeasureCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesUnitOfMeasureCode);
                }
                //else if (txtMinDeliveryUnitCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinDeliveryUnitCode);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtDistributionChannelCode || sender == imgbtnDistributionChannel)
            {
                if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);
                }
                else if (txtSalesUnitOfMeasureCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesUnitOfMeasureCode);
                }
                //else if (txtMinDeliveryUnitCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinDeliveryUnitCode);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            else if (sender == txtSalesUnitOfMeasureCode || sender == imgbtnSalesUnitOfMeasure)
            {
                if (txtSalesUnitOfMeasureCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesUnitOfMeasureCode);
                }
                //else if (txtMinDeliveryUnitCode.Text == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinDeliveryUnitCode);
                //}
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
            //else if (sender == txtMinDeliveryUnitCode || sender == imgbtnMinDeliveryUnit)
            //{
            //    if (txtMinDeliveryUnitCode.Text == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinDeliveryUnitCode);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            //    }
            //}
            else if (sender == txtVolumeRebateGroupCode || sender == imgbtnVolumeRebateGrp)
            {
                if (txtVolumeRebateGroupCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtVolumeRebateGroupCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                }
            }
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn, object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                int varReturnValue = 0;

                if (Convert.ToInt32(hdfSalesUnitOfMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesUnitOfMeasureID.Value) == 0
                    && (txtCommissionInPercent.Text == "" || BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtCommissionInPercent.Text) == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && (Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Tables[0].Rows.Count == 0
                    && (Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCommissionInPercent);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (optbtnFlatCommissionAmount.Checked == true)
                //{
                //    if (Convert.ToDecimal(txtFlatCommissionAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtFlatCommissionAmount.Text) == 0)
                //    {
                //        ////rdTabStripCommissionInformation.SelectedIndex = 0;
                //        ////rdMulPageCommissionInformation.SelectedIndex = 0;
                //        ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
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
                //        ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCommissionInPercent);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

                //varReturnValue = objWS_MaterialManagement.MM_MItem_SalesInfo_SavingValidations(Convert.ToBoolean(ViewState["ScreenInEditMode"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_SalesInfo_DataSet"] as DataSet).Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["ItemID"]) : Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_SalesInfo_DataSet"] as DataSet).Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"]) : Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfSalesUnitOfMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesUnitOfMeasureID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_SalesInfo_DataSet"] as DataSet).Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesUOMID"]) : Convert.ToInt32(hdfSalesUnitOfMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesUnitOfMeasureID.Value), 
                //    Convert.ToInt32(hdfMinDeliveryUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMinDeliveryUnitID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_SalesInfo_DataSet"] as DataSet).Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DeliveryUOMID"]) : Convert.ToInt32(hdfMinDeliveryUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMinDeliveryUnitID.Value), 0, Convert.ToInt32(hdfCommisionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCommisionGroupID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_SalesInfo_DataSet"] as DataSet).Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["ParentCommissionGroupID"]) : Convert.ToInt32(hdfCommisionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCommisionGroupID.Value));

                varReturnValue = objWS_MaterialManagement.MM_MItem_SalesInfo_SavingValidations(Convert.ToBoolean(ViewState["ScreenInEditMode"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_SalesInfo_DataSet"] as DataSet).Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["ItemID"]) : Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_SalesInfo_DataSet"] as DataSet).Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"]) : Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfSalesUnitOfMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesUnitOfMeasureID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_SalesInfo_DataSet"] as DataSet).Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesUOMID"]) : Convert.ToInt32(hdfSalesUnitOfMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesUnitOfMeasureID.Value),
                    0, 0, 0, 0);

                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine:
                        {
                            ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten:
                        {
                            ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven:
                        {
                            ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBaseUnitOfMeasureCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                        {
                            ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesUnitOfMeasureCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                        {
                            ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinDeliveryUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen:
                        {
                            ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCommisiongroupCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Tables[0], pconst_grdItemInformation_ItemID, pconst_grdItemInformation_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                for (int i = 0; i < (Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {
                        varReturnValue = (objWS_MaterialManagement.MM_MItem_SalesInfo_SavingValidations_Detail(Convert.ToBoolean(ViewState["ScreenInEditMode"]),
                                        Convert.ToInt32((Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Tables[0].Rows[i]["OrganizationUnitID"]),
                                        Convert.ToInt32((Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Tables[0].Rows[i]["OrganizationUnitID_Old"]),
                                        Convert.ToInt32((Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Tables[0].Rows[i]["ParentPricelistID"]),
                                        Convert.ToInt32((Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Tables[0].Rows[i]["ParentPricelistID_Old"])));
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                                {
                                    ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarehouseIteminfo, i, pconst_grdItemInformation_OrganizationUnitCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarehouseIteminfo, i, pconst_grdItemInformation_OrganizationUnit, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                                {
                                    ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ParentPricelistCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ParentPricelist, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                for (int i = 0; i < (Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false)
                    {
                        varReturnValue = (objWS_MaterialManagement.MM_MItem_WarehouseSalesInfo_SavingValidations_Detail(Convert.ToBoolean(ViewState["ScreenInEditMode"]),
                                        Convert.ToInt32((Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Tables[0].Rows[i]["WarehouseID"]),
                                        Convert.ToInt32((Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Tables[0].Rows[i]["WarehouseID_Old"]),
                                        Convert.ToInt32((Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Tables[0].Rows[i]["ParentPricelistID"]),
                                        Convert.ToInt32((Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Tables[0].Rows[i]["ParentPricelistID_Old"])));
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen:
                                {
                                    ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_OrganizationUnitCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_OrganizationUnit, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                                {
                                    ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ParentPricelistCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_ParentPricelist, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                    }
                }
            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItem.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode, txtSalesOrganizationCode.ID, imgbtnSalesOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode, txtDistributionChannelCode.ID, imgbtnDistributionChannel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtBaseUnitOfMeasureCode, txtBaseUnitOfMeasureCode.ID, imgbtnBaseUnitOfMeasure.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtSalesUnitOfMeasureCode, txtSalesUnitOfMeasureCode.ID, imgbtnSalesUnitOfMeasure.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtMinDeliveryUnitCode, txtMinDeliveryUnitCode.ID, imgbtnMinDeliveryUnit.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, txtCommisiongroupCode, txtCommisiongroupCode.ID, imgbtnCommisionGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MVolumeRebateGroup, txtVolumeRebateGroupCode, txtVolumeRebateGroupCode.ID, imgbtnVolumeRebateGrp.ID, "", 0, "");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                try
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemSalesInformation);
                    Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemSalesInformation, hlnkHelp);

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmItemSalesInformation);

                    hdfItemID.Value = Request.QueryString["ItemID"].ToString();
                    txtItemCode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                    txtItemDescription.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());
                    hdfBaseUnitOfMeasureID.Value = Request.QueryString["BaseUOMID"].ToString();
                    txtBaseUnitOfMeasureDescription.Text = Server.UrlDecode(Request.QueryString["BaseUOM"].ToString());
                    txtBaseUnitOfMeasureCode.Text = Server.UrlDecode(Request.QueryString["BaseUOMCode"].ToString());
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    optbtnFlatCommissionAmount.Font.Bold = false;
                    rqfvFlatCommissionAmount.Enabled = false;
                    optbtnCommissionInPercent.Font.Bold = true;
                    //rqfvCommissionInPercent.Enabled = true;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), false);

                    Set_Operation_Button();

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;

                }
            }

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    try
                    {
                        int varError_Number;

                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["MM_MItem_SalesInfo_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            //varError_Number = objWS_MaterialManagement.MM_MItem_SalesInformation_Update(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value),
                            //   Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0,
                            //   Convert.ToInt32(hdfSalesUnitOfMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesUnitOfMeasureID.Value),
                            //   0,
                            //   chkCashDiscount.Checked,
                            //   Convert.ToDecimal(txtMinOrderQuantity.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinOrderQuantity.Text),
                            //   Convert.ToDecimal(txtMinDeliveryQuantity.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinDeliveryQuantity.Text),
                            //   Convert.ToInt32(hdfMinDeliveryUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMinDeliveryUnitID.Value),
                            //   Convert.ToInt32(hdfVolumeRebateGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeRebateGroupID.Value),
                            //   Convert.ToInt32(hdfCommisionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCommisionGroupID.Value),
                            //   (Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet));


                            varError_Number = objWS_MaterialManagement.MM_MItem_SalesInformation_Update(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value),
                               Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), 0,
                               Convert.ToInt32(hdfSalesUnitOfMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesUnitOfMeasureID.Value),
                               0,
                               chkCashDiscount.Checked,
                               0,
                               0,
                               0,
                               Convert.ToInt32(hdfVolumeRebateGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeRebateGroupID.Value),
                                //Convert.ToInt32(hdfCommisionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCommisionGroupID.Value),
                               optbtnCommissionInPercent.Checked,
                                Convert.ToDecimal(txtFlatCommissionAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtFlatCommissionAmount.Text.Trim()),
                                Convert.ToDecimal(txtCommissionInPercent.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtCommissionInPercent.Text.Trim())),
                               (Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet), (Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet));

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), false);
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
                            // $$$ If update into database is not sucessful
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                            }
                        }
                        // $$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            //varError_Number = objWS_MaterialManagement.MM_MItem_SalesInformation_Insert(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value),
                            //   Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                            //   0,
                            //   Convert.ToInt32(hdfSalesUnitOfMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesUnitOfMeasureID.Value),
                            //   0,
                            //   chkCashDiscount.Checked,
                            //   Convert.ToDecimal(txtMinOrderQuantity.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinOrderQuantity.Text),
                            //   Convert.ToDecimal(txtMinDeliveryQuantity.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinDeliveryQuantity.Text),
                            //   Convert.ToInt32(hdfMinDeliveryUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfMinDeliveryUnitID.Value),
                            //   Convert.ToInt32(hdfVolumeRebateGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeRebateGroupID.Value),
                            //   Convert.ToInt32(hdfCommisionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCommisionGroupID.Value),
                            //   (Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet));


                            varError_Number = objWS_MaterialManagement.MM_MItem_SalesInformation_Insert(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value),
                               Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value),
                               0,
                               Convert.ToInt32(hdfSalesUnitOfMeasureID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesUnitOfMeasureID.Value),
                               0,
                               chkCashDiscount.Checked,
                               0,
                               0,
                               0,
                               Convert.ToInt32(hdfVolumeRebateGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfVolumeRebateGroupID.Value),
                                //Convert.ToInt32(hdfCommisionGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCommisionGroupID.Value),
                               optbtnCommissionInPercent.Checked,
                                Convert.ToDecimal(txtFlatCommissionAmount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtFlatCommissionAmount.Text.Trim()),
                                Convert.ToDecimal(txtCommissionInPercent.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtCommissionInPercent.Text.Trim())),
                               (Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet), (Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet));
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //else if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                                //{
                                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PrimaryKeyContraintFail]["Description"].ToString());
                                //}
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                    }
                }
            }
        }

        private void FlatPercentCommission_Changed()
        {
            if (optbtnFlatCommissionAmount.Checked == true)
            {
                txtFlatCommissionAmount.ReadOnly = false;
                optbtnFlatCommissionAmount.Font.Bold = true;
                optbtnCommissionInPercent.Font.Bold = false;
                rqfvFlatCommissionAmount.Enabled = true;
                // rqfvCommissionInPercent.Enabled = false;
                txtCommissionInPercent.ReadOnly = true;
            }
            else
            {
                txtFlatCommissionAmount.ReadOnly = true;
                optbtnFlatCommissionAmount.Font.Bold = false;
                optbtnCommissionInPercent.Font.Bold = true;
                rqfvFlatCommissionAmount.Enabled = false;
                //rqfvCommissionInPercent.Enabled = true;
                txtCommissionInPercent.ReadOnly = false;
            }
        }

        protected void FlatPercentCommission_CheckedChanged(object sender, EventArgs e)
        {
            FlatPercentCommission_Changed();
            if (optbtnFlatCommissionAmount.Checked == true)
            {
                txtCommissionInPercent.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFlatCommissionAmount);
            }
            else
            {
                txtFlatCommissionAmount.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCommissionInPercent);
            }
        }

        private void GetItemSalesInfo()
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                //*** Screen wise changes for parameter
                Sql_MyDataSet = objWS_MaterialManagement.MM_MItem_SalesInformation_Search(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), Convert.ToInt32(hdfDistributionChannelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannelID.Value), out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["MM_MItem_SalesInfo_DataSet"] = Sql_MyDataSet;
                    Session["MM_MItem_SalesInfo_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                // objWS_MaterialManagement = new MetaCube.WebRef_Admin.WS_MaterialManagement();
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["MM_MItem_SalesInfo_DataSet"];


                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows.Count;

                    int varDeleteditemID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["itemID"];
                    int varSalesOrganizationID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"];
                    int varDistributionChannelID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows[pvarDataSet_RowCounter]["DistributionChannelID"];

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_MaterialManagement.MM_MItem_SalesInformation_Delete(varDeleteditemID, varSalesOrganizationID, varDistributionChannelID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["MM_MItem_SalesInfo_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                // $$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        // $$$ If delete from database is not successful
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
                    // $$$ If delete from dataset is not successful
                    else
                    {
                        Sql_MyDataSet.RejectChanges();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;

                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
        }
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {

                DataSet Sql_MyDataSet = new DataSet();
                DataSet Sql_MyDataSet_Warehouse = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MItem_SalesInfo_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //  $$$ If in search system found records
                    if ((Sql_MyDataSet != null) && Sql_MyDataSet.Tables.Count > 0)
                    {
                        if ((Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                        {
                            Session["MM_MItem_SalesInfo_DataSet"] = Sql_MyDataSet;

                            if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MItem_SalesInfo].Rows.Count)
                            {
                                pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                            }
                            Set_Control_Value_From_DataSet();
                            Set_Operation_Button();

                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                
                        }
                    }
                    //  $$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    }
                    if ((Sql_MyDataSet_Warehouse != null) && Sql_MyDataSet_Warehouse.Tables.Count > 0)
                    {
                        if ((Sql_MyDataSet_Warehouse.Tables[pconstDataSet_Table_MItem_SalesInfo_Detail].Rows.Count > 0) && (Sql_MyDataSet_Warehouse.IsInitialized != false))
                        {
                            Session["MM_MItem_SalesInfo_WarehouseDetail_DataSet"] = Sql_MyDataSet_Warehouse;

                            if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet_Warehouse.Tables[pconstDataSet_Table_MItem_SalesInfo_Detail].Rows.Count)
                            {
                                pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                            }
                            Set_Control_Value_From_DataSet();
                            Set_Operation_Button();

                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                        }
                    }
                    //  $$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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

        #region Image Click Events

        protected void imgbtnItem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }
        protected void imgbtnSalesOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesOrganizationCode_TextChanged(sender, e);
        }
        protected void imgbtnDistributionChannel_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDistributionChannelCode_TextChanged(sender, e);
        }
        protected void imgbtnBaseUnitOfMeasure_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBaseUnitOfMeasure_TextChanged(sender, e);
        }
        protected void imgbtnSalesUnitOfMeasure_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesUnitOfMeasure_TextChanged(sender, e);
        }
        //protected void imgbtnMinDeliveryUnit_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtMinDeliveryUnitCode_TextChanged(sender, e);
        //}
        protected void imgbtnCommisionGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCommisiongroupCode_TextChanged(sender, e);
        }
        protected void imgbtnVolumeRebateGrp_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtVolumeRebateCodeGroup_TextChanged(sender, e);
        }

        #endregion


        #region TextChange  Events.................

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow);
            //Code Modified After Confirmation from Kartikey Sir.
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Six, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginSalesOrganizationID, 0, 0, 0, txtItemCode.Text.Trim(), false, false, 0, 0, 0, (short)BL_Common.Common.Enum_SituationID.Six);
            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItemDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                if ((hdfItemID.Value != "") && (hdfSalesOrganizationID.Value != "") && (hdfDistributionChannelID.Value != ""))
                {
                    GetItemSalesInfo();
                }
            }
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtSalesOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow);
              Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, txtSalesOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfSalesOrganizationID.Value = My_DataRow["ID"].ToString();
            txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
            txtSalesOrganization.Text = My_DataRow["Description"].ToString();
            hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
            txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
            txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

            if ((hdfItemID.Value != "") && (hdfSalesOrganizationID.Value != "") && (hdfDistributionChannelID.Value != ""))
            {
                GetItemSalesInfo();
            }
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtDistributionChannelCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow);
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow, txtDistributionChannelCode.Text.Trim(), 0, Convert.ToInt32(hdfSalesOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesOrganizationID.Value), BL_Common.Common.Enum_SituationID.None);
                ViewState["ImageButtonClicked"] = false;
                hdfDistributionChannelID.Value = My_DataRow["ID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["Code"].ToString();
                txtDistributionChannel.Text = My_DataRow["Description"].ToString();
                if ((hdfItemID.Value != "") && (hdfSalesOrganizationID.Value != "") && (hdfDistributionChannelID.Value != ""))
                {
                    GetItemSalesInfo();
                }

                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
            }
        }


        protected void txtBaseUnitOfMeasure_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtBaseUnitOfMeasureCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBaseUnitOfMeasureCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfBaseUnitOfMeasureID.Value = My_DataRow["ID"].ToString();
            txtBaseUnitOfMeasureCode.Text = My_DataRow["Code"].ToString();
            txtBaseUnitOfMeasureDescription.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtSalesUnitOfMeasure_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtSalesUnitOfMeasureCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesUnitOfMeasureCode.ID, out My_DataRow, txtSalesUnitOfMeasureCode.Text.Trim(), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfSalesUnitOfMeasureID.Value = My_DataRow["ID"].ToString();
            txtSalesUnitOfMeasureCode.Text = My_DataRow["Code"].ToString();
            txtSalesUnitOfMeasureDescription.Text = My_DataRow["Description"].ToString();
            Set_Focus_To_Next_Control(sender as Control);
        }

        //protected void txtMinDeliveryUnitCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtMinDeliveryUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtMinDeliveryUnitCode.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;
        //    hdfMinDeliveryUnitID.Value = My_DataRow["ID"].ToString();
        //    txtMinDeliveryUnitCode.Text = My_DataRow["Code"].ToString();
        //    txtMinDeliveryUnitDescription.Text = My_DataRow["Description"].ToString();
        //    Set_Focus_To_Next_Control(sender as Control);
        //}

        protected void txtCommisiongroupCode_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, txtCommisiongroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCommisiongroupCode.ID, out My_DataRow);
            //ViewState["ImageButtonClicked"] = false;
            //hdfCommisionGroupID.Value = My_DataRow["ID"].ToString();
            //txtCommisiongroupCode.Text = My_DataRow["Code"].ToString();
            //txtCommisiongroupDescription.Text = My_DataRow["Description"].ToString();
            //Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtVolumeRebateCodeGroup_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MVolumeRebateGroup, txtVolumeRebateGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtVolumeRebateGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfVolumeRebateGroupID.Value = My_DataRow["ID"].ToString();
            txtVolumeRebateGroupCode.Text = My_DataRow["Code"].ToString();
            txtVolumeRebateGroupDescription.Text = My_DataRow["Description"].ToString();

            Set_Focus_To_Next_Control(sender as Control);
        }


        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Logistic, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text, false, false, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, (sender as TextBox).Text);
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ParentPricelistCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ParentPricelist].Controls[0] as TextBox));
                }
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].UniqueName].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtWarehouse_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();


            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdWarehouseIteminfo_WarehouseCode.ToString()), out My_DataRow,
               objLogin_Information.LoginCompanyID, 0, (sender as TextBox).Text, 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdWarehouseIteminfo_WarehouseID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdWarehouseIteminfo_WarehouseCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdWarehouseIteminfo_Warehouse].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdWarehouseIteminfo_WarehouseID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdWarehouseIteminfo_ParentPricelistCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdWarehouseIteminfo_ParentPricelist].Controls[0] as TextBox));
                }
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[grdWarehouseIteminfo.Columns[pconst_grdWarehouseIteminfo_ColIndex_WarehouseCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdWarehouseIteminfo.Columns[pconst_grdWarehouseIteminfo_ColIndex_Warehouse].UniqueName].Controls[0] as TextBox).Text);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }



        protected void txtPriceList_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (((varGridEditableItem)[pconst_grdItemInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ||
                    ((varGridEditableItem)[pconst_grdItemInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, 0, pconst_grdItemInformation_CurrencyID, false);
            }
            else
            {
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ParentPricelistCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.Trim(), objLogin_Information.NullDate, Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), 0, Convert.ToByte(((varGridEditableItem)[pconst_grdItemInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales), 0, false, false, BL_Common.Common.Enum_SituationID.Two);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                     (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, (sender as TextBox).Text.ToString(), false,
                     Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ParentPricelistCode.ToString()), out My_DataRow,
                     BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, (sender as TextBox).Text.ToString(), objLogin_Information.LocalCurrencyID, objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Sales);

                (varGridEditableItem[pconst_grdItemInformation_ParentPricelistID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_ParentPricelistCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdItemInformation_ParentPricelist].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if (((varGridEditableItem[pconst_grdItemInformation_ParentPricelistID].Controls[0] as RadNumericTextBox).Text) != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ParentPricelistIsFix].Controls[0] as CheckBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        #endregion

        #region GridEvents
        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Tables[pconstDataSet_Table_MItem_SalesInfo_Detail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
           BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["MM_MItem_SalesInfo_Detail_Dataset"];
            }
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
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
                Session["MM_MItem_SalesInfo_Detail_Dataset"] = null;
                Session["MM_MItem_SalesInfo_Detail_Dataset"] = (Session["MM_MItem_SalesInfo_Detail_Original"] as DataSet).Copy();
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

                if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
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
                SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_MItem_SalesInfo_Detail_Dataset"];
                Session["MM_MItem_SalesInfo_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
            }

        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdItemInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_ParentPricelistIsFix].Controls[0] as CheckBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), (item[pconst_grdItemInformation_ParentPricelistIsFix].Controls[0] as CheckBox));
                }

                if (((e.Item as GridEditableItem)[pconst_grdItemInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ||
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemInformation, pconst_grdItemInformation_CreationDate, pconst_grdItemInformation_ModificationDate);

            }

            if (e.Item is GridCommandItem)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    hdfFixedColumnText1.Value = pconst_grdItemInformation_OrganizationUnitCode + "," + pconst_grdItemInformation_OrganizationUnit + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    //hdfFixedColumnText1.Value = pconst_grdItemInformation_OrganizationUnitCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfFixedColumnText1.Value = pconst_grdItemInformation_OrganizationUnitCode + "," + pconst_grdItemInformation_OrganizationUnit + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
      
            }
        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelistCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelistCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelistCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ParentPricelistCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);


                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelist].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelist].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelist].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ParentPricelist.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_OrganizationUnit.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);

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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_MItem_SalesInfo_Detail_Dataset"];
                    Session["MM_MItem_SalesInfo_Detail_Dataset_Compare"] = (Session["MM_MItem_SalesInfo_Detail_Dataset"] as DataSet).Copy();
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        //DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }
                    //Set_Quntity_Rate_Compulsory(e);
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
                                DataSet_Row[pconst_grdItemInformation_ItemID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["MM_MItem_SalesInfo_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                Session["MM_MItem_SalesInfo_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);

                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_MItem_SalesInfo_Detail_Dataset"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    Session["MM_MItem_SalesInfo_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Update_Single_Row_In_Dataset_Warehouse(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"];
                    Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset_Compare"] = (Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Copy();
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        //DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }
                    //Set_Quntity_Rate_Compulsory(e);
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        //comapsary colum remaning for WarehouseManagement house grid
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
                                DataSet_Row[pconst_grdItemInformation_ItemID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);

                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_MItem_SalesInfo_Detail_Dataset"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    Session["MM_MItem_SalesInfo_Detail_Dataset"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }




        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varRowIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_OrganizationUnitID)
                {
                    ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_OrganizationUnitCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_OrganizationUnit, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdWarehouseIteminfo_WarehouseID)
                {
                    ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdWarehouseIteminfo, varRowIndex, pconst_grdWarehouseIteminfo_WarehouseCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdWarehouseIteminfo_Warehouse, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdItemInformation_CurrencyID)
                {
                    ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_CurrencyID, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ParentPricelistID)
                {
                    ajxmngr.Alert((Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ParentPricelistCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, varRowIndex, pconst_grdItemInformation_ParentPricelist, false);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region WarehouseGridEvents
        protected void grdWarehouseIteminfo_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdWarehouseIteminfo.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdWarehouseIteminfo, (Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] as DataSet).Tables[pconstDataSet_Table_MItem_SalesInfo_Detail], pconst_grdItemInformation_Edit, pconst_grdWarehouseIteminfo_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdWarehouseIteminfo, pconst_grdWarehouseIteminfo_CreationDate, pconst_grdWarehouseIteminfo_ModificationDate);

        }

        protected void grdWarehouseIteminfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdWarehouseIteminfo.DataSource = (DataSet)Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"];
            }
        }

        protected void grdWarehouseIteminfo_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_Warehouse(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] = null;
                Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] = (Session["MM_MItem_SalesInfo_WarehouseDetail_Original"] as DataSet).Copy();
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

                if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdWarehouseIteminfo.EditItems.Count != 0) || (grdWarehouseIteminfo.MasterTableView.IsItemInserted == true))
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
                SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"];
                Session["MM_MItem_SalesInfo_WarehouseDetail_Dataset"] = SQL_MyDataSet_Detail_Information;
            }

        }

        protected void grdWarehouseIteminfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdWarehouseIteminfo, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdWarehouseIteminfo, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdItemInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdWarehouseIteminfo, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdWarehouseIteminfo_WarehouseCode].Controls[0] as TextBox), (item[pconst_grdWarehouseIteminfo_PricelistIsFix].Controls[0] as CheckBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdWarehouseIteminfo, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdWarehouseIteminfo_Warehouse].Controls[0] as TextBox), (item[pconst_grdWarehouseIteminfo_PricelistIsFix].Controls[0] as CheckBox));
                }

                if (((e.Item as GridEditableItem)[pconst_grdItemInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ||
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
               
                //(item[pconst_grdWarehouseIteminfo_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdWarehouseIteminfo_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdWarehouseIteminfo_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdWarehouseIteminfo_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdWarehouseIteminfo, pconst_grdWarehouseIteminfo_CreationDate, pconst_grdWarehouseIteminfo_ModificationDate);

            }

            if (e.Item is GridCommandItem)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    hdfFixedColumnText1.Value = pconst_grdWarehouseIteminfo_WarehouseCode + "," + pconst_grdWarehouseIteminfo_Warehouse + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    //hdfFixedColumnText1.Value = pconst_grdWarehouseIteminfo_WarehouseCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfFixedColumnText1.Value = pconst_grdWarehouseIteminfo_WarehouseCode + "," + pconst_grdWarehouseIteminfo_Warehouse + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["MM_MItem_SalesInfo_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.One);
   
            }
        }

        protected void grdWarehouseIteminfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon_Warehouse"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelistCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelistCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelistCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdWarehouseIteminfo_ParentPricelistCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdWarehouseIteminfo.ID);


                    ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_WarehouseCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_WarehouseCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtWarehouse_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdWarehouseIteminfo.Columns[pconst_grdWarehouseIteminfo_ColIndex_Warehouse].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_WarehouseCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdWarehouseIteminfo_WarehouseCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdWarehouseIteminfo.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelist].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelist].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelist].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdWarehouseIteminfo_ParentPricelist.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdWarehouseIteminfo.ID);

                    ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_Warehouse].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_Warehouse].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdWarehouseIteminfo.Columns[pconst_grdWarehouseIteminfo_ColIndex_Warehouse].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, ((e.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_Warehouse].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdWarehouseIteminfo_Warehouse.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdWarehouseIteminfo.ID);
                }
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
                GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                GridItemEventArgs e2 = (GridItemEventArgs)Session["AccountDefinationInformationCommon_Warehouse"];


                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList))
                {
                    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[2]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[2])) == Convert.ToString(grdItemInformation.ID.ToString()))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtPriceList_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelistCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtPriceList_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelist].Controls[0] as TextBox), e);
                        }
                    }
                    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[2]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[2])) == Convert.ToString(grdWarehouseIteminfo.ID.ToString()))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtPriceList_TextChanged(((e2.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelistCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtPriceList_TextChanged(((e2.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelist].Controls[0] as TextBox), e);
                        }
                    }
                }


                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }


                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtWarehouse_TextChanged(((e2.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_WarehouseCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtWarehouse_TextChanged(((e2.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_Warehouse].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemSalesInformation);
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
                                        if (varSearchComponent[2].ToString() == txtItemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemID);
                                            varControlArrayList.Add(txtItemCode);
                                            varControlArrayList.Add(txtItemDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if ((hdfItemID.Value != "") && (hdfSalesOrganizationID.Value != "") && (hdfDistributionChannelID.Value != ""))
                                            {
                                                GetItemSalesInfo();
                                            }
                                            if (hdfItemID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrganizationCode);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSalesOrganizationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalesOrganizationID);
                                            varControlArrayList.Add(txtSalesOrganizationCode);
                                            varControlArrayList.Add(txtSalesOrganization);
                                            varControlArrayList.Add(hdfDistributionChannelID);
                                            varControlArrayList.Add(txtDistributionChannelCode);
                                            varControlArrayList.Add(txtDistributionChannel);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            if ((hdfItemID.Value != "") && (hdfSalesOrganizationID.Value != "") && (hdfDistributionChannelID.Value != ""))
                                            {
                                                GetItemSalesInfo();
                                            }
                                            Set_Focus_To_Next_Control(txtSalesOrganizationCode);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDistributionChannelCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDistributionChannelID);
                                            varControlArrayList.Add(txtDistributionChannelCode);
                                            varControlArrayList.Add(txtDistributionChannel);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if ((hdfItemID.Value != "") && (hdfSalesOrganizationID.Value != "") && (hdfDistributionChannelID.Value != ""))
                                            {
                                                GetItemSalesInfo();
                                            }
                                            Set_Focus_To_Next_Control(txtDistributionChannelCode);
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtCommisiongroupCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfCommisionGroupID);
                                //            varControlArrayList.Add(txtCommisiongroupCode);
                                //            varControlArrayList.Add(txtCommisiongroupDescription);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                //            Set_Focus_To_Next_Control(txtCommisiongroupCode);
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MVolumeRebateGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtVolumeRebateGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfVolumeRebateGroupID);
                                            varControlArrayList.Add(txtVolumeRebateGroupCode);
                                            varControlArrayList.Add(txtVolumeRebateGroupDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtVolumeRebateGroupCode);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBaseUnitOfMeasureCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBaseUnitOfMeasureID);
                                            varControlArrayList.Add(txtBaseUnitOfMeasureCode);
                                            varControlArrayList.Add(txtBaseUnitOfMeasureDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtBaseUnitOfMeasureCode);
                                        }
                                        if (varSearchComponent[2].ToString() == txtSalesUnitOfMeasureCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSalesUnitOfMeasureID);
                                            varControlArrayList.Add(txtSalesUnitOfMeasureCode);
                                            varControlArrayList.Add(txtSalesUnitOfMeasureDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtSalesUnitOfMeasureCode);

                                        }
                                        //if (varSearchComponent[2].ToString() == txtMinDeliveryUnitCode.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfMinDeliveryUnitID);
                                        //    varControlArrayList.Add(txtMinDeliveryUnitCode);
                                        //    varControlArrayList.Add(txtMinDeliveryUnitDescription);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        //    Set_Focus_To_Next_Control(txtMinDeliveryUnitCode);
                                        //}
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdWarehouseIteminfo.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon_Warehouse"];
                                                if (varSearchComponent[2].ToString() == pconst_grdWarehouseIteminfo_WarehouseCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_WarehouseID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_WarehouseCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_Warehouse].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_WarehouseID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_WarehouseCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_Warehouse].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Set_Focus_To_Next_Control(txtSalesUnitOfMeasureCode);
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[grdWarehouseIteminfo.Columns[pconst_grdWarehouseIteminfo_ColIndex_WarehouseCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdWarehouseIteminfo.Columns[pconst_grdWarehouseIteminfo_ColIndex_Warehouse].UniqueName].Controls[0] as TextBox).Text);
                                                    }
                                                }
                                                Session["AccountDefinationInformationCommon_Warehouse"] = null;
                                            }

                                        }

                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ParentPricelistCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelistID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelistCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelist].Controls[0] as TextBox);

                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelistID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelistIsFix].Controls[0] as RadNumericTextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelistCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelist].Controls[0] as TextBox);
                                                        }
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["AccountDefinationInformationCommon"] = null;
                                            }
                                            if (varSearchComponent_Grid[2] == grdWarehouseIteminfo.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon_Warehouse"];
                                                if (varSearchComponent[2].ToString() == pconst_grdWarehouseIteminfo_ParentPricelistCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelistID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelistCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelist].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if ((((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelistID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_PricelistIsFix].Controls[0] as RadNumericTextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelistCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdWarehouseIteminfo_ParentPricelist].Controls[0] as TextBox);
                                                        }
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["AccountDefinationInformationCommon_Warehouse"] = null;
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit:
                                        {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                if (varSearchComponent[2].ToString() == pconst_grdItemInformation_OrganizationUnitCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text) != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelistCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ParentPricelist].Controls[0] as TextBox));
                                                        }
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnitCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_OrganizationUnit].UniqueName].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {

                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnitCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_OrganizationUnit].Controls[0] as TextBox));
                                                        }
                                                    }

                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["AccountDefinationInformationCommon"] = null;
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
        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency);
            }
            catch
            {
            }
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>


    }
}
