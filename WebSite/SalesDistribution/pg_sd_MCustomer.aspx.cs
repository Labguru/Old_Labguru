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

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_MCustomer : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD_MCustomer = 0;
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        BL_Common.Login_Information objLogin_Information;
        //WS_DentaSoft.WS_Reports objWS_Report;
        //WS_MetaCube.WS_General objWS_General;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCustomerCustomerAccountDefinationCode.ErrorMessage = (ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCustomerGroup.ErrorMessage = (ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvCustomerCode.ErrorMessage = (ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCustomerdesc.ErrorMessage = (ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvLanguage.ErrorMessage = (ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvNatureOfBusiness.ErrorMessage = (ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCompany.ErrorMessage = (ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                btnPrint.Enabled = Convert.ToBoolean((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report]["Hasprivilege"]);
                Set_Navigate_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["SD_MCustomer_DataSet"] == null ? null : (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Form_CustomerGroupExists()
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            if (objWS_SalesDistribution.Check_GroupCustomer_Exists_ForCompany(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(Convert.ToString(ViewState["CustomerID"]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerID"])) == true)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        }

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            try
            {
                //$$ Compulsary Field Check When Tab Exist 
                //if (hdfCustomerAccountDefinationID.Value == "")
                //{
                //    ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                //{
                //    if (txtCustomerCode.Text == "")
                //    {
                //        ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //if (txtCustomer.Text == "")
                //{
                //    ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (hdfCustomerGroupID.Value == "")
                //{
                //    ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (cmbCustomerType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCustomerType);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (cmbLanguage.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (cmbNatureOfBusiness.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //$$ Compulsary Field Check When Tab Exist 
          
                if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    bool varRetValue = false;
                    varRetValue = objWS_SalesDistribution.Check_Customer_IsMapped(Convert.ToInt32(ViewState["CustomerID"]));

                    if (varRetValue == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }
                else
                {
                    if (chkIsgroupcustomer.Checked == true)
                    {
                        if (Check_Form_CustomerGroupExists() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                        {
                            if (Convert.ToBoolean(objWS_SalesDistribution.Check_Customer_Group_Company_Valid(Convert.ToInt32(ViewState["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerID"]), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value))) == false)
                            {
                                ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                    if (dtpCustomerwindate.SelectedDate > objLogin_Information.ServerDate)
                    {
                        ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerwindate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (Convert.ToBoolean(objWS_SalesDistribution.Check_Customer_CRNumber_UK(Convert.ToInt32(ViewState["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerID"]), txtCRNumber.Text)) == true)
                    {
                        ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCRNumber);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                    //{
                    //    if (Convert.ToInt32(hdfCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCodeID.Value) == Convert.ToInt32(hdfParentCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerID.Value))
                    //    {
                    //        ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //    }
                    //}

                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)] as DataSet);
                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer), Convert.ToInt32(ViewState["CustomerID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)] = SQL_MyDataSet_MultiLanguage_Information;

                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                txtCustomerAccountDefinationCode.ReadOnly = true;
                imgbtnCustomerAccountDefination.Enabled = false;

                ViewState["CustomerID"] = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();

                hdfCodeID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                hdfCustomerAccountDefinationID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationID"].ToString();
                txtCustomerAccountDefinationCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationCode"].ToString();
                txtCustomerAccountDefination.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefination"].ToString();
                hdfNumberingSystemID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustAccGrNumberingsystemID"].ToString();
                txtNumberingType.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustAccGrNumberingsystem"].ToString();

                hdfCustomerGroupID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupID"].ToString();
                txtCustomerGroupCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupCode"].ToString();
                txtCustomerGroup.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroup"].ToString();

                hdfCustomerCategoryID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategoryID"].ToString();
                txtCustomerCategoryCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategoryCode"].ToString();
                txtCustomerCategory.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategory"].ToString();

                if (((ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerWinDate"]).ToString() == DBNull.Value.ToString())
                {
                    dtpCustomerwindate.SelectedDate = null;
                }
                else
                {
                    dtpCustomerwindate.SelectedDate = Convert.ToDateTime((ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerWinDate"]);
                }

                hdfCRMAccountID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["crmAccountID"].ToString();
                hdfCRMAccountreferanceID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["crmAccountReferenceID"].ToString();
                txtCRMaccountcode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["crmAccountCode"].ToString();
                txtCRMaccount.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["crmAccount"].ToString();

                txtCustomerCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtCustomer.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtCRNumber.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CRNumber"].ToString();

                //cmbCustomerType.SelectedValue = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["customertypeid"].ToString();
                cmbLanguage.SelectedValue = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerLanguageID"].ToString();
                cmbNatureOfBusiness.SelectedValue = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["NatureOfBusinessID"].ToString();
                //hdfPayTermID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                //txtPayTermCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PayTermCode"].ToString();
                //txtPayTerm.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PayTerm"].ToString();
                //hdfGroupTCDID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                //txtGroupTCDCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                //txtGroupTCD.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();
                //hdfPriceListID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PriceListID"].ToString();
                //txtPriceListCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PriceListCode"].ToString();
                //txtPriceList.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PriceList"].ToString();


                chkIsgroupcustomer.Checked = Convert.ToBoolean((ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["IsGroupCustomer"]);
                hdfCompanyID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanycode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Company"].ToString();

                hdfAssetLocationID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["AssetLocationID"].ToString();
                txtAssetLocationCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["AssetLocationCode"].ToString();
                txtAssetLocation.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["AssetLocation"].ToString();

                hdfCostCenterID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CostCenterID"].ToString();
                txtCostCenterCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CostCenterCode"].ToString();
                txtCostCenter.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CostCenter"].ToString();

                txtRemark.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                //chkIsPrimary.Enabled = Convert.ToBoolean((ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["IsPrimary"]);
                txtParentCustomer.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomer"].ToString();
                txtParentCustomerCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomerCode"].ToString();
                hdfParentCustomerID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomerID"].ToString();

                txtSupplierCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["SupplierCode"].ToString();
                txtSupplier.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Supplier"].ToString();
                hdfSupplierCodeID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString(); ;

                //SetControls();
                txtCreditTermCode.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditTermCode"].ToString();
                txtCreditTerm.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditTerm"].ToString();
                hdfCreditTermID.Value = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditTermID"].ToString();
                txtCreditLimit.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditLimit"].ToString());

                txtCreditUsed.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditUsed"].ToString());
                txtCreditCurrency.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditCurrency"].ToString();
                if (hdfParentCustomerID.Value == "" || hdfParentCustomerID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    chkUseParentCreditTermAsBoundry.Enabled = false;
                }
                else
                {
                    chkUseParentCreditTermAsBoundry.Enabled = true;
                }
                chkUseParentCreditTermAsBoundry.Checked = Convert.ToBoolean((ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["UseParentCreditTermAsBoundry"]);
                ActivateRelatedButtonsDocument();
                Set_Company();
                enablecontrol();
                lblCreatedBy.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows.Count.ToString());

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)] = null;
                //Set_MultiLanguage_Attribute();

                ActivateRelatedButtons();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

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

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (ViewState["SD_MCustomer_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationID"] = Convert.ToInt32(hdfCustomerAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountDefinationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefinationCode"] = txtCustomerAccountDefinationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerAccountDefination"] = txtCustomerAccountDefination.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustAccGrNumberingsystemID"] = hdfNumberingSystemID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["crmAccountID"] = hdfCRMAccountID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["crmAccountReferenceID"] = hdfCRMAccountreferanceID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["crmAccountCode"] = txtCRMaccountcode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["crmAccount"] = txtCRMaccount.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupID"] = hdfCustomerGroupID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroupCode"] = txtCustomerGroupCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerGroup"] = txtCustomerGroup.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategoryID"] = hdfCustomerCategoryID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategoryCode"] = txtCustomerCategoryCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerCategory"] = txtCustomerCategory.Text.Trim();

                if (dtpCustomerwindate.SelectedDate == null) //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerWinDate"] == null) // || dtpCustomerwindate.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerWinDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerWinDate"] = dtpCustomerwindate.SelectedDate;
                }

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Code"] = txtCustomerCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Description"] = txtCustomer.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CRNumber"] = txtCRNumber.Text;

                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerTypeID"] = Convert.ToInt32(cmbCustomerType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerLanguageID"] = Convert.ToInt32(cmbLanguage.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["NatureOfBusinessID"] = Convert.ToInt32(cmbNatureOfBusiness.SelectedValue);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PayTermCode"] = txtPayTermCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PayTerm"] = txtPayTerm.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCDCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PriceListID"] = Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PriceListCode"] = txtPriceListCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["PriceList"] = txtPriceList.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["IsGroupCustomer"] = chkIsgroupcustomer.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyID"] = (hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanycode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["AssetLocationID"] = (hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["AssetLocationCode"] = txtAssetLocationCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["AssetLocation"] = txtAssetLocation.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CostCenterID"] = Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CostCenterCode"] = txtCostCenterCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CostCenter"] = txtCostCenter.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();


                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["IsPrimary"] = chkIsPrimary.Enabled;
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomerID"] = Convert.ToInt32(hdfParentCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerID.Value);

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomerCode"] = txtParentCustomerCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["ParentCustomer"] = txtParentCustomer.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["SupplierID"] = Convert.ToInt32(hdfSupplierCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCodeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["SupplierCode"] = txtSupplierCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Supplier"] = txtSupplier.Text.Trim();

                //SetControls();

                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditTermID"] = Convert.ToInt32(hdfCreditTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditTermID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditTermCode"] = txtCreditTermCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditTerm"] = txtCreditTerm.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditLimit"] = Convert.ToDecimal(txtCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtCreditLimit.Text.Trim()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditUsed"] = Convert.ToDecimal(txtCreditUsed.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtCreditUsed.Text.Trim()));
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CreditCurrency"] = txtCreditCurrency.Text;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["SD_MCustomer_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        private void enablecontrol()
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                chkIsgroupcustomer.Enabled = false;
                txtCompanycode.ReadOnly = true;
                imgbtnCompany.Enabled = false;
            }
            else
            {
                chkIsgroupcustomer.Enabled = true;

            }
        }

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {

                txtCustomerAccountDefinationCode.ReadOnly = false;
                imgbtnCustomerAccountDefination.Enabled = true;
                ViewState["CustomerID"] = 0;
                hdfCustomerAccountDefinationID.Value = "";
                txtCustomerAccountDefinationCode.Text = "";
                txtCustomerAccountDefination.Text = "";
                hdfNumberingSystemID.Value = "";
                txtNumberingType.Text = "";

                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                hdfCodeID.Value = "";

                txtCRNumber.Text = "";
                hdfCRMAccountID.Value = "";
                hdfCRMAccountreferanceID.Value = "";
                txtCRMaccountcode.Text = "";
                txtCRMaccount.Text = "";

                hdfCustomerCategoryID.Value = "";
                txtCustomerCategoryCode.Text = "";
                txtCustomerCategory.Text = "";

                hdfCustomerGroupID.Value = "";
                txtCustomerGroupCode.Text = "";
                txtCustomerGroup.Text = "";
                dtpCustomerwindate.SelectedDate = null;

                txtSupplier.Text = "";
                txtSupplierCode.Text = "";
                hdfSupplierCodeID.Value = "";

                txtParentCustomer.Text = "";
                txtParentCustomerCode.Text = "";
                hdfParentCustomerID.Value = "";

                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                //cmbCustomerType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbLanguage.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbNatureOfBusiness.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                chkIsgroupcustomer.Checked = false;

                hdfCompanyID.Value = "";
                txtCompanycode.Text = "";
                txtCompany.Text = "";

                hdfAssetLocationID.Value = "";
                txtAssetLocationCode.Text = "";
                txtAssetLocation.Text = "";

                hdfCostCenterID.Value = "";
                txtCostCenterCode.Text = "";
                txtCostCenter.Text = "";

                txtRemark.Text = "";

                hdfCreditTermID.Value = "";
                txtCreditTermCode.Text = "";
                txtCreditTerm.Text = "";
                txtCreditLimit.Text = "";
                txtCreditUsed.Text = "";
                txtCreditCurrency.Text = "";
                chkUseParentCreditTermAsBoundry.Enabled = false;
                chkUseParentCreditTermAsBoundry.Checked = false;

                //SetControls();

                Session["SD_MCustomer_DataAdapter"] = null;
                ViewState["SD_MCustomer_DataSet"] = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                Set_Company();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)] = null;
                //Set_MultiLanguage_Attribute();
                ActivateRelatedButtonsDocument();
                set_Link_Button_Information();
                enablecontrol();
                //rtsHeader.SelectedIndex = 0;
                //rdmulpageHeader.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region ActivateRelatedButtons
        private void ActivateRelatedButtons()
        {
            //lnkbtnBranchInformation.Attributes.Add("OnClick", "Open_Customer_BranchInformation('" + hdfCodeID.Value + "','" + txtCustomerCode.Text + "','" + txtCustomer.Text + "')");
            lnkbtnBranchInformation.Attributes.Add("OnClick", "Open_Customer_BranchInformation(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomer.Text).Replace("'", "\\'") + "')");
            lnkbtnAccountingInfo.Attributes.Add("OnClick", "Open_Customer_AccountInfo('" + hdfCodeID.Value + "','" + Server.UrlEncode(txtCustomerCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomer.Text).Replace("'", "\\'") + "')");
            lnkbtnCompanyPortalInfo.Attributes.Add("OnClick", "Open_Customer_PortalInfo(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomer.Text).Replace("'", "\\'") + "')");
            lnkbtnOpeningBalanceDocument.Attributes.Add("OnClick", "Open_OpeningBalanceDocument('" + hdfCodeID.Value + "','" + Server.UrlEncode(txtCustomerCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomer.Text).Replace("'", "\\'") + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) + "')");
            //lnkbtnCompanyPortalInfo.Attributes.Add("OnClick", "Open_Customer_PortalInfo('" + hdfCodeID.Value + "','" + txtCustomerCode.Text + "','" + txtCustomer.Text + "')");
            lnkbtnAvailiblityRule.Attributes.Add("OnClick", "Open_Common_AvailiblityRule(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomer.Text).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) + ")");
            //lnkbtnCompanyLevel.Attributes.Add("OnClick", "Open_Item_CompanyConfigurationWindow('" + hdfCodeID.Value + "','" + txtCustomerCode.Text + "','" + txtCustomer.Text + "')");
            lnkbtnSalesmanmapping.Attributes.Add("OnClick", "Open_Customer_SalesManMapping(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomer.Text).Replace("'", "\\'") + "')");
            lnkbtnCustomerCreditConfig.Attributes.Add("OnClick", "Open_Customer_CreditConfiguration(" + Convert.ToInt32(ViewState["CustomerID"]) + " ,'" + Server.UrlEncode(txtCustomerCode.Text).Replace("'", "\\'") + "','" + Server.UrlEncode(txtCustomer.Text).Replace("'", "\\'") + "','" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtCreditLimit.Text) + "')");   
        }

        private void DeActivateRelatedButtons()
        {
            lnkbtnAccountingInfo.Attributes.Remove("Onclick");
            lnkbtnAvailiblityRule.Attributes.Remove("Onclick");
            lnkbtnBranchInformation.Attributes.Remove("Onclick");
            //lnkbtnCompanyLevel.Attributes.Remove("Onclick");
            lnkbtnCompanyPortalInfo.Attributes.Remove("Onclick");
            lnkbtnOpeningBalanceDocument.Attributes.Remove("Onclick");
            //lnkbtnBlockingCustomerAccount.Attributes.Remove("Onclick");
            //lnkbtnInsuranceInformation.Attributes.Remove("Onclick");
            lnkbtnSalesmanmapping.Attributes.Remove("Onclick");
            lnkbtnCustomerCreditConfig.Attributes.Remove("Onclick");
        }

        #endregion

        #region set Link Button

        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                lnkbtnAccountingInfo.Enabled = true;
                lnkbtnAvailiblityRule.Enabled = true;
                //lnkbtnBlockingCustomerAccount.Enabled = true;
                lnkbtnBranchInformation.Enabled = true;
                //lnkbtnCompanyLevel.Enabled = true;
                lnkbtnCompanyPortalInfo.Enabled = true;
                //lnkbtnInsuranceInformation.Enabled = true;
                lnkbtnOpeningBalanceDocument.Enabled = true;
                lnkbtnSalesmanmapping.Enabled = true;

                if (Convert.ToDouble(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtCreditLimit.Text)) > 0)
                {
                    lnkbtnCustomerCreditConfig.Enabled = true;
                }
                else
                {
                    lnkbtnCustomerCreditConfig.Enabled = false;
                }
            }
            else
            {
                DeActivateRelatedButtons();
                lnkbtnAccountingInfo.Enabled = false;
                lnkbtnAvailiblityRule.Enabled = false;
                //lnkbtnBlockingCustomerAccount.Enabled = false;
                lnkbtnBranchInformation.Enabled = false;
                //lnkbtnCompanyLevel.Enabled = false;
                lnkbtnCompanyPortalInfo.Enabled = false;
                //lnkbtnInsuranceInformation.Enabled = false;
                lnkbtnOpeningBalanceDocument.Enabled = false;
                lnkbtnSalesmanmapping.Enabled = false;
                lnkbtnCustomerCreditConfig.Enabled = false;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLanguage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language, BL_Common.Common.Enum_ComboListType.Clt_Boundid, true, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNatureOfBusiness, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_natureofbusiness, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbCustomerType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_customertype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, (byte)objLogin_Information.LoginLanguageID, false);
            cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtParentCustomerCode, txtParentCustomerCode.ID, imgbtnParentCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, txtCustomerAccountDefinationCode, txtCustomerAccountDefinationCode.ID, imgbtnCustomerAccountDefination.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.CRM, BL_Common.Common.Enum_SoftwareSubComponent.CRM_MAccount, txtCRMaccountcode, txtCRMaccountcode.ID, imgbtnCRMaccountcode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerGroup, txtCustomerGroupCode, txtCustomerGroupCode.ID, imgbtnCustomerGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerCategory, txtCustomerCategoryCode, txtCustomerCategoryCode.ID, imgbtnCustomerCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, txtCreditTermCode, txtCreditTermCode.ID, imgbtnCreditTerm.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode, txtAssetLocationCode.ID, imgbtnAssetLocation.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode, txtCostCenterCode.ID, imgbtnCostCenter.ID, "", 0, "");
        }
        #endregion

        #region Set_Default_Value_In_Controls
        protected void Set_Default_Value_In_Controls()
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbLanguage.SelectedValue = objLogin_Information.LoginLanguageID.ToString();
            //cmbCustomerType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_customertype);
        }
        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) + ",'" + ViewState["CustomerID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) + ",'" + ViewState["CustomerID"].ToString() + "',0,0,true,0);", true);
        }


        protected void Set_Company()
        {
            if (chkIsgroupcustomer.Checked == true)
            {
                lblCompany.Font.Bold = true;
                rqfvCompany.Enabled = true;
                txtCompanycode.ReadOnly = false;
                imgbtnCompany.Enabled = true;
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
            }
        }

        protected void chkIsgroupcustomer_CheckedChanged(object sender, EventArgs e)
        {
            Set_Company();
            if (chkIsgroupcustomer.Checked == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        #region Activate_Related_ButtonsDocument

        private void ActivateRelatedButtonsDocument()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["CustomerID"]) + "','" + Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer + "," + 0 + ")");

                if (hdfAssetLocationID.Value != "" && hdfAssetLocationID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    lnkAssetInformation.Enabled = BL_Common.Form_Common_Method.Check_For_Security(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Assets), objLogin_Information.LoginRoleID, BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report);
                }
                else
                {
                    lnkAssetInformation.Enabled = false;
                }
            }
            else
            {
                lnkAssetInformation.Enabled = false;
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }

        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_MCustomer_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMCustomer);

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["CustomerID"] = 0;
                    ViewState["AutomaticNumberingSystem"] = false;
                    ViewState["ConfirmationPostBack"] = false;

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();



                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Default_Value_In_Controls();
                    //Set_MultiLanguage_Attribute();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    set_Link_Button_Information();
                    ActivateRelatedButtonsDocument();
                    Set_Company();
                    enablecontrol();
                    //SetControls();                       
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                }
            }
        }

        #region Operation Buttons

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            //objWS_Report = new WS_DentaSoft.WS_Reports();
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //ReportDocument myReportDocument = new ReportDocument();
            //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_sd_MCustomer_Details.rpt"));
            //if (objWS_Report.SD_MCustomer_Details(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Login_Company_Wise) ? true : false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            //    return;
            //}

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    string varCustomerCode;
                    int varCustomerID;
                    int varError_Number = 0;

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_SalesDistribution.SD_MCustomer_Update(
                            Convert.ToInt32(ViewState["CustomerID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerID"].ToString()),
                            Convert.ToInt32(hdfCustomerAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountDefinationID.Value),
                            Convert.ToInt32(hdfCRMAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCRMAccountID.Value),
                            Convert.ToInt32(hdfCRMAccountreferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCRMAccountreferanceID.Value),
                            Convert.ToInt32(hdfCustomerGroupID.Value),
                                //Convert.ToByte(cmbCustomerType.SelectedValue),
                            Convert.ToDateTime(dtpCustomerwindate.SelectedDate == null ? objLogin_Information.NullDate : dtpCustomerwindate.SelectedDate),
                            Convert.ToInt32(hdfCustomerCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCategoryID.Value),
                            txtCustomerCode.Text.Trim(),
                            Convert.ToInt32(hdfParentCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerID.Value),
                            Convert.ToInt32(hdfSupplierCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCodeID.Value),
                            txtCustomer.Text.Trim(),
                            txtCRNumber.Text.Trim(),
                            Convert.ToByte(cmbLanguage.SelectedValue),
                            Convert.ToByte(cmbNatureOfBusiness.SelectedValue),
                                //Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value),
                                //Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                //Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value),                            
                            Convert.ToInt32(hdfCreditTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditTermID.Value),
                            chkUseParentCreditTermAsBoundry.Checked,
                            chkIsgroupcustomer.Checked,
                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                            Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                            Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                            txtRemark.Text.Trim(),
                            Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)] as DataSet).Copy())
                            );


                            if (varError_Number == 0)
                            {
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
                                }
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
                            }
                        }
                        else
                        {
                            varError_Number = objWS_SalesDistribution.SD_MCustomer_Insert(
                            Convert.ToInt32(hdfCustomerAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountDefinationID.Value),
                            Convert.ToInt32(hdfNumberingSystemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemID.Value),
                            Convert.ToInt32(hdfCRMAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCRMAccountID.Value),
                            Convert.ToInt32(hdfCRMAccountreferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCRMAccountreferanceID.Value),
                            Convert.ToInt32(hdfCustomerGroupID.Value),
                                //Convert.ToByte(cmbCustomerType.SelectedValue),
                            Convert.ToDateTime(dtpCustomerwindate.SelectedDate == null ? objLogin_Information.NullDate : dtpCustomerwindate.SelectedDate),
                            Convert.ToInt32(hdfCustomerCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCategoryID.Value),
                            txtCustomerCode.Text.Trim(),
                            txtCustomer.Text.Trim(),
                            txtCRNumber.Text.Trim(),
                            Convert.ToInt32(hdfParentCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerID.Value),
                            Convert.ToInt32(hdfSupplierCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCodeID.Value),
                            Convert.ToByte(cmbLanguage.SelectedValue),
                            Convert.ToByte(cmbNatureOfBusiness.SelectedValue),
                                //Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value),
                                //Convert.ToInt32(hdfGroupTCDID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCDID.Value),
                                //Convert.ToInt32(hdfPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPriceListID.Value),                            
                            Convert.ToInt32(hdfCreditTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditTermID.Value),
                            chkUseParentCreditTermAsBoundry.Checked,
                            chkIsgroupcustomer.Checked,
                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                            Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                            Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                            txtRemark.Text.Trim(),
                            Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                            out varCustomerCode, out varCustomerID,
                            ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)] as DataSet).Copy())
                            );

                            if (varError_Number == 0)
                            {
                                ViewState["CustomerCode"] = varCustomerCode;
                                //txtCustomerCode.Text = varCustomerCode;
                                ViewState["CustomerID"] = varCustomerID;
                                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["ConfirmationPostBack"] = true;
                                return;
                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);

                            //if (varError_Number == 0)
                            //{
                            //    Clear_Page_Control();
                            //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCustomerCode;
                            //}
                            //if (varError_Number == 0)
                            //{
                            //    if (varError_Number == 0)
                            //    {
                            //        hdfCodeID.Value = hdfCodeID.ToString();
                            //        ViewState["ScreenInEditMode"] = true;
                            //        ActivateRelatedButtons();
                            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCustomerCode;
                            //    }
                            //    else
                            //    {
                            //        Clear_Page_Control();
                            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCustomerCode;
                            //    }
                            //}


                        }
                    }
                    catch
                    {
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_SalesDistribution = null;
                    }
                }
            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_SalesDistribution.SD_MCustomer_Search(0, 0, 0, 0,
                        objLogin_Information.NullDate, 0, txtCustomerCode.Text.Trim(), "", "", 0, 0,
                        0, 0, 0, 0, 0, 0, "", false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_SalesDistribution.SD_MCustomer_Search(
                    Convert.ToInt32(hdfCustomerAccountDefinationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAccountDefinationID.Value),
                    Convert.ToInt32(hdfCRMAccountID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCRMAccountID.Value),
                    Convert.ToInt32(hdfCRMAccountreferanceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCRMAccountreferanceID.Value),
                    Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value),
                    Convert.ToDateTime(dtpCustomerwindate.SelectedDate == null ? objLogin_Information.NullDate : dtpCustomerwindate.SelectedDate),
                    Convert.ToInt32(hdfCustomerCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCategoryID.Value),
                    txtCustomerCode.Text.Trim(),
                    txtCustomer.Text.Trim(),
                    txtCRNumber.Text.Trim(),
                    Convert.ToInt32(hdfParentCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCustomerID.Value),
                    Convert.ToInt32(hdfSupplierCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCodeID.Value),
                    Convert.ToByte(cmbLanguage.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLanguage.SelectedValue),
                    Convert.ToByte(cmbNatureOfBusiness.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNatureOfBusiness.SelectedValue),
                    Convert.ToInt32(hdfCreditTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditTermID.Value),
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                    Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value),
                    Convert.ToInt32(hdfCostCenterID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCostCenterID.Value),
                    txtRemark.Text.Trim(),
                    chkIsgroupcustomer.Checked,
                    (chkIsgroupcustomer.Checked == true ? false : true),
                    out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["SD_MCustomer_DataSet"] = Sql_MyDataSet;
                    Session["SD_MCustomer_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    //rtsHeader.SelectedIndex = 0;
                    //rdmulpageHeader.SelectedIndex = 0;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    set_Link_Button_Information();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    set_Link_Button_Information();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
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
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Sql_MyDataSet = (ViewState["SD_MCustomer_DataSet"] as DataSet);
                        int varTotalCount = (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows.Count;
                        int varDeletedCustomerID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["CustomerID"]);

                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            varError_Number = objWS_SalesDistribution.SD_MCustomer_Delete(varDeletedCustomerID);

                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["SD_MCustomer_DataSet"] = Sql_MyDataSet;

                                if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                }
                                else
                                {
                                    if (varTotalCount == (Convert.ToInt32(ViewState["DataSet_RowCounter"]) + 1))
                                    {
                                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                    }
                                    Set_Control_Value_From_DataSet();
                                    Set_Navigate_Button();
                                }
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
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
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    Sql_MyDataSet.RejectChanges();
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_MCustomer_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["SD_MCustomer_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MCustomer].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    }

                }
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
                SQL_MyDataAdapter = null;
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
        #endregion

        #region Navigation Buttons
        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();
                set_Link_Button_Information();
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
                Set_Control_Value_From_DataSet();
                set_Link_Button_Information();
                Set_Navigate_Button();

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
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;

                if (((varMoveToRecordCounter + 1) <= (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    set_Link_Button_Information();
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
        }
        #endregion

        #region TextChange

        protected void imgbtnAssetLocation_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetLocationCode_TextChanged(sender, e);
        }

        protected void txtAssetLocationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetLocationCode.ID, out My_DataRow,
                    txtAssetLocationCode.Text.Trim(), 0, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfAssetLocationID.Value = My_DataRow["ID"].ToString();
            txtAssetLocationCode.Text = My_DataRow["Code"].ToString();
            txtAssetLocation.Text = My_DataRow["Description"].ToString();

            if (hdfAssetLocationID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
        }

        protected void imgbtnCostCenter_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCostCenterCode_TextChanged(sender, e);
        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling, (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, txtCostCenterCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCostCenterCode.ID, out My_DataRow,
            //        txtCostCenterCode.Text.Trim(), 0, 0, BL_Common.Common.Enum_SituationID.None);

            //ViewState["ImageButtonClicked"] = false;

            //hdfCostCenterID.Value = My_DataRow["ID"].ToString();
            //txtCostCenterCode.Text = My_DataRow["Code"].ToString();
            //txtCostCenter.Text = My_DataRow["Description"].ToString();

            //if (hdfCostCenterID.Value == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            //}
        }
        protected void txtPayTermCode_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    DataRow My_DataRow;                
            //    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtPayTermCode.Text.Trim());
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtPayTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPayTermCode.ID, out My_DataRow,
            //        BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, txtPayTermCode.Text.Trim(), false, true, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Master);

            //    hdfPayTermID.Value = My_DataRow["ParentPayTermID"].ToString();
            //    txtPayTermCode.Text = My_DataRow["Code"].ToString();
            //    txtPayTerm.Text = My_DataRow["Description"].ToString();
            //    if (My_DataRow["ID"].ToString() == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            //    }
            //    ViewState["ImageButtonClicked"] = false;
            //}
            //catch
            //{
            //    hdfPayTermID.Value = "";
            //    txtPayTermCode.Text = "";
            //    txtPayTerm.Text = "";
            //}  



        }

        protected void txtCreditTermCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                //if (Convert.ToByte(cmbCurrency.SelectedValue) != 0)
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm, txtCreditTermCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCreditTermCode.ID, out My_DataRow,
                        txtCreditTermCode.Text.Trim(), 0, BL_Common.Common.Enum_Auto_fi_acc_CreditType.Customer, BL_Common.Common.Enum_SituationID.None);
                    //txtCreditTermCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);

                    hdfCreditTermID.Value = My_DataRow["ID"].ToString();
                    txtCreditTermCode.Text = My_DataRow["Code"].ToString();
                    txtCreditTerm.Text = My_DataRow["Description"].ToString();
                    txtCreditLimit.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, My_DataRow["CreditLimit"].ToString());
                    txtCreditUsed.Text = My_DataRow["CreditUsed"].ToString();
                    txtCreditCurrency.Text = My_DataRow["CreditCurrency"].ToString();

                    txtCreditLimit.Text = txtCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, txtCreditLimit.Text);
                    txtCreditUsed.Text = txtCreditUsed.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, txtCreditUsed.Text);

                    if (My_DataRow["ID"].ToString() == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditTermCode);
                    }
                    else
                    {
                        if (chkUseParentCreditTermAsBoundry.Enabled == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkUseParentCreditTermAsBoundry);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                        }
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                //else
                //{
                //    ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                //    hdfCreditTermID.Value = "";
                //    txtCreditTermCode.Text = "";
                //    txtCreditTerm.Text = "";
                //    txtCreditLimit.Text = "";
                //    txtCreditUsed.Text = "";
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                //}
            }
            catch
            {
                hdfCreditTermID.Value = "";
                txtCreditTermCode.Text = "";
                txtCreditTerm.Text = "";
                txtCreditLimit.Text = "";
                txtCreditUsed.Text = "";
            }
        }

        protected void txtPriceListCode_TextChanged(object sender, EventArgs e)
        {
            //if(Convert.ToByte(cmbCurrency.SelectedValue) != 0)
            //{
            //    DataRow My_DataRow;

            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPriceListCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPriceListCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, txtPriceListCode.Text.Trim(), objLogin_Information.NullDate, 0, 0, Convert.ToByte(cmbCurrency.SelectedValue), (byte)BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, 0, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Master);
            //    hdfPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
            //    txtPriceListCode.Text = My_DataRow["Code"].ToString();
            //    txtPriceList.Text = My_DataRow["Description"].ToString();
            //    if (My_DataRow["ID"].ToString() == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditTermCode);
            //    }
            //    ViewState["ImageButtonClicked"] = false;
            //}
            //else
            //{
            //    ajxmngr.Alert((ViewState["SD_MCustomer_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
            //    hdfPriceListID.Value = "";
            //    txtPriceListCode.Text = "";
            //    txtPriceList.Text = "";
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
            //}  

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

        protected void txtCRMaccountcode_TextChanged(object sender, EventArgs e)
        {
            try
            {

                //DataRow My_DataRow;
                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.CRM, (short)BL_Common.Common.Enum_SoftwareSubComponent.CRM_MAccount, txtCRMaccountcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCRMaccountcode.ID, out My_DataRow);
                ////BL_Common.Common.Enum_SoftwareSubComponent.CRM_MAccount, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.RoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtCRMaccountcode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                //hdfCRMAccountID.Value = My_DataRow["ID"].ToString();
                //txtCRMaccountcode.Text = My_DataRow["Code"].ToString();
                //txtCRMaccount.Text = My_DataRow["Description"].ToString();
                //hdfCRMAccountreferanceID.Value = My_DataRow["ReferenceID"].ToString();
                //if (My_DataRow["ID"].ToString() == "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCRMaccountcode);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //}
                //ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                //hdfCRMAccountID.Value = "";
                //txtCRMaccountcode.Text = "";
                //txtCRMaccount.Text = "";
            }


        }

        protected void txtGroupTCDCode_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    DataRow My_DataRow;
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCDCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCDCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtGroupTCDCode.Text.Trim(), false, false, true);
            //    hdfGroupTCDID.Value = My_DataRow["ID"].ToString();
            //    txtGroupTCDCode.Text = My_DataRow["Code"].ToString();
            //    txtGroupTCD.Text = My_DataRow["Description"].ToString();
            //    if (My_DataRow["ID"].ToString() == "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
            //    }
            //    ViewState["ImageButtonClicked"] = false;
            //}
            //catch
            //{
            //    hdfGroupTCDID.Value = "";
            //    txtGroupTCDCode.Text = "";
            //    txtGroupTCD.Text = "";
            //}  


        }

        protected void txtCustomerAccountDefinationCode_TextChanged(object sender, EventArgs e)
        {

            try
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination, txtCustomerAccountDefinationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerAccountDefinationCode.ID, out My_DataRow,
                    0, txtCustomerAccountDefinationCode.Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);

                hdfCustomerAccountDefinationID.Value = My_DataRow["ID"].ToString();
                txtCustomerAccountDefinationCode.Text = My_DataRow["Code"].ToString();
                txtCustomerAccountDefination.Text = My_DataRow["Description"].ToString();
                hdfNumberingSystemID.Value = My_DataRow["NumberingsystemID"].ToString();
                txtNumberingType.Text = My_DataRow["Numberingsystem"].ToString();

                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                ViewState["ImageButtonClicked"] = false;
                if (hdfNumberingSystemID.Value == "" && hdfCustomerAccountDefinationID.Value != "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                }
                else if (hdfNumberingSystemID.Value != "")
                {
                    if (Convert.ToInt32(My_DataRow["NumberingsystemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["NumberingsystemID"]) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                    {
                        lblCustomerCode.Font.Bold = true;
                        lblCustomerCode.Font.Italic = true;
                        ViewState["AutomaticNumberingSystem"] = false;
                        rqfvCustomerCode.Enabled = true;
                    }
                    else
                    {
                        lblCustomerCode.Font.Bold = false;
                        lblCustomerCode.Font.Italic = false;
                        ViewState["AutomaticNumberingSystem"] = true;
                        rqfvCustomerCode.Enabled = false;
                    }
                }
                else
                {
                    lblCustomerCode.Font.Bold = true;
                    lblCustomerCode.Font.Italic = true;
                    ViewState["AutomaticNumberingSystem"] = false;
                    rqfvCustomerCode.Enabled = true;
                }
            }
            catch
            {
                hdfCustomerAccountDefinationID.Value = "";
                txtCustomerAccountDefinationCode.Text = "";
                txtCustomerAccountDefination.Text = "";
                hdfNumberingSystemID.Value = "";
                txtNumberingType.Text = "";
            }

        }

        protected void txtParentCustomerCode_TextChanged(object sender, EventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtParentCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentCustomerCode.ID, out My_DataRow,
                    objLogin_Information.LoginCompanyID, 0, 0, txtParentCustomerCode.Text.Trim(), 0, (Convert.ToInt32(hdfCodeID.Value == "" ? "0" : hdfCodeID.Value)), 0, 0, false, true, BL_Common.Common.Enum_SituationID.Three);
                hdfParentCustomerID.Value = My_DataRow["ID"].ToString();
                txtParentCustomerCode.Text = My_DataRow["Code"].ToString();
                txtParentCustomer.Text = My_DataRow["Description"].ToString();
                if (hdfParentCustomerID.Value != "")
                {
                    chkUseParentCreditTermAsBoundry.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerwindate);
                }
                else
                {
                    chkUseParentCreditTermAsBoundry.Checked = false;
                    chkUseParentCreditTermAsBoundry.Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                }
                ViewState["ImageButtonClicked"] = false;
            }
            catch
            {
                hdfParentCustomerID.Value = "";
                txtParentCustomerCode.Text = "";
                txtParentCustomer.Text = "";
                chkUseParentCreditTermAsBoundry.Checked = false;
                chkUseParentCreditTermAsBoundry.Enabled = false;
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                try
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
                    //objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtCustomerCode.Text.Trim(), 0, 0, false, true, BL_Common.Common.Enum_SituationID.One);


                    if (My_DataRow["Code"].ToString() != "")
                    {
                        txtCustomerCode.Text = My_DataRow["Code"].ToString();
                        ViewState["Search_From_TextChange"] = true;
                        btnSearch_Click(sender, e);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
                    }
                    ViewState["ImageButtonClicked"] = false;
                }
                catch
                {
                    hdfCodeID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomer.Text = "";
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
            }
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow);
                //objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtSupplierCode.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.None);
                hdfSupplierCodeID.Value = My_DataRow["ID"].ToString();
                txtSupplierCode.Text = My_DataRow["Code"].ToString();
                txtSupplier.Text = My_DataRow["Description"].ToString();
                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
                }
                ViewState["ImageButtonClicked"] = false;

            }
            catch
            {
                hdfSupplierCodeID.Value = "";
                txtSupplierCode.Text = "";
                txtSupplier.Text = "";
            }
        }

        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out My_DataRow);
            //0, 0, txtCompanycode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
            }
        }


        #endregion

        #region ImageButton Click // Component Search

        protected void imgbtnCustomerAccountGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerAccountDefinationCode_TextChanged(sender, e);
        }
        protected void imgbtnParentCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnCRMaccountcode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCRMaccountcode_TextChanged(sender, e);
        }
        protected void imgbtnSupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }
        protected void imgbtnCustomerGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerGroupCode_TextChanged(sender, e);
        }
        protected void imgbtnCustomerCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCategoryCode_TextChanged(sender, e);
        }
        protected void imgbtnGroupTCDCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCDCode_TextChanged(sender, e);
        }
        protected void imgbtnPayTermCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPayTermCode_TextChanged(sender, e);
        }
        protected void imgbtnPriceListCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPriceListCode_TextChanged(sender, e);
        }
        protected void imgbtnCreditTermCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCreditTermCode_TextChanged(sender, e);
        }
        //protected void imgbtnSalesPersonCode_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtSalesPersonCode_TextChanged(sender, e);
        //}
        protected void imgbtnCompany_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }

        #endregion

        #region btnrdWinClose Click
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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            string[] varResponse = hdfSoftwareSubComponentID.Value.Split(',');

                            if (Convert.ToBoolean(varResponse[1] == "" ? "false" : varResponse[1]) == true)
                            {
                                txtCustomerCode.Text = ViewState["CustomerCode"].ToString();
                                hdfCodeID.Value = ViewState["CustomerID"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerCode"].ToString();
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["CustomerCode"].ToString();
                            }
                            ViewState["ConfirmationPostBack"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID.ToString(), false);
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer);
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
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtCostCenterCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfCostCenterID);
                                //            varControlArrayList.Add(txtCostCenterCode);
                                //            varControlArrayList.Add(txtCostCenter);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfCostCenterID.Value == "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCostCenterCode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                //            }
                                //        }
                                //    }
                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAssetLocationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAssetLocationID);
                                            varControlArrayList.Add(txtAssetLocationCode);
                                            varControlArrayList.Add(txtAssetLocation);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAssetLocationID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MCustomerGroupAccountDefination:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerAccountDefinationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerAccountDefinationID);
                                            varControlArrayList.Add(txtCustomerAccountDefinationCode);
                                            varControlArrayList.Add(txtCustomerAccountDefination);
                                            varControlArrayList.Add(hdfNumberingSystemID);
                                            varControlArrayList.Add(txtNumberingType);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerAccountDefinationID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAccountDefinationCode);
                                            }
                                            else
                                            {
                                                if (hdfNumberingSystemID.Value == "" && hdfCustomerAccountDefinationID.Value != "")
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                                                }
                                                else if (hdfNumberingSystemID.Value != "")
                                                {
                                                    if (Convert.ToInt32(hdfNumberingSystemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNumberingSystemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                                                    {
                                                        ViewState["AutomaticNumberingSystem"] = false;
                                                        rqfvCustomerCode.Enabled = true;
                                                    }
                                                    else
                                                    {
                                                        ViewState["AutomaticNumberingSystem"] = true;
                                                        rqfvCustomerCode.Enabled = false;
                                                    }
                                                }
                                                else
                                                {
                                                    ViewState["AutomaticNumberingSystem"] = false;
                                                    rqfvCustomerCode.Enabled = true;
                                                }
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Auto_ParentNode:
                                    {
                                        if (varSearchComponent[2].ToString() == txtParentCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentCustomerID);
                                            varControlArrayList.Add(txtParentCustomerCode);
                                            varControlArrayList.Add(txtParentCustomer);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["Search_From_TextChange"] = true;
                                            if (hdfParentCustomerID.Value != "")
                                            {
                                                chkUseParentCreditTermAsBoundry.Enabled = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerwindate);
                                            }
                                            else
                                            {
                                                chkUseParentCreditTermAsBoundry.Checked = false;
                                                chkUseParentCreditTermAsBoundry.Enabled = false;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                                            }

                                        }
                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.CRM_MAccount:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtCRMaccountcode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfCRMAccountID);
                                //            varControlArrayList.Add(hdfCRMAccountreferanceID);
                                //            varControlArrayList.Add(txtCRMaccountcode);
                                //            varControlArrayList.Add(txtCRMaccount);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfCRMAccountID.Value == "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCRMaccountcode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                //            }
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCodeID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCodeID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomer);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtParentCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentCustomerID);
                                            varControlArrayList.Add(txtParentCustomerCode);
                                            varControlArrayList.Add(txtParentCustomer);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["Search_From_TextChange"] = true;
                                            if (hdfParentCustomerID.Value != "")
                                            {
                                                chkUseParentCreditTermAsBoundry.Enabled = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpCustomerwindate);
                                            }
                                            else
                                            {
                                                chkUseParentCreditTermAsBoundry.Checked = false;
                                                chkUseParentCreditTermAsBoundry.Enabled = false;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCustomerCode);
                                            }

                                        }
                                    }
                                    break;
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbLanguage);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierCodeID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSupplierCodeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureOfBusiness);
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

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                                            }
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtPayTermCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfPayTermID);
                                //            varControlArrayList.Add(txtPayTermCode);
                                //            varControlArrayList.Add(txtPayTerm);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Master);
                                //            if (hdfPayTermID.Value == "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPayTermCode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCurrency);
                                //            }

                                //        }
                                //    }
                                //    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtGroupTCDCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfGroupTCDID);
                                //            varControlArrayList.Add(txtGroupTCDCode);
                                //            varControlArrayList.Add(txtGroupTCD);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfGroupTCDID.Value == "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                //            }

                                //        }
                                //    }
                                //    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtPriceListCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfPriceListID);
                                //            varControlArrayList.Add(txtPriceListCode);
                                //            varControlArrayList.Add(txtPriceList);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Master);
                                //            if (hdfPriceListID.Value == "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPriceListCode);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditTermCode);
                                //            }
                                //        }
                                //    }
                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_MCreditterm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCreditTermCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCreditTermID);
                                            varControlArrayList.Add(txtCreditTermCode);
                                            varControlArrayList.Add(txtCreditTerm);
                                            varControlArrayList.Add(txtCreditLimit);
                                            varControlArrayList.Add(txtCreditUsed);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtCreditCurrency);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);

                                            txtCreditLimit.Text = txtCreditLimit.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, txtCreditLimit.Text);
                                            txtCreditUsed.Text = txtCreditUsed.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, txtCreditUsed.Text);

                                            if (hdfCreditTermID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditTermCode);
                                            }
                                            else
                                            {                                                   
                                                if (chkUseParentCreditTermAsBoundry.Enabled == true)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkUseParentCreditTermAsBoundry);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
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
                    break;
            }

        }
        #endregion

        protected void SetControls()
        {

            //            if (chkIsPrimary.Checked == false)
            //          {
            //              txtParentCustomerCode.Enabled = true;
            //              rqfvParentCustomer.Enabled = true;
            //              imgbtnParentCustomer.Enabled = true;

            //          }
            ////          else
            //          {
            //              txtParentCustomerCode.Enabled = false;
            //              txtParentCustomerCode.Text = "";
            //              txtParentCustomer.Text = "";
            //              rqfvParentCustomer.Enabled = false;
            //              imgbtnParentCustomer.Enabled = false;
            //          }
        }

        protected void chkIsPrimary_CheckedChanged(object sender, EventArgs e)
        {
            SetControls();
        }

        protected void btnCompanyLevel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/SalesDistribution/pg_sd_MCustomer_SalesOrganization_Mapping.aspx?ID=16&Code=Cust001&Description=Customer Description&SSCID=" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) + "");
        }

        protected void btnControlInformation_Click(object sender, EventArgs e)
        {
            Response.Redirect("pg_sd_MCustomer_InsuranceInformation.aspx");
        }

        protected void lnkAssetInformation_Clicked(object sender, EventArgs e)
        {
            //objWS_Report = new WS_DentaSoft.WS_Reports();
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //ReportDocument myReportDocument = new ReportDocument();

            //myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_MAsset_Information.rpt"));
            //if (objWS_Report.Asset_Information(Session, this, myReportDocument,
            //        0, "", "",
            //        0, "", "",
            //        Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), "", "",
            //        0, "", "",
            //        0, "",
            //        Convert.ToByte(BL_Common.Common.Enum_Auto_Common_GroupBy.Asset_class), "", 0, "",
            //        objLogin_Information.NullDate, objLogin_Information.NullDate, true
            //       ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkAssetInformation);
            //    return;
            //}

        }

        protected void lnkbtnBlockingCustomerAccount_Click(object sender, EventArgs e)
        {
            //(ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Code"].ToString();
            //ViewState["CustomerID"]
            Response.Redirect("pg_sd_MCustomer_BlockingCustomerInformation.aspx?ModuleID=" + ViewState["CustomerID"].ToString() + "&Code=" + (ViewState["SD_MCustomer_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Code"].ToString() + "");
        }

        protected void btnBranchInformation_Click(object sender, EventArgs e)
        {
            //Response.Redirect("../SalesDistribution/pg_sd_MBranchInformation.aspx");
            Response.Redirect("../SalesDistribution/pg_sd_MBranchInformation.aspx?ModuleID=16" + "&Code=C0M2" + "&Description=Description of S0M2");
        }

        protected void btnOpeningBalanceDocument_Click(object sender, EventArgs e)
        {
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            Response.Redirect("../MaterialManagement/pg_mm_TOpeningBalanceDocument.aspx?ModuleID=" + ((DataSet)ViewState["SD_MCustomer_DataSet"]).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["CustomerID"] +
            "&Code=" + ((DataSet)ViewState["SD_MCustomer_DataSet"]).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Code"] +
            "&Description=" + ((DataSet)ViewState["SD_MCustomer_DataSet"]).Tables[pconstDataSet_Table_SD_MCustomer].Rows[pvarDataSet_RowCounter]["Description"] +
            "&ModuleSoftwareSubcomponentID=" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer);
        }



    }
}
