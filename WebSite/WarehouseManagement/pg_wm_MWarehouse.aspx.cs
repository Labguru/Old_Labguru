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
using AjaxControlToolkit;
using DentaSoft;
namespace DentaSoft.WarehouseManagement
{
    public partial class pg_wm_MWarehouse : System.Web.UI.Page
    {
        //*** Replace WM_MWarehouse With the your table name
        //*** Replace WS_WarehouseManagement With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_WM_MWarehouse = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_WarehouseManagement objWS_WarehouseManagement;
        int pvarDataSet_RowCounter;

        //*** Address Contact Grid
        const string pconst_grd_Code = "Code";
        const string pconst_grd_Attribute = "Attribute";
        const string pconst_grd_Attribute1 = "Attribute1";
        const string pconst_grd_Description = "Description";
        const string pconst_grd_OtherLanguage = "Language";
        const string pconst_grd_Description1 = "Description1";
        const string pconst_grd_AttributeID = "AttributeID";
        const string pconst_grd_ValidRange = "ValidRange";
        const string pconst_grd_AttributeFormatTypeID = "AttributeFormatTypeID";
        const string pconst_grd_InfoTypeID = "InfoTypeID";
        const string pconst_grd_Compulsory = "Compulsory";
        const string pconst_grd_AttributeValidRangeID = "AttributeValidRangeID";
        const string pconst_grd_ClassManagementID = "ClassManagementID";
        const string pconst_grd_ClassAttributeID = "ClassAttributeID";

