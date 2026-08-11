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
using System.Collections;
using System.Data.SqlClient;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItem_OUConfiguration : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_Item_OUConfiguration = 0;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        int pvarDataSet_RowCounter;
        bool pvarScreenInEditMode;

        const string pconst_grdValidStoargeLocation_Select = "Select";
        const string pconst_grdValidStoargeLocation_SerialNo = "SerialNo";
        const string pconst_grdValidStoargeLocation_StorageLocationCode = "StorageLocationCode";
        const string pconst_grdValidStoargeLocation_StorageLocation = "StorageLocation1";
        const string pconst_grdValidStoargeLocation_StorageLocation1 = "StorageLocation1";
        const string pconst_grdValidStoargeLocation_MinimumQuantity = "MinimumQuantity";
        const string pconst_grdValidStoargeLocation_MaximumQuantity = "MaximumQuantity";
        const string pconst_grdValidStoargeLocation_Createdby = "Createdby";
        const string pconst_grdValidStoargeLocation_CreationDate = "CreationDate";
        const string pconst_grdValidStoargeLocation_ModifyBy = "ModifyBy";
        const string pconst_grdValidStoargeLocation_ModificationDate = "ModificationDate";

        const int pconst_grdValidStoargeLocation_ColIndex_Select = 0;
        const int pconst_grdValidStoargeLocation_ColIndex_SerialNo = 1;
        const int pconst_grdValidStoargeLocation_ColIndex_StorageLocationCode = 2;
        const int pconst_grdValidStoargeLocation_ColIndex_StorageLocation = 3;
        const int pconst_grdValidStoargeLocation_ColIndex_StorageLocation1 = 4;
        const int pconst_grdValidStoargeLocation_ColIndex_MinimumQuantity = 5;
        const int pconst_grdValidStoargeLocation_ColIndex_MaximumQuantity = 6;
        const int pconst_grdValidStoargeLocation_ColIndex_Createdby = 7;
        const int pconst_grdValidStoargeLocation_ColIndex_CreationDate = 8;
        const int pconst_grdValidStoargeLocation_ColIndex_ModifyBy = 9;
        const int pconst_grdValidStoargeLocation_ColIndex_ModificationDate = 10;


        #endregion

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                int varReturnValue = 0;
                varReturnValue = objWS_MaterialManagement.MM_MItem_OUConfiguration_SavingValidations(Convert.ToBoolean(ViewState["ScreenInEditMode"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_OUConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ItemID"]) : Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_OUConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"]) : Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfStockUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockUOMID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_OUConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StockUOMID"]) : Convert.ToInt32(hdfStockUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockUOMID.Value), Convert.ToInt32(hdfPurchaseUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseUOMID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_OUConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOMID"]) : Convert.ToInt32(hdfPurchaseUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseUOMID.Value),Convert.ToInt32(hdfStandardSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStandardSupplierID.Value), Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true ? Convert.ToInt32((Session["MM_MItem_OUConfiguration_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardSupplierID"]) : Convert.ToInt32(hdfStandardSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStandardSupplierID.Value),Convert.ToDecimal(txtMinimumQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumQuantity.Text.Trim()),Convert.ToDecimal(txtMaximumQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumQuantity.Text.Trim()));

                switch (varReturnValue)
                {
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight:
                        {
                            ajxmngr.Alert((Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine:
                        {
                            ajxmngr.Alert((Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten:
                        {
                            ajxmngr.Alert((Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockUOMCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven:
                        {
                            ajxmngr.Alert((Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseUOMCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve:
                        {
                            ajxmngr.Alert((Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStandardSupplierCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        } 
                  case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven:
                        {
                         ajxmngr.Alert((Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMinimumQuantity);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                } 


                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session["MM_mitem_ouconfirugation_storagelocation"] as DataSet);
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected(((Session["MM_mitem_ouconfirugation_storagelocation"] as DataSet).Tables[0]), pconst_grdValidStoargeLocation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdValidStorageLocation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdValidStoargeLocation_Select]) == true && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdValidStoargeLocation_MinimumQuantity]) > Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdValidStoargeLocation_MaximumQuantity]))
                    {
                        ajxmngr.Alert((Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidStorageLocation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }                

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
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, false);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvOrganizationUnitCode.ErrorMessage = (Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvStockUOMCode.ErrorMessage = (Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvCostingMethod.ErrorMessage = (Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvSource.ErrorMessage = (Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvUsage.ErrorMessage = (Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["MM_MItem_OUConfiguration_DataSet"];
                pvarDataSet_RowCounter = 0;

                //*** Screen wise changes
                hdfItemID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ItemID"].ToString();
                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfStockUOMID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StockUOMID"].ToString();
                txtStockUOMCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StockUOMCode"].ToString();
                txtStockUOMDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StockUOM"].ToString();
                cmbCostingMethod.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["CostingMethodID"].ToString();
                txtStdCost.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardCost"].ToString();
                cmbSource.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["SourceID"].ToString();
                cmbUsage.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ItemUsageID"].ToString();
                cmbDefaultAllocationMethod.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["AllocationMethodID"].ToString();
                cmbLotSeriesControl.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["LotSerialControlID"].ToString();
                SetControls();
                cmbLotNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["LotNumberingSystemID"].ToString();
                cmbSerialNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["SerialNumberingSystemID"].ToString();

                cmbTrackingBy.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["TrackingID"].ToString();
                txtSelfLifeDays.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["SelfLife"].ToString();
                cmbSelfLife.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["SelfLifeDurationID"].ToString();
                cmbPlanningType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["PlanningTypeID"].ToString();
                cmbReorderActivityBy.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ReorderActivityBySSCID"].ToString();

                txtMinRemainingSelfLife.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["MinimumRemainingSelfLife"].ToString();
                cmbMinRemainingSelfLife.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["MinimumRemainingSelfLifeDurationID"].ToString();
                txtStorageCondition.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StorageCondition"].ToString();
                txtTemperatureCondition.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["TemperatureCondition"].ToString();

                txtReorderLevel.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ReorderLevel"].ToString();
                txtReorderQuantity.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ReorderQuantity"].ToString();
                txtMinimumQuantity.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["MinimumQuatity"].ToString();
                txtMaximumQuantity.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["MaximumQuantity"].ToString();
                chkStorageAllocationMandatory.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StorageAllocationMandatory"]);
                txtStdUnitPurchasePrice.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardUnitPurchasePrice"].ToString();
                hdfPurchaseUOMID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOMID"].ToString();
                txtPurchaseUOMCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOMCode"].ToString();
                txtPurchaseUOMDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOM"].ToString();
                hdfStandardSupplierID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardSupplierID"].ToString();
                txtStandardSupplierCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardSupplierCode"].ToString();
                txtStandardSupplierDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardSupplier"].ToString();

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                txtItemCode.ReadOnly = true;
                imgbtnOUCode.Enabled = false;
                imgbtnItem.Enabled = false;
                ViewState["SetReadOnlyColumn"] = true;

            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());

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
                Sql_MyDataSet = (DataSet)Session["MM_MItem_OUConfiguration_DataSet"];

                pvarDataSet_RowCounter = 0;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StockUOMID"] = hdfStockUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockUOMID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["CostingMethodID"] = cmbCostingMethod.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCostingMethod.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardCost"] = txtStdCost.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["SourceID"] = cmbSource.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSource.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ItemUsageID"] = cmbUsage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsage.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["AllocationMethodID"] = cmbDefaultAllocationMethod.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDefaultAllocationMethod.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["LotSerialControlID"] = cmbLotSeriesControl.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotSeriesControl.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["TrackingID"] = cmbTrackingBy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTrackingBy.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["SelfLife"] = txtSelfLifeDays.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["SelfLifeDurationID"] = cmbSelfLife.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelfLife.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["PlanningTypeID"] = cmbPlanningType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPlanningType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ReorderActivityBySSCID"] = cmbReorderActivityBy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReorderActivityBy.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ReorderLevel"] = txtReorderLevel.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["ReorderQuantity"] = txtReorderQuantity.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["MinimumQuatity"] = txtMinimumQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumQuantity.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["MaximumQuantity"] = txtMaximumQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumQuantity.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StorageAllocationMandatory"] = chkStorageAllocationMandatory.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["LotNumberingSystemID"] = cmbLotNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingSystem.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["SerialNumberingSystemID"] = cmbSerialNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingSystem.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardUnitPurchasePrice"] = txtStdUnitPurchasePrice.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOMID"] = hdfPurchaseUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseUOMID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOMCode"] = txtPurchaseUOMCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseUOM"] = txtPurchaseUOMDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardSupplierID"] = hdfStandardSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStandardSupplierID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardSupplierCode"] = txtStandardSupplierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StandardSupplier"] = txtStandardSupplierDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["MinimumRemainingSelfLife"] = txtMinRemainingSelfLife.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinRemainingSelfLife.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["MinimumRemainingSelfLifeDurationID"] = cmbMinRemainingSelfLife.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["StorageCondition"] = txtStorageCondition.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStorageCondition.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter]["TemperatureCondition"] = txtTemperatureCondition.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTemperatureCondition.Text;

                Sql_MyDataSet.AcceptChanges();
                Session["MM_MItem_OUConfiguration_DataSet"] = Sql_MyDataSet;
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

        #region Search_Detail_Information //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varItemID, int varOrganizationUnitID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                //Grid New Code
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MItem_Search_OUConfiguratio_storage_location((short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemOrganizationUnitConfiguration,
                    varItemID,
                    varOrganizationUnitID);

                Session["MM_mitem_ouconfirugation_storagelocation"] = SQL_MyDataSet_Detail_Information;
                Session["MM_mitem_ouconfirugation_storagelocation_original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        //#region Delete_From_DataSet

        //protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        //{
        //    bool varReturnVal = true;
        //    try
        //    {
        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows[pvarDataSet_RowCounter].Delete();
        //    }
        //    catch
        //    {



        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());



        //        varReturnVal = false;
        //    }
        //    return varReturnVal;
        //}

        //#endregion

        #region Update_Into_Detail_DataSet //Grid New Code
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_mitem_ouconfirugation_storagelocation"];

                for (int i = 0; i < grdValidStorageLocation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdValidStoargeLocation_Select] = (grdValidStorageLocation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdValidStoargeLocation_SerialNo.Replace("#", "")] = Convert.ToInt16((grdValidStorageLocation.Items[i][pconst_grdValidStoargeLocation_SerialNo].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdValidStoargeLocation_MinimumQuantity.Replace("#", "")] = Convert.ToDecimal((grdValidStorageLocation.Items[i][pconst_grdValidStoargeLocation_MinimumQuantity].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdValidStoargeLocation_MaximumQuantity.Replace("#", "")] = Convert.ToDecimal((grdValidStorageLocation.Items[i][pconst_grdValidStoargeLocation_MaximumQuantity].Controls[0] as RadNumericTextBox).Text);

                }
                Session["MM_mitem_ouconfirugation_storagelocation"] = SQL_MyDataSet_Detail_Information;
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

        #region Set_Grid_Value_From_DataSet
        private void Set_Grid_Value_From_DataSet(int varItemID, int varOrganizationUnitID)
        {
            try
            {
                if (Search_Detail_Information(varItemID, varOrganizationUnitID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdValidStorageLocation.DataSource = (DataSet)Session["MM_mitem_ouconfirugation_storagelocation"];
                    grdValidStorageLocation.VirtualItemCount = (Session["MM_mitem_ouconfirugation_storagelocation"] as DataSet).Tables[0].Rows.Count;

                    grdValidStorageLocation.CurrentPageIndex = 0;
                    grdValidStorageLocation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes

                txtOrganizationUnitCode.Text = "";
                txtStockUOMDescription.Text = "";
                txtStockUOMCode.Text = "";
                hdfStockUOMID.Value = "";
                cmbCostingMethod.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtStdCost.Text = "";
                cmbSource.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbUsage.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDefaultAllocationMethod.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbLotSeriesControl.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPlanningType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtReorderLevel.Text = "";
                txtReorderQuantity.Text = "";
                txtMinimumQuantity.Text = "";
                txtMaximumQuantity.Text = "";
                chkStorageAllocationMandatory.Checked = false;
                txtOrganizationUnitDescription.Text = "";
                txtSelfLifeDays.Text = "";
                cmbSelfLife.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbReorderActivityBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbLotNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbSerialNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtStorageCondition.Text = "";
                txtTemperatureCondition.Text = "";
                txtMinRemainingSelfLife.Text = "";
                txtStdUnitPurchasePrice.Text = "";
                hdfPurchaseUOMID.Value = "";
                txtPurchaseUOMCode.Text = "";
                txtPurchaseUOMDescription.Text = "";
                hdfStandardSupplierID.Value = "";
                txtStandardSupplierCode.Text = "";
                txtStandardSupplierDescription.Text = "";
                txtOrganizationUnitCode.ReadOnly = false;
                txtItemCode.ReadOnly = false;
                imgbtnOUCode.Enabled = true;
                imgbtnItem.Enabled = true;
                //txtItemCode.Text = "";
                //txtItemDescription.Text = "";
                //hdfItemID.Value = "";
                cmbTrackingBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbMinRemainingSelfLife.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                pvarScreenInEditMode = false;
                ViewState["ScreenInEditMode"] = pvarScreenInEditMode;
                hdfOrganizationUnitID.Value = "";
                ViewState["SetReadOnlyColumn"] = true;
                Set_Grid_Value_From_DataSet(0, 0);
                Session["MM_MItem_DataAdapter"] = null;
                Session["MM_MItem_OUConfiguration_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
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

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItem.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOUCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtPurchaseUOMCode, txtPurchaseUOMCode.ID, imgbtnPurchaseUOM.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtStockUOMCode, txtStockUOMCode.ID, imgbtnStockUOM.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtStandardSupplierCode, txtStandardSupplierCode.ID, imgbtnStandardSupplier.ID, "", 0, "");

        }

        //Search_Component


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //objWS_MaterialManagement = new MetaCube.WebRef_Admin.WS_MaterialManagement();
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    hdfItemID.Value = Request.QueryString["ItemID"].ToString();
                    txtItemCode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                    txtItemDescription.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());
                    txtItemType.Text = Server.UrlDecode(Request.QueryString["ItemTypeCode"].ToString());
                    txtItemTypeDesc.Text = Server.UrlDecode(Request.QueryString["ItemType"].ToString());
                    SetControls(Convert.ToByte(Request.QueryString["ItemTypeID"]));
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemOrganizationUnitConfiguration);
                    Session["MM_MItem_OUConfiguration_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemOrganizationUnitConfiguration, hlnkHelp);

                    FillCombo();
                    pvarScreenInEditMode = false;
                    ViewState["ScreenInEditMode"] = pvarScreenInEditMode;

                    Set_Operation_Button();
                    ViewState["SetReadOnlyColumn"] = true;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(0, 0);
                    Set_Validator_Error_Message();
                    
                    {
                    //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmOUConfiguration);
                    }
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdValidStorageLocation.Columns[pconst_grdValidStoargeLocation_ColIndex_StorageLocation1].Visible = true;
                    }
                    else
                    {
                        grdValidStorageLocation.Columns[pconst_grdValidStoargeLocation_ColIndex_StorageLocation1].Visible = false;
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //*** Screen wise changes set focus on first control of page.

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
                    objLogin_Information = null;
                }
            }
        }
       
        protected void btnSave_Click(object sender, EventArgs e)
        {
            Page.Validate();
            if (Page.IsValid)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                int varError_Number = 0;
                try
                {

                    if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["MM_mitem_ouconfirugation_storagelocation"] != null))
                    {
                        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                DataSet Sql_MyDataSet = new DataSet();
                                Sql_MyDataSet = (DataSet)Session["MM_MItem_OUConfiguration_DataSet"];

                                //*** Screen wise changes for parameters
                                varError_Number = objWS_MaterialManagement.MM_MItem_OUConfiguration_Update(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfStockUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockUOMID.Value), Convert.ToInt32(cmbCostingMethod.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCostingMethod.SelectedValue), Convert.ToDecimal(txtStdCost.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStdCost.Text.Trim()), Convert.ToByte(cmbSource.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSource.SelectedValue), 0, 0, Convert.ToByte(cmbUsage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsage.SelectedValue), Convert.ToByte(cmbDefaultAllocationMethod.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDefaultAllocationMethod.SelectedValue), Convert.ToByte(cmbLotSeriesControl.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotSeriesControl.SelectedValue), Convert.ToInt32(cmbLotNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingSystem.SelectedValue), Convert.ToInt32(cmbSerialNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingSystem.SelectedValue), Convert.ToByte(cmbTrackingBy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTrackingBy.SelectedValue), Convert.ToDecimal(txtSelfLifeDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSelfLifeDays.Text.Trim()), Convert.ToByte(cmbSelfLife.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelfLife.SelectedValue), Convert.ToByte(cmbPlanningType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPlanningType.SelectedValue), Convert.ToInt16(cmbReorderActivityBy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReorderActivityBy.SelectedValue), Convert.ToDecimal(txtReorderLevel.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReorderLevel.Text.Trim()), Convert.ToDecimal(txtReorderQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReorderQuantity.Text.Trim()), Convert.ToDecimal(txtMinimumQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumQuantity.Text.Trim()), Convert.ToDecimal(txtMaximumQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumQuantity.Text.Trim()), chkStorageAllocationMandatory.Checked, Convert.ToDecimal(txtStdUnitPurchasePrice.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStdUnitPurchasePrice.Text), Convert.ToInt32(hdfPurchaseUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseUOMID.Value), Convert.ToInt32(hdfStandardSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStandardSupplierID.Value), Convert.ToDecimal(txtMinRemainingSelfLife.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinRemainingSelfLife.Text), Convert.ToByte(cmbMinRemainingSelfLife.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMinRemainingSelfLife.SelectedValue), Convert.ToDecimal(txtStorageCondition.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStorageCondition.Text), Convert.ToDecimal(txtTemperatureCondition.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTemperatureCondition.Text), false, false, (Session["MM_mitem_ouconfirugation_storagelocation"] as DataSet));
                                Sql_MyDataSet = null;

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet())
                                    {
                                        Search_Detail_Information(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();

                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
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
                            //$$$ If Screen is in insert mode then inseert record
                            else
                            {
                                //*** Screen wise changes for parameters
                                varError_Number = objWS_MaterialManagement.MM_MItem_OUConfiguration_Insert(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value),
                               Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                               Convert.ToInt32(hdfStockUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStockUOMID.Value),
                               Convert.ToInt32(cmbCostingMethod.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCostingMethod.SelectedValue),
                               Convert.ToDecimal(txtStdCost.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStdCost.Text.Trim()),
                               Convert.ToByte(cmbSource.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSource.SelectedValue), 0, 0,
                               Convert.ToByte(cmbUsage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsage.SelectedValue),
                               Convert.ToByte(cmbDefaultAllocationMethod.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDefaultAllocationMethod.SelectedValue),
                               Convert.ToByte(cmbLotSeriesControl.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotSeriesControl.SelectedValue),
                               Convert.ToInt32(cmbLotNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLotNumberingSystem.SelectedValue),
                               Convert.ToInt32(cmbSerialNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSerialNumberingSystem.SelectedValue),
                               Convert.ToByte(cmbTrackingBy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTrackingBy.SelectedValue),
                               Convert.ToDecimal(txtSelfLifeDays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtSelfLifeDays.Text.Trim()),
                               Convert.ToByte(cmbSelfLife.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelfLife.SelectedValue),
                               Convert.ToByte(cmbPlanningType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPlanningType.SelectedValue),
                               Convert.ToInt16(cmbReorderActivityBy.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReorderActivityBy.SelectedValue),
                               Convert.ToDecimal(txtReorderLevel.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReorderLevel.Text.Trim()),
                               Convert.ToDecimal(txtReorderQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtReorderQuantity.Text.Trim()),
                               Convert.ToDecimal(txtMinimumQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinimumQuantity.Text.Trim()),
                               Convert.ToDecimal(txtMaximumQuantity.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMaximumQuantity.Text.Trim()),
                               chkStorageAllocationMandatory.Checked,
                               Convert.ToDecimal(txtStdUnitPurchasePrice.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStdUnitPurchasePrice.Text),
                               Convert.ToInt32(hdfPurchaseUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchaseUOMID.Value),
                               Convert.ToInt32(hdfStandardSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfStandardSupplierID.Value),
                               Convert.ToDecimal(txtMinRemainingSelfLife.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtMinRemainingSelfLife.Text),
                               Convert.ToByte(cmbMinRemainingSelfLife.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMinRemainingSelfLife.SelectedValue),
                               Convert.ToDecimal(txtStorageCondition.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStorageCondition.Text),
                               Convert.ToDecimal(txtTemperatureCondition.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTemperatureCondition.Text), false, false,
                               (Session["MM_mitem_ouconfirugation_storagelocation"] as DataSet));

                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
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
                        }
                    }
                }
                catch  
                {
                    //$$$ If Screen is in insert mode
                    if ((bool)ViewState["ScreenInEditMode"] == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    //$$$ If Screen is in edit mode
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                }
                finally
                {
                    objWS_MaterialManagement = null;

                }
            }

        }

        private void SearchRecord()
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                //*** Screen wise changes for parameter
                Sql_MyDataSet = objWS_MaterialManagement.MM_MItem_OUConfiguration_Search(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    Session["MM_MItem_OUConfiguration_DataSet"] = Sql_MyDataSet;
                    Session["MM_MItem_DataAdapter"] = SQL_MyDataAdapter;
                    pvarScreenInEditMode = true;
                    ViewState["ScreenInEditMode"] = pvarScreenInEditMode;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    //Clear_Page_Control();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;
                try
                {
                    varError_Number = objWS_MaterialManagement.MM_MItem_OUConfiguration_Delete(Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                    if (varError_Number == 0)
                    {

                        Clear_Page_Control();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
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

                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                try
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MItem_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_MItem_OUConfiguration_DataSet"] = Sql_MyDataSet;

                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Item_OUConfiguration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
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

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbCostingMethod, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_costingmethod, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbDefaultAllocationMethod, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_allocationmethod, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbPlanningType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_planningtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbSource, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_source, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbUsage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbLotSeriesControl, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_lotserialcontrol, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbSelfLife, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemOrganizationUnitConfiguration, (byte)objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbMinRemainingSelfLife, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemOrganizationUnitConfiguration, (byte)objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbTrackingBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_item_tracking, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbReorderActivityBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, (short)BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Reorder_Activity, false, true);
        }

        private void SetControls(int varItemType)
        {
            if (varItemType == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.SerialControl))
            {
                cmbSerialNumberingSystem.Enabled = true;
                cmbTrackingBy.Enabled = true;
                cmbSelfLife.Enabled = true;
                txtSelfLifeDays.Enabled = true;
                txtMinRemainingSelfLife.Enabled = true;
                cmbMinRemainingSelfLife.Enabled = true;
                cmbPlanningType.Enabled = false;
                cmbPlanningType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtReorderLevel.Enabled = false;
                txtReorderQuantity.Enabled = false;
                cmbReorderActivityBy.Enabled = false;
                cmbReorderActivityBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtMinimumQuantity.Enabled = false;
                txtMaximumQuantity.Enabled = false;
                chkStorageAllocationMandatory.Enabled = false;
                chkStorageAllocationMandatory.Checked = false;
            }
            else
            {
                txtMinRemainingSelfLife.Enabled = false;
                cmbMinRemainingSelfLife.Enabled = false;
                cmbSerialNumberingSystem.Enabled = false;
                cmbTrackingBy.Enabled = false;
                cmbSelfLife.Enabled = false;
                txtSelfLifeDays.Enabled = false;
                cmbPlanningType.Enabled = true;
                txtReorderLevel.Enabled = true;
                txtReorderQuantity.Enabled = true;
                cmbReorderActivityBy.Enabled = true;
                txtMinimumQuantity.Enabled = true;
                txtMaximumQuantity.Enabled = true;
                chkStorageAllocationMandatory.Enabled = true;
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnitDescription.Text = My_DataRow["Description"].ToString();
            if (hdfOrganizationUnitID.Value != "" && hdfItemID.Value != "")
            {
                SearchRecord();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value));
            }
            if (hdfOrganizationUnitID.Value != "")
            {

                ViewState["SetReadOnlyColumn"] = true;
                if (chkMaintainIndependentStdCost.Checked == true)
                {
                    lblStdCost.Font.Bold = true;
                }
                else
                {
                    lblStdCost.Font.Bold = false;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockUOMCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtStockUOMCode__TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtStockUOMCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStockUOMCode.ID, out My_DataRow);
            hdfStockUOMID.Value = My_DataRow["ID"].ToString();
            txtStockUOMCode.Text = My_DataRow["Code"].ToString();
            txtStockUOMDescription.Text = My_DataRow["Description"].ToString();
            hdfDecimalAllowed.Value = My_DataRow["DecimalAllowed"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                StdCostDecimalAllowed();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCostingMethod);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockUOMCode);
            }
        }

        private void StdCostDecimalAllowed()
        {
            if (Convert.ToBoolean(hdfDecimalAllowed.Value) == false)
            {
                txtStdCost.NumberFormat.KeepNotRoundedValue = false;
                txtStdCost.NumberFormat.KeepTrailingZerosOnFocus = false;
                txtStdCost.NumberFormat.AllowRounding = true;
                txtStdCost.NumberFormat.GroupSeparator = "";
                txtStdCost.NumberFormat.DecimalDigits = 0;
            }
            else
            {
                txtStdCost.NumberFormat.DecimalDigits = 2;
                txtStdCost.NumberFormat.KeepNotRoundedValue = true;
                txtStdCost.NumberFormat.KeepTrailingZerosOnFocus = true;
                txtStdCost.NumberFormat.AllowRounding = true;
                txtStdCost.NumberFormat.GroupSeparator = ".";
            }
        }

        protected void txtPurchaseUOMCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtPurchaseUOMCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchaseUOMCode.ID, out My_DataRow);
            hdfPurchaseUOMID.Value = My_DataRow["ID"].ToString();
            txtPurchaseUOMCode.Text = My_DataRow["Code"].ToString();
            txtPurchaseUOMDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStdUnitPurchasePrice);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseUOMCode);
            }

        }

        #region txtSupplierCode_TextChanged

        protected void txtStandardSupplierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtStandardSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtStandardSupplierCode.ID, out My_DataRow);
            hdfStandardSupplierID.Value = My_DataRow["ID"].ToString();
            txtStandardSupplierCode.Text = My_DataRow["Code"].ToString();
            txtStandardSupplierDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidStorageLocation);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStandardSupplierCode);
            }
        }
        #endregion

        protected void cmbLotSeriesControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetControls();
        }

        private void SetControls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.LotAndSerialControl))
            {
                cmbLotNumberingSystem.Enabled = true;
                cmbSerialNumberingSystem.Enabled = true;
                cmbLotNumberingSystem.Items.Clear();
                cmbSerialNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbLotNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_OrganizationUnitLotNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0,0,0, true, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbSerialNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_OrganizationUnitSerialNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0,0,0, true, true);
            }
            else if (Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.LotControl))
            {
                cmbLotNumberingSystem.Enabled = true;
                cmbSerialNumberingSystem.Enabled = false;
                cmbLotNumberingSystem.Items.Clear();
                cmbSerialNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbLotNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_OrganizationUnitLotNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0,0,0, true, true);

            }
            else if (Convert.ToByte(cmbLotSeriesControl.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_mitem_lotserialcontrol.SerialControl))
            {
                cmbLotNumberingSystem.Enabled = false;
                cmbSerialNumberingSystem.Enabled = true;
                cmbLotNumberingSystem.Items.Clear();
                cmbSerialNumberingSystem.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbSerialNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_OrganizationUnitSerialNumber, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, 0,0,0, true, true);
            }
            else
            {
                cmbLotNumberingSystem.Enabled = false;
                cmbSerialNumberingSystem.Enabled = false;
            }
        }

        protected void grdValidStorageLocation_PreRender(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SetReadOnlyColumn"]) == true)
            {
                for (int i = 0; i < grdValidStorageLocation.Items.Count; i++)
                {
                    grdValidStorageLocation.Items[i][pconst_grdValidStoargeLocation_SerialNo].Text = i.ToString();
                    grdValidStorageLocation.Items[i].Edit = true;
                }
                ViewState["SetReadOnlyColumn"] = false;
                grdValidStorageLocation.Rebind();
                SetSelectColumnForAttributes();
            }
        }

        private void SetSelectColumnForAttributes()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["MM_mitem_ouconfirugation_storagelocation"] as DataSet;
            for (int i = 0; i < grdValidStorageLocation.Items.Count; i++)
            {
                (grdValidStorageLocation.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdValidStoargeLocation_Select]);
                (grdValidStorageLocation.Items[i]["MinimumQuantity"].Controls[0] as RadNumericTextBox).EnabledStyle.HorizontalAlign = HorizontalAlign.Right;
                (grdValidStorageLocation.Items[i]["MaximumQuantity"].Controls[0] as RadNumericTextBox).EnabledStyle.HorizontalAlign = HorizontalAlign.Right;
            }
        }

        protected void grdValidStorageLocation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdValidStorageLocation.DataSource = (DataSet)Session["MM_mitem_ouconfirugation_storagelocation"];
            }
        }

        protected void grdValidStorageLocation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }
        protected void grdValidStorageLocation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdValidStorageLocation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdValidStorageLocation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }



        protected void txtItemCode_TextChange(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItemDescription.Text = My_DataRow["Description"].ToString();
            if (hdfOrganizationUnitID.Value != "" && hdfItemID.Value != "")
            {
                SearchRecord();
            }
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }

        // Search Component part
        protected void imgbtnItem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChange(sender, e);
        }

        protected void imgbtnOUCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnStockUOM_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStockUOMCode__TextChanged(sender, e);
        }

        protected void imgbtnPurchaseUOM_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchaseUOMCode_TextChanged(sender, e);
        }

        protected void imgbtnStandardSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtStandardSupplierCode_TextChanged(sender, e);
        }
        //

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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemOrganizationUnitConfiguration);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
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

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "" && hdfItemID.Value != "")
                                            {
                                                SearchRecord();
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value));
                                            }
                                            if (hdfItemID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnitDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "" && hdfItemID.Value != "")
                                            {
                                                SearchRecord();
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfItemID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value));
                                            }
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockUOMCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (varSearchComponent[2].ToString() == txtStockUOMCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfStockUOMID);
                                            varControlArrayList.Add(txtStockUOMCode);
                                            varControlArrayList.Add(txtStockUOMDescription);
                                            varControlArrayList.Add(hdfDecimalAllowed);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfStockUOMID.Value != "")
                                            {
                                                StdCostDecimalAllowed();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCostingMethod);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStockUOMCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtPurchaseUOMCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchaseUOMID);
                                            varControlArrayList.Add(txtPurchaseUOMCode);
                                            varControlArrayList.Add(txtPurchaseUOMDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfPurchaseUOMID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStdUnitPurchasePrice);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchaseUOMCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtStandardSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfStandardSupplierID);
                                            varControlArrayList.Add(txtStandardSupplierCode);
                                            varControlArrayList.Add(txtStandardSupplierDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfStandardSupplierID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdValidStorageLocation);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStandardSupplierCode);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        break;

                    }
            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }
    }
}
