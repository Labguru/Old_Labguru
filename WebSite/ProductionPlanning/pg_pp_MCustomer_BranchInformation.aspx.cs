using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCustomer_BranchInformation : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomer_Branch_Info = 0;
        const byte pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI=0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        //*** Address Contact Grid
        const string pconst_grd_Code = "Code";
        const string pconst_grd_Attribute = "Attribute";
        const string pconst_grd_Attribute1 = "Attribute1";
        const string pconst_grd_Description = "Description#";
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

        //*** Doctor info Grid
        const byte pconstDataSet_Table_PP_MCustomer_Branch_Doctor = 0;

        const string pconst_grdDoctorInfo_Edit = "Edit";
        const string pconst_grdDoctorInfo_Delete = "Delete";
        const string pconst_grdDoctorInfo_DoctorID = "DoctorID";
        const string pconst_grdDoctorInfo_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdDoctorInfo_Code = "Code";
        const string pconst_grdDoctorInfo_Description = "Description#";
        const string pconst_grdDoctorInfo_Description1 = "Description1";
        const string pconst_grdDoctorInfo_Createdby = "Createdby";
        const string pconst_grdDoctorInfo_CreationDate = "CreationDate";
        const string pconst_grdDoctorInfo_ModifyBy = "ModifyBy";
        const string pconst_grdDoctorInfo_ModificationDate = "ModificationDate";


        const int pconst_grdDoctorInfo_ColIndex_Edit = 0;
        const int pconst_grdDoctorInfo_ColIndex_Delete = 1;
        const int pconst_grdDoctorInfo_ColIndex_DoctorID = 2;
        const int pconst_grdDoctorInfo_ColIndex_CustomerBranchID = 3;
        const int pconst_grdDoctorInfo_ColIndex_Code = 4;
        const int pconst_grdDoctorInfo_ColIndex_Description = 5;
        const int pconst_grdDoctorInfo_ColIndex_Description1 = 6;
        const int pconst_grdDoctorInfo_ColIndex_Createdby = 7;
        const int pconst_grdDoctorInfo_ColIndex_CreationDate = 8;
        const int pconst_grdDoctorInfo_ColIndex_ModifyBy = 9;
        const int pconst_grdDoctorInfo_ColIndex_ModificationDate = 10;


        //*** User info Grid
        const byte pconstDataSet_Table_PP_MCustomer_Branch_User = 0;

        const string pconst_grdUserMapping_Edit = "Edit";
        const string pconst_grdUserMapping_Delete = "Delete";
        const string pconst_grdUserMapping_MappingID = "MappingID";
        const string pconst_grdUserMapping_CustomerID = "CustomerID";
        const string pconst_grdUserMapping_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdUserMapping_UserID = "UserID";
        const string pconst_grdUserMapping_UserCode = "UserCode";
        const string pconst_grdUserMapping_User = "User#";
        const string pconst_grdUserMapping_Createdby = "Createdby";
        const string pconst_grdUserMapping_CreationDate = "CreationDate";
        const string pconst_grdUserMapping_ModifyBy = "ModifyBy";
        const string pconst_grdUserMapping_ModificationDate = "ModificationDate";


        const int pconst_grdUserMapping_ColIndex_Edit = 0;
        const int pconst_grdUserMapping_ColIndex_Delete = 1;
        const int pconst_grdUserMapping_ColIndex_MappingID = 2;
        const int pconst_grdUserMapping_ColIndex_CustomerID = 3;
        const int pconst_grdUserMapping_ColIndex_CustomerBranchID = 4;
        const int pconst_grdUserMapping_ColIndex_UserID = 5;
        const int pconst_grdUserMapping_ColIndex_UserCode = 6;
        const int pconst_grdUserMapping_ColIndex_User = 7;
        const int pconst_grdUserMapping_ColIndex_Createdby = 8;
        const int pconst_grdUserMapping_ColIndex_CreationDate = 9;
        const int pconst_grdUserMapping_ColIndex_ModifyBy = 10;
        const int pconst_grdUserMapping_ColIndex_ModificationDate = 11;
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                ////*** Screen wise changes
                rqfvCustomerCode.ErrorMessage = ((DataSet)ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvBranchCode.ErrorMessage = ((DataSet)ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvBranchDescription.ErrorMessage = ((DataSet)ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvCustomerareacode.ErrorMessage = ((DataSet)ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"]).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["PP_MCustomer_Branch_Info_DataSet"] == null ? null : (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                cmbGSTState.SelectedValue = "0";

                ViewState["CustomerCode"] = 0;
                ViewState["BranchID"] = 0;
                chkHeadOffice.Checked = false;
                chkIsdeactivate.Checked = false;
                hdfBranchID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtContactperson.Text = "";
                txtBranchDescription.Text.Trim();
                txtlegacy.Text = "";
                txtParticular.Text = "";
                txtCode.Text = "";
                txtCustomerareacode.Text = "";
                txtCustomerareadescription.Text = "";
                hdfCustomerareaID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtBranchDescription.Text = "";
                txtAddressClassDescription.Text = "";
                txtContactClassDescription.Text = "";
                txtCustomerCode.Enabled = true;
                imgbtnCustomer.Enabled = true;
                hdfGroupTCDID.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCD.Text = "";
                hdfPayTermID.Value = "";
                txtPayTermCode.Text = "";
                txtPayTerm.Text = "";
                hdfPriceListID.Value = "";
                txtPriceListCode.Text = "";
                txtPriceList.Text = "";
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtTechnicalSupportNo.Text = "";
                txtCustomerSupportNo.Text = "";
                txtCostCenter.Text = "";
                txtBusinessUnit.Text = "";
                txtHeartlandOfficeID.Text = "";
                txtHeartlandEmailID.Text = "";
                chkMapUser.Checked = false;
                lnkbtnZoneBranchMapping.Enabled = false;
                // imgbtnSearchCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //*** Screen wise changes
                Session[BL_Common.Common.Const_Languagewise_Data_Session + BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info] = null;
                Session["PP_MCustomer_Branch_Info_DataAdapter"] = null;
                ViewState["PP_MCustomer_Branch_Info_DataSet"] = null;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Fill_Combo();

                Set_Grid_Value_From_DataSet_For_ClassInformation();
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany)] = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblMobileNo.Text = "";
                lblEmailID.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                if (ViewState["PP_MCustomer_Branch_Doctor_Info"] != null)
                {
                    (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[0].Rows.Clear();
                    grdDoctorInfo.DataSource = (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet);
                    grdDoctorInfo.DataBind();
                }

                if (ViewState["PP_MCustomer_Branch_User_Info"] != null)
                {
                    (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet).Tables[0].Rows.Clear();
                    grdUserMapping.DataSource = (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet);
                    grdUserMapping.DataBind();
                }
                BL_Common.Grid_Common_Function.Clear_Grid(grdDoctorInfo);
                BL_Common.Grid_Common_Function.Clear_Grid(grdUserMapping);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message); throw ex;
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
                Sql_MyDataSet = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerID"] = hdfCustomerID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerCode"] = txtCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Customer"] = txtCustomerDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerBranchID"] = Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Description"] = txtBranchDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerAreaID"] = hdfCustomerareaID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerAreaCode"] = txtCustomerareacode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerArea"] = txtCustomerareadescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Legacy"] = txtlegacy.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["ContactPerson"] = txtContactperson.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Particulars"] = txtParticular.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["IsHeadOffice"] = chkHeadOffice.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["IsDeactivate"] = chkIsdeactivate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["TechnicalSupportNo"] = txtTechnicalSupportNo.Text == "" ? "0" : txtTechnicalSupportNo.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTerm.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["ParentPriceListID"] = Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["PriceListCode"] = txtPriceListCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["PriceList"] = txtPriceList.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Currency"] = cmbCurrency.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["IsUserMapping"] = chkMapUser.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["IsUserMapping"] = chkMapUser.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["WarrantyCardTypeID"] = Convert.ToInt32(cmbWarrantyCardType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWarrantyCardType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["IsBilling_Shiiping_address"] = ckhBilling_Shiiping_Different.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["GSTStateID"] = Convert.ToInt32(cmbGSTState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGSTState.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerSupportNo"] = txtCustomerSupportNo.Text == "" ? "" : txtCustomerSupportNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CostCenter"] = txtCostCenter.Text == "" ? "" : txtCostCenter.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["BusinessUnit"] = txtBusinessUnit.Text == "" ? "" : txtBusinessUnit.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Heartland_OfficeID"] = txtHeartlandOfficeID.Text == "" ? "" : txtHeartlandOfficeID.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Heartland_EmailID"] = txtHeartlandEmailID.Text == "" ? "" : txtHeartlandEmailID.Text.Trim();
                
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["WarrantyCard"] = cmbWarrantyCardType.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MCustomer_Branch_Info_DataSet"] = Sql_MyDataSet;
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["BranchID"] = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerBranchID"];
                hdfBranchID.Value = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerBranchID"].ToString();
                hdfCustomerID.Value = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomerDescription.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                //hdfBranchID.Value = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["BranchID"].ToString();
                hdfCustomerareaID.Value = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerAreaID"].ToString();
                txtCustomerareacode.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerAreaCode"].ToString();
                txtCustomerareadescription.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerArea"].ToString();
                txtCode.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtBranchDescription.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtContactperson.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["ContactPerson"].ToString();
                txtlegacy.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Legacy"].ToString();
                txtParticular.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Particulars"].ToString();
                //txtPayTermCode.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Particulars"].ToString();
                chkHeadOffice.Checked = Convert.ToBoolean((ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["IsHeadOffice"]);
                //sudhir
                chkIsdeactivate.Checked = Convert.ToBoolean((ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["IsDeactivate"]);
                txtTechnicalSupportNo.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["TechnicalSupportNo"].ToString();

                hdfPayTermID.Value = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTerm.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                hdfGroupTCDID.Value = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCD.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();
                hdfPriceListID.Value = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["ParentPriceListID"].ToString();
                txtPriceListCode.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["PriceListCode"].ToString();
                txtPriceList.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["PriceList"].ToString();
                cmbCurrency.SelectedValue = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                txtCustomerSupportNo.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CustomerSupportNo"].ToString();
                txtCostCenter.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();
                txtBusinessUnit.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["BusinessUnit"].ToString();
                txtHeartlandOfficeID.Text= (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Heartland_OfficeID"].ToString();
                txtHeartlandEmailID.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Heartland_EmailID"].ToString();

                Fill_Combo();
                ckhBilling_Shiiping_Different.Checked = Convert.ToBoolean((ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["IsBilling_Shiiping_address"]);
                cmbGSTState.SelectedValue = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["GSTStateID"].ToString();
                ckhBilling_Shiiping_Different_CheckedChanged(null, null);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                chkMapUser.Checked = Convert.ToBoolean((ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["IsUserMapping"]);
                grdUserMapping_EnableDisable(chkMapUser.Checked);
                //*** Address Contact Grid

                
                cmbWarrantyCardType.SelectedValue = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["WarrantyCardTypeID"].ToString();
                Set_Grid_Value_From_DataSet_For_ClassInformation();
                Set_Grid_Value_From_DataSet_For_DoctorInformation(Convert.ToInt32(ViewState["BranchID"]), false);
                Set_Grid_Value_From_DataSet_For_UserMappingInformation(Convert.ToInt32(ViewState["BranchID"]), false);
                BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info)] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);


                //*** Address Contact Grid

                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info)] = null;

                lblCreatedBy.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                lblMobileNo.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["MobileNo"].ToString();
                lblEmailID.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["EmailID"].ToString();



                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows.Count.ToString();
                lnkbtnZoneBranchMapping.Enabled = true;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBranchID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtBranchDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtCode.Text != "" && txtBranchDescription.Text != "")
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerareacode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerareaID);
                                            varControlArrayList.Add(txtCustomerareacode);
                                            varControlArrayList.Add(txtCustomerareadescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerareaID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactperson);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerareacode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGroupTCDID);
                                            varControlArrayList.Add(txtGroupTCDCode);
                                            varControlArrayList.Add(txtGroupTCD);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfGroupTCDID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticular);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPriceListCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPriceListID);
                                            varControlArrayList.Add(txtPriceListCode);
                                            varControlArrayList.Add(txtPriceList);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPriceListID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPayTermID);
                                            varControlArrayList.Add(txtPayTermCode);
                                            varControlArrayList.Add(txtPayTerm);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfPayTermID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser:
                                    {
                                        if (varSearchComponent_Grid[2] == grdUserMapping.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdUserMapping_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdUserMapping_User)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUserMapping_UserID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUserMapping_UserCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                Session["grdUserMapping_Row"] = null;
                                                if (((e1.Item as GridEditableItem)[pconst_grdUserMapping_UserID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserMapping_UserCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserMapping_UserCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser_QuickSearch:
                                    {
                                        if (varSearchComponent_Grid[2] == grdUserMapping.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdUserMapping_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdUserMapping_User)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUserMapping_UserID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUserMapping_UserCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                Session["grdUserMapping_Row"] = null;
                                                if (((e1.Item as GridEditableItem)[pconst_grdUserMapping_UserID].Controls[0] as RadNumericTextBox).Text == "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserMapping_UserCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserMapping_UserCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    break;

                            }
                            //if (hdfAddressClassID.Value != "")
                            //{
                            //    Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address);
                            //}

                            //if (hdfContactClassID.Value != "")
                            //{
                            //    Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Contact);

                            //}
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

            }
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, txtCode.Text, txtBranchDescription.Text, 0, false, 0, false);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtBranchDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                txtBranchDescription.Text = "";
                ViewState["BranchID"] = 0;
                Set_Grid_Value_From_DataSet_For_DoctorInformation(Convert.ToInt32(ViewState["BranchID"]), false);
                Set_Grid_Value_From_DataSet_For_UserMappingInformation(Convert.ToInt32(ViewState["BranchID"]), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);

            }
        }

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCode, txtCode.ID, imgbtnBranch.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerareacode, txtCustomerareacode.ID, imgbtnCustomerarea.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTermCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCDCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPriceListCode, txtPriceListCode.ID, imgbtnPriceListCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, hlnkHelp);

        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    ViewState["CustomerID"] = Convert.ToInt32(Request.QueryString["ModuleID"]);
                    hdfCustomerID.Value = ViewState["CustomerID"].ToString();
                    txtCustomerCode.Text = Request.QueryString["Code"].ToString();
                    txtCustomerDescription.Text = Request.QueryString["Description"].ToString();
                    ViewState["NatureID"] = Convert.ToByte(Request.QueryString["NatureID"]);
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["BranchID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn_DoctorInfo"] = true;
                    ViewState["SetReadOnlyColumn_UserInfo"] = true;

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();                   
                    Set_Validator_Error_Message();
                    Set_Operation_Button();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAIQualification, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_AI_Qualification, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAIEducation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_AI_Education, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAISpeciality, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_AI_Speciality, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet_For_ClassInformation();
                    //sudhir
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    if (
                         objLogin_Information.MultiLanguageSupported == false
                         ||
                         (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                         )
                    {


                        grdAddressInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;
                        grdTaxInformation.Columns[pconst_grd_ColIndex_Attribute1].Visible = false;

                        grdAddressInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdContactInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;
                        grdTaxInformation.Columns[pconst_grd_ColIndex_Description1].Visible = false;

                        if (objLogin_Information.MultiLanguageSupported == false)
                        {
                            grdAddressInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            grdContactInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;
                            grdTaxInformation.Columns[pconst_grd_ColIndex_Code].Visible = false;

                            grdAddressInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                            grdContactInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                            grdTaxInformation.Columns[pconst_grd_ColIndex_OtherLanguage].Visible = false;
                        }
                    }

                    Fill_Combo();
                    btnSearch_Click(sender, e);
                    //grid Doctor Info

                    Set_Grid_Value_From_DataSet_For_DoctorInformation(Convert.ToInt32(ViewState["BranchID"]), true);
                    Set_Grid_Value_From_DataSet_For_UserMappingInformation(Convert.ToInt32(ViewState["BranchID"]), true);

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdDoctorInfo.Columns[pconst_grdDoctorInfo_ColIndex_Description1].Visible = true;
                    }
                    else
                    {
                        grdDoctorInfo.Columns[pconst_grdDoctorInfo_ColIndex_Description1].Visible = false;
                    }

                    if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchDescription);
                    }

                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    // txtCustomerCode_TextChanged(null, null);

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
        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWarrantyCardType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Warranty_Card_Type, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["BranchID"]), 0, false, true, false, true);

            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTax, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Tax, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.LoginLanguageID, 0, 0, false, false, false, true);

            }
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGSTState, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0, 6);
        }

        #endregion



        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnBranch_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }
        protected void imgbtnCustomerarea_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerareacode_TextChanged(sender, e);
        }
        //sudhir
        protected void imgbtnPriceListCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPriceListCode_TextChanged(sender, e);
        }
        protected void imgbtnPayTermCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTermCode_TextChanged(sender, e);
        }
        protected void imgbtnGroupTCDCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }
        //sudhir
        protected void txtCustomerareacode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerareacode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerareacode.ID, out My_DataRow);//, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, "", txtCustomerCode.Text.Trim());
            hdfCustomerareaID.Value = My_DataRow["ID"].ToString();
            txtCustomerareacode.Text = My_DataRow["Code"].ToString();
            txtCustomerareadescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactperson);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerareacode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {
                //int CustomerBranchID = Convert.ToInt32((Session["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["CustomerPortalID"]);
                if (objWS_ProductionPlanning.PP_MCustomer_Branch_Info_Check_For_HeadOffice_Exists(Convert.ToInt32(ViewState["CustomerID"]), Convert.ToInt32(ViewState["BranchID"])) && chkHeadOffice.Checked == true)
                {
                    ajxmngr.Alert((ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkHeadOffice);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //Neha
                //Check HeadOffice is selected or not while cretaing Office for New User
                if (!(objWS_ProductionPlanning.PP_MCustomer_Branch_Info_Check_For_HeadOffice_Exists(Convert.ToInt32(ViewState["CustomerID"]), Convert.ToInt32(ViewState["BranchID"]))) && chkHeadOffice.Checked == false)
                {
                    ajxmngr.Alert("Please select Head Office.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkHeadOffice);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (!(objWS_ProductionPlanning.PP_MCustomer_Branch_Info_Check_For_Pricelist_Exists(Convert.ToInt32(ViewState["CustomerID"]), Convert.ToInt32(hdfPriceListID.Value))))
                //{
                //    ajxmngr.Alert("Please Provide Price list.");
                //    txtPriceListCode.Text = "";
                //    txtPriceList.Text = "";
                //    hdfPriceListID.Value = "";
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //Neha
                //Check atleast 1 doctor is added in grid or not for "Dental_Lab"
                if (Convert.ToByte(ViewState["NatureID"]) == (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Dental_Lab)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Doctor], pconst_grdDoctorInfo_CustomerBranchID, pconst_grdDoctorInfo_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDoctorInfo);
                        rdmulpageDetailInformation.SelectedIndex = 3;
                        rdtabDetailInformation.SelectedIndex = 3;
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (chkMapUser.Checked == true)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_MCustomer_Branch_User_Info"] as DataSet).Tables[0], pconst_grdUserMapping_CustomerBranchID, pconst_grdUserMapping_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUserMapping);
                        rdmulpageDetailInformation.SelectedIndex = 4;
                        rdtabDetailInformation.SelectedIndex = 4;
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdUserMapping, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet).Tables[0], pconst_grdUserMapping_ColIndex_UserID, pconst_grdUserMapping_ColIndex_Delete, false, 7) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUserMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdDoctorInfo, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[0], pconst_grdDoctorInfo_ColIndex_DoctorID, pconst_grdDoctorInfo_ColIndex_Delete, false, pconst_grdDoctorInfo_ColIndex_Description) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDoctorInfo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.All) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        string varBranchCode;
                        int varError_Number = 0;

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                                //Neha
                                for (int i = 0; i < (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[0].Rows.Count; i++)
                                {
                                    if ((Convert.ToBoolean((ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[0].Rows[i]["Delete"]) == true) && (Convert.ToInt32((ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[0].Rows[i]["DoctorID"]) !=0))
                                    {
                                        //string varDoctorName = Convert.ToString((ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[0].Rows[i]["Description"]);
                                        int varDoctorID = Convert.ToInt32((ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[0].Rows[i]["DoctorID"]);
                                        //Check if Job Entry with the selected Doctor already exists or not, if yes then don't allow to delete.
                                        if (objWS_ProductionPlanning.PP_MCustomer_PortalInformation_Check_JobEntryExist(Convert.ToInt32(hdfBranchID.Value), varDoctorID, 0) == true)
                                        {
                                            ajxmngr.Alert("Job Entry already exists with the selected Doctor.");
                                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdDoctorInfo, i, pconst_grd_Description);
                                            return;

                                        }
                                    }
                                }

                                varError_Number = objWS_ProductionPlanning.PP_MCustomer_Branch_Info_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                                           objLogin_Information.LoginLanguageID,
                                           Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                           Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                           txtCode.Text.Trim(),
                                           txtBranchDescription.Text.Trim(), chkHeadOffice.Checked, txtlegacy.Text.Trim(),
                                           Convert.ToInt32(hdfCustomerareaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerareaID.Value),
                                           txtContactperson.Text.Trim(),
                                           txtParticular.Text.Trim(),
                                           objLogin_Information.LoginUserID, Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value),
                                           Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                           Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                           Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value),
                                           Convert.ToString(txtTechnicalSupportNo.Text),
                                           Convert.ToBoolean(chkMapUser.Checked),
                                            Convert.ToBoolean(chkIsdeactivate.Checked),
                                           (DataSet)ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"], (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet), (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet), txtCustomerDescription.Text,
                                            Convert.ToInt32(cmbWarrantyCardType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWarrantyCardType.SelectedValue),
                                             Convert.ToBoolean(ckhBilling_Shiiping_Different.Checked), Convert.ToInt32(cmbGSTState.SelectedValue==""? BL_Common.Common.Const_Zero_Value_In_String_DataType :cmbGSTState.SelectedValue),
                                             Convert.ToString(txtCustomerSupportNo.Text), txtCostCenter.Text.Trim(), txtBusinessUnit.Text.Trim(),
                                             txtHeartlandOfficeID.Text.Trim(), txtHeartlandEmailID.Text.Trim());

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {

                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value), 0, false, false, false, true);
                                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContact, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value), 0, false, false, false, true);

                                        // ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                                        // ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                                        // hdfAddressClassID.Value = cmbAddress.SelectedValue;
                                        // txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                        // ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                                        // ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                                        // hdfContactClassID.Value = cmbAddress.SelectedValue;
                                        // txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                        Set_Control_Value_From_DataSet();
                                        //Set_Grid_Value_From_DataSet_For_ClassInformation();    
                                        Set_Grid_Value_From_DataSet_For_DoctorInformation(Convert.ToInt32(ViewState["BranchID"]), true);
                                        Set_Grid_Value_From_DataSet_For_UserMappingInformation(Convert.ToInt32(ViewState["BranchID"]), true);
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
                                varError_Number = objWS_ProductionPlanning.PP_MCustomer_Branch_Info_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                                objLogin_Information.LoginLanguageID,
                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                txtCode.Text.Trim(),
                                txtBranchDescription.Text.Trim(), chkHeadOffice.Checked, txtlegacy.Text.Trim(), Convert.ToInt32(hdfCustomerareaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerareaID.Value),
                                txtContactperson.Text.Trim(),
                                txtParticular.Text.Trim(),
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginUserID,
                                Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value),
                                Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value),
                                Convert.ToString(txtTechnicalSupportNo.Text),
                                Convert.ToBoolean(chkMapUser.Checked),
                                out varBranchCode,
                                (DataSet)ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"], (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet), (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet), txtCustomerDescription.Text,
                                Convert.ToInt32(cmbWarrantyCardType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWarrantyCardType.SelectedValue)
                                , Convert.ToBoolean(ckhBilling_Shiiping_Different.Checked), Convert.ToInt32(cmbGSTState.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGSTState.SelectedValue),
                                Convert.ToString(txtCustomerSupportNo.Text), txtCostCenter.Text.Trim(), txtBusinessUnit.Text.Trim(), 
                                txtHeartlandOfficeID.Text.Trim(), txtHeartlandEmailID.Text.Trim()); 

                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varBranchCode;
                                }
                                //$$$ If insert into database is not sucessfull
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
                        catch (Exception ex)
                        {
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                if (objWS_ProductionPlanning.PP_MCustomer_PortalInformation_Check_JobEntryExist(Convert.ToInt32(hdfBranchID.Value), Convert.ToInt32(hdfCustomerID.Value), 1) == true)
                {
                    ajxmngr.Alert("Job Entry already exists with the this Office.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    return;
                }

                hdfSoftwareSubComponentID.Value = "";
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    Sql_MyDataSet = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet);
                    int varTotalCount = (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows.Count;
                    int varDeletedCustomerID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[(int)ViewState["DataSet_RowCounter"]]["CustomerID"]);
                    int varBranchID = Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);


                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MCustomer_Branch_Info_Delete(varDeletedCustomerID, varBranchID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_MCustomer_Branch_Info_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MCustomer_Branch_Info_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MCustomer_Branch_Info_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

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
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MCustomer_Branch_Info_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                         objLogin_Information.OrganizationLanguageID,
                         objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0,
                         txtCode.Text.Trim(), txtBranchDescription.Text.Trim(), 0, false, 0, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MCustomer_Branch_Info_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToByte(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                    txtCode.Text.Trim(), txtBranchDescription.Text.Trim(), Convert.ToInt32(hdfCustomerareaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerareaID.Value), false, 0, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MCustomer_Branch_Info_DataSet"] = Sql_MyDataSet;
                    Session["PP_MCustomer_Branch_Info_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    ViewState["CheckForUpdate_Address"] = true;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    txtCustomerCode.Enabled = false;
                    imgbtnCustomer.Enabled = false;

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    Clear_Page_Control();
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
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
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_MCustomer_Branch_Info_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);//, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, "", txtCustomerCode.Text.Trim());
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();

            ViewState["CustomerID"] = My_DataRow["ID"].ToString();


            //cmbCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            //hdfCustomerareaID.Value = My_DataRow["CustomerAreaID"].ToString();
            //txtCustomerareacode.Text = My_DataRow["CustomerAreaCode"].ToString();
            //txtCustomerareadescription.Text = My_DataRow["CustomerArea"].ToString();

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        //Sudhir
        protected void txtPriceListCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) != 0)
            {
                DataRow My_DataRow = null;

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPriceListCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceListCode.ID, out My_DataRow,
                //    0, 0, txtPriceListCode.Text.Trim(), objLogin_Information.NullDate, 0, 0, Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales), 0, false, true, BL_Common.Common.Enum_SituationID.Two);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                 (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, txtPriceListCode.Text.ToString(), false,
                 Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceListCode.ID, out My_DataRow,
                 BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtPriceListCode.Text.ToString(), Convert.ToInt32(cmbCurrency.SelectedValue), objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Sales);

                ViewState["ImageButtonClicked"] = false;

                hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
                txtPriceListCode.Text = My_DataRow["Code"].ToString();
                txtPriceList.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
            }
            else
            {
                //ajxmngr.Alert((Session["SD_MCustomer_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            }
        }
        //sudhir
        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;


            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow,
            //     0, txtGroupTCDCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;
            hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCD.Text = My_DataRow["Description"].ToString();

            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtContactperson);
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticular);
            }
        }
        //sudhir
        protected void txtPayTermCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfPayTermID.Value = My_DataRow["ID"].ToString();
            txtPayTermCode.Text = My_DataRow["Code"].ToString();
            txtPayTerm.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
        }

        //sudhir
        //*** Address, Contact, Tax, Document
        #region Address_Grid_Related_Code

        protected void cmbAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                grdAddressInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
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
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info)] as DataSet), Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]), false);
                grdAddressInformation.Rebind();
                (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
            }
        }

        protected void imgbtnAddressClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbAddress.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address);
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
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"], grdAddressInformation, Convert.ToInt32(cmbAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAddress.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Address_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdAddressInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdAddressInformation, cmbAddress, imgbtnAddressClassCancel, imgbtnAddressClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info) + ",'" + ViewState["BranchID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address) + ")");
            }
        }

        protected void grdAddressInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAddressInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"]));//txtAddressClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAddressClassCode.Text));
            }
        }

        #endregion

        #region Contact_Grid_Related_Code

        protected void cmbContact_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                grdContactInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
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
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info)] as DataSet), Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]), false);
                grdContactInformation.Rebind();
                (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnContactClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbContact.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Contact);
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
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"], grdContactInformation, Convert.ToInt32(cmbContact.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContact.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Contact_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdContactInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdContactInformation, cmbContact, imgbtnContactClassCancel, imgbtnContactClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info) + ",'" + ViewState["BranchID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact) + ")");
            }
        }

        protected void grdContactInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdContactInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]));//txtContactClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtContactClassCode.Text));
            }
        }

        #endregion

        #region Tax_Grid_Related_Code

        protected void cmbTax_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;

                ViewState["Edit_Tax_GridRow"] = true;
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                ViewState["Tax_SelectedIndex"] = cmbTax.SelectedIndex;
                ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                ViewState["Tax_SelectedIndex_IsDeactivate"] = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                grdTaxInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                grdTaxInformation.Rebind();
            }
            else
            {
                txtTaxClassDescription.Text = "";

                ViewState["Tax_SelectedIndex"] = 0;
                ViewState["Tax_Class_ID"] = 0;
                grdTaxInformation.Rebind();
            }
        }

        protected void imgbtnTaxClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;
                BL_Common.Common_Admin_ClassDetailInformation.Reset_GridAndDataSet_AddressContactInfo((ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet), (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info)] as DataSet), Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"]), false);
                grdTaxInformation.Rebind();
                (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"])].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
            }
        }

        protected void imgbtnTaxClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbTax.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Tax);
            }
        }

        protected void grdTaxInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Edit_Tax_GridRow"]) == true)
            {
                for (int i = 0; i < grdTaxInformation.Items.Count; i++)
                {
                    grdTaxInformation.Items[i].Edit = true;
                }
                grdTaxInformation.Rebind();
                ViewState["Edit_Tax_GridRow"] = false;
            }

            if (Convert.ToBoolean(ViewState["Set_Tax_Grid_ControlWise_Information"]) == true)
            {
                if (BL_Common.Common_Admin_ClassDetailInformation.Set_AddressContact_Value_From_Datail_DataSet(Session, (DataSet)ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"], grdTaxInformation, Convert.ToInt32(cmbTax.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTax.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Set_Tax_Grid_ControlWise_Information"] = false;
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetAddressContactDetail]["Description"].ToString());
                }
            }
        }

        protected void grdTaxInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Common_Admin_ClassDetailInformation.Set_Grid_Control(Session, grdTaxInformation, cmbTax, imgbtnTaxClassCancel, imgbtnTaxClassConfirm, pconst_grd_OtherLanguage, e);
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ImageButton btnOtherLanguage = (ImageButton)item[pconst_grd_OtherLanguage].FindControl("imgbtnLanguage");
                btnOtherLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_ForAddCont(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info) + ",'" + ViewState["BranchID"].ToString() + "'," + 0 + ", " + (item[pconst_grd_ClassAttributeID].Controls[0] as TextBox).Text + "," + Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Tax) + ")");
            }

        }

        protected void grdTaxInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdTaxInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"]));//txtTaxClassCode.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtTaxClassCode.Text));
            }
        }

        #endregion



        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype enuminfotype)
        {
            try
            {
                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Address || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbAddress.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {
                        DataSet SQL_MyDataSet_Address_Information = new DataSet();
                        SQL_MyDataSet_Address_Information = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Address_GridRow"] = true;
                        ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Address_Information, grdAddressInformation, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Address_Information, Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbAddress.SelectedValue = ViewState["Address_Class_ID"].ToString();
                                txtAddressClassDescription.Text = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;

                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 0;
                                rdmulpageDetailInformation.SelectedIndex = 0;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;
                            BL_Common.Common_Admin_ClassDetailInformation.Deselect_For_Repeated_Infosubtype(cmbAddress);
                        }
                        else
                        {
                            (cmbAddress.Items[Convert.ToInt32(ViewState["Address_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                            BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbAddress);
                        }
                        ViewState["Address_SelectedIndex"] = cmbAddress.SelectedIndex;
                        ViewState["Address_Class_ID"] = cmbAddress.SelectedValue;
                        ViewState["Address_SelectedIndex_IsDeactivate"] = (cmbAddress.Items[cmbAddress.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] = SQL_MyDataSet_Address_Information;
                        grdAddressInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                        grdAddressInformation.Rebind();
                    }
                }

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Contact || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbContact.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {

                        DataSet SQL_MyDataSet_Contact_Information = new DataSet();
                        SQL_MyDataSet_Contact_Information = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Contact_GridRow"] = true;
                        ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Contact_Information, grdContactInformation, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Contact_Information, Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbContact.SelectedValue = ViewState["Contact_Class_ID"].ToString();
                                txtContactClassDescription.Text = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 1;
                                rdmulpageDetailInformation.SelectedIndex = 1;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            (cmbContact.Items[Convert.ToInt32(ViewState["Contact_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Contact_SelectedIndex"] = cmbContact.SelectedIndex;
                        ViewState["Contact_Class_ID"] = cmbContact.SelectedValue;
                        ViewState["Contact_SelectedIndex_IsDeactivate"] = (cmbContact.Items[cmbContact.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] = SQL_MyDataSet_Contact_Information;
                        grdContactInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                        grdContactInformation.Rebind();
                    }
                }

                if ((enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.Tax || enuminfotype == BL_Common.Common.Enum_Auto_admin_infotype.All) && cmbTax.SelectedIndex != -1)
                {
                    if (Convert.ToBoolean((cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value == "" ? "false" : (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value) == false)
                    {

                        DataSet SQL_MyDataSet_Tax_Information = new DataSet();
                        SQL_MyDataSet_Tax_Information = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet);

                        ViewState["Edit_Tax_GridRow"] = true;
                        ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                        BL_Common.Common_Admin_ClassDetailInformation.Update_AddressContactInfo_Into_DataSet(Session, SQL_MyDataSet_Tax_Information, grdTaxInformation, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                        if (BL_Common.Common_Admin_ClassDetailInformation.AddreessContact_Information_Exists(Session, SQL_MyDataSet_Tax_Information, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString())))
                        {
                            if (BL_Common.Common_Admin_ClassDetailInformation.AddressContact_Saving_Validation(Session, SQL_MyDataSet_Tax_Information, Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                cmbTax.SelectedValue = ViewState["Tax_Class_ID"].ToString();
                                txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
                                rdtabDetailInformation.SelectedIndex = 2;
                                rdmulpageDetailInformation.SelectedIndex = 2;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = true;

                        }
                        else
                        {
                            (cmbTax.Items[Convert.ToInt32(ViewState["Tax_SelectedIndex"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_SelectedIndex"].ToString())].FindControl("ckInfoAvailable") as CheckBox).Checked = false;
                        }
                        ViewState["Tax_SelectedIndex"] = cmbTax.SelectedIndex;
                        ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                        ViewState["Tax_SelectedIndex_IsDeactivate"] = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("hdfIsDeactivate") as HiddenField).Value;
                        ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] = SQL_MyDataSet_Tax_Information;
                        grdTaxInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                        grdTaxInformation.Rebind();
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
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_Info_Information = BL_Common.Common_Admin_ClassDetailInformation.Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["BranchID"]), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info));
                ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] = SQL_MyDataSet_Info_Information;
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

                ViewState["Tax_SelectedIndex"] = 0;
                ViewState["Tax_Class_ID"] = cmbTax.SelectedValue;
                if (cmbTax.SelectedIndex != -1)
                {
                    txtTaxClassDescription.Text = (cmbTax.Items[cmbTax.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtTaxClassDescription.Text = "";
                }


                ViewState["Edit_Address_GridRow"] = true;
                ViewState["Set_Address_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Contact_GridRow"] = true;
                ViewState["Set_Contact_Grid_ControlWise_Information"] = true;

                ViewState["Edit_Tax_GridRow"] = true;
                ViewState["Set_Tax_Grid_ControlWise_Information"] = true;

                if (Search_Detail_Information_For_ClassInformation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAddressInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Address_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Address_Class_ID"].ToString()));
                    grdAddressInformation.DataBind();

                    grdContactInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"].ToString()));
                    grdContactInformation.DataBind();

                    grdTaxInformation.DataSource = (ViewState["PP_MCustomer_Branch_Info_InfoType_DataSet"] as DataSet).Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Tax_Class_ID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Tax_Class_ID"].ToString()));
                    grdTaxInformation.DataBind();

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion
        //*** Address, Contact, Tax, Document


        //*** code for doctor information
        #region Grid_For_Doctor_INformation


        protected void grdDoctorInfo_PreRender(object source, EventArgs e)
        {

            if ((bool)ViewState["SetReadOnlyColumn_DoctorInfo"] == true)
            {
                for (int i = 0; i < grdDoctorInfo.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDoctorInfo, (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[0], pconst_grdDoctorInfo_Edit, pconst_grdDoctorInfo_Delete, i);
                }
                //Set_Attribute_On_SaveButton();
                ViewState["SetReadOnlyColumn_DoctorInfo"] = false;
            }
        }

        protected void grdDoctorInfo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDoctorInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDoctorInfo, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdDoctorInfo);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdDoctorInfo_Description].Controls[0] as TextBox));

                LinkButton lnkbtnviewPreference = (LinkButton)item["viewPref"].FindControl("lnkbtnviewPreference");
                if (lnkbtnviewPreference != null)
                    lnkbtnviewPreference.Visible = false;


                (item["QueryNotAllowed"].FindControl("ImpNotClear") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("Margin") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("OcclusalClearance") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("ImplantPartsNeeded") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("PathOfInsertionUndercut") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("Shade") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("StumpShade") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("RedoReason") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("PhotosRequired") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("ConfirmPrep") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("ConfirmBiteReg") as CheckBox).Enabled = true;
                (item["QueryNotAllowed"].FindControl("BiteRegNeeded") as CheckBox).Enabled = true;

                //if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                //{
                //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDoctorInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdDoctorInfo_Description1].Controls[0] as TextBox), (item[pconst_grdDoctorInfo_Description1].Controls[0] as TextBox));
                //}
                //else
                //{
                //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDoctorInfo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdDoctorInfo_Description].Controls[0] as TextBox), (item[pconst_grdDoctorInfo_Description].Controls[0] as TextBox));
                //}
                (item["AssignedCustomerNo"].Controls[0] as RadNumericTextBox).NumberFormat.GroupSeparator = "";
                (item["AssignedCustomerNo"].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
            }
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfItemCommandLabelName.Value = pconst_grdDoctorInfo_Description + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }

        protected void grdDoctorInfo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDoctorInfo.DataSource = (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet);//.Tables[0].Select("ClassManagementID = " + Convert.ToInt32(ViewState["Contact_Class_ID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["Contact_Class_ID"]));
            }
        }

        protected void grdDoctorInfo_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                ViewState["PP_MCustomer_Branch_Doctor_Info"] = null;
                ViewState["PP_MCustomer_Branch_Doctor_Info"] = (ViewState["PP_MCustomer_Branch_Doctor_Info_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_DoctorInfo"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    //else
                    //{
                    //    ViewState["SetReadOnlyColumn_UserMappingInfo"] = true;
                    //    grdDoctorInfo.Rebind();
                    //}

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_Branch_Doctor_Info"];
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (hdfBranchID.Value == "")
                    {
                        ajxmngr.Alert((ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    if ((grdDoctorInfo.EditItems.Count != 0) || (grdDoctorInfo.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }

        }

        private void Set_Grid_Value_From_DataSet_For_DoctorInformation(int varBranchID, bool varIsPageLoad)
        {
            try
            {
                if (Search_Detail_Information_For_DoctorInformation(varBranchID, varIsPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdDoctorInfo.DataSource = (DataSet)ViewState["PP_MCustomer_Branch_Doctor_Info"];
                    grdDoctorInfo.VirtualItemCount = (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[0].Rows.Count;

                    grdDoctorInfo.Rebind();
                    ViewState["SetReadOnlyColumn_DoctorInfo"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        private void Set_Grid_Value_From_DataSet_For_UserMappingInformation(int varBranchID, bool varIsPageLoad)
        {
            try
            {
                if (Search_Detail_Information_For_UserMappingInformation(varBranchID, varIsPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdUserMapping.DataSource = (DataSet)ViewState["PP_MCustomer_Branch_User_Info"];
                    grdUserMapping.VirtualItemCount = (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet).Tables[0].Rows.Count;

                    grdUserMapping.Rebind();
                    ViewState["SetReadOnlyColumn_UserInfo"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_DoctorInformation(int varBranchID, bool varIsPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if (varIsPageLoad == true && varBranchID == 0)
                //{
                //    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDoctorInfo);
                //    ViewState["PP_MCustomer_Branch_Doctor_Info"] = SQL_MyDataSet_Detail_Information;
                //    ViewState["PP_MCustomer_Branch_Doctor_Info_Original"] = (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Copy();
                //}
                if (varIsPageLoad == false && varBranchID == 0)
                {
                    (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PP_MCustomer_Branch_Doctor_Info_Original"] = (ViewState["PP_MCustomer_Branch_Doctor_Info"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter                                        
                    returnVal = objWS_ProductionPlanning.PP_MCustomer_Branch_Doctor_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), varBranchID, "", "", false, out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
                    ViewState["PP_MCustomer_Branch_Doctor_Info"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MCustomer_Branch_Doctor_Info_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_For_UserMappingInformation(int varBranchID, bool varIsPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varIsPageLoad == false && varBranchID == 0)
                {
                    (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PP_MCustomer_Branch_User_Info_Original"] = (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter                                        
                    returnVal = objWS_ProductionPlanning.PP_MCustomer_Branch_User_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_User_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), varBranchID, "", "", false, out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
                    ViewState["PP_MCustomer_Branch_User_Info"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MCustomer_Branch_User_Info_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_Branch_Doctor_Info"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdDoctorInfo.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Doctor].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdDoctorInfo.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Doctor].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdDoctorInfo.ID)
                                {
                                    DataSet_Row[pconst_grdDoctorInfo_Delete] = false;
                                    DataSet_Row[pconst_grdDoctorInfo_CustomerBranchID] = Convert.ToInt32(hdfBranchID.Value);
                                    DataSet_Row[pconst_grdDoctorInfo_DoctorID] = 0;

                                    GridEditableItem editedItem = e.Item as GridEditableItem;
                                    GridEditManager editMan = editedItem.EditManager;
                                    foreach (GridColumn column in e.Item.OwnerTableView.RenderColumns)
                                    {
                                        if (column is IGridEditableColumn && column.UniqueName == "QueryNotAllowed")
                                        {
                                            IGridEditableColumn editableCol = (column as IGridEditableColumn);
                                            //if (editableCol.IsEditable)
                                            //{
                                            IGridColumnEditor editor = editMan.GetColumnEditor(editableCol);
                                            if (editor is GridTemplateColumnEditor)
                                            {
                                                DataSet_Row["ImpNotClear"] = (editor.ContainerControl.FindControl("ImpNotClear") as CheckBox).Checked;
                                                DataSet_Row["Margin"] = (editor.ContainerControl.FindControl("Margin") as CheckBox).Checked;
                                                DataSet_Row["OcclusalClearance"] = (editor.ContainerControl.FindControl("OcclusalClearance") as CheckBox).Checked;
                                                DataSet_Row["ImplantPartsNeeded"] = (editor.ContainerControl.FindControl("ImplantPartsNeeded") as CheckBox).Checked;
                                                DataSet_Row["PathOfInsertionUndercut"] = (editor.ContainerControl.FindControl("PathOfInsertionUndercut") as CheckBox).Checked;
                                                DataSet_Row["Shade"] = (editor.ContainerControl.FindControl("Shade") as CheckBox).Checked;
                                                DataSet_Row["StumpShade"] = (editor.ContainerControl.FindControl("StumpShade") as CheckBox).Checked;
                                                DataSet_Row["RedoReason"] = (editor.ContainerControl.FindControl("RedoReason") as CheckBox).Checked;
                                                DataSet_Row["PhotosRequired"] = (editor.ContainerControl.FindControl("PhotosRequired") as CheckBox).Checked;
                                                DataSet_Row["ConfirmPrep"] = (editor.ContainerControl.FindControl("ConfirmPrep") as CheckBox).Checked;
                                                DataSet_Row["ConfirmBiteReg"] = (editor.ContainerControl.FindControl("ConfirmBiteReg") as CheckBox).Checked;
                                                DataSet_Row["BiteRegNeeded"] = (editor.ContainerControl.FindControl("BiteRegNeeded") as CheckBox).Checked;
                                            }
                                            //}
                                        }
                                    }


                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Doctor].Rows.Add(DataSet_Row);
                                }



                                ViewState["PP_MCustomer_Branch_Doctor_Info"] = SQL_MyDataSet_Detail_Information;
                                grdDoctorInfo.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Doctor].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdDoctorInfo.ID)
                                {
                                    DataSet_Row[pconst_grdDoctorInfo_Edit] = true;

                                    DataSet_Row["ImpNotClear"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("ImpNotClear") as CheckBox).Checked;
                                    DataSet_Row["Margin"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("Margin") as CheckBox).Checked;
                                    DataSet_Row["OcclusalClearance"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("OcclusalClearance") as CheckBox).Checked;
                                    DataSet_Row["ImplantPartsNeeded"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("ImplantPartsNeeded") as CheckBox).Checked;
                                    DataSet_Row["PathOfInsertionUndercut"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("PathOfInsertionUndercut") as CheckBox).Checked;
                                    DataSet_Row["Shade"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("Shade") as CheckBox).Checked;
                                    DataSet_Row["StumpShade"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("StumpShade") as CheckBox).Checked;
                                    DataSet_Row["RedoReason"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("RedoReason") as CheckBox).Checked;
                                    DataSet_Row["PhotosRequired"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("PhotosRequired") as CheckBox).Checked;
                                    DataSet_Row["ConfirmPrep"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("ConfirmPrep") as CheckBox).Checked;
                                    DataSet_Row["ConfirmBiteReg"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("ConfirmBiteReg") as CheckBox).Checked;
                                    DataSet_Row["BiteRegNeeded"] = (grdDoctorInfo.Items[e.Item.ItemIndex]["QueryNotAllowed"].FindControl("BiteRegNeeded") as CheckBox).Checked;
                                }

                                ViewState["PP_MCustomer_Branch_Doctor_Info"] = SQL_MyDataSet_Detail_Information;
                            }
                            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdDoctorInfo.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_Branch_Doctor_Info"];
                    if (e.Item.OwnerGridID == grdDoctorInfo.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Doctor].Rows[e.Item.ItemIndex][pconst_grdDoctorInfo_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Doctor].Rows[e.Item.ItemIndex][pconst_grdDoctorInfo_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Doctor].Rows[e.Item.ItemIndex][pconst_grdDoctorInfo_Delete].ToString()));
                    }
                    //Set_Delete_Column_For_Grid(SQL_MyDataSet_Detail_Information);
                    //ViewState["PP_MCustomer_Branch_Doctor_Info"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (varColumnUniqueName == pconst_grdDoctorInfo_Description)
                    {
                        ajxmngr.Alert((ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    }
                }
                else
                {
                    if (varColumnUniqueName == pconst_grdDoctorInfo_Description)
                    {
                        ajxmngr.Alert((ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

            }
        }

        #endregion

        //****code for doctor informaiton
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void lnkbtnviewPreference_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                int varViewPref, varCustomerID, varCustomerBranchID, varDoctorID;
                varViewPref = 1;
                varCustomerID = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);//Convert.ToInt32(item["CustomerID"].Text);
                varCustomerBranchID = Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);//Convert.ToInt32(item["CustomerBranchID"].Text);
                if (item["DoctorID"].Text == "&nbsp;") { item["DoctorID"].Text = ""; }
                varDoctorID = Convert.ToInt32(String.IsNullOrEmpty(item["DoctorID"].Text) ? BL_Common.Common.Const_Zero_Value_In_String_DataType : item["DoctorID"].Text);
                if (varDoctorID > 0 && varCustomerBranchID > 0 && varCustomerID > 0)
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Doctor_Preference(" + varViewPref + "," + varCustomerID + "," + varCustomerBranchID + "," + varDoctorID + ")", true);
                }
                else
                {
                    ajxmngr.Alert("Please add the Doctor first.");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

        }

        protected void chkMapUser_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMapUser.Checked == true)
            {
                grdUserMapping_EnableDisable(true);
            }
            else
            {
                grdUserMapping_EnableDisable(false);
            }

        }

        private void grdUserMapping_EnableDisable(bool varchkMapUser)
        {
            if (chkMapUser.Checked == true)
            {
                grdUserMapping.Enabled = true;
                if ((ViewState["PP_MCustomer_Branch_User_Info"] as DataSet) != null)
                {
                    grdUserMapping.DataSource = (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet).Tables[0];
                    grdUserMapping.DataBind();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUserMapping);
            }
            else
            {
                if ((ViewState["PP_MCustomer_Branch_User_Info"] as DataSet) != null)
                {
                    DataTable Sql_MyDataTable = ((DataTable)(ViewState["PP_MCustomer_Branch_User_Info"] as DataSet).Tables[0]);
                }

                ViewState["SetReadOnlyColumn_CustomerArea"] = true;
                if ((ViewState["PP_MCustomer_Branch_User_Info"] as DataSet) != null)
                {
                    grdUserMapping.DataSource = (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet);
                    grdUserMapping.Enabled = false;
                }
                grdUserMapping.DataBind();
            }
        }

        protected void lnkbtnEntryPreference_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                int varEntryPref, varCustomerID, varCustomerBranchID, varDoctorID;
                varEntryPref = 1;
                varCustomerID = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                varCustomerBranchID = Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);
                if (item["DoctorID"].Text == "&nbsp;") { item["DoctorID"].Text = ""; }
                varDoctorID = Convert.ToInt32(String.IsNullOrEmpty(item["DoctorID"].Text) ? BL_Common.Common.Const_Zero_Value_In_String_DataType : item["DoctorID"].Text);
                if (varDoctorID > 0 && varCustomerBranchID > 0 && varCustomerID > 0)
                {

                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Entry_Preference(" + varEntryPref + "," + varCustomerID + "," + varCustomerBranchID + "," + varDoctorID + ")", true);
                }
                else
                {
                    ajxmngr.Alert("Please add the Entry first.");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        protected void lnkbtnAlignerPreference_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton imgbtnview = sender as LinkButton;
                GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                int varAlignerPref, varCustomerID, varCustomerBranchID, varDoctorID;
                varAlignerPref = 1;
                varCustomerID = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);
                varCustomerBranchID = Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value);
                if (item["DoctorID"].Text == "&nbsp;") { item["DoctorID"].Text = ""; }
                varDoctorID = Convert.ToInt32(String.IsNullOrEmpty(item["DoctorID"].Text) ? BL_Common.Common.Const_Zero_Value_In_String_DataType : item["DoctorID"].Text);
                ViewState["CustomerID_AlignerPref"] = varCustomerID;
                ViewState["CustomerBranchID_AlignerPref"] = varCustomerBranchID;
                ViewState["DoctorID_AlignerPref"] = varDoctorID;
                if (varDoctorID > 0 && varCustomerBranchID > 0 && varCustomerID > 0)
                {
                    DataSet ds = new DataSet();
                    ds = new BL_Common.Form_Common_Method().Get_AlignerPreferences(varCustomerID, varCustomerBranchID, varDoctorID);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                       txtPreference_CR.Text = Convert.ToString(ds.Tables[0].Rows[0]["Preference_CR"]);
                       txtPreference_VS.Text = Convert.ToString(ds.Tables[0].Rows[0]["Preference_VS"]);
                       txtPreference_F.Text = Convert.ToString(ds.Tables[0].Rows[0]["Preference_F"]);
                        ViewState["PreferenceID_AlignerPref"] =Convert.ToInt32(ds.Tables[0].Rows[0]["PreferenceID"]);
                        lblCreatedBy_AlignerPref.Text = (ds.Tables[0].Rows[0]["Createdby"]).ToString();
                        lblCreationDate_AlignerPref.Text = (ds.Tables[0].Rows[0]["CreationDate"]).ToString();
                        lblModifyBy_AlignerPref.Text = (ds.Tables[0].Rows[0]["ModifyBy"]).ToString();
                        lblModificationDate_AlignerPref.Text = (ds.Tables[0].Rows[0]["ModificationDate"]).ToString();
                        //ViewState["Createdby_AlignerPref"]
                        //    ViewState["ModifyBy_AlignerPref"]
                        //    ViewState["CreationDate_AlignerPref"]
                        //    ViewState["ModificationDate_AlignerPref"]

                    }
                    else
                    {
                        ViewState["PreferenceID_AlignerPref"] = "0";
                        txtPreference_CR.Text = "";
                        txtPreference_VS.Text = "";
                        txtPreference_F.Text = "";
                        lblCreatedBy_AlignerPref.Text = "";
                        lblCreationDate_AlignerPref.Text = "";
                        lblModifyBy_AlignerPref.Text = "";
                        lblModificationDate_AlignerPref.Text = "";

                        //ajxmngr.Alert("No Record Found...");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,grdDoctorInfo);
                    }
                    tltpAlignerPref.Show();

                    //Page page = HttpContext.Current.CurrentHandler as Page;
                    //ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Entry_Preference(" + varAlignerPref + "," + varCustomerID + "," + varCustomerBranchID + "," + varDoctorID + ")", true);
                }
                else
                {
                    ajxmngr.Alert("Please add the Entry first.");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }


     



        #region User Mapping

        protected void Update_Single_Row_In_Dataset_User(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_Branch_User_Info"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdUserMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_User].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdUserMapping.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_User].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column_User(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdUserMapping.ID)
                                {
                                    DataSet_Row[pconst_grdUserMapping_Delete] = false;
                                    DataSet_Row[pconst_grdUserMapping_MappingID] = 0;
                                }

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["PP_MCustomer_Branch_User_Info"] = SQL_MyDataSet_Detail_Information;
                                grdUserMapping.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row["Edit"] = true;
                                ViewState["PP_MCustomer_Branch_User_Info"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdUserMapping.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_Branch_User_Info"];
                    if (e.Item.OwnerGridID == grdUserMapping.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_User].Rows[e.Item.ItemIndex][pconst_grdDoctorInfo_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_User].Rows[e.Item.ItemIndex][pconst_grdUserMapping_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MCustomer_Branch_User].Rows[e.Item.ItemIndex][pconst_grdUserMapping_Delete].ToString()));
                    }
                }

            }
            catch
            {
                e.Canceled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column_User(string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (varColumnUniqueName == pconst_grdUserMapping_User)
                    {
                        ajxmngr.Alert((ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    }
                }
                else
                {
                    if (varColumnUniqueName == pconst_grdDoctorInfo_Description)
                    {
                        ajxmngr.Alert((ViewState["PP_MCustomer_Branch_Info_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

            }
        }

        protected void grdUserMapping_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_UserInfo"] == true)
            {
                for (int i = 0; i < grdUserMapping.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdUserMapping, (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet).Tables[0], pconst_grdUserMapping_Edit, pconst_grdUserMapping_Delete, i);
                }
                //Set_Attribute_On_SaveButton();
                ViewState["SetReadOnlyColumn_UserInfo"] = false;
            }
        }

        protected void grdUserMapping_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUserMapping.DataSource = (ViewState["PP_MCustomer_Branch_User_Info"] as DataSet);
            }
        }

        protected void grdUserMapping_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
               (e.CommandName == RadGrid.PerformInsertCommandName)
               || (e.CommandName == RadGrid.UpdateCommandName)
               || (e.CommandName == RadGrid.DeleteCommandName)
              )
            {
                Update_Single_Row_In_Dataset_User(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["PP_MCustomer_Branch_User_Info"] = null;
                ViewState["PP_MCustomer_Branch_User_Info"] = (ViewState["PP_MCustomer_Branch_User_Info_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_UserInfo"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_UserInfo"] = true;
                        grdUserMapping.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdUserMapping.EditItems.Count != 0 || grdUserMapping.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_Branch_User_Info"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MCustomer_Branch_User_Info"];
                ViewState["PP_MCustomer_Branch_User_Info"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdUserMapping_ItemDataBound(object sender, GridItemEventArgs e)
        {

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdUserMapping, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdUserMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdUserMapping_User].Controls[0] as TextBox));
                //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdUserMapping, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdUserMapping_User].Controls[0] as TextBox), (item[pconst_grdUserMapping_User].Controls[0] as TextBox));

            }
        }

        protected void grdUserMapping_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = e.Item as GridEditableItem;

                Session["grdUserMapping_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox).TextChanged += new EventHandler(txtUser_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, ((e.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdUserMapping_User.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdUserMapping.ID);
            }
        }

        protected void txtUser_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdUserMapping_User.ToString()), out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser_QuickSearch, (sender as TextBox).Text.ToString(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdUserMapping_User.ToString()), out My_DataRow, 1);

            (varGridEditableItem[pconst_grdUserMapping_UserID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdUserMapping_UserCode].Controls[0] as TextBox).Text = My_DataRow["code"].ToString();
            (varGridEditableItem[pconst_grdUserMapping_User].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUserMapping_User].Controls[0] as TextBox));
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdUserMapping_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdUserMapping_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MUser))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtUser_TextChanged(((e1.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtUser_TextChanged(((e1.Item as GridEditableItem)[pconst_grdUserMapping_User].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        #endregion
        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfPriceListID.Value = "";
            txtPriceListCode.Text = "";
            txtPriceList.Text = "";
        }

        protected void lnkbtnZoneBranchMapping_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg122", "Open_Branch_ZoneMapping(" + Convert.ToInt32(hdfBranchID.Value) + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtBranchDescription.Text.Trim()).Replace("'", "\\'") + "');", true);
            //  lnkbtnZoneBranchMapping.Attributes.Add("OnClick", "Open_Branch_ZoneMapping(" + Convert.ToInt32(hdfBranchID.Value) + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtBranchDescription.Text.Trim()).Replace("'", "\\'") + "')");//rupesh

        }

        protected void grdContactInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = e.Item as GridEditableItem;
                RadTextBox varEmailid = (RadTextBox)item["Description"].FindControl("txtCharValue");
                varEmailid.AutoPostBack = true;
                varEmailid.TextChanged += new EventHandler(txtCharValue_TextChanged);
            }

        }

        protected void txtCharValue_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as RadTextBox).NamingContainer as GridEditableItem;
            string varAttributeName = (varGridEditableItem[pconst_grd_Attribute].Controls[0] as TextBox).Text;

            if (varAttributeName == "E-Mail ID")
            {
                string[] values = (varGridEditableItem["Description"].FindControl("txtCharValue") as RadTextBox).Text.Trim().Split(',');
                if (values == null || values.Length == 0 || values[0] == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem["Description"].FindControl("txtCharValue") as RadTextBox));
                    ajxmngr.Alert("Please Enter Email ID ");
                    return;
                }
                else
                {
                    for (int i = 0; i < values.Length; i++)
                    {
                        if (BL_Common.Form_Common_Method.Email_Validation_API(values[i], objLogin_Information.MailBoxLayerApiKey) == false)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem["Description"].FindControl("txtCharValue") as RadTextBox));
                            ajxmngr.Alert("Please Enter Valid Email ID : " + values[i]);
                            (varGridEditableItem["Description"].FindControl("txtCharValue") as RadTextBox).Text = "";
                            return;
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem["Description"].FindControl("txtCharValue") as RadTextBox));
                        }
                    }

                }

            }

        }

        protected void grdDoctorInfo_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)["EmailID"].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)["EmailID"].Controls[0] as TextBox).TextChanged += new EventHandler(txtEmailID_TextChanged);

            }
        }

        protected void txtEmailID_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            string[] values = (varGridEditableItem["EmailID"].Controls[0] as TextBox).Text.Trim().Split(',');
            if (values == null || values.Length == 0 || values[0] == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem["EmailID"].Controls[0] as TextBox));
                ajxmngr.Alert("Please Enter Email ID ");
                return;
            }
            else
            {
                for (int i = 0; i < values.Length; i++)
                {
                    if (BL_Common.Form_Common_Method.Email_Validation_API(values[i], objLogin_Information.MailBoxLayerApiKey) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem["EmailID"].Controls[0] as TextBox));
                        ajxmngr.Alert("Please Enter Valid Email ID : " + values[i]);
                        (varGridEditableItem["EmailID"].Controls[0] as TextBox).Text = "";
                        return;
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem["EmailID"].Controls[0] as TextBox));
                    }
                }

            }



        }

        protected void ckhBilling_Shiiping_Different_CheckedChanged(object sender, EventArgs e)
        {
            if (ckhBilling_Shiiping_Different.Checked)
            {
                cmbGSTState.Enabled = true;
                lblGSTState.Font.Bold = true;
                rqftGSTState.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGSTState);
            }
            else
            {
                cmbGSTState.Enabled = false;
                cmbGSTState.SelectedValue = "0";
                lblGSTState.Font.Bold = false;
                rqftGSTState.Enabled = false;
            }
        }

        protected void btnSaveAlignerpref_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int varError_Number = 0;
            varError_Number = new BL_Common.Form_Common_Method().AlignerPreferences_Update(
           Convert.ToInt32(ViewState["PreferenceID_AlignerPref"]==null?0: ViewState["PreferenceID_AlignerPref"]),
            Convert.ToInt32(ViewState["CustomerID_AlignerPref"] == null ? 0 : ViewState["CustomerID_AlignerPref"]),
             Convert.ToInt32(ViewState["CustomerBranchID_AlignerPref"] == null ? 0 : ViewState["CustomerBranchID_AlignerPref"]),
             Convert.ToInt32(ViewState["DoctorID_AlignerPref"] == null ? 0 : ViewState["DoctorID_AlignerPref"]),
            txtPreference_CR.Text, txtPreference_VS.Text, txtPreference_F.Text,
            Convert.ToInt32(objLogin_Information.LoginUserID),
             Convert.ToInt32(objLogin_Information.LoginUserID),
             1 );
            if(varError_Number == 0)
            {
                ajxmngr.Alert("Record saved Successfully .");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDoctorInfo);
            }
             else
            {
                ajxmngr.Alert("Record saved Failed.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDoctorInfo);
            }
        }

        protected void lnkbtnOfficeAI_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            
          
            
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_Mcustomer_Branch_Info_AI(Convert.ToInt32(hdfBranchID.Value),Convert.ToInt32(hdfCustomerID.Value));
            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
            {
                ajxmngr.Alert("No Records Found");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnOfficeAI);
                //return;
            }
            else
            {
                tltpOfficeAI.Show();
                txtBranchCodeAI.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["BranchCode"].ToString();
                txtDescriptionAI.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["BranchDescription"].ToString();
                txtDentistName.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DentistName"].ToString();
                txtClinicName.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ClinicName"].ToString();
                txtClinicTiming.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ClinicTiming"].ToString();
                txtServices.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Services"].ToString();
                txtLatitude.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Latitude"].ToString();
                txtLongitude.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Longitude"].ToString();
                txtLatitude2.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Latitude_1"].ToString();
                txtLongitude2.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Longitude_1"].ToString();
                txtURL.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["URL"].ToString();
                txtDistanceType.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DistanceType"].ToString();
            }
            
            //txtKiloMeter.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["KiloMeters"].ToString();
            //txtClinicName.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["CustomerBranchId"].ToString();

        }

        protected void lnkbtnDoctor_AI_Click(object sender, EventArgs e)
        {
            //tltpDoctor_AI
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int DoctorId = Convert.ToInt32(item["DoctorID"].Text);
            int BranchId = Convert.ToInt32(item["CustomerBranchID"].Text);
            ViewState["DoctorId"] = DoctorId;
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_Mcustomer_Doctor_Info_AI(Convert.ToInt32(hdfBranchID.Value), Convert.ToInt32(hdfCustomerID.Value), DoctorId);
            ViewState["PP_Mcustomer_Doctor_Info_AI"] = SQL_MyDataSet_Detail_Information;
            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
            {
                ajxmngr.Alert("No Records Found");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDoctorInfo);
            }
            else
            {
                tltpDoctor_AI.Show();
                //DataTable dbData = new DataTable();
                ////dbData.Merge(cmbAISpeciality.Items);
                //foreach (var item in cmbAISpeciality.Items)
                //{
                //    DataRow dataRow = dbData.NewRow();
                //    dataRow["ID"] = ID;
                //}


                txtDoctorBranchCode.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["BranchCode"].ToString();
                txtDoctorBranchDescription.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["BranchDescription"].ToString();

                //cmbAIQualification.SelectedValue = cmbAIQualification.Items.FindItemIndexByText(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Qualification"].ToString()).ToString();
                cmbAIQualification.SelectedValue = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["QualificationID"].ToString();
                //txtQualification.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Qualification"].ToString();
                txtYearOfExperience.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["YearOfExperience"].ToString();
                var specialityOld = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Speciality"].ToString();
                var Speciality = cmbAISpeciality.Items.FindItemIndexByText(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Speciality"].ToString()).ToString();
                //cmbAISpeciality.SelectedValue = cmbAISpeciality.Items.FindItemIndexByText(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Speciality"].ToString();
                cmbAISpeciality.SelectedValue = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["SpecialityID"].ToString();
                //txtSpeciality.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Speciality"].ToString();
                //cmbAISpeciality.SelectedItem.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Speciality"].ToString();
                txtOtherTreatmentArea.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["OtherTreatmentArea"].ToString();
                //cmbAIEducation.SelectedValue = cmbAIEducation.Items.FindItemIndexByText(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Education"].ToString()).ToString();
                cmbAIEducation.SelectedValue = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["EducationID"].ToString();
                //txtEducation.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Education"].ToString();
                txtPastExperience.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["PastExperience"].ToString();
                txtLanguageSpoken.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["LanguageSpoken"].ToString();
                txtProfessionalMembership.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ProfessionalMembership"].ToString();
                txtRegistratorNo.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RegistratorNo"].ToString();
                txtDoctorNameAI.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DoctorName"].ToString();
            }
            
            //txtDistanceType.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DistanceType"].ToString();

        }

        protected void btnSaveAIInfo_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            int varError_Number = 0;
            varError_Number = objWS_ProductionPlanning.Update_PP_Mcustomer_Doctor_Info_AI(
                cmbAIQualification.SelectedItem.Text.Trim(),
                txtYearOfExperience.Text,
                 cmbAISpeciality.SelectedItem.Text.Trim(),
                  txtOtherTreatmentArea.Text,
                cmbAIEducation.SelectedItem.Text.Trim(),
                 txtPastExperience.Text, txtLanguageSpoken.Text, txtProfessionalMembership.Text, txtRegistratorNo.Text,
                 objLogin_Information.LoginUserID, Convert.ToInt32(hdfBranchID.Value), Convert.ToInt32(hdfCustomerID.Value),
                 Convert.ToInt32(ViewState["DoctorId"])


                ); ;

            //$$$ If update into database is sucessful
            if (varError_Number == 0)
            {
                //$$$ If insert into dataset is sucessful
                if (Update_Into_DataSet_AI() == true)
                {
                    
                    SetValueFromDataSetMcustomer_Doctor_Info_AI();
                    ajxmngr.Alert("Record updated sucessfully.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDoctorInfo);
                    // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                }
                //$$$ If update into dataset is not sucessful
                else
                {
                    //Clear_Page_Control();
                   // Set_Operation_Button();
                    ajxmngr.Alert("Record updated Failed.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDoctorInfo);
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected bool Update_Into_DataSet_AI()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (ViewState["PP_Mcustomer_Doctor_Info_AI"] as DataSet);
                //  pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                 pvarDataSet_RowCounter =0;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["BranchCode"] = txtDoctorBranchCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["BranchDescription"] = txtDoctorBranchDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["Qualification"] = cmbAIQualification.SelectedItem.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["YearOfExperience"] = txtYearOfExperience.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["Speciality"] = cmbAISpeciality.SelectedItem.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["OtherTreatmentArea"] = txtOtherTreatmentArea.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["Education"] = cmbAIEducation.SelectedItem.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["PastExperience"] = txtPastExperience.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["LanguageSpoken"] = txtLanguageSpoken.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["ProfessionalMembership"] = txtProfessionalMembership.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["RegistratorNo"] = txtRegistratorNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_Mcustomer_Doctor_Info_AI].Rows[pvarDataSet_RowCounter]["DoctorName"] = txtDoctorNameAI.Text.Trim();


                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_Mcustomer_Doctor_Info_AI"] = Sql_MyDataSet;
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

            //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_Branch_Info].Rows[pvarDataSet_RowCounter]["WarrantyCard"] = cmbWarrantyCardType.Text.Trim();
        }
        private void SetValueFromDataSetMcustomer_Doctor_Info_AI()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_Mcustomer_Doctor_Info_AI(Convert.ToInt32(hdfBranchID.Value), Convert.ToInt32(hdfCustomerID.Value), Convert.ToInt32(ViewState["DoctorId"]));
           // ViewState["PP_Mcustomer_Doctor_Info_AI"] = SQL_MyDataSet_Detail_Information;
            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
            {
                ajxmngr.Alert("No Records Found");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDoctorInfo);
            }
            else
            {
                tltpDoctor_AI.Show();
                txtDoctorBranchCode.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["BranchCode"].ToString();
                txtDoctorBranchDescription.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["BranchDescription"].ToString();

                cmbAIQualification.SelectedItem.Text =SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Qualification"].ToString();
                //txtQualification.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Qualification"].ToString();
                txtYearOfExperience.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["YearOfExperience"].ToString();
                cmbAISpeciality.SelectedItem.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Speciality"].ToString();
                //txtSpeciality.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Speciality"].ToString();
                txtOtherTreatmentArea.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["OtherTreatmentArea"].ToString();
                cmbAIEducation.SelectedItem.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Education"].ToString();
                //txtEducation.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Education"].ToString();
                txtPastExperience.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["PastExperience"].ToString();
                txtLanguageSpoken.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["LanguageSpoken"].ToString();
                txtProfessionalMembership.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ProfessionalMembership"].ToString();
                txtRegistratorNo.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["RegistratorNo"].ToString();
                txtDoctorNameAI.Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["DoctorName"].ToString();
            }

        }

        
    }
}