        const int pconst_grd_ColIndex_Code = 0;
        const int pconst_grd_ColIndex_Attribute = 1;
        const int pconst_grd_ColIndex_Attribute1 = 2;
        const int pconst_grd_ColIndex_Description = 3;
        const int pconst_grd_ColIndex_OtherLanguage = 4;
        const int pconst_grd_ColIndex_Description1 = 5;
        const int pconst_grd_ColIndex_AttributeID = 6;
        const int pconst_grd_ColIndex_ValidRange = 7;
        const int pconst_grd_ColIndex_AttributeFormatTypeID = 8;
        const int pconst_grd_ColIndex_InfoTypeID = 9;
        const int pconst_grd_ColIndex_Compulsory = 10;
        const int pconst_grd_ColIndex_AttributeValidRangeID = 11;
        const int pconst_grd_ColIndex_ClassManagementID = 12;
        const int pconst_grd_ColIndex_ClassAttributeID = 13;
        //*** Address Contact Grid

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["WM_MWarehouse_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["WM_MWarehouse_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();

                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["WM_MWarehouse_DataSet"] == null ? null : (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["WM_MWarehouse_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["WM_MWarehouse_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            WS_MetaCube.WS_WarehouseManagement objWS_WarehouseManagement;
            objWS_WarehouseManagement = new WS_MetaCube.WS_WarehouseManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            //if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
            //{
            //    if (objWS_WarehouseManagement.Check_warehouse_Exit(Convert.ToInt32(ViewState["WarehouseID"]), Convert.ToInt16(BL_Common.Common.Enum_SituationID.One)) == true)
            //    {
            //        ajxmngr.Alert((Session["WM_MWarehouse_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //}

            //if (btn == BL_Common.Common.Enum_Operation_Button.Save)
            //{
            //    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] as DataSet);
            //    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New), Convert.ToInt32(ViewState["WarehouseID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //    {
            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    }
            //    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] = SQL_MyDataSet_MultiLanguage_Information;

            //    //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false)
            //    //{
            //    //    if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEstablishmentDate.Text)).Date > objLogin_Information.ServerDate.Date)
            //    //    {
            //    //        ajxmngr.Alert(lblEstablishmentDate.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ServerDateViolation]["Description"].ToString());
            //    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEstablishmentDate);
            //    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    //    }
            //    //}

            //    //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            //    //{
            //    //    if (objWS_WarehouseManagement.Check_warehouse_Exit(Convert.ToInt32(ViewState["WarehouseID"]), Convert.ToInt16(BL_Common.Common.Enum_SituationID.One)) == true)
            //    //    {
            //    //        if (chkStockismanagedinsubdivision.Checked == false && Convert.ToBoolean((Session["WM_MWarehouse_DataSet"] as DataSet).Tables[0].Rows[0]["StockIsManagedInSubDivison"]) == true)
            //    //        {
            //    //            ajxmngr.Alert((Session["WM_MWarehouse_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            //    //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //    //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    //        }
            //    //    }
            //    //}

            //    //if (Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.All, true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //    //{
            //    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    //}

            //    //if (BL_Common.Common_Admin_ClassDetailInformation.Address_Contact_Validation(Session, ajxmngr, (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet), BL_Common.Common.Enum_Auto_admin_infotype.Address, cmbAddress, txtAddressClassDescription, grdAddressInformation, rdtabDetailInformation, rdmulpageDetailInformation) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //    //{
            //    //    ViewState["Edit_Address_GridRow"] = true;
            //    //    ViewState["Set_Address_Grid_ControlWise_Information"] = true;

            //    //    ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
            //    //    ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
            //    //    ViewState["Address_SelectedIndex_Deactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;

            //    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    //}

            //    //if (BL_Common.Common_Admin_ClassDetailInformation.Address_Contact_Validation(Session, ajxmngr, (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet), BL_Common.Common.Enum_Auto_admin_infotype.Contact, cmbContact, txtContactClassDescription, grdContactInformation, rdtabDetailInformation, rdmulpageDetailInformation) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //    //{
            //    //    ViewState["Edit_Contact_GridRow"] = true;
            //    //    ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

            //    //    ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
            //    //    ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
            //    //    ViewState["Contact_SelectedIndex_Deactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;

            //    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //    //}
            //}

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["WarehouseID"] = (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["WarehouseID"].ToString();
                txtCode.Text = (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                //hdfCostCenterID.Value = (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                //txtCostCenterCode.Text = (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["CostCenterCode"].ToString();
                //txtCostCenter.Text = (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();

                // txtEstablishmentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["EffectiveFrom"].ToString()).ToShortDateString());

                // chkStockismanagedinsubdivision.Checked = Convert.ToBoolean((Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["StockIsManagedInSubDivison"]);
                chkDeactivate.Checked = Convert.ToBoolean((Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["Deactivate"]);

                txtEstablishmentDate.ReadOnly = true;
                //txtEstablishmentDate.DateInput.ReadOnly = true;
                //txtEstablishmentDate.DatePopupButton.Enabled = false;

                Fill_Combo();
                ActivateRelatedButtons();
                //*** Address Contact Grid
                Set_Grid_Value_From_DataSet_For_ClassInformation();
                BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] = null;
                //*** Address Contact Grid

                //Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] = null;
                //Set_MultiLanguage_Attribute();
                //*** Screen wise changes

                lblCreatedBy.Text = (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (Session["WM_MWarehouse_DataSet"] as DataSet).Tables[pconstDataSet_Table_WM_MWarehouse].Rows.Count.ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["WM_MWarehouse_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();

                //Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["CostCenterID"] = Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["CostCenterCode"] = txtCostCenterCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["CostCenter"] = txtCostCenter.Text.Trim();

                //Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEstablishmentDate.Text));
                //Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["StockIsManagedInSubDivison"] = chkStockismanagedinsubdivision.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["WM_MWarehouse_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                ViewState["WarehouseID"] = 0;
                txtCode.Text = "";
                txtDescription.Text = "";

                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenter.Text = "";

                chkStockismanagedinsubdivision.Checked = false;
                chkDeactivate.Checked = false;
                txtEstablishmentDate.Text = "";

                txtEstablishmentDate.ReadOnly = false;
                //txtEstablishmentDate.DateInput.ReadOnly = false;
                //txtEstablishmentDate.DatePopupButton.Enabled = true;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["WM_MWarehouse_DataAdapter"] = null;
                Session["WM_MWarehouse_DataSet"] = null;

                Fill_Combo();
                ActivateRelatedButtons();
                //*** Address Contact Grid
                Set_Grid_Value_From_DataSet_For_ClassInformation();
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] = null;
                //*** Address Contact Grid

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] = null;
                //Set_MultiLanguage_Attribute();
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtEstablishmentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.ServerDate).ToShortDateString());
                }

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, Convert.ToInt32(ViewState["WarehouseID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, Convert.ToInt32(ViewState["WarehouseID"]), 0, false, true, false, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, 0, 0, false, false, false, true);
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, txtCode, txtCode.ID, imgbtnWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, txtCode, txtCode.ID, imgbtnWarehouse.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenter.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenter.ID, "", 0, "");



            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, txtCode, txtCode.ID, imgbtnWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, hlnkHelp);
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New) + ",'" + ViewState["WarehouseID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New) + ",'" + ViewState["WarehouseID"].ToString() + "',0,0,true,0)", true);
        }

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["WarehouseID"]) + "','" + Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_WarehouseManagement = new WS_MetaCube.WS_WarehouseManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_WarehouseManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["WM_MWarehouse_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, hlnkHelp);
                    ViewState["WarehouseID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;

                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    //Set_MultiLanguage_Attribute();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ActivateRelatedButtons();
                    //*** Address Contact Grid
                    Set_Grid_Value_From_DataSet_For_ClassInformation();


                    if (
                        objLogin_Information.MultiLanguageSupported == false
                        ||
                        (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        )
                    {
                        grdAddressInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;

                        grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        if (objLogin_Information.MultiLanguageSupported == false)
                        {
                            grdAddressInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            grdContactInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                        }
                    }

                    if (
                        objLogin_Information.MultiLanguageSupported == true
                        &&
                        (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        )
                    {
                        grdAddressInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;
                        grdContactInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = true;

                        grdAddressInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;

                        grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                    }

                    txtEstablishmentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, objLogin_Information.ServerDate.ToShortDateString());
                    //*** Address Contact Grid

                    //{
                    //    BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmWarehouse);
                    //}
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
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
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_WarehouseManagement = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_WarehouseManagement = new WS_MetaCube.WS_WarehouseManagement();

                string varWarehouseCode;
                int varError_Number = 0;

                //*** Address Contact Grid

                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        //$$$ If Screen is in insert mode then inseert record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["WM_MWarehouse_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_WarehouseManagement.WM_MWarehouse_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["WarehouseID"]), txtCode.Text.Trim(),
                            txtDescription.Text.Trim(), chkDeactivate.Checked,
                            (bool)ViewState["AutomaticNumberingSystem"]);
                            Sql_MyDataSet = null;

                            //$$$ If Screen is in edit mode then update record
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                        //$$$ If update into database is sucessful
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_WarehouseManagement.WM_MWarehouse_Insert(txtCode.Text.Trim(), txtDescription.Text.Trim(),
                            chkDeactivate.Checked, (bool)ViewState["AutomaticNumberingSystem"], out varWarehouseCode);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                ViewState["WarehouseCode"] = varWarehouseCode;
                                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["ConfirmationPostBack_Save"] = true;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                            }
                        }
                    }
                }
                catch
                {
                    //$$$ If Screen is in edit mode
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_WarehouseManagement = null;
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_WarehouseManagement = new WS_MetaCube.WS_WarehouseManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_WarehouseManagement.WM_MWarehouse_Search(0, txtCode.Text.Trim(), "", false, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    // *** Screen wise changes for parameter
                    SearchResult = objWS_WarehouseManagement.WM_MWarehouse_Search(0, txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    Session["WM_MWarehouse_DataSet"] = Sql_MyDataSet;
                    Session["WM_MWarehouse_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }

                // $$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_WarehouseManagement = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            //objWS_WarehouseManagement = new MetaCube.WebRef_Ctrl.WS_WarehouseManagement();
            objWS_WarehouseManagement = new WS_MetaCube.WS_WarehouseManagement();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }

            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                try
                {
                    //if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    ViewState["Delete_Confirmation"] = false;
                    if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                    {
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                    hdfSoftwareSubComponentID.Value = "";


                    Sql_MyDataSet = (DataSet)Session["WM_MWarehouse_DataSet"];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows.Count;

                    int varDeletedWarehouseID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["WarehouseID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_WarehouseManagement.WM_MWarehouse_Delete(varDeletedWarehouseID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["WM_MWarehouse_DataSet"] = Sql_MyDataSet;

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
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    //}
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_WarehouseManagement = null;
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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["WM_MWarehouse_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        //protected void btnDelete_Click(object sender, EventArgs e)
        //{
        //    //if (chkPreExist.Checked == true)
        //    //{
        //    //    ajxmngr.Alert((Session["MM_MItem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
        //    //    return;
        //    //}
        //    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //    {
        //        objWS_WarehouseManagement = new WS_MetaCube.WS_WarehouseManagement();

        //        int varError_Number = 0;
        //        DataSet Sql_MyDataSet = new DataSet();

        //        try
        //        {
        //            Sql_MyDataSet = (DataSet)Session["WM_MWarehouse_DataSet"];
        //            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //            int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows.Count;
        //            int varDeletedWarehouseID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows[pvarDataSet_RowCounter]["WarehouseID"];

        //            //$$$ If delete from dataset is successful
        //            if (Delete_From_DataSet(Sql_MyDataSet))
        //            {
        //                //*** Screen wise changes for parameter
        //                varError_Number = objWS_WarehouseManagement.WM_MWarehouse_Delete(varDeletedWarehouseID);

        //                //$$$ If delete from database is successful
        //                if (varError_Number == 0)
        //                {
        //                    Sql_MyDataSet.AcceptChanges();
        //                    Session["WM_MWarehouse_DataSet"] = Sql_MyDataSet;

        //                    //$$$ If only one record was present and that was deleted suceessfully.
        //                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
        //                    {
        //                        Clear_Page_Control();
        //                        Set_Operation_Button();
        //                    }
        //                    //$$$ If last record was deleted and that was deleted suceessfully.
        //                    else
        //                    {
        //                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
        //                        {
        //                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
        //                        }
        //                        Set_Control_Value_From_DataSet();
        //                        Set_Navigate_Button();

        //                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
        //                    }
        //                }
        //                //$$$ If delete from database is not successful
        //                else
        //                {
        //                    if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
        //                    {
        //                        Sql_MyDataSet.RejectChanges();
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
        //                    }
        //                    else
        //                    {
        //                        Sql_MyDataSet.RejectChanges();
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //                    }
        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
        //                }
        //            }
        //            //$$$ If delete from dataset is not successful
        //            else
        //            {
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
        //            }
        //        }
        //        catch
        //        {
        //            Sql_MyDataSet.RejectChanges();
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
        //        }
        //        finally
        //        {
        //            objWS_WarehouseManagement = null;
        //            Sql_MyDataSet = null;

        //        }
        //    }
        //}

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["WM_MWarehouse_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["WM_MWarehouse_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_WM_MWarehouse].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Search_Component

        protected void imgbtnWarehouse_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);

                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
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
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

        protected void imgbtnCostCenter_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterCode_TextChanged(sender, e);
        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow,
                    txtCostCenterCode.Text.Trim(), 0, 0, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfCostCenterID.Value = My_DataRow["ID"].ToString();
            txtCostCenterCode.Text = My_DataRow["Code"].ToString();
            txtCostCenter.Text = My_DataRow["Description"].ToString();

            if (hdfCostCenterID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
            }
            else
            {
                if (txtEstablishmentDate.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEstablishmentDate);
                }
                else if (chkStockismanagedinsubdivision.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkStockismanagedinsubdivision);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                }
            }
        }


        #endregion

        //*** Address Contact 
        #region Address_Grid_Related_Code

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue) != 0)
            {
                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                ViewState["Set_Address_Grid_Focus"] = true;

                ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                ViewState["Address_SelectedIndex_Deactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                grdAddressInformation.DataSource = (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                grdAddressInformation.Rebind();
            }
            else
            {
                txtAddressClassDescription.Text = "";

                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = 0;
                grdAddressInformation.Rebind();
            }
        }

        protected void imgbtnAddressClassCancel_OnClick(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue) != 0)
            {
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["WM_MWarehouse_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] as DataSet), Convert.ToInt32(ViewState["Address_Class_ID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]), false);
                grdAddressInformation.Rebind();
                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
            }
        }

        protected void imgbtnAddressClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue) != 0)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address, false);
            }
        }

        protected void grdAddressInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Address_GridRow"]) == true)
            {
                for (int i = 0; i < grdAddressInformation.Items.Count; i++)
                {
                    grdAddressInformation.Items[i].Edit = true;
                }
                grdAddressInformation.Rebind();
                ViewState["Edit_Address_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Address_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet_New(Session, ajxmngr, (DataSet)Session["WM_MWarehouse_InfoType_DataSet"], grdAddressInformation, Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Address_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
            if (Convert.ToBoolean(ViewState["Set_Address_Grid_Focus"]) == true)
            {
                BL_Common.Common_Admin_ClassDetailInformation.SetGridControlFocus_New(grdAddressInformation, ajxmngr);
                ViewState["Set_Address_Grid_Focus"] = false;
            }

        }

        protected void grdAddressInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control_New(Session, grdAddressInformation, cmbAddress, imgbtnAddressClassCancel, imgbtnAddressClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New) + ",'" + ViewState["WarehouseID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + ")");
            }

            if (Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue) != 0)
            {
                imgbtnAddressClassCancel.Attributes.Add("onClick", "if(confirm('" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString() + "') == true) {document.getElementById('" + imgbtnAddressClassCancel.ID + "').click();} else {return false;}");
            }
            else
            {
                imgbtnAddressClassCancel.Attributes.Remove("onClick");
            }
        }

        protected void grdAddressInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAddressInformation.DataSource = (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));//txtAddressClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAddressClassCode.Text));
            }
        }

        #endregion

        #region Contact_Grid_Related_Code

        protected void cmbContact_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue) != 0)
            {
                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_Focus"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                ViewState["Contact_SelectedIndex_Deactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;

                grdContactInformation.Rebind();
            }
            else
            {
                txtContactClassDescription.Text = "";

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = 0;
                grdContactInformation.Rebind();
            }
        }

        protected void imgbtnContactClassCancel_OnClick(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue) != 0)
            {
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((Session["WM_MWarehouse_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New)] as DataSet), Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()), false);
                grdContactInformation.Rebind();
                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnContactClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue) != 0)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Contact, false);
            }
        }

        protected void grdContactInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Contact_GridRow"]) == true)
            {
                for (int i = 0; i < grdContactInformation.Items.Count; i++)
                {
                    grdContactInformation.Items[i].Edit = true;
                }
                grdContactInformation.Rebind();
                ViewState["Edit_Contact_GridRow"] = false;
            }
            if (Convert.ToBoolean(ViewState["Set_Contact_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet_New(Session, ajxmngr, (DataSet)Session["WM_MWarehouse_InfoType_DataSet"], grdContactInformation, Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Contact_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
            if (Convert.ToBoolean(ViewState["Set_Contact_Grid_Focus"]) == true)
            {
                BL_Common.Common_Admin_ClassDetailInformation.SetGridControlFocus_New(grdContactInformation, ajxmngr);
                ViewState["Set_Contact_Grid_Focus"] = false;
            }
        }

        protected void grdContactInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control_New(Session, grdContactInformation, cmbContact, imgbtnContactClassCancel, imgbtnContactClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New) + ",'" + ViewState["WarehouseID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact) + ")");
            }

            if (Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue) != 0)
            {
                imgbtnContactClassCancel.Attributes.Add("onClick", "if(confirm('" + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString() + "') == true) {document.getElementById('" + imgbtnContactClassCancel.ID + "').click();} else {return false;}");
            }
            else
            {
                imgbtnContactClassCancel.Attributes.Remove("onClick");
            }
        }

        protected void grdContactInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdContactInformation.DataSource = (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
            }
        }

        #endregion

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype enuminfotype, bool varFrombtnSave)
        {
            try
            {
                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Address || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbAddress.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value == "" ? "false" : (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value) == false)
                    {
                        DataSet SQL_MyDataSet_Address_Information = new DataSet();
                        SQL_MyDataSet_Address_Information = (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Address_GridRow"] = true;
                        ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet_New(Session, SQL_MyDataSet_Address_Information, grdAddressInformation, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, ajxmngr, grdAddressInformation, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbAddress.SelectedValue = ViewState["Address_Class_ID"].ToString();
                                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 0;
                                rdmulpageDetailInformation.SelectedIndex = 0;
                                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;
                            BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                        }
                        else
                        {
                            if (varFrombtnSave == true)
                            {
                                if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, ajxmngr, grdAddressInformation, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    cmbAddress.SelectedValue = ViewState["Address_Class_ID"].ToString();
                                    txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                    rdtabDetailInformation.SelectedIndex = 0;
                                    rdmulpageDetailInformation.SelectedIndex = 0;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                            BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
                        }
                        ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                        ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                        ViewState["Address_SelectedIndex_Deactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                        Session["WM_MWarehouse_InfoType_DataSet"] = SQL_MyDataSet_Address_Information;
                        grdAddressInformation.DataSource = (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        grdAddressInformation.Rebind();
                    }
                }

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Contact || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbContact.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value == "" ? "false" : (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value) == false)
                    {

                        DataSet SQL_MyDataSet_Contact_Information = new DataSet();
                        SQL_MyDataSet_Contact_Information = (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Contact_GridRow"] = true;
                        ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet_New(Session, SQL_MyDataSet_Contact_Information, grdContactInformation, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, ajxmngr, grdContactInformation, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbContact.SelectedValue = ViewState["Contact_Class_ID"].ToString();
                                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 1;
                                rdmulpageDetailInformation.SelectedIndex = 1;
                                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            if (varFrombtnSave == true)
                            {
                                if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, ajxmngr, grdContactInformation, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    cmbContact.SelectedValue = ViewState["Contact_Class_ID"].ToString();
                                    txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                    rdtabDetailInformation.SelectedIndex = 1;
                                    rdmulpageDetailInformation.SelectedIndex = 1;
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckValidationFailed") as CheckBox).Checked = false;
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                        ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                        ViewState["Contact_SelectedIndex_Deactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfDeactivate") as HiddenField).Value;
                        Session["WM_MWarehouse_InfoType_DataSet"] = SQL_MyDataSet_Contact_Information;
                        grdContactInformation.DataSource = (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        grdContactInformation.Rebind();
                    }
                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #region Search_Detail_Information_For_ClassInformation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_ClassInformation()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Info_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, Convert.ToByte(ViewState["WarehouseID"]), 0, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New));
                Session["WM_MWarehouse_InfoType_DataSet"] = SQL_MyDataSet_Info_Information;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Info_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_For_ClassInformation//Grid New Code

        private void Set_Grid_Value_From_DataSet_For_ClassInformation()
        {
            try
            {
                ViewState["Address_SelectedIndex"] = 0;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                if (cmbAddress.SelectedIndex != -1)
                {
                    txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtAddressClassDescription.Text = "";
                }

                ViewState["Contact_SelectedIndex"] = 0;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                if (cmbContact.SelectedIndex != -1)
                {
                    txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtContactClassDescription.Text = "";
                }

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Set_Address_Grid_Focus"] = false;
                ViewState["Set_Contact_Grid_Focus"] = false;


                if (Search_Detail_Information_For_ClassInformation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAddressInformation.DataSource = (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                    grdAddressInformation.DataBind();

                    grdContactInformation.DataSource = (Session["WM_MWarehouse_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                    grdContactInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        //*** Address Contact 

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtCode.Text = ViewState["WarehouseCode"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["WarehouseCode"];

                            }
                            else
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["WarehouseCode"];

                            }
                            ViewState["WarehouseCode"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MWarehouse_New:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtCode);
                                                varControlArrayList.Add(txtDescription);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.One);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_18, varSearchComponent.Length);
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

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCostCenterCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCostCenterID);
                                                varControlArrayList.Add(txtCostCenterCode);
                                                varControlArrayList.Add(txtCostCenter);

                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                if (hdfCostCenterID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                                }
                                                else
                                                {
                                                    if (txtEstablishmentDate.Enabled == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEstablishmentDate);
                                                    }
                                                    else if (chkStockismanagedinsubdivision.Enabled == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkStockismanagedinsubdivision);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                                                    }
                                                }
                                            }
                                        }
                                        break;

                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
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

        protected void calAddressDateTimeValue_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceAddressDateTimeValue = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceAddressDateTimeValue");
            pceAddressDateTimeValue.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }
        protected void txtAddressDateTimeValue_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                throw;
            }
        }
        protected void calAddressDateTimeValue_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }


        //

        //contact

        protected void calContactDateTimeValue_SelectionChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceContactDateTimeValue = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceContactDateTimeValue");
            pceContactDateTimeValue.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
        }
        protected void txtContactDateTimeValue_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAddressInformation, itm.ItemIndex, pconst_grd_Description, "txtDateTimeValue", false);
                throw;
            }
        }


        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtEstablishmentDate)
            {

                if (BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEstablishmentDate.Text) == "" && txtEstablishmentDate.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEstablishmentDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }


    }

}
