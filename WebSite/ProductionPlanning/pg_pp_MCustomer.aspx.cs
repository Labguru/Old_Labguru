using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using BL_Common;
using CrystalDecisions.CrystalReports.Engine;
using System.Net;
using System.Web.Script.Serialization;
using System.Text;
using System.IO;
using System.Text.RegularExpressions;
using RestSharp;
using Newtonsoft.Json;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCustomer : System.Web.UI.Page
    {
        //**** Replace PP_MCustomer With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomer = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_General objWS_General;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                //rqfvCustomerGroup.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCode.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvCustomerName.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                ///add saving validation of customer area code 
                rqfvCustomerAreaCode.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
                rqfvLanguage.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //rqfvCustomerAccountGroupCode.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvPriceListCode.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvTeethNumberingSystem.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvQCCode.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvCompany.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvCompanyName.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString();

                rqfvUploadScanDocBasedOn.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvOverruleReason.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString();
                revEmailAddress.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString();

               // rqfvtxtMobileNo.ErrorMessage = "Please Provide Mobile No ";
               // rqfvtxtEmailID.ErrorMessage = "Please Provide Email ID ";
                //rqfcmbCustomerUserRole.ErrorMessage = "Please Select Customer User Role";
                //rqfvPreferenceCode.ErrorMessage = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                //$$$ If code generation setting is automatic.              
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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_MCustomer_DataSet"] as DataSet) == null ? null : (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SavingValidation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_General = new WS_DentaSoft.WS_General();

             


                if (dtpCustomerWinDate.SelectedDate > objLogin_Information.ServerDate)
                {
                    ajxmngr.Alert((ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerWinDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkRateFix.Checked == true && Convert.ToDecimal(txtRatePerShipment.Text == "" ? "0" : txtRatePerShipment.Text) == 0)
                {
                    ajxmngr.Alert("Please Provide Shipment Rate");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRatePerShipment);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((bool)ViewState["ScreenInEditMode"] != true)
                {
                    if (cmbAccount.SelectedValue == "0")
                    {
                        ajxmngr.Alert("Please Select Account Group");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAccount);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (cmbDefaultOU.SelectedValue == "0")
                    {
                        ajxmngr.Alert("Please Select Default OU");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDefaultOU);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if(chkCreateCustomerUser.Checked)
                    {
                        if (cmbCustomerUserRoleMobileApp.SelectedValue == "0" || cmbCustomerUserRoleMobileApp.SelectedValue == "")
                        {
                            ajxmngr.Alert("Please Select Customer User Role (MobileApp)");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerUserRoleMobileApp);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (cmbCustomerUserRolePortal.SelectedValue == "0" || cmbCustomerUserRolePortal.SelectedValue == "")
                        {
                            ajxmngr.Alert("Please Select Customer User Role (Portal)");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerUserRolePortal);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (txtMobileNo.Text == "null" || txtMobileNo.Text == "")
                        {
                            ajxmngr.Alert("Please Provide Mobile No");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMobileNo);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (txtEmailID.Text == "0" || txtEmailID.Text == "")
                        {
                            ajxmngr.Alert("Please Provide Email ID");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    
                }
                else
                {
                    cmbDefaultOU.Enabled = false;
                    //txtEmailID.Enabled = false;
                    //txtMobileNo.Enabled = false;
                    cmbCustomerUserRoleMobileApp.Enabled = false;
                    cmbCustomerUserRolePortal.Enabled = false;
                    chkCreateCustomerUser.Enabled = false;
                }
                if (chkIsgroupcustomer.Checked == true)
                {
                    //----- MIlind 08022023 --
                    //if (Check_Form_CustomerGroupExists() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    //{
                    //    ajxmngr.Alert((ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}
                    if (cmdCompanyOU.SelectedValue == "0")
                    {
                        ajxmngr.Alert("Please Select Company OU");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmdCompanyOU);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if ((bool)ViewState["ScreenInEditMode"] == true)
                    //{
                    //    if (Convert.ToBoolean(objWS_General.Common_AvailiblityRule_Check_Availability_Rule_Exists((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, Convert.ToInt32(ViewState["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0)) == true)
                    //    {
                    //        ajxmngr.Alert((ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}
                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #region Set_Control_Value_From_DataSet


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Form_CustomerGroupExists()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            if (objWS_ProductionPlanning.Check_GroupCustomer_Exists_ForCompany(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(ViewState["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerID"])) == true)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                //txtCustomerAccountDefinationCode.ReadOnly = true;
                txtCustomerAccountGroupCode.ReadOnly = true;
                imgbtnCustomerAccountGroup.Enabled = false;
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                //hdfCustomerAccountGroup.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationID"].ToString();
                //txtCustomerAccountGroupCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationCode"].ToString();
                //txtCustomerAccountGroup.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefination"].ToString();

                //hdfCustomerGroupId.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupID"].ToString();
                //txtCustomerGroupCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupCode"].ToString();
                //txtCustomerGroupDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroup"].ToString();

                //Added by Neha

                cmbNatureOfBusiness.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["NatureOfBusinessID"].ToString();
                CmbShipmentType.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ShipmentTypeID"].ToString();
                cmbDefaultOU.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DefaultOU"].ToString();
                cmbDefaultOU.Enabled = false;
                //txtEmailID.Enabled = false;
                //txtMobileNo.Enabled = false;
               
                cmbCustomerUserRoleMobileApp.Enabled = false;
                cmbCustomerUserRolePortal.Enabled = false;
                chkCreateCustomerUser.Enabled = false;
                txtCustomerAccountGroupCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationCode"].ToString();
                txtCustomerAccountGroup.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefination"].ToString();
                hdfCustomerAccountGroup.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationID"].ToString();
                // hdfNumberingSystemID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustAccGrNumberingsystemID"].ToString();
                txtCustomerGroupCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupCode"].ToString();
                txtCustomerGroup.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroup"].ToString();
                hdfCustomerGroupID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupID"].ToString();
                txtCustomerCategoryCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategoryCode"].ToString();
                txtCustomerCategory.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategory"].ToString();
                hdfCustomerCategoryID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategoryID"].ToString();
                //Added by Neha

                txtCustomerCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtCustomerName.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                ViewState["CustomerID"] = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                hdfCode.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();

                cmbLanguage.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerLanguageID"].ToString();

                hdfParentCustomerId.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomerID"].ToString();
                txtParentCustomerCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomerCode"].ToString();
                txtParentCustomerDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomer"].ToString();

                hdfCreditID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCreditID"].ToString();
                txtCreditcode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCreditCode"].ToString();
                txtCredit.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCredit"].ToString();
                hdfCreditlimit.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCreditLimit"].ToString();

                hdfProspectID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ProspectID"].ToString();
                txtProspectCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ProspectCode"].ToString();
                txtProspect.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Prospect"].ToString();

                txtProspectCode.Enabled = false;

                chkIsgroupcustomer.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["IsGroupCustomer"]);
                hdfCompanyID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanycode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                GetCompanyOUBind(Convert.ToInt32(hdfCompanyID.Value));
                cmdCompanyOU.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["GroupCustomerOUID"].ToString();

                cmbGroupCustomer.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["GroupCustomerID"].ToString();

                hdfDownLoadInformationID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DownLoadInformationID"].ToString();
                txtDownLoadInformationCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DownLoadInformationCode"].ToString();
                txtDownLoadInformation.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DownLoadInformation"].ToString();

                hdfCustomerAreaID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAreaID"].ToString();
                txtCustomerAreacode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAreaCode"].ToString();
                txtCustomerAreadescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerArea"].ToString();

                if ((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerWinDate"] != System.DBNull.Value)
                    dtpCustomerWinDate.SelectedDate = Convert.ToDateTime((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerWinDate"]);
                else
                    dtpCustomerWinDate.SelectedDate = null;

                chkOverruleCreditCheck.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["OverruleCreditCheck"]);
                txtOverruleReason.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["OverruleReason"].ToString();
                if (chkOverruleCreditCheck.Checked == true)
                {
                    txtOverruleReason.Enabled = true;
                    rqfvOverruleReason.Enabled = true;
                    lblOverruleReason.Font.Bold = true;
                }
                else
                {
                    txtOverruleReason.Enabled = false;
                    rqfvOverruleReason.Enabled = false;
                    lblOverruleReason.Font.Bold = false;
                }

                hdfTeethNumberingSystem.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["TeethNumberingSystemID"].ToString();
                txtTeethNumberingSystemCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["TeethNumberingSystemCode"].ToString();
                txtTeethNumberingSystemDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["TeethNumberingSystem"].ToString();

                chkQCSet.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["QualityWise"]);
                hdfQC.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["QualityFeedBackID"].ToString();
                txtQCCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["QualityFeedBackCode"].ToString();
                txtQCDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["QualityFeedBack"].ToString();

                hdfDefaultProduct.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ProductID"].ToString();
                txtDefaultProduct.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ProductCode"].ToString();
                txtProductDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Product"].ToString();

                hdfJobPreferenceInEditMode.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferenceFeedBackID"].ToString();
                hdfJobPreference.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferenceFeedBackID"].ToString();
                txtJobPreference.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferenceFeedBackCode"].ToString();
                txtJobPreferenceDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferenceFeedBack"].ToString();
                if (Convert.ToInt32(hdfJobPreference.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobPreference.Value) != 0)
                {
                    txtJobPreference.Enabled = false;
                    imgbtnJobPreference.Enabled = false;
                }
                else
                {
                    txtJobPreference.Enabled = true;
                    imgbtnJobPreference.Enabled = true;
                }

                hdfPayTerm.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                txtPayTermCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                txtPayTermDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();

                hdfCustomerStatementNote.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerStatementNoteID"].ToString();
                txtCustomerStatementNoteCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerStatementNoteCode"].ToString();
                txtCustomerStatementNoteDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerStatementNote"].ToString();

                cmbCurrency.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();

                hdfGroupTCD.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                txtGroupTCDCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                txtGroupTCDDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                hdfCustomerContactProfileID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerContactProfileID"].ToString();
                txtCustomerContactProfileCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerContactProfileCode"].ToString();
                txtCustomerContactProfile.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerContactProfile"].ToString();

                hdfEmergencyGroupTCDID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCDID"].ToString();
                txtEmergencyGroupTCDCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCDCode"].ToString();
                txtEmergencyGroupTCDDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCD"].ToString();

                hdfPriceList.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentPriceListID"].ToString();
                txtPriceListCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentPriceListCode"].ToString();
                txtPriceListDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentPriceList"].ToString();
                cmbCategory.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CategoryID"].ToString();
                cmbPaymentCategory.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PaymentCategoryID"].ToString();
                cmbUploadScanDocBasedOn.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["UploadScanDocBasedOnID"].ToString();

                cmbDeliveryZone.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DeliveryZoneID"].ToString();
                chkPrintDeliveryChallan.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PrintDeliveryChallan"]);
                txtShippingDetails.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ShippingDetails"].ToString();

                chkRateFix.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["RateFix"]);
                cmbShipmentRate.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ShipmentRateSheetID"].ToString();
                chkShippingChargeApply.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ShippingChargeApply"]);

                chkShippingChargeApply_CheckedChanged(null, null);

                chkConvenienceFeeApply.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ConvenienceFeeApply"]);
                txtConvenienceFee.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ConvenienceFee"].ToString();
                txtConvenienceFeeCriteria.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ConvenienceFeeCriteria"].ToString();

                chkConvenienceFeeApply_CheckedChanged(null, null);

                txtRemark.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                txtCustomerCompany.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyName"].ToString();
                txtPreferedEmailID.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EmailIDForQualityFeedBack"].ToString();
                lblCreatedBy.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                lblBooksID.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BooksID"].ToString()
                    == "0" ? "" : (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BooksID"].ToString();
                lblDeskID.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DeskID"].ToString()
                    == "0" ? "" : (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DeskID"].ToString();

                txtNoOfShipments.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["NoOfShipments"].ToString();
                txtRatePerShipment.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["RatePerShipment"].ToString();
                chkBlockDelivery.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BlockDelivery"]);

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows.Count.ToString();

                hdfBDID.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BDID"].ToString();
                txtBDCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BDCode"].ToString();
                txtBDDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BDDescription"].ToString();
                //rupesh

                hdfReferencePriceList.Value = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ReferencePriceListID"].ToString();
                txtReferencePriceListCode.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ReferencePriceListCode"].ToString();
                txtReferencePriceListDescription.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ReferencePriceList"].ToString();




                //added by VivEk
                RadRating.Value = Convert.ToDouble((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Rating"].ToString());
                RadRating_Rate(null, null);
                cmbAccount.Enabled = false;
                if ((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferedCallingTime"] == DBNull.Value ||
                    Convert.ToDateTime((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferedCallingTime"]) == objLogin_Information.NullDate)
                {
                    dtpPreferCallingTime.SelectedDate = null;
                }
                else
                {
                    dtpPreferCallingTime.SelectedDate = Convert.ToDateTime((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferedCallingTime"]);
                }


                chkcustomizedPricelist.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomizedPriceList"]);
                if (chkcustomizedPricelist.Checked)
                {
                    lnkbtnCustomerPricelistMapping.Enabled = true;
                    lnkbtnCustomerPricelistMapping.Attributes.Add("OnClick", "Open_CustomerPricelistMapping(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) + ")");//sudhir

                }
                else
                {
                    lnkbtnCustomerPricelistMapping.Enabled = false;
                    lnkbtnCustomerPricelistMapping.Attributes.Remove("Onclick");
                }
                ChkPOD.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["IsPODPrint"]);
                cmbSource.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["SourceID"].ToString();
                txtReference.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Reference"].ToString();
                ChkBlockCSI.Checked = Convert.ToBoolean((Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BlockCSI"]);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                ClearFields();
                cmbEvents.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EventID"].ToString();
                txtMobileNo.Text= (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["MobileNo"].ToString();
                txtEmailID.Text = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EmailID"].ToString();
                cmbCustType.SelectedValue = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerType"].ToString();

                ViewState["CustomerBranchID"] = (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerHeadBranchID"].ToString();
                //cmbCustomerUserRole.SelectedValue= (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerUserRoleID"].ToString();
                lnkPrintPriceList.Enabled = true;

                SetControls();
                Set_Company(1);
                ActivateRelatedButtons();
                cmbNatureOfBusiness.Enabled = true;
                setNatureOfBusiness(false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session_ForAddressContact + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer] = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet--new

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["PP_MCustomer_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationID"] = Convert.ToInt32(hdfCustomerAccountGroup.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountGroup.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationCode"] = txtCustomerAccountGroupCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefination"] = txtCustomerAccountGroup.Text.Trim();

                //Added by Neha
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["NatureOfBusinessID"] = Convert.ToByte(cmbNatureOfBusiness.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ShipmentTypeID"] = Convert.ToByte(CmbShipmentType.SelectedValue);

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationCode"] = txtCustomerAccountGroupCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefination"] = txtCustomerAccountGroup.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationID"] = Convert.ToInt32(hdfCustomerAccountGroup.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountGroup.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustAccGrNumberingsystemID"] = hdfNumberingSystemID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupCode"] = txtCustomerGroupCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroup"] = txtCustomerGroup.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupID"] = hdfCustomerGroupID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategoryCode"] = txtCustomerCategoryCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategory"] = txtCustomerCategory.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategoryID"] = hdfCustomerCategoryID.Value;
                //Added by Neha

                //Old Code Commented by Neha
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationID"] = 0;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationCode"] = "";
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefination"] = "";
                //Old Code Commented by Neha

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupID"] = Convert.ToInt32(hdfCustomerGroupId.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupId.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupCode"] = txtCustomerGroupCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroup"] = txtCustomerGroupCode.Text.Trim();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Code"] = txtCustomerCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Description"] = txtCustomerName.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerLanguageID"] = Convert.ToByte(cmbLanguage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLanguage.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerLanguage"] = cmbLanguage.SelectedItem;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomerID"] = Convert.ToInt32(hdfParentCustomerId.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerId.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomerCode"] = txtParentCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomer"] = txtParentCustomerDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["IsGroupCustomer"] = chkIsgroupcustomer.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanycode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["GroupCustomerID"] = cmbGroupCustomer.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DownLoadInformationID"] = Convert.ToInt32(hdfDownLoadInformationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDownLoadInformationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DownLoadInformationCode"] = txtDownLoadInformationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DownLoadInformation"] = txtDownLoadInformation.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAreaID"] = Convert.ToInt32(hdfCustomerAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAreaID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAreaCode"] = txtCustomerAreacode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerArea"] = txtCustomerAreadescription.Text.Trim();
                if (dtpCustomerWinDate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerWinDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerWinDate"] = dtpCustomerWinDate.SelectedDate;
                }

                if (dtpPreferCallingTime.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferedCallingTime"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferedCallingTime"] = dtpPreferCallingTime.SelectedDate;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["TeethNumberingSystemID"] = Convert.ToInt32(hdfTeethNumberingSystem.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTeethNumberingSystem.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["TeethNumberingSystemCode"] = txtTeethNumberingSystemCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["TeethNumberingSystem"] = txtTeethNumberingSystemDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["OverruleCreditCheck"] = chkOverruleCreditCheck.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["OverruleReason"] = txtOverruleReason.Text.Trim();

                (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["QualityWise"]) = chkQCSet.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["QualityFeedBackID"] = Convert.ToInt32(hdfQC.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfQC.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["QualityFeedBackCode"] = txtQCCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["QualityFeedBack"] = txtQCDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ProductID"] = Convert.ToInt32(hdfDefaultProduct.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultProduct.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ProductCode"] = txtDefaultProduct.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Product"] = txtProductDescription.Text.Trim();


                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferenceFeedBackID"] = Convert.ToInt32(hdfJobPreference.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobPreference.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferenceFeedBackCode"] = txtJobPreference.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PreferenceFeedBack"] = txtJobPreferenceDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPayTerm.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTerm.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTermDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerStatementNoteID"] = Convert.ToInt32(hdfCustomerStatementNote.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerStatementNote.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerStatementNoteCode"] = txtCustomerStatementNoteCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerStatementNote"] = txtCustomerStatementNoteDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CurrencyID"] = Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Currency"] = cmbCurrency.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCD.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCD.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCDDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerContactProfileID"] = Convert.ToInt32(hdfCustomerContactProfileID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerContactProfileID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerContactProfileCode"] = txtCustomerContactProfileCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerContactProfile"] = txtCustomerContactProfile.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCDID"] = Convert.ToInt32(hdfEmergencyGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmergencyGroupTCDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCDCode"] = txtEmergencyGroupTCDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EmergencyGroupTCD"] = txtEmergencyGroupTCDDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentPriceListID"] = Convert.ToInt32(hdfPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceList.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentPriceListCode"] = txtPriceListCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ParentPriceList"] = txtPriceListDescription.Text.Trim();

                //rupesh
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ReferencePriceListID"] = Convert.ToInt32(hdfReferencePriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferencePriceList.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ReferencePriceListCode"] = txtReferencePriceListCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ReferencePriceList"] = txtReferencePriceListDescription.Text.Trim();


                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["UploadScanDocBasedOnID"] = Convert.ToByte(cmbUploadScanDocBasedOn.SelectedValue);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["AlloyRateID"] = Convert.ToInt32(hdfAlloyRate.Value == "" ? "0" : hdfAlloyRate.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["AlloyRateCode"] = txtAlloyRateCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["AlloyRate"] = txtAlloyRateDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["DeliveryZoneID"] = Convert.ToInt32(cmbDeliveryZone.SelectedValue);

                (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PrintDeliveryChallan"]) = chkPrintDeliveryChallan.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ShippingDetails"] = txtShippingDetails.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyName"] = txtCustomerCompany.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EmailIDForQualityFeedBack"] = txtPreferedEmailID.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["NoOfShipments"] = txtNoOfShipments.Text == "" ? "0" : txtNoOfShipments.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["RatePerShipment"] = txtRatePerShipment.Text == "" ? "0" : txtRatePerShipment.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["RateFix"] = chkRateFix.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ShipmentRateSheetID"] = cmbShipmentRate.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BlockDelivery"] = chkBlockDelivery.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ShippingChargeApply"] = chkShippingChargeApply.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ConvenienceFeeApply"] = chkConvenienceFeeApply.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ConvenienceFee"] = txtConvenienceFee.Text == "" ? "0" : txtConvenienceFee.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["ConvenienceFeeCriteria"] = txtConvenienceFeeCriteria.Text == "" ? "0" : txtConvenienceFeeCriteria.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCreditID"] = hdfCreditID.Value == "" ? "0" : hdfCreditID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCreditCode"] = txtCreditcode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCredit"] = txtCredit.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCreditLimit"] = hdfCreditlimit.Value == "" ? "0" : hdfCreditlimit.Value;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Rating"] = RadRating.Value.ToString();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BDID"] = Convert.ToInt32(hdfBDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBDID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BDCode"] = txtBDCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BDDescription"] = txtBDDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["SourceID"] = cmbSource.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EventID"] = Convert.ToInt32(cmbEvents.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEvents.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Reference"] = txtReference.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["BlockCSI"] = ChkBlockCSI.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CategoryID"] = Convert.ToInt32(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["Category"] = cmbCategory.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PaymentCategoryID"] = Convert.ToInt32(cmbPaymentCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentCategory.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["PaymentCategory"] = cmbPaymentCategory.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["IsPODPrint"] = ChkBlockCSI.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomizedPriceList"] = chkcustomizedPricelist.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["MobileNo"] = txtMobileNo.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["EmailID"] = txtEmailID.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["GroupCustomerOUID"] = Convert.ToInt32(cmdCompanyOU.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmdCompanyOU.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerType"] = cmbCustType.SelectedValue;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_MCustomer_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control -----not done

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                ViewState["LanguageID"] = 0;
                //hdfCustomerAccountGroup.Value = "";
                //txtCustomerAccountGroupCode.Text = "";
                //txtCustomerAccountGroup.Text = "";

                //Added by Neha
                //txtCustomerAccountDefinationCode.ReadOnly = false;
                txtCustomerAccountGroupCode.ReadOnly = false;
                

                cmbNatureOfBusiness.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //txtCustomerAccountDefinationCode.Text = "";
                //txtCustomerAccountDefination.Text = "";
                //hdfCustomerAccountDefinationID.Value = "";
                chkcustomizedPricelist.Checked = false;

                txtCustomerAccountGroupCode.Text = "";
                txtCustomerAccountGroup.Text = "";
                hdfCustomerAccountGroup.Value = "";
                cmbAccount.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbPaymentCategory.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDefaultOU.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDefaultOU.Enabled = true;
                txtEmailID.Enabled = true;
                txtMobileNo.Enabled = true;
                //cmbCustomerUserRole.Enabled = true;
                cmbCustomerUserRoleMobileApp.Enabled = true;
                cmbCustomerUserRolePortal.Enabled = true;
                chkCreateCustomerUser.Enabled = true;
                txtMobileNo.Enabled = true;
                txtEmailID.Enabled = true;
                //hdfNumberingSystemID.Value = "";
                txtCustomerGroupCode.Text = "";
                txtCustomerGroup.Text = "";
                hdfCustomerGroupID.Value = "";
                txtCustomerCategoryCode.Text = "";
                txtCustomerCategory.Text = "";
                hdfCustomerCategoryID.Value = "";
                cmbNatureOfBusiness.Enabled = true;
                //Added by Neha

                txtProspectCode.Enabled = true;
                txtProspectCode.Text = "";
                txtProspect.Text = "";
                hdfProspectID.Value = "";

                hdfCustomerContactProfileID.Value = "";
                txtCustomerContactProfileCode.Text = "";
                txtCustomerContactProfile.Text = "";

                
                //hdfCustomerGroupId.Value = "";
                //txtCustomerGroupCode.Text = "";
                //txtCustomerGroupDescription.Text = "";
                txtNoOfShipments.Text = "";
                txtRatePerShipment.Text = "";
                txtCustomerCode.Text = "";
                txtCustomerName.Text = "";
                ViewState["CustomerID"] = 0;
                hdfCode.Value = "";
                cmbCustType.SelectedValue = "0";

                hdfBDID.Value = "";
                txtBDCode.Text = "";
                txtBDDescription.Text = "";

                cmbSource.SelectedValue = "0";
                cmbEvents.SelectedValue = "0";
                txtMobileNo.Text = "";
                txtEmailID.Text = "";
                txtReference.Text = "";
                cmbCustomerUserRoleMobileApp.SelectedValue = "0";
                cmbCustomerUserRolePortal.SelectedValue = "0";
                chkCreateCustomerUser.Enabled = true;

                txtMobileNo.Enabled = true;
                txtEmailID.Enabled = true;

                cmbLanguage.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbUploadScanDocBasedOn.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDeliveryZone.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfParentCustomerId.Value = "";
                txtParentCustomerCode.Text = "";
                txtParentCustomerDescription.Text = "";

                chkIsgroupcustomer.Checked = false;
                ChkBlockCSI.Checked = false;
                lblCompany.Font.Bold = false;
                rqfvCompany.Enabled = false;
                hdfCompanyID.Value = "";
                txtCompanycode.Text = "";
                txtCompany.Text = "";
                txtCustomerCompany.Text = "";

                cmbGroupCustomer.SelectedValue = "0";

                hdfDownLoadInformationID.Value = "";
                txtDownLoadInformationCode.Text = "";
                txtDownLoadInformation.Text = "";

                hdfCustomerAreaID.Value = "";
                txtCustomerAreacode.Text = "";
                txtCustomerAreadescription.Text = "";
                dtpCustomerWinDate.Clear();
                dtpPreferCallingTime.SelectedDate = null;
                hdfTeethNumberingSystem.Value = "";
                txtTeethNumberingSystemCode.Text = "";
                txtTeethNumberingSystemDescription.Text = "";

                chkQCSet.Checked = false;
                hdfQC.Value = "";
                txtQCCode.Text = "";
                txtQCDescription.Text = "";
                txtPreferedEmailID.Text = "";
                hdfDefaultProduct.Value = "";
                txtDefaultProduct.Text = "";
                txtProductDescription.Text = "";

                hdfJobPreference.Value = "";
                hdfJobPreferenceInEditMode.Value = "";
                txtJobPreferenceDescription.Text = "";
                txtJobPreference.Text = "";
                txtJobPreference.Enabled = true;
                imgbtnJobPreference.Enabled = true;

                hdfPayTerm.Value = "";
                txtPayTermCode.Text = "";
                txtPayTermDescription.Text = "";

                hdfCustomerStatementNote.Value = "";
                txtCustomerStatementNoteCode.Text = "";
                txtCustomerStatementNoteDescription.Text = "";

                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                hdfGroupTCD.Value = "";
                txtGroupTCDCode.Text = "";
                txtGroupTCDDescription.Text = "";

                hdfEmergencyGroupTCDID.Value = "";
                txtEmergencyGroupTCDCode.Text = "";
                txtEmergencyGroupTCDDescription.Text = "";

                hdfPriceList.Value = "";
                txtPriceListCode.Text = "";
                txtPriceListDescription.Text = "";


                hdfReferencePriceList.Value = "";
                txtReferencePriceListCode.Text = "";
                txtReferencePriceListDescription.Text = "";

                chkOverruleCreditCheck.Checked = false;
                txtOverruleReason.Text = "";
                txtOverruleReason.Enabled = false;
                rqfvOverruleReason.Enabled = false;
                lblOverruleReason.Font.Bold = false;

                hdfCreditID.Value = "";
                txtCreditcode.Text = "";
                txtCredit.Text = "";

                //hdfAlloyRate.Value = "";
                //txtAlloyRateCode.Text = "";
                //txtAlloyRateDescription.Text = "";

                chkPrintDeliveryChallan.Checked = false;
                txtShippingDetails.Text = "";
                txtRemark.Text = "";
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblBooksID.Text = "";
                lblDeskID.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                chkRateFix.Checked = false;
                cmbShipmentRate.SelectedValue = "0";
                chkShippingChargeApply.Checked = false;
                //chkShippingChargeApply_CheckedChanged(null, null);
                chkConvenienceFeeApply.Checked = false;
                // chkConvenienceFeeApply_CheckedChanged(null, null);
                chkShippingChargeApply_Function(false);
                chkConvenienceFeeApply_Function(false);
                CmbShipmentType.Text = "";
                CmbShipmentType.SelectedValue = "0";
                chkBlockDelivery.Checked = false;
                SetControls();
                lnkPrintPriceList.Enabled = false;
                //added by VivEk
                RadRating.Value = 0;
                RadRating_Rate(null, null);
                ChkPOD.Checked = false;
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                cmbAccount.Enabled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MCustomer_DataAdapter"] = null;
                Session["PP_MCustomer_DataSet"] = null;
                lnkbtnCustomerPricelistMapping.Enabled = false;
                lnkbtnCustomerPricelistMapping.Attributes.Remove("Onclick");
                cmdCompanyOU.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        private void ActivateRelatedButtons()
        {
            lnkbtnBranchInformation.Attributes.Add("OnClick", "Open_Customer_BranchInformation(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "','" + cmbNatureOfBusiness.SelectedValue + "')");
            lnkbtnAccountingInfo.Attributes.Add("OnClick", "Open_Customer_AccountInfo(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')");
            lnkbtnCompanyPortalInfo.Attributes.Add("OnClick", "Open_Customer_PortalInfo(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')");
            lnkbtnSetPreferences.Attributes.Add("OnClick", "Open_PP_TSetPreferences(" + Convert.ToInt32(ViewState["CustomerID"]) + "," + Convert.ToInt32(hdfJobPreferenceInEditMode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobPreferenceInEditMode.Value) + ", '" + (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString() + "')");
            lnkbtnUploadDocuments.Attributes.Add("OnClick", "Open_PP_TDocuments(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')");
            lnkbtnCompanyLevel.Attributes.Add("OnClick", "Open_Common_AvailiblityRule(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) + ")");
            lnkbtnMapTaxInfo.Attributes.Add("OnClick", "Open_Common_Map_Tax_Info(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) + ")");//sudhir
            lnkbtnCommunicationLevel.Attributes.Add("OnClick", "Open_Common_CommunicationRule(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) + ")");//Added by Vikash
            lnkbtnParentBranchMapping.Attributes.Add("OnClick", "Open_PP_MCustomer_ParentBranchMapping(" + Convert.ToInt32(hdfParentCustomerId.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerId.Value) + ",'" + txtParentCustomerCode.Text + "','" + txtParentCustomerDescription.Text + "','" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt32(ViewState["CustomerID"]) + ",'" + (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString() + "')");
            // lnkbtnOpeningBalanceDocument.Attributes.Add("OnClick", "Open_OpeningBalanceDocument(" + Convert.ToInt32(ViewState["CustomerID"]) + ",'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) + ")");
            lnkbtnOpeningBalanceDocument.Attributes.Add("OnClick", "Open_OpeningBalanceDocument_New('" + Convert.ToInt32(ViewState["CustomerID"]) + "','" + Server.UrlEncode(txtCustomerCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text).Replace("'", "\\'") + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MCustomer_OpeningBalanceDocument) + "')");
            lnkbtnAddAdditionalInformation.Attributes.Add("OnClick", "Open_Common_AddAdditionalInformation(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) + ")");//Added by Neha
            lnkbtnSalesmanmapping.Attributes.Add("OnClick", "Open_Customer_SalesManMapping(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text).Replace("'", "\\'") + "')");//Added by sudhir
            lnkbtnCustomerCreditConfig.Attributes.Add("OnClick", "Open_Customer_CreditConfiguration(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text).Replace("'", "\\'") + "','" + hdfCreditlimit.Value + "')");   //Added by sudhir 
            lnkbtnAWMapping.Attributes.Add("OnClick", "Open_AllowWeight_AWMapping(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) + ")");//Vishal            
            lnkbtnBDE_DeliveryBoy_Mapping.Attributes.Add("OnClick", "Open_BDE_DeliveryBoy_Mapping(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')");//rupesh
            lnkFacebowFagCustomer.Attributes.Add("OnClick", "Open_Face_bow_Fag_Customer(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) + ")");//sudhir
            //lnkbtnCreditCardAndeChecks.Attributes.Add("OnClick", "Open_CreditCardAndeChecks(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')");//rupesh
            //lnkbtnCustomerPricelistMapping.Attributes.Add("OnClick", "Open_CustomerPricelistMapping(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer) + ")");//sudhir
            lnkbtnCustomerConfig.Attributes.Add("OnClick", "Open_PP_CustomerConfig(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')");
            lnkbtnCustomerDiscount.Attributes.Add("OnClick", "Open_PP_CustomerDiscount(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')");
            lnkbtnProductMapping.Attributes.Add("OnClick", "Open_PP_CustomerProductMapping(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')");
            lnkbtnDefaultProductMapping.Attributes.Add("OnClick", "Open_PP_CustomerDefaultProductMapping(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')");
            lnkbtnCustomerTransfer.Attributes.Add("OnClick", "Open_PP_CustomerTransfer(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomerName.Text.Trim()).Replace("'", "\\'") + "')");
            set_Link_Button_Information();
        }

        private void DeActivateRelatedButtons()
        {
            lnkbtnAccountingInfo.Attributes.Remove("Onclick");
            lnkbtnBranchInformation.Attributes.Remove("Onclick");
            lnkbtnCompanyLevel.Attributes.Remove("Onclick");
            lnkbtnMapTaxInfo.Attributes.Remove("Onclick");//sudhir
            lnkbtnCommunicationLevel.Attributes.Remove("Onclick");//Added by Vikash
            lnkbtnCompanyPortalInfo.Attributes.Remove("Onclick");
            lnkbtnOpeningBalanceDocument.Attributes.Remove("Onclick");
            lnkbtnParentBranchMapping.Attributes.Remove("Onclick");
            lnkbtnSetPreferences.Attributes.Remove("Onclick");
            lnkbtnUploadDocuments.Attributes.Remove("Onclick");// Neha
            lnkbtnCustomerConfig.Attributes.Remove("Onclick");// rupesh
            lnkbtnCustomerDiscount.Attributes.Remove("Onclick");// rupesh
            lnkbtnProductMapping.Attributes.Remove("Onclick");// rupesh
            lnkbtnDefaultProductMapping.Attributes.Remove("Onclick");// rupesh
            lnkbtnAddAdditionalInformation.Attributes.Remove("Onclick");// Neha
            lnkbtnAWMapping.Attributes.Remove("Onclick");//Vishal
            lnkbtnBDE_DeliveryBoy_Mapping.Attributes.Remove("Onclick");//rupesh
           // lnkbtnCreditCardAndeChecks.Attributes.Remove("Onclick");//rupesh
            lnkFacebowFagCustomer.Attributes.Remove("Onclick");//rupesh
                                                               // lnkbtnCustomerPricelistMapping.Attributes.Remove("Onclick");//rupesh

            lnkbtnCustomerTransfer.Attributes.Remove("Onclick");




        }

        #region set Link Button

        protected void set_Link_Button_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if ((bool)ViewState["ScreenInEditMode"])
            {
                //cmbCustomerUserRolePortal.SkinID = "";
                //cmbCustomerUserRoleMobileApp.SkinID = "";
                lnkbtnAccountingInfo.Enabled = true;
                //lnkbtnBlockingCustomerAccount.Enabled = true;
                lnkbtnBranchInformation.Enabled = true;
                lnkbtnUploadDocuments.Enabled = true;
                lnkbtnCustomerConfig.Enabled = true;
                lnkbtnCustomerDiscount.Enabled = true;
                lnkbtnProductMapping.Enabled = true;
                lnkbtnDefaultProductMapping.Enabled = true;



                lnkbtnCompanyLevel.Enabled = true;
                lnkbtnMapTaxInfo.Enabled = true;//sudhir
                lnkbtnCommunicationLevel.Enabled = true;//Added by Vikash
                lnkbtnCompanyPortalInfo.Enabled = true;
                lnkbtnParentBranchMapping.Enabled = true;
                lnkbtnOpeningBalanceDocument.Enabled = true;
                lnkbtnSetPreferences.Enabled = true;
                lnkbtnAddAdditionalInformation.Enabled = true;
                lnkbtnSalesmanmapping.Enabled = true;//Added by sudhir
                lnkbtnCustomerCreditConfig.Enabled = true;//Added by sudhir
                lnkbtnAWMapping.Enabled = true;//Added by Vishal
                lnkbtnBDE_DeliveryBoy_Mapping.Enabled = true;//rupesh
                //lnkbtnCreditCardAndeChecks.Enabled = true;//rupesh
                btnPasswordVerification.Enabled = true;
                lnkFacebowFagCustomer.Enabled = true;//rupesh
                //lnkbtnCustomerPricelistMapping.Enabled = true;//rupesh
                lnkbtnCustomerTransfer.Enabled = BL_Common.Form_Common_Method.Check_For_Security((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_CustomerTransfer, objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted);
            }
            else
            {
                DeActivateRelatedButtons();
                lnkbtnAccountingInfo.Enabled = false;
                //lnkbtnBlockingCustomerAccount.Enabled = false;
                lnkbtnBranchInformation.Enabled = false;
                lnkbtnUploadDocuments.Enabled = false;
                lnkbtnCustomerConfig.Enabled = false;
                lnkbtnCustomerDiscount.Enabled =false;
                lnkbtnProductMapping.Enabled = false;
                lnkbtnDefaultProductMapping.Enabled = false;
                lnkbtnCompanyLevel.Enabled = false;
                lnkbtnMapTaxInfo.Enabled = false;//sudhir
                lnkbtnCommunicationLevel.Enabled = false;//Added by Vikash
                lnkbtnCompanyPortalInfo.Enabled = false;
                lnkbtnParentBranchMapping.Enabled = false;
                lnkbtnSetPreferences.Enabled = false;
                lnkbtnOpeningBalanceDocument.Enabled = false;
                lnkbtnAddAdditionalInformation.Enabled = false;
                lnkbtnSalesmanmapping.Enabled = false;//Added by sudhir
                lnkbtnCustomerCreditConfig.Enabled = false;//Added by sudhir
                lnkbtnAWMapping.Enabled = false;//Added by Vishal
                lnkbtnBDE_DeliveryBoy_Mapping.Enabled = false;//rupesh
                //lnkbtnCreditCardAndeChecks.Enabled = false;//rupesh
                btnPasswordVerification.Enabled = false;
                lnkFacebowFagCustomer.Enabled = false;//rupesh
                ///lnkbtnCustomerPricelistMapping.Enabled = false;//rupesh
                lnkbtnCustomerTransfer.Enabled = false;
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, txtCustomerAccountGroupCode, txtCustomerAccountGroupCode.ID, imgbtnCustomerAccountGroup.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, txtCustomerAccountDefinationCode, txtCustomerAccountDefinationCode.ID, imgbtnCustomerAccountDefination.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, txtCustomerGroupCode, txtCustomerGroupCode.ID, imgbtnCustomerGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, txtCustomerGroupCode, txtCustomerGroupCode.ID, imgbtnCustomerGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory, txtCustomerCategoryCode, txtCustomerCategoryCode.ID, imgbtnCustomerCategory.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_ParentNode, txtParentCustomerCode, txtParentCustomerCode.ID, imgbtnParentCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerAreacode, txtCustomerAreacode.ID, imgbtnCustomerAreacode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile, txtCustomerContactProfileCode, txtCustomerContactProfileCode.ID, imgbtnCustomerContactProfileCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MTeethNumberingSystem, txtTeethNumberingSystemCode, txtTeethNumberingSystemCode.ID, imgbtnTeethNumberingSystem.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, txtQCCode, txtQCCode.ID, imgbtnQC.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation, txtDownLoadInformationCode, txtDownLoadInformationCode.ID, imgbtnDownLoadInformation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, txtJobPreference, txtJobPreference.ID, imgbtnJobPreference.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtDefaultProduct, txtDefaultProduct.ID, imgbtnProduct.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect, txtProspectCode, txtProspectCode.ID, imgbtnProspectCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerStatementNote, txtCustomerStatementNoteCode, txtCustomerStatementNoteCode.ID, imgbtnCustomerStatementNote.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode, txtPayTermCode.ID, imgbtnPayTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtEmergencyGroupTCDCode, txtEmergencyGroupTCDCode.ID, imgbtnEmergencyGroupTCDCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode, txtGroupTCDCode.ID, imgbtnGroupTCD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPriceListCode, txtPriceListCode.ID, imgbtnPriceList.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, txtCreditcode, txtCreditcode.ID, imgbtncredit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtBDCode, txtBDCode.ID, imgbtnBD.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtReferencePriceListCode, txtReferencePriceListCode.ID, imgbtnReferencePriceList.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, hlnkHelp);
        }

        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanycode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            else
            {
                ajxmngr.Alert(txtCompany.Text);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
        }

        protected void txtProspectCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect, txtProspectCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProspectCode.ID, out My_DataRow, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                txtProspectCode.Text.Trim());
            ViewState["ImageButtonClicked"] = false;
            hdfProspectID.Value = My_DataRow["ID"].ToString();
            txtProspectCode.Text = My_DataRow["Code"].ToString();
            txtProspect.Text = My_DataRow["Description"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerName.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProspectCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void imgbtnCompany_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerContactProfileCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerContactProfileCode_TextChanged(sender, e);
        }

        protected void txtCustomerContactProfileCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile, txtCustomerContactProfileCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerContactProfileCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCustomerContactProfileID.Value = My_DataRow["ID"].ToString();
            txtCustomerContactProfileCode.Text = My_DataRow["Code"].ToString();
            txtCustomerContactProfile.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerContactProfileCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoOfShipments);
            }
        }

        protected void imgbtnProspectCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProspectCode_TextChanged(sender, e);
        }


        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            cmbLanguage.SelectedValue = objLogin_Information.LoginLanguageID.ToString();
            cmbUploadScanDocBasedOn.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_UploadScanDocBasedOn.Impression_No));
            //Added by Neha
            cmbNatureOfBusiness.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_PriceListType.Dental_Lab));// DENTAL LAB
            setNatureOfBusiness(false);


        }
        #endregion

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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCustomer_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["CustomerID"] = 0;

                    fuBtnUpload.Attributes.Clear();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    set_Link_Button_Information();
                    Fill_Combo();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSource, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TSource, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0);
                    Set_Default_Value_In_Controls();
                    SetControls();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Company(0);


                    lnkbtnUpdateShipmentRate.Attributes.Add("OnClick", "Open_UpdateShipmentRate()");   //Added by Neha
                    //lblUploadScanDocBasedOn.SkinID = "RequiredField";
                    //lblTeethNumberingSystemCode.SkinID = "RequiredField";
                    //Added by Neha

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                    Set_Operation_Button();

                    txtOverruleReason.Enabled = false;
                    rqfvOverruleReason.Enabled = false;
                    lblOverruleReason.Font.Bold = false;

                    //string[] strMessages = new string[(ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows.Count];
                    //for (int i = 0; i < (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows.Count; i++)
                    //{
                    //    strMessages[i] = (ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[i]["Description"].ToString();
                    //}
                    //btnSave.Attributes.Add("onClick", "if(Saving_Validation('" + strMessages[0] + "','" + strMessages[1] + "','" + strMessages[2] + "','" + strMessages[3] + "','" + strMessages[4] + "','" + strMessages[5] + "','" + strMessages[6] + "','" + strMessages[7] + "','" + strMessages[9] + "','" + strMessages[10] + "','" + strMessages[11] + "','" + strMessages[12] + "') == true) {document.getElementById('" + btnSave.ID + "').click();}else {return false;}");

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }

                    chkShippingChargeApply_Function(false);
                    chkConvenienceFeeApply_Function(false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                //if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                //{
                //    string[] varResponse = hdfSoftwareSubComponentID.Value.Split(',');

                //    if (Convert.ToBoolean(varResponse[1] == "" ? "false" : varResponse[1]) == true)
                //    {
                //        txtCustomerCode.Text = ViewState["CustomerCode"].ToString();
                //        hdfCode.Value = ViewState["CustomerID"].ToString();
                //        ViewState["Search_From_TextChange"] = true;
                //        btnSearch_Click(sender, e);
                //        //ViewState["ScreenInEditMode"] = true;
                //        //Set_Operation_Button();                                
                //        //ActivateRelatedButtons();
                //        //set_Link_Button_Information();
                //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerCode"].ToString();
                //    }
                //    else
                //    {
                //        Clear_Page_Control();
                //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerCode"].ToString();
                //    }
                //    ViewState["ConfirmationPostBack"] = false;
                //    hdfSoftwareSubComponentID.Value = "";
                //}
                //else
                //{
                ///add saving validation group in operation button after checking
                if (SavingValidation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //objWS_ProductionPlanning = new DentaSoft.WebRef_Ctrl.WS_ProductionPlanning();
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    string varCustomerCode;
                    int varError_Number = 0;
                    int varCustomerID;
                    bool varIsPrimary;
                    string varerrMsg = "";
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                    string DatabaseName = Convert.ToString(ConfigurationManager.AppSettings["DatabaseName"]).ToString().ToUpper();
                    TimeSpan varTimeIn = new TimeSpan();
                    DateTime varPreferCallingTime;
                    varTimeIn = Convert.ToDateTime(dtpPreferCallingTime.SelectedDate).TimeOfDay;
                    varPreferCallingTime = objLogin_Information.NullDate;
                    varPreferCallingTime = varPreferCallingTime.AddMinutes(varTimeIn.TotalMinutes);

                    if (Convert.ToInt32(hdfParentCustomerId.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerId.Value) != 0)
                    {
                        varIsPrimary = false;
                    }
                    else
                    {
                        varIsPrimary = true;
                    }
                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {


                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MCustomer_Update(
                                BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer,
                                objLogin_Information.LoginLanguageID,
                                Convert.ToInt32(ViewState["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerID"].ToString()),
                                Convert.ToInt32(hdfCustomerAccountGroup.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountGroup.Value),
                                0,
                                txtCustomerCode.Text.Trim(),
                                txtCustomerName.Text.Trim(),
                                Convert.ToByte(cmbLanguage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLanguage.SelectedValue),
                                varIsPrimary,
                                Convert.ToInt32(hdfParentCustomerId.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerId.Value.Trim()),
                                Convert.ToBoolean(chkIsgroupcustomer.Checked),
                                Convert.ToInt32(chkIsgroupcustomer.Checked ? hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value : BL_Common.Common.Const_Zero_Value_In_String_DataType),
                                Convert.ToInt32(hdfDownLoadInformationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDownLoadInformationID.Value),
                                Convert.ToInt32(hdfCreditID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditID.Value),
                                Convert.ToInt32(hdfCustomerAreaID.Value), chkOverruleCreditCheck.Checked, txtOverruleReason.Text.Trim(),
                                Convert.ToDateTime(dtpCustomerWinDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCustomerWinDate.SelectedDate),
                                Convert.ToInt32(hdfTeethNumberingSystem.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTeethNumberingSystem.Value),
                                chkQCSet.Checked,
                                Convert.ToInt32(hdfQC.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfQC.Value),
                                Convert.ToInt32(hdfJobPreference.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobPreference.Value),
                                Convert.ToInt32(hdfPayTerm.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTerm.Value.Trim()),
                                Convert.ToInt32(hdfCustomerStatementNote.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerStatementNote.Value.Trim()),
                                Convert.ToByte(cmbCurrency.SelectedValue.Trim()),
                                Convert.ToInt32(hdfGroupTCD.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCD.Value.Trim()),
                                Convert.ToByte(cmbUploadScanDocBasedOn.SelectedValue),//new added
                                Convert.ToInt32(hdfEmergencyGroupTCDID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmergencyGroupTCDID.Value.Trim()),
                                Convert.ToInt32(hdfDefaultProduct.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Common.Const_Zero_Value_In_String_DataType),
                                Convert.ToInt32(hdfPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceList.Value.Trim()),
                                chkPrintDeliveryChallan.Checked,
                                txtShippingDetails.Text.Trim(),
                                txtRemark.Text.Trim(),
                                txtCustomerCompany.Text.Trim(),
                                txtPreferedEmailID.Text.Trim(),
                                objLogin_Information.LoginUserID,
                                (bool)ViewState["AutomaticNumberingSystem"],
                                Convert.ToDecimal(txtNoOfShipments.Text == "" ? "0" : txtNoOfShipments.Text),
                                Convert.ToDecimal(txtRatePerShipment.Text == "" ? "0" : txtRatePerShipment.Text),
                                Convert.ToInt32(hdfCustomerContactProfileID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerContactProfileID.Value),
                                chkRateFix.Checked, Convert.ToInt32(cmbShipmentRate.SelectedValue),
                                chkShippingChargeApply.Checked,
                                chkConvenienceFeeApply.Checked,
                                Convert.ToDecimal(txtConvenienceFee.Text == "" ? "0" : txtConvenienceFee.Text),
                                Convert.ToByte(txtConvenienceFeeCriteria.Text == "" ? "0" : txtConvenienceFeeCriteria.Text),
                                Convert.ToByte(cmbNatureOfBusiness.SelectedValue),
                                Convert.ToInt32(CmbShipmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : CmbShipmentType.SelectedValue),
                                chkBlockDelivery.Checked,
                                Convert.ToInt32(hdfBDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBDID.Value),
                                Convert.ToInt32(cmbSource.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSource.SelectedValue),
                                Convert.ToInt32(cmbEvents.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEvents.SelectedValue),
                                txtReference.Text.Trim(),
                                Convert.ToDecimal(RadRating.Value), Convert.ToInt32(cmbDeliveryZone.SelectedValue),
                                varPreferCallingTime,
                                 Convert.ToBoolean(ChkBlockCSI.Checked),
                                 Convert.ToInt32(hdfReferencePriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferencePriceList.Value.Trim()),
                                 Convert.ToInt32(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue),
                                  Convert.ToInt32(cmbPaymentCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentCategory.SelectedValue),
                                  ChkPOD.Checked,
                                  chkcustomizedPricelist.Checked,
                                  Convert.ToInt32(cmbGroupCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGroupCustomer.SelectedValue),
                                  txtEmailID.Text.Trim(), txtMobileNo.Text.Trim() 
                                  , Convert.ToInt32(cmdCompanyOU.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmdCompanyOU.SelectedValue),
                                  cmbCustType.SelectedValue
                                //Convert.ToInt32(hdfCustomerAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountDefinationID.Value),
                                //Convert.ToInt32(hdfCustomerGroupID.Value)
                                //Convert.ToInt32(hdfCustomerCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCategoryID.Value)
                                ) ;

                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {

                            CUSTOMEROTHERINFO customerotherinfo = new CUSTOMEROTHERINFO();
                            customerotherinfo.CustomerID = 0;
                            customerotherinfo.Code = txtCustomerCode.Text;
                            customerotherinfo.Description = txtCustomerName.Text;
                            customerotherinfo.LoginCurrencyID = objLogin_Information.LocalCurrencyID;
                            customerotherinfo.LoginLoginChartOfAccountID = objLogin_Information.LoginCompanyChartOfAccountID;
                            customerotherinfo.AccountGroupID = Convert.ToInt32(cmbAccount.SelectedValue);
                            customerotherinfo.varLogingCompanyID = objLogin_Information.LoginCompanyID;
                            customerotherinfo.ModifyByID = objLogin_Information.LoginUserID;
                            customerotherinfo.ControlAccountTypeID = Convert.ToByte(BL_Common.Common.Enum_Auto_fi_acc_controlaccounttype.Customer_Receivable_Account);
                            customerotherinfo.varCustomerAreaID = Convert.ToInt32(hdfCustomerAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAreaID.Value);
                            customerotherinfo.CustomizedPriceList = chkcustomizedPricelist.Checked;
                            customerotherinfo.MobileNO = txtMobileNo.Text;
                            customerotherinfo.EmailID = txtEmailID.Text;
                            customerotherinfo.CustomerUserRoleIDPortal = Convert.ToInt32(cmbCustomerUserRolePortal.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerUserRolePortal.SelectedValue);
                            customerotherinfo.CustomerUserRoleIDMobileApp = Convert.ToInt32(cmbCustomerUserRoleMobileApp.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCustomerUserRoleMobileApp.SelectedValue);
                            customerotherinfo.CreateCustomerUser = chkCreateCustomerUser.Checked;
                            //*** Screen wise changes for parameters
                            //not using now bcoz many fields it req doesnt hav forms ready yet. to be use later as original
                            
                            varError_Number = objWS_ProductionPlanning.PP_MCustomer_Insert(
                                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                                objLogin_Information.LoginLanguageID,
                                Convert.ToInt32(hdfCustomerAccountGroup.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountGroup.Value),
                                Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value),
                                0,
                                txtCustomerCode.Text.Trim(), txtCustomerName.Text.Trim(),
                                Convert.ToByte(cmbLanguage.SelectedValue), varIsPrimary,
                                Convert.ToInt32(hdfParentCustomerId.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerId.Value),
                                Convert.ToBoolean(chkIsgroupcustomer.Checked),
                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                Convert.ToInt32(hdfDownLoadInformationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDownLoadInformationID.Value),
                                Convert.ToInt32(hdfCreditID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditID.Value),
                                Convert.ToInt32(hdfCustomerAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAreaID.Value), chkOverruleCreditCheck.Checked, txtOverruleReason.Text.Trim(),
                                Convert.ToDateTime(dtpCustomerWinDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCustomerWinDate.SelectedDate),
                                Convert.ToInt32(hdfTeethNumberingSystem.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTeethNumberingSystem.Value), chkQCSet.Checked, Convert.ToInt32(hdfQC.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfQC.Value),
                                Convert.ToInt32(hdfJobPreference.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobPreference.Value),
                                Convert.ToInt32(hdfPayTerm.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTerm.Value),
                                Convert.ToInt32(hdfCustomerStatementNote.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerStatementNote.Value.Trim()),
                                Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                Convert.ToInt32(hdfGroupTCD.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCD.Value),
                                Convert.ToByte(cmbUploadScanDocBasedOn.SelectedValue),//new added
                                Convert.ToInt32(hdfEmergencyGroupTCDID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmergencyGroupTCDID.Value),
                                Convert.ToInt32(hdfDefaultProduct.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultProduct.Value),
                                Convert.ToInt32(hdfPriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceList.Value.Trim()),
                                //Convert.ToInt32(hdfAlloyRate.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAlloyRate.Value.Trim()), removed
                                Convert.ToBoolean(chkPrintDeliveryChallan.Checked),
                                txtShippingDetails.Text.Trim(), txtRemark.Text.Trim(), txtCustomerCompany.Text.Trim(), txtPreferedEmailID.Text.Trim(), objLogin_Information.LoginUserID,
                                objLogin_Information.LoginUserID,
                                (bool)ViewState["AutomaticNumberingSystem"],
                                Convert.ToDecimal(txtNoOfShipments.Text == "" ? "0" : txtNoOfShipments.Text),
                                Convert.ToDecimal(txtRatePerShipment.Text == "" ? "0" : txtRatePerShipment.Text),
                                Convert.ToInt32(hdfCustomerContactProfileID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerContactProfileID.Value),
                                chkRateFix.Checked, Convert.ToInt32(cmbShipmentRate.SelectedValue),
                                chkShippingChargeApply.Checked,
                                chkConvenienceFeeApply.Checked,
                                Convert.ToDecimal(txtConvenienceFee.Text == "" ? "0" : txtConvenienceFee.Text),
                                Convert.ToByte(txtConvenienceFeeCriteria.Text == "" ? "0" : txtConvenienceFeeCriteria.Text),
                                Convert.ToByte(cmbNatureOfBusiness.SelectedValue),
                                Convert.ToInt32(CmbShipmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : CmbShipmentType.SelectedValue),
                                chkBlockDelivery.Checked,
                                Convert.ToInt32(hdfBDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBDID.Value),
                                Convert.ToInt32(cmbSource.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSource.SelectedValue),
                                Convert.ToInt32(cmbEvents.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbEvents.SelectedValue),
                                txtReference.Text.Trim(),
                                Convert.ToDecimal(RadRating.Value), Convert.ToInt32(cmbDeliveryZone.SelectedValue), varPreferCallingTime,
                                  Convert.ToBoolean(ChkBlockCSI.Checked),
                                  Convert.ToInt32(hdfReferencePriceList.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferencePriceList.Value.Trim()),
                                  Convert.ToInt32(cmbCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCategory.SelectedValue),
                                  Convert.ToInt32(cmbPaymentCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPaymentCategory.SelectedValue),
                                //Convert.ToInt32(hdfCustomerAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountDefinationID.Value),
                                //Convert.ToInt32(hdfNumberingSystemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemID.Value),
                                //Convert.ToInt32(hdfCustomerGroupID.Value),
                                //Convert.ToInt32(hdfCustomerCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCategoryID.Value),uncomment
                                out varCustomerCode,
                                out varCustomerID, customerotherinfo, ChkPOD.Checked, out varerrMsg,
                                  Convert.ToInt32(cmbGroupCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbGroupCustomer.SelectedValue)
                                  , Convert.ToInt32(cmbDefaultOU.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDefaultOU.SelectedValue),
                                  false,DatabaseName
                                  , Convert.ToInt32(cmdCompanyOU.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmdCompanyOU.SelectedValue)
                                  , 0, 0, false ,0, cmbCustType.SelectedValue
                                ); //SalesParentPriceListID SalesZoneID IsBilling_Shiiping_address GSTStateID


                            if (varError_Number == 0 && varerrMsg == "")
                            {
                                ////CUSTOMEROTHERINFO customerotherinfo = new CUSTOMEROTHERINFO();

                                Clear_Page_Control(true);
                                ViewState["CustomerCode"] = varCustomerCode;
                                txtCustomerCode.Text = varCustomerCode;
                                ViewState["CustomerID"] = varCustomerID;
                                BL_Common.Error_Message.ShowConfirm((ViewState["PP_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);

                                if (chkCreateCustomerUser.Checked)
                                {
                                    string varPassword = System.Web.Security.Membership.GeneratePassword(8, 2);
                                    SendNewUserCreationMailToUser_Customer(txtCustomerCode.Text.Trim(), varPassword, txtCustomerName.Text.Trim());
                                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                                    {
                                        try
                                        {
                                            CometChat_Login(txtCustomerCode.Text, 1);

                                        }
                                        catch (Exception ex)
                                        {
                                            ajxmngr.Alert(ex.Message);
                                            throw;
                                        }
                                    }
                                }
                                
                                ViewState["ConfirmationPostBack"] = true;
                                return;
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
                                    ajxmngr.Alert(varerrMsg);
                                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
                //}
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
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MCustomer_Search(
                        Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                        objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCode.Value), 0, txtCustomerCode.Text, txtCustomerName.Text, 0, 0, 0, 0, 0, 0,
                                                           objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, "", "", "", 0, false, 0, 0, 0, 0,
                                                           out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_ProductionPlanning.PP_MCustomer_Search(
                        Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                        objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                        Convert.ToInt32(hdfCode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCode.Value),
                        Convert.ToInt32(hdfCustomerAccountGroup.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountGroup.Value),
                        //0,
                        // Convert.ToInt32(hdfCustomerGroupID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value.Trim()),
                        txtCustomerCode.Text.Trim(),
                        txtCustomerName.Text.Trim(),
                        Convert.ToByte(cmbLanguage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLanguage.SelectedValue),
                        Convert.ToInt32(hdfParentCustomerId.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerId.Value),
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfDownLoadInformationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDownLoadInformationID.Value),
                        Convert.ToInt32(hdfCreditID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditID.Value),
                        Convert.ToInt32(hdfCustomerAreaID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAreaID.Value),
                        Convert.ToDateTime(dtpCustomerWinDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCustomerWinDate.SelectedDate),
                        Convert.ToInt32(hdfTeethNumberingSystem.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTeethNumberingSystem.Value),
                        Convert.ToInt32(hdfQC.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfQC.Value),
                        Convert.ToInt32(hdfJobPreference.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobPreference.Value),
                         Convert.ToInt32(hdfPayTerm.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTerm.Value.Trim()),
                         Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue.Trim()),
                        Convert.ToInt32(hdfGroupTCD.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCD.Value),
                        Convert.ToByte(cmbUploadScanDocBasedOn.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUploadScanDocBasedOn.SelectedValue),
                          Convert.ToInt32(hdfEmergencyGroupTCDID.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmergencyGroupTCDID.Value),
                          Convert.ToInt32(txtDefaultProduct.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDefaultProduct.Text.Trim()),
                          Convert.ToInt32(hdfPriceList.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceList.Value.Trim()),
                        //Convert.ToInt32(hdfAlloyRate.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAlloyRate.Value.Trim()),to be removed
                        txtShippingDetails.Text, txtRemark.Text, txtCustomerCompany.Text.Trim(), Convert.ToInt32(hdfCustomerStatementNote.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerStatementNote.Value.Trim()),
                        false, Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue),
                       Convert.ToDecimal(RadRating.Value),
                       Convert.ToInt32(cmbDeliveryZone.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryZone.SelectedValue),
                       Convert.ToInt32(hdfReferencePriceList.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferencePriceList.Value.Trim()),
                        //  Convert.ToInt32(CmbShipmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : CmbShipmentType.SelectedValue),
                        //Convert.ToInt32(hdfCustomerAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountDefinationID.Value),
                        //Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value),
                        //Convert.ToInt32(hdfCustomerCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCategoryID.Value),uncomment
                        out Sql_MyDataSet, out SQL_MyDataAdapter);

                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MCustomer_DataSet"] = Sql_MyDataSet;
                    Session["PP_MCustomer_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    set_Link_Button_Information();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    set_Link_Button_Information();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            finally
            {
                objWS_ProductionPlanning = null;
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["PP_MCustomer_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows.Count;
                    int varDeletedCustomerID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows[(int)ViewState["DataSet_RowCounter"]]["CustomerID"].ToString());

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MCustomer_Delete(varDeletedCustomerID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_MCustomer_DataSet"] = Sql_MyDataSet;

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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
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
                if (((varMoveToRecordCounter + 1) <= (Session["PP_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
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
                set_Link_Button_Information();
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
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MCustomer_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_MCustomer_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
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
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        #region imgbutton_onclick
        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnDownLoadInformation_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDownLoadInformationCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerAccountGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerAccountGroupCode_TextChanged(sender, e);
        }
        protected void imgbtnCustomerGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerGroup_TextChanged(sender, e);
        }
        protected void imgbtnParentCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnCustomerAreacode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerAreacode_TextChanged(sender, e);
        }
        protected void imgbtnTeethNumberingSystem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTeethNumberingSystemCode_TextChanged(sender, e);
        }
        protected void imgbtnQC_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtQCCode_TextChanged(sender, e);
        }
        /// no software subcomponent
        protected void imgbtnJobPreference_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobPreference__TextChanged(sender, e);
        }
        protected void imgbtnPayTerm_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTermCode_TextChanged(sender, e);
        }
        protected void imgbtnCustomerStatementNote_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerStatementNoteCode_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }
        protected void imgbtnEmergencyGroupTCDCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmergencyGroupTCDCode_TextChanged(sender, e);
        }
        protected void imgbtnPriceList_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPriceListCode_TextChanged(sender, e);
        }
        protected void imgbtnReferencePriceList_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferencePriceListCode_TextChanged(sender, e);
        }
        //imgbtnAddressClass,tax

        protected void imgbtnProduct_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDefaultProduct_TextChanged(sender, e);
        }


        #endregion

        #region textchanged-----left

        protected void txtDefaultProduct_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtDefaultProduct.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultProduct.ID, out My_DataRow);
            hdfDefaultProduct.Value = My_DataRow["ID"].ToString();
            txtDefaultProduct.Text = My_DataRow["Code"].ToString();
            txtProductDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultProduct);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDownLoadInformationCode);
            }

        }
        protected void txtCredit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) != 0)
            {
                DataRow My_DataRow;
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, txtCreditcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCreditcode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerCredit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", txtCreditcode.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue), true);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, txtCreditcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCreditcode.ID, out My_DataRow);

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, txtCreditcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCreditcode.ID, out My_DataRow, 0, txtCreditcode.ID, false, false, BL_Common.Common.Enum_SituationID.Two);

                hdfCreditID.Value = My_DataRow["ID"].ToString();
                txtCreditcode.Text = My_DataRow["Code"].ToString();
                txtCredit.Text = My_DataRow["Description"].ToString();
                hdfCreditlimit.Value = My_DataRow["Creditlimit"].ToString();
                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditcode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            }
        }

        protected void imgbtncredit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCredit_TextChanged(sender, e);
        }

        protected void txtPayTermCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow);
            hdfPayTerm.Value = My_DataRow["ID"].ToString();
            txtPayTermCode.Text = My_DataRow["Code"].ToString();
            txtPayTermDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtCustomerStatementNoteCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerStatementNote, txtCustomerStatementNoteCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerStatementNoteCode.ID, out My_DataRow);
            hdfCustomerStatementNote.Value = My_DataRow["ID"].ToString();
            txtCustomerStatementNoteCode.Text = My_DataRow["Code"].ToString();
            txtCustomerStatementNoteDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerStatementNoteCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTeethNumberingSystemCode);
            }
            ViewState["ImageButtonClicked"] = false;

        }
        //done..checking left
        protected void txtPriceListCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) != 0)
            {
                if (cmbNatureOfBusiness.SelectedValue != "0")
                {
                    DataRow My_DataRow;

                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, 
                    (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, txtPriceListCode.Text.Trim(), false,
                    Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceListCode.ID, out My_DataRow,
                    BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtPriceListCode.Text.Trim(), 
                    Convert.ToByte(cmbCurrency.SelectedValue), objLogin_Information.NullDate, 0, 0, 
                    BL_Common.Common.Enum_Auto_PP_PriceListType.Dental_Lab);

                    hdfPriceList.Value = My_DataRow["ParentPriceListID"].ToString();
                    txtPriceListCode.Text = My_DataRow["Code"].ToString();
                    txtPriceListDescription.Text = My_DataRow["Description"].ToString();

                    if (My_DataRow["Description"].ToString() == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferencePriceListCode);
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                else
                {
                    ajxmngr.Alert("Please Select Nature of business.");
                    txtPriceListCode.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
                }
            }
            else
            {
                ajxmngr.Alert("Please Select Currency.");
                txtPriceListCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            }
        }
        //done left checking

        //rupesh


        protected void txtReferencePriceListCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbCurrency.SelectedValue) != 0)
            {
                if (cmbNatureOfBusiness.SelectedValue != "0")
                {
                    DataRow My_DataRow;
                    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, txtReferencePriceListCode.Text.Trim(), false,
                        Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferencePriceListCode.ID, out My_DataRow,
                        BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtReferencePriceListCode.Text.Trim(), Convert.ToByte(cmbCurrency.SelectedValue), objLogin_Information.NullDate, 0, 0,
                        BL_Common.Common.Enum_Auto_PP_PriceListType.Dental_Lab);
                    hdfReferencePriceList.Value = My_DataRow["ParentPriceListID"].ToString();
                    txtReferencePriceListCode.Text = My_DataRow["Code"].ToString();
                    txtReferencePriceListDescription.Text = My_DataRow["Description"].ToString();

                    if (My_DataRow["Description"].ToString() == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferencePriceListCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditcode);
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                else
                {
                    ajxmngr.Alert("Please Select Nature of business.");
                    txtReferencePriceListCode.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
                }
            }
            else
            {

                ajxmngr.Alert("Please Select Currency.");
                txtReferencePriceListCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            }
        }
        //rupesh




        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow);
            hdfGroupTCD.Value = My_DataRow["ID"].ToString();
            txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtGroupTCDDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmergencyGroupTCDCode);
            }
            ViewState["ImageButtonClicked"] = false;

        }
        //done left checking
        protected void txtEmergencyGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtEmergencyGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmergencyGroupTCDCode.ID, out My_DataRow);
            hdfEmergencyGroupTCDID.Value = My_DataRow["ID"].ToString();
            txtEmergencyGroupTCDCode.Text = My_DataRow["Code"].ToString();
            txtEmergencyGroupTCDDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmergencyGroupTCDCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkPrintDeliveryChallan);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtParentCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_ParentNode, txtParentCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentCustomerCode.ID, out My_DataRow,
                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, Convert.ToInt32(hdfCode.Value == "" ? "0" : hdfCode.Value), 0, Convert.ToByte(objLogin_Information.OrganizationLanguageID), Convert.ToByte(objLogin_Information.LoginLanguageID), "", txtParentCustomerCode.Text.Trim(), 0, 0, false, true);
            hdfParentCustomerId.Value = My_DataRow["ID"].ToString();
            txtParentCustomerCode.Text = My_DataRow["Code"].ToString();
            txtParentCustomerDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreacode);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            hdfCode.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerName.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtCustomerGroup_TextChanged(object sender, EventArgs e)
        {

            //DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup, txtCustomerGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerGroupCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtCustomerGroupCode.Text, 0, true);
            //hdfCustomerAccountGroup.Value = My_DataRow["ID"].ToString();
            //txtCustomerAccountGroupCode.Text = My_DataRow["Code"].ToString();
            //txtCustomerAccountGroup.Text = My_DataRow["Description"].ToString();

            //if (My_DataRow["Description"].ToString() == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountGroupCode);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            //}
            //ViewState["ImageButtonClicked"] = false;

        }

        protected void txtDownLoadInformationCode_TextChanged(object sender, EventArgs e)
        {

            try
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation, txtDownLoadInformationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDownLoadInformationCode.ID, out My_DataRow);
                ViewState["ImageButtonClicked"] = false;
                hdfDownLoadInformationID.Value = My_DataRow["ID"].ToString();
                txtDownLoadInformationCode.Text = My_DataRow["Code"].ToString();
                txtDownLoadInformation.Text = My_DataRow["Description"].ToString();

                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsgroupcustomer);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDownLoadInformationCode);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfDownLoadInformationID.Value = "";
                txtDownLoadInformationCode.Text = "";
                txtDownLoadInformation.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDownLoadInformationCode);
            }

        }


        //to be checked not working
        protected void txtTeethNumberingSystemCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MTeethNumberingSystem, txtTeethNumberingSystemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTeethNumberingSystemCode.ID, out My_DataRow);
            hdfTeethNumberingSystem.Value = My_DataRow["ID"].ToString();
            txtTeethNumberingSystemCode.Text = My_DataRow["Code"].ToString();
            txtTeethNumberingSystemDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTeethNumberingSystemCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerWinDate);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        //to be checked not working
        protected void txtCustomerAreacode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerAreacode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerAreacode.ID, out My_DataRow);
            hdfCustomerAreaID.Value = My_DataRow["ID"].ToString();
            txtCustomerAreacode.Text = My_DataRow["Code"].ToString();
            txtCustomerAreadescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreacode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtCustomerAccountGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, txtCustomerAccountGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerAccountGroupCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtCustomerAccountGroupCode.Text.Trim(), 0, false, false, true);
            hdfCustomerAccountGroup.Value = My_DataRow["ID"].ToString();
            txtCustomerAccountGroupCode.Text = My_DataRow["Code"].ToString();
            txtCustomerAccountGroup.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            ViewState["ImageButtonClicked"] = false;

        }


        protected void txtJobPreference__TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MQualityCode, txtQCCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtQCCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, txtJobPreference.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobPreference.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, BL_Common.Common.Enum_Auto_PP_FeedBackType.Doctor_Preference, "", txtJobPreference.Text.Trim(), true);
            hdfJobPreference.Value = My_DataRow["ID"].ToString();
            txtJobPreference.Text = My_DataRow["Code"].ToString();
            txtJobPreferenceDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobPreference);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultProduct);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtQCCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MQualityCode, txtQCCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtQCCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, txtQCCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtQCCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, BL_Common.Common.Enum_Auto_PP_FeedBackType.Quality_Control, "", txtQCCode.Text.Trim(), true);
            hdfQC.Value = My_DataRow["ID"].ToString();
            txtQCCode.Text = My_DataRow["Code"].ToString();
            txtQCDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQCCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobPreference);
            }
            ViewState["ImageButtonClicked"] = false;
        }


        #endregion

        protected void chkOverruleCreditCheck_CheckedChanged(object sender, EventArgs e)
        {
            txtOverruleReason.Text = "";
            if (chkOverruleCreditCheck.Checked == true)
            {
                txtOverruleReason.Enabled = true;
                lblOverruleReason.Font.Bold = true;
                rqfvOverruleReason.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOverruleReason);
            }
            else
            {
                txtOverruleReason.Enabled = false;
                lblOverruleReason.Font.Bold = false;
                rqfvOverruleReason.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkOverruleCreditCheck);
            }
        }

        # region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNatureOfBusiness, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_natureofbusiness, BL_Common.Common.Enum_ComboListType.Clt_Boundid);//Added by Neha
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLanguage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbUploadScanDocBasedOn, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_UploadScanDocBasedOn, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShipmentRate, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MShipmentRateSheet, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryZone, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDeliveryZone, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccount, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true,objLogin_Information.LoginCompanyID);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MCustomerCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPaymentCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MCustomerPaymentCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, CmbShipmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_MShipmentType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGroupCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDefaultOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID,  false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerUserRolePortal, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_CustomerUserRole, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true,0);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomerUserRoleMobileApp, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_CustomerUserRole, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true,1);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDefaultOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, true, false);
        }
        #endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtCustomerCode.Text = ViewState["CustomerCode"].ToString();
                                hdfCode.Value = ViewState["CustomerID"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerCode"];
                            }
                            else
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerCode"];
                            }
                            ViewState["CustomerCode"] = "";
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDownLoadInformationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDownLoadInformationID);
                                            varControlArrayList.Add(txtDownLoadInformationCode);
                                            varControlArrayList.Add(txtDownLoadInformation);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfDownLoadInformationID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsgroupcustomer);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDownLoadInformationCode);
                                            }
                                        }
                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtCustomerAccountDefinationCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfCustomerAccountDefinationID);
                                //            varControlArrayList.Add(txtCustomerAccountDefinationCode);
                                //            varControlArrayList.Add(txtCustomerAccountDefination);
                                //            //varControlArrayList.Add(hdfNumberingSystemID);
                                //            //varControlArrayList.Add(txtNumberingType);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfCustomerAccountDefinationID.Value == "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
                                //            }
                                //            else
                                //            {

                                //            }

                                //        }
                                //    }
                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerGroupID);
                                            varControlArrayList.Add(txtCustomerGroupCode);
                                            varControlArrayList.Add(txtCustomerGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCategoryCode);
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerCategoryID);
                                            varControlArrayList.Add(txtCustomerCategoryCode);
                                            varControlArrayList.Add(txtCustomerCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerCategoryID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCategoryCode);
                                            }
                                            else
                                            {
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDefaultProduct.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDefaultProduct);
                                            varControlArrayList.Add(txtDefaultProduct);
                                            varControlArrayList.Add(txtProductDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfDefaultProduct.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDownLoadInformationCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultProduct);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerContactProfileCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerContactProfileID);
                                            varControlArrayList.Add(txtCustomerContactProfileCode);
                                            varControlArrayList.Add(txtCustomerContactProfile);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfCustomerContactProfileID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerContactProfileCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerContactProfileCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanycode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanycode);
                                            varControlArrayList.Add(txtCompany);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDefaultOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(varControlArrayList[0].ToString()), objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, false, true);
                                                GetCompanyOUBind(Convert.ToInt32(hdfCompanyID.Value));
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerCredit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCreditcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCreditID);
                                            varControlArrayList.Add(txtCreditcode);
                                            varControlArrayList.Add(txtCredit);
                                            varControlArrayList.Add(hdfCreditlimit);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            // BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            //ViewState["Search_From_TextChange"] = true;
                                            if (hdfCreditID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditcode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {//
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCode);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerName);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if ((txtCustomerCode.Text != "") && (txtCustomerName.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBDCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBDID);
                                            varControlArrayList.Add(txtBDCode);
                                            varControlArrayList.Add(txtBDDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfBDID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBDCode);
                                            }
                                            else
                                            {
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerAccountGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerAccountGroup);
                                            varControlArrayList.Add(txtCustomerAccountGroupCode);
                                            varControlArrayList.Add(txtCustomerAccountGroup);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerAccountGroup.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountGroupCode);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea://
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerAreacode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerAreaID);
                                            varControlArrayList.Add(txtCustomerAreacode);
                                            varControlArrayList.Add(txtCustomerAreadescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerAreaID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreacode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm://
                                    {
                                        if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPayTerm);
                                            varControlArrayList.Add(txtPayTermCode);
                                            varControlArrayList.Add(txtPayTermDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPayTerm.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerStatementNote://
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerStatementNoteCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerStatementNote);
                                            varControlArrayList.Add(txtCustomerStatementNoteCode);
                                            varControlArrayList.Add(txtCustomerStatementNoteDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerStatementNote.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTeethNumberingSystemCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerStatementNoteCode);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGroupTCD);
                                            varControlArrayList.Add(txtGroupTCDCode);
                                            varControlArrayList.Add(txtGroupTCDDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfGroupTCD.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmergencyGroupTCDCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtEmergencyGroupTCDCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmergencyGroupTCDID);
                                            varControlArrayList.Add(txtEmergencyGroupTCDCode);
                                            varControlArrayList.Add(txtEmergencyGroupTCDDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfEmergencyGroupTCDID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerStatementNoteCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmergencyGroupTCDCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPriceListCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPriceList);
                                            varControlArrayList.Add(txtPriceListCode);
                                            varControlArrayList.Add(txtPriceListDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfPriceList.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferencePriceListCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtReferencePriceListCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReferencePriceList);
                                            varControlArrayList.Add(txtReferencePriceListCode);
                                            varControlArrayList.Add(txtReferencePriceListDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfPriceList.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditcode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferencePriceListCode);
                                            }
                                        }



                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProspect:
                                    {
                                        if (varSearchComponent[2].ToString() == txtProspectCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfProspectID);
                                            varControlArrayList.Add(txtProspectCode);
                                            varControlArrayList.Add(txtProspect);
                                            // varControlArrayList.Add(txtCustomerCode);
                                            // varControlArrayList.Add(txtCustomerName);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (hdfProspectID.Value != "")
                                            {
                                                txtCustomerCode.Text = txtProspectCode.Text;
                                                txtCustomerName.Text = txtProspect.Text;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProspectCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_ParentNode:
                                    {
                                        if (varSearchComponent[2].ToString() == txtParentCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentCustomerId);
                                            varControlArrayList.Add(txtParentCustomerCode);
                                            varControlArrayList.Add(txtParentCustomerDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfParentCustomerId.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreacode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback://
                                    {
                                        if (varSearchComponent[2].ToString() == txtQCCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfQC);
                                            varControlArrayList.Add(txtQCCode);
                                            varControlArrayList.Add(txtQCDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfQC.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobPreference);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQCCode);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtJobPreference.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobPreference);
                                            varControlArrayList.Add(txtJobPreference);
                                            varControlArrayList.Add(txtJobPreferenceDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfJobPreference.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultProduct);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobPreference);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MTeethNumberingSystem://
                                    {
                                        if (varSearchComponent[2].ToString() == txtTeethNumberingSystemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfTeethNumberingSystem);
                                            varControlArrayList.Add(txtTeethNumberingSystemCode);
                                            varControlArrayList.Add(txtTeethNumberingSystemDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfTeethNumberingSystem.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerWinDate);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTeethNumberingSystemCode);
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

        protected void Set_Company(int ID)
        {
            if (chkIsgroupcustomer.Checked == true)
            {
                lblCompany.Font.Bold = true;
                rqfvCompany.Enabled = true;
                txtCompanycode.ReadOnly = false;
                imgbtnCompany.Enabled = true;
                cmbGroupCustomer.Enabled = false;
                cmbGroupCustomer.SelectedValue = "0";
                lblCompanyOU.Font.Bold = true;
                cmdCompanyOU.Enabled = true;
            }
            else
            {
                lblCompany.Font.Bold = false;
                rqfvCompany.Enabled = false;
                txtCompanycode.ReadOnly = true;
                txtCompanycode.Text = "";
                txtCompany.Text = "";
                hdfCompanyID.Value = "";
                imgbtnCompany.Enabled = false;
                if (ID == 0)
                {
                    cmbGroupCustomer.SelectedValue = "0";
                }
                cmbGroupCustomer.Enabled = true;
                lblCompanyOU.Font.Bold = false; 
                cmdCompanyOU.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmdCompanyOU.Enabled = false;
            }
        }

        protected void chkIsgroupcustomer_CheckedChanged(object sender, EventArgs e)
        {
            Set_Company(0);
            if (chkIsgroupcustomer.Checked == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGroupCustomer);
            }
        }

        protected void chkQCSet_CheckedChanged(object sender, EventArgs e)
        {
            SetControls();
            if (chkQCSet.Checked == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtQCCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobPreference);
            }
        }

        protected void SetControls()
        {
            if (chkQCSet.Checked == true)
            {
                chkQCSet.Font.Bold = true;
                txtQCCode.Enabled = true;
                rqfvQCCode.Enabled = true;
                imgbtnQC.Enabled = true;
                txtPreferedEmailID.Enabled = true;
                revEmailAddress.Enabled = true;
            }
            else
            {
                chkQCSet.Font.Bold = false;
                txtQCCode.Enabled = false;
                txtQCCode.Text = "";
                txtQCDescription.Text = "";
                hdfQC.Value = "";
                txtPreferedEmailID.Text = "";
                rqfvQCCode.Enabled = false;
                imgbtnQC.Enabled = false;
                txtPreferedEmailID.Enabled = false;
                revEmailAddress.Enabled = false;
            }

            if (lblBooksID.Text == "")
            {
                btnResync.Visible = false;
            }
            else
            {
                btnResync.Visible = true;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }



        protected void chkRateFix_CheckedChanged(object sender, EventArgs e)
        {
            chkRateFix_Function(true);
        }

        private void chkRateFix_Function(bool varSetFocus)
        {
            if (chkRateFix.Checked == true)
            {
                txtRatePerShipment.Enabled = true;
                rqfvRatePerShipment.Enabled = true;
                cmbShipmentRate.Enabled = false;
                rqfvShipmentRate.Enabled = false;
                cmbShipmentRate.SelectedValue = "0";
                if (varSetFocus == true)
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRatePerShipment);
            }
            else
            {
                txtRatePerShipment.Enabled = false;
                rqfvRatePerShipment.Enabled = false;
                cmbShipmentRate.Enabled = true;
                rqfvShipmentRate.Enabled = true;
                txtRatePerShipment.Text = "";
                if (varSetFocus == true)
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbShipmentRate);
            }
        }

        protected void chkShippingChargeApply_CheckedChanged(object sender, EventArgs e)
        {
            chkShippingChargeApply_Function(true);
        }

        private void chkShippingChargeApply_Function(bool varSetFocus)
        {
            if (chkShippingChargeApply.Checked == true)
            {
                chkRateFix.Enabled = true;
                chkRateFix_Function(varSetFocus);
                // if (varSetFocus == true)
                //   BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkRateFix);
            }
            else
            {
                txtRatePerShipment.Enabled = false;
                cmbShipmentRate.Enabled = false;
                chkRateFix.Enabled = false;

                rqfvRatePerShipment.Enabled = false;
                rqfvShipmentRate.Enabled = false;

                txtRatePerShipment.Text = "";
                cmbShipmentRate.SelectedValue = "0";
                chkRateFix.Checked = false;
                if (varSetFocus == true)
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkConvenienceFeeApply);
            }
        }

        protected void chkConvenienceFeeApply_CheckedChanged(object sender, EventArgs e)
        {
            chkConvenienceFeeApply_Function(true);
        }
        private void chkConvenienceFeeApply_Function(bool varSetFocus)
        {
            if (chkConvenienceFeeApply.Checked == true)
            {
                txtConvenienceFee.Enabled = true;
                txtConvenienceFeeCriteria.Enabled = true;
                rqfvConvenienceFee.Enabled = true;
                rqfvConvenienceFeeCriteria.Enabled = true;
                if (varSetFocus == true)
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtConvenienceFee);
            }
            else
            {
                txtConvenienceFee.Enabled = false;
                txtConvenienceFeeCriteria.Enabled = false;
                rqfvConvenienceFee.Enabled = false;
                rqfvConvenienceFeeCriteria.Enabled = false;
                txtConvenienceFee.Text = "";
                txtConvenienceFeeCriteria.Text = "";
                if (varSetFocus == true)
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkConvenienceFeeApply);
            }
        }

        //protected void txtCustomerAccountDefinationCode_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        DataRow My_DataRow;
        //        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, txtCustomerAccountDefinationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerAccountDefinationCode.ID, out My_DataRow,
        //            0, txtCustomerAccountDefinationCode.Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);

        //        hdfCustomerAccountDefinationID.Value = My_DataRow["ID"].ToString();
        //        txtCustomerAccountDefinationCode.Text = My_DataRow["Code"].ToString();
        //        txtCustomerAccountDefination.Text = My_DataRow["Description"].ToString();
        //        //hdfNumberingSystemID.Value = My_DataRow["NumberingsystemID"].ToString();
        //        //txtNumberingType.Text = My_DataRow["Numberingsystem"].ToString();

        //        if (My_DataRow["ID"].ToString() == "")
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
        //        }
        //        else
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        //        }
        //        ViewState["ImageButtonClicked"] = false;
        //        //if (hdfNumberingSystemID.Value == "" && hdfCustomerAccountDefinationID.Value != "")
        //        //{
        //        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
        //        //}
        //        //else if (hdfNumberingSystemID.Value != "")
        //        //{
        //        //    if (Convert.ToInt32(My_DataRow["NumberingsystemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["NumberingsystemID"]) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
        //        //    {
        //        //        lblCustomerCode.Font.Bold = true;
        //        //        lblCustomerCode.Font.Italic = true;
        //        //        ViewState["AutomaticNumberingSystem"] = false;
        //        //       // rqfvCustomerCode.Enabled = true;
        //        //    }
        //        //    else
        //        //    {
        //        //        lblCustomerCode.Font.Bold = false;
        //        //        lblCustomerCode.Font.Italic = false;
        //        //        ViewState["AutomaticNumberingSystem"] = true;
        //        //        //rqfvCustomerCode.Enabled = false;
        //        //    }
        //        //}
        //        //else
        //        //{
        //        //    lblCustomerCode.Font.Bold = true;
        //        //    lblCustomerCode.Font.Italic = true;
        //        //    ViewState["AutomaticNumberingSystem"] = false;
        //        //    //rqfvCustomerCode.Enabled = true;
        //        //}
        //    }
        //    catch
        //    {
        //        hdfCustomerAccountDefinationID.Value = "";
        //        txtCustomerAccountDefinationCode.Text = "";
        //        txtCustomerAccountDefination.Text = "";
        //        //hdfNumberingSystemID.Value = "";
        //        //txtNumberingType.Text = "";
        //    }

        //}

        protected void imgbtnCustomerAccountDefination_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            // txtCustomerAccountDefinationCode_TextChanged(sender, e);
        }

        protected void txtCustomerGroupCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, txtCustomerGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerGroupCode.ID, out My_DataRow);
                //txtCustomerGroupCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Two);


                hdfCustomerGroupID.Value = My_DataRow["ID"].ToString();
                txtCustomerGroupCode.Text = My_DataRow["Code"].ToString();
                txtCustomerGroup.Text = My_DataRow["Description"].ToString();
                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCategoryCode);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfCustomerGroupID.Value = "";
                txtCustomerGroupCode.Text = "";
                txtCustomerGroup.Text = "";
            }
        }

        protected void imgbtnCustomerGroup_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerGroupCode_TextChanged(sender, e);
        }

        protected void txtCustomerCategoryCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory, txtCustomerCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCategoryCode.ID, out My_DataRow);
                //txtCustomerCategoryCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.Two);

                hdfCustomerCategoryID.Value = My_DataRow["ID"].ToString();
                txtCustomerCategoryCode.Text = My_DataRow["Code"].ToString();
                txtCustomerCategory.Text = My_DataRow["Description"].ToString();
                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCategoryCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfCustomerCategoryID.Value = "";
                txtCustomerCategoryCode.Text = "";
                txtCustomerCategory.Text = "";
            }
        }

        protected void imgbtnCustomerCategory_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCategoryCode_TextChanged(sender, e);
        }

        private void setNatureOfBusiness(bool varClearControl)
        {
            if (varClearControl)
            {
                txtPriceListCode.Text = "";
                txtPriceListDescription.Text = "";
                hdfPriceList.Value = "";

                txtReferencePriceListCode.Text = "";
                txtReferencePriceListDescription.Text = "";
                hdfReferencePriceList.Value = "";


                cmbUploadScanDocBasedOn.SelectedValue = "";
                hdfTeethNumberingSystem.Value = "";
                txtTeethNumberingSystemCode.Text = "";
                txtTeethNumberingSystemDescription.Text = "";
            }
            //RequiredFieldValidator rf = new RequiredFieldValidator();
            if (Convert.ToByte(cmbNatureOfBusiness.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_PriceListType.Dental_Lab))
            {
                //tblNOB.Visible = true;
                //tblNOB.Enabled = true;

                rqfvTeethNumberingSystem.Visible = true;
                rqfvUploadScanDocBasedOn.Visible = true;
                lblUploadScanDocBasedOn.Font.Bold = true;
                lblTeethNumberingSystemCode.Font.Bold = true;
            }
            else
            {
                //tblNOB.Visible = false;
                //tblNOB.Enabled = false;

                rqfvTeethNumberingSystem.Visible = false;
                rqfvUploadScanDocBasedOn.Visible = false;

                lblUploadScanDocBasedOn.Font.Bold = false;
                lblTeethNumberingSystemCode.Font.Bold = false;
            }
        }

        protected void cmbNatureOfBusiness_SelectedIndexChanged(object sender, EventArgs e)
        {
            setNatureOfBusiness(true);

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        }

        protected void txtBDCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtBDCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBDCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfBDID.Value = My_DataRow["ID"].ToString();
            txtBDCode.Text = My_DataRow["Code"].ToString();
            txtBDDescription.Text = My_DataRow["Description"].ToString();
            if (hdfBDID.Value != "")
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBDCode);
            }


        }

        protected void imgbtnBD_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBDCode_TextChanged(sender, e);
        }

        protected void ClearFields()
        {
            if (cmbSource.SelectedValue != "0")
            {
                if (cmbSource.SelectedValue == "4")//Representative
                {
                    lblBD.Visible = true;
                    lblBD.Text = "B.D.E";
                    imgbtnBD.Visible = true;
                    txtBDDescription.Visible = true;
                    txtBDCode.Visible = true;
                    txtReference.Text = "";
                    cmbEvents.SelectedValue = "0";
                    txtReference.Visible = false;
                    cmbEvents.Visible = false;
                }
                else if (cmbSource.SelectedValue == "6")//Call Lead
                {
                    lblBD.Visible = true;
                    lblBD.Text = "Executive";
                    txtBDCode.Visible = true;
                    imgbtnBD.Visible = true;
                    txtBDDescription.Visible = true;
                    txtReference.Text = "";
                    cmbEvents.SelectedValue = "0";

                    txtReference.Visible = false;
                    cmbEvents.Visible = false;

                }
                else if (cmbSource.SelectedValue == "5")//Reference
                {
                    txtReference.Visible = true;
                    lblBD.Visible = true;
                    lblBD.Text = "Reference";
                    cmbEvents.SelectedValue = "0";
                    hdfBDID.Value = "0";
                    txtBDCode.Text = "";
                    txtBDDescription.Text = "";

                    txtBDCode.Visible = false;
                    imgbtnBD.Visible = false;
                    txtBDDescription.Visible = false;
                    cmbEvents.Visible = false;

                }
                else if (cmbSource.SelectedValue == "7" || cmbSource.SelectedValue == "3" || cmbSource.SelectedValue == "2")//Events, campaign, Dental Show
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbEvents, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.pp_MEvents, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt32(cmbSource.SelectedValue));

                    lblBD.Visible = true;
                    lblBD.Text = "Events";
                    cmbEvents.Visible = true;
                    txtReference.Text = "";
                    hdfBDID.Value = "0";
                    txtBDCode.Text = "";
                    txtBDDescription.Text = "";

                    txtBDCode.Visible = false;
                    imgbtnBD.Visible = false;
                    txtBDDescription.Visible = false;
                    txtReference.Visible = false;

                }
                else
                {
                    cmbEvents.Visible = false;
                    lblBD.Visible = false;
                    txtBDCode.Visible = false;
                    imgbtnBD.Visible = false;
                    txtBDDescription.Visible = false;
                    txtReference.Visible = false;

                    txtReference.Text = "";
                    cmbEvents.SelectedValue = "0";
                    hdfBDID.Value = "0";
                    txtBDCode.Text = "";
                    txtBDDescription.Text = "";
                }
            }
            else
            {
                cmbEvents.Visible = false;
                lblBD.Visible = false;
                txtBDCode.Visible = false;
                imgbtnBD.Visible = false;
                txtBDDescription.Visible = false;
                txtReference.Visible = false;

                txtReference.Text = "";
                cmbEvents.SelectedValue = "0";
                hdfBDID.Value = "0";
                txtBDCode.Text = "";
                txtBDDescription.Text = "";
            }
        }

        protected void cmbSource_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            ClearFields();
        }
        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            hdfPriceList.Value = "";
            txtPriceListCode.Text = "";
            txtPriceListDescription.Text = "";
            hdfReferencePriceList.Value = "";
            txtReferencePriceListCode.Text = "";
            txtReferencePriceListDescription.Text = "";
        }
        protected void RadRating_Rate(object sender, EventArgs e) //added by VivEk
        {
            //ViewState["varRating"]= Convert.ToDecimal(RadRating.Value);
            RadRating rating = (RadRating)sender;
            if (RadRating.Value != 0)
            {
                lblRating.Text = "Current Rating is: " + "<span style='color:Red'>" + RadRating.Value.ToString() + "</span>";
            }
            else
            {
                lblRating.Text = "Rating";
            }

        }
        protected void btnclearRating_Click(object sender, EventArgs e) //added by VivEk
        {
            RadRating.Value = 0;
            lblRating.Text = "Rating";
        }

        protected void txtPreferedEmailID_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Email_Validation_API(txtPreferedEmailID.Text.Trim(), objLogin_Information.MailBoxLayerApiKey) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPreferedEmailID);
                ajxmngr.Alert("Please Enter Valid Email ID : " + txtPreferedEmailID.Text);
                txtPreferedEmailID.Text = "";
                return;
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerWinDate);
            }


        }

        protected void btnPrintPOD_Click(object sender, EventArgs e)
        {
            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                ReportDocument myReportDocument_PL = new ReportDocument();
                myReportDocument_PL.Load(Server.MapPath(@"~/Reports1/rpt_Customer_PriceList.rpt"));

                if (objWS_ProductionPlanning.Show_RPT_PP_Customer_PL(Session, this, myReportDocument_PL, Convert.ToInt32(ViewState["CustomerID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return;
                }
                objWS_ProductionPlanning.Dispose();
            }
            catch (Exception ss)
            {
                ajxmngr.Alert(ss.Message);
            }
        }

        protected void btnPasswordVerification_Click(object sender, EventArgs e) 
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                txt_Password.Text = "";
                tltpPasswordVerification.Show();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txt_Password);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void btnSubmitPassword_Click(object sender, EventArgs e)
        {
            if (txt_Password.Text == HiddenPassword.Value)
            {
                int varCustomerID = Convert.ToInt32(ViewState["CustomerID"]);
                string varCustomerCode = txtCustomerCode.Text.Trim(), varCustomerDescription = txtCustomerName.Text.Trim();
                ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), "Javascript", "javascript:Open_CreditCardAndeChecks(" + varCustomerID+",'" + varCustomerCode+"','"+ varCustomerDescription+"'); ", true);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txt_Password);
                ajxmngr.Alert("Please Enter Correct Password");
                txt_Password.Text = "";
                tltpPasswordVerification.Show();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txt_Password);
                return;
            }
        }
       
        protected void btnAttached_Click(object sender, EventArgs e)
            {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning(); 
                if (fuBtnUpload.HasFile == true)
                {
                    string varFileExt = System.IO.Path.GetExtension(fuBtnUpload.FileName);
                    if (varFileExt.ToLower() == ".xls" || varFileExt.ToLower() == ".xlsx")
                    {
                        string strFileName = fuBtnUpload.FileName;
                        string strFileType = varFileExt;
                        string strNewPath = string.Empty;

                        if (varFileExt.ToLower() == ".xls")
                        {
                            if (strFileName.Remove(strFileName.LastIndexOf("."), 4) != "DeactivateCustomer")
                            {
                                ajxmngr.Alert("File name is not same as dowloaded file name.");
                                fuBtnUpload.Attributes.Clear();
                            return;
                            }
                        }

                        if (varFileExt.ToLower() == ".xlsx")
                        {
                            if (strFileName.Remove(strFileName.LastIndexOf("."), 5) != "DeactivateCustomer")
                            {
                                ajxmngr.Alert("File name is not same as dowloaded file name.");
                            fuBtnUpload.Attributes.Clear();
                            return;
                            }
                        }

                        if (varFileExt.ToLower() == ".xls")
                        {
                            strFileType = ".xls";//".xlsx";
                            strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xls";// ".xlsx";
                            fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                            strNewPath = Server.MapPath("~/Import/" + strFileName);
                        }
                        else if (varFileExt.ToLower() == ".xlsx")
                        {
                            strFileType = ".xlsx";//".xlsx";
                            strFileName = strFileName.Remove(strFileName.LastIndexOf("."), 4) + ".xlsx";// ".xlsx";
                            fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                            strNewPath = Server.MapPath("~/Import/" + strFileName);
                        }
                        else
                        {
                            fuBtnUpload.SaveAs(Server.MapPath("~/Import/" + strFileName));
                            strNewPath = Server.MapPath("~/Import/" + strFileName);
                        }
                        ViewState["strFileType"] = strFileType;
                        ViewState["strNewPath"] = strNewPath;

                    int varError_Number = objWS_ProductionPlanning.PP_MCustomer_DeactiveCustomerFromExcelFile(strFileType, strNewPath);
                    if (varError_Number == 0)
                    {
                        ajxmngr.Alert("Excel File Data update successfully");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else
                    {
                        ajxmngr.Alert("Excel File Data not update successfully");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

                    }
                   
                }
                    else
                    {
                        ajxmngr.Alert("File type should be .xls or .xslx");
                        fuBtnUpload.Attributes.Clear();
                     }
                }

                else
                {
                    ajxmngr.Alert("File not found");
                    fuBtnUpload.Attributes.Clear();
                }
               
        }

        protected void txtEmailID_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] values = txtEmailID.Text.Trim().Split(',');
           
            if (values == null || values.Length == 0 || values[0] == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
                ajxmngr.Alert("Please Enter Email ID ");
                return;
            }else if (values.Count() > 1)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
                ajxmngr.Alert("Only One Email ID Allow ");
                return;
            }
             
            else
            {
                for (int i = 0; i < values.Length; i++)
                {
                    string email = values[i];

                    if (BL_Common.Form_Common_Method.Email_Validation_API(values[i], objLogin_Information.MailBoxLayerApiKey) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
                        ajxmngr.Alert("Please Enter Valid Email ID : " + values[i]);
                        txtEmailID.Text = "";
                        return;
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerUserRolePortal);
                    }

                    //Regex regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                    //Match match = regex.Match(email);
                    //if (!match.Success)
                    //{
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
                    //    ajxmngr.Alert("Please Enter Valid Email ID : " + values[i]);
                    //    txtEmailID.Text = "";
                    //    return;
                    //}

                }
            }
        }

        protected void txtMobileNo_TextChanged(object sender, EventArgs e)
        {
            if(txtMobileNo.Text.Length !=10)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMobileNo);
                ajxmngr.Alert("Please Enter 10 Digit Mobile No : " + txtMobileNo.Text);
                txtMobileNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMobileNo);
                return;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmailID);
        }
        public void CometChat_Login(string UserCode, int FlagID)
        {

            var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Mobile/Cometchat_Login");
            //var client = new RestClient(Convert.ToString("https://localhost:44354/api") + "/Mobile/Cometchat_Login");

            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AlwaysMultipartFormData = true;
            request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + UserCode + "\",\"FlagID\":\"" + FlagID + "\"}");
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);

        }

        protected void chkCreateCustomerUser_CheckedChanged(object sender, EventArgs e)
        {
            if(chkCreateCustomerUser.Checked)
            {
                //lblName.CssClass = lblName.CssClass.Replace("required", "")
                lblCustomerUserRolePortal.Attributes.Add("class", "validation");
                lblCustomerUserRoleMobileApp.Attributes.Add("class", "validation");

                lblEmailID.Attributes.Add("class", "validation");
                lblMobileNO.Attributes.Add("class", "validation");


            }
            else
            {
                txtEmailID.Text = "";
                txtMobileNo.Text = "";
                lblEmailID.Attributes.Remove("class");
                lblMobileNO.Attributes.Remove("class");

                cmbCustomerUserRoleMobileApp.SelectedValue = "0";
                cmbCustomerUserRolePortal.SelectedValue = "0";
                //chkCreateCustomerUser.Enabled = true;
                lblCustomerUserRolePortal.Attributes.Remove("class");
                lblCustomerUserRoleMobileApp.Attributes.Remove("class");
            }

        }


        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SendNewUserCreationMailToUser_Customer
       (
          string UserCode,
          string Password,
          string DisplayName
       )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //for (int i = 0; i < MyDataSet_PortalInformation_Detail.Tables[0].Rows.Count; i++)
            {
                //if ((Convert.ToInt32(MyDataSet_PortalInformation_Detail.Tables[0].Rows[i]["CustomerPortalID"]) == 0) && (Convert.ToBoolean((ViewState["PP_MCustomer_PortalInformation_Detail_DataSet"] as DataSet).Tables[0].Rows[i]["Delete"]) == false))
                {

                    string ToEmailID = txtEmailID.Text.Trim();

                    string varBody = "";

                    string varPortalURL = "", varRegards = "", varWelcomeMsg = "", varCSRNo = "";
                    varRegards = "<tr><td> Illusion Dental </td></tr></table>";

                    varWelcomeMsg = "<tr><td style='font-weight:bold;'>WELCOME to Illusion Dental App Program.</td></tr>";
                    if (objLogin_Information.LoginCompany == "Laxmi Dental Exports Pvt. Ltd.")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }
                    else if (objLogin_Information.LoginCompany == "Laxmi Dental Lab USA Inc")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }
                    else if (objLogin_Information.LoginCompany == "Illusion")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                    }
                    else if (objLogin_Information.LoginCompany == "Solitaire Smile Dental Studio LLC")
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion App from App store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }
                    else
                    {
                        varPortalURL = "<tr><td> 1. Download the Illusion Dental App from your app store/Play store.</a></td></tr>";
                        varCSRNo = "8087465527/7506864671";
                    }

                    varBody = "<table><tr><td>Dear " + DisplayName + ", </td></tr>" +
                      "<tr><td><br/></td></tr>                 " +
                      //"<tr><td style='font-weight:bold;'>WELCOME to Laxmi Dental Online Program.</td></tr>" +
                      varWelcomeMsg +
                      "<tr><td>Tracking your or to access your account just got easier!</td></tr>" +
                      "<tr><td><br/></td></tr>                 " +
                      "<tr><td style='font-weight:bold;'>Below is the info for getting started with the new Illusion App:</td></tr>                 " +
                      //"<tr><td> <a href='http://customerportal.laxmidental.com' 'target=_blank' >1. Click at: customerportal.laxmidental.com</a></td></tr>" +
                      varPortalURL +

                      "<tr><td>2. Enter User Id: " + UserCode + " and Password: " + Password + "  and click on Login</td></tr>                 " +
                      "<tr><td>3. Once you get the access, please change the password. You are now ready to start.</td></tr>                 " +

                      "<tr><td><br/></td></tr>                 " +
                        "<tr><td>If you have any other questions, please call customer service: " + varCSRNo + "</td></tr>                 " +
                          "<tr><td>We look forward to working for you.</td></tr>                 " +
                          "<tr><td><br/></td></tr>                 " +
                            "<tr><td>Sincerely,</td></tr>                 " +
                             //"<tr><td>Laxmi Dental</td></tr></table>";
                             varRegards;





                    BL_Common.EmailTransactionDTO objEmailTransactionDTO = new BL_Common.EmailTransactionDTO();
                    objEmailTransactionDTO.EmailAttachmentsID = Guid.Empty;
                    objEmailTransactionDTO.EmailFrom = objLogin_Information.LaxmiDentalEmailID;
                    objEmailTransactionDTO.EmailFromName = objLogin_Information.LoginCompany;
                    objEmailTransactionDTO.EmailCC = ToEmailID;
                    objEmailTransactionDTO.EmailBcc = "";
                    //objEmailTransactionDTO.EmailTo = ToEmailID;
                    objEmailTransactionDTO.Subject = "Customer Portal Login created.";
                    objEmailTransactionDTO.MessageText = varBody;
                    objEmailTransactionDTO.ScheduledOn = objLogin_Information.ServerDate;
                    objEmailTransactionDTO.CreatedBy = objLogin_Information.LoginUser;
                    objEmailTransactionDTO.Status = 0;//0:Not Sent; 1: Sent
                    objEmailTransactionDTO.EmailTypeID = 6; // Portal Login Mail
                    objEmailTransactionDTO.SituationCode = 3061; // customer portal info
                    objEmailTransactionDTO.OrganisationUnitID = objLogin_Information.LoginOrganizationUnitID;
                    objEmailTransactionDTO.SituationDescription = "Portal Login";
                    objEmailTransactionDTO.TransactionNumber = DisplayName;//txtCustomerCode.Text.Trim();
                    objEmailTransactionDTO.CustomerID = 0;//Convert.ToInt32(hdfCustomerID.Value);
                    objEmailTransactionDTO.BranchID = 0;
                    objEmailTransactionDTO.JobEntryNo = Convert.ToString("");
                    objEmailTransactionDTO.DoctorID = Convert.ToInt32(0);

                    BL_Common.Form_Common_Method.Save_EmailTransaction(objEmailTransactionDTO, null);
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }

        protected void GetCompanyOUBind(int CompanyID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmdCompanyOU, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, 
                objLogin_Information.LoginLanguageID, CompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, false, true);
        }

        protected void btnResync_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                long ZohoID = lblBooksID.Text == "" ? 0 : Convert.ToInt64(lblBooksID.Text);
                int CustomerID = Convert.ToInt32(ViewState["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerID"]);
                int CustomerBranchID = Convert.ToInt32(ViewState["CustomerBranchID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerBranchID"]);            
                int OUID = Convert.ToInt32(cmbDefaultOU.SelectedValue);
                if (ZohoID != 0)
                {
                    var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Zoho/UpdateContact");
                    client.Timeout = -1;
                    var request = new RestRequest(Method.POST);
                    request.AddHeader("postman-token", "6c934297-79cb-766a-0bc2-bd1ce60840f6");
                    request.AddHeader("cache-control", "no-cache");
                    request.AddHeader("Content-Type", "application/json");
                    var body = @"{""CustomerID"":" + CustomerID + "," +
                        @"""CustomerBranchID"":" + CustomerBranchID + "," +
                        @"""OUID"":" + OUID + "," +
                        @"""ZohoID"":" + ZohoID + @"}";
                    request.AddParameter("application/json", body, ParameterType.RequestBody);
                    IRestResponse response = client.Execute(request);
                    //dynamic json = JsonConvert.DeserializeObject(response.Content);

                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        dynamic json = JsonConvert.DeserializeObject(response.Content);

                        if (json != null && json.message != null && json.message.ToString() == "Error")
                        {
                            string errorDetail = json.data != null ? json.data.ToString() : "Unknown error";
                            ajxmngr.Alert("Sync failed: " + errorDetail);
                        }
                        else
                        {
                            ajxmngr.Alert("Customer re-synced successfully");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return;
            }

        }
    }
}
