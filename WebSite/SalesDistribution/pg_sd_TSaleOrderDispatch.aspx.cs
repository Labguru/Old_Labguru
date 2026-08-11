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
using System.Text.RegularExpressions;
using System.IO;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_TSaleOrderDispatch : System.Web.UI.Page
    {



        #region Set_Validator_Message
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_MetaCube.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_TCustomerCreditNoteInvoice = 0;
        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute(short varSSCF)
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch) + ",'" + ViewState["CustomerCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSSCF + "')");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch) + ",'" + ViewState["CustomerCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSSCF + "')");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
           
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            //}

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch) + ",'" + ViewState["CustomerCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #endregion


        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["TSaleOrderDispatch_DataSet"] as DataSet) == null ? null : (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["TSaleOrderDispatch_DataSet"] as DataSet) == null ? null : (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, false);
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                //BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //  BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton, (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                //   BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New1(pnlOperationButton_Top, (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));


                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //  ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                throw ex;
            }
        }

        #endregion
        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                cmbDeliveryMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                DeliveryModeChange();

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationunitID.Value = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationunitcode.Text = "";
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.Items.Clear();
                    cmbNumberingType.Enabled = true;
                    txtOrganizationunitcode.ReadOnly = false;
                    imgbtnOrganizationunit.Enabled = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }
                cmbNumberingType.Enabled = true;
                //*** Screen wise changes
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbNoteType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                
                txtSalesOrderDispatcnNumber.Text = "";
                hdfSaleOrderDispatchID.Value = "0";
                hdfSaleOrderDispatchReferenceID.Value ="0";
                txtInvoiceNo.Text = "";
                hdfInvoiceID.Value = "0";
                hdfInvoiceRefID.Value = "0";
                hdfCustomerID.Value = "0";
                ClearInvoiceINfo();
                dtpEntryDate.SelectedDate = null;
                dtpSaleOrderDispatchDate.SelectedDate = null;
                dtpRefDocDate.SelectedDate = null;
                txtInvoiceNo.Enabled = false;
                imgbtnInvoiceNo.Enabled = false;
                dtpRefDocDate.Enabled = false;
                // lblStatusSet.Text = "";
                // Set_Numbering_System_ViewState();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();

                   
                }
                else
                {
                    
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingDescription.Text = "";
                    hdfCustomerID.Value = "";
                    
                }

                btnAccountEffect.Visible = false;
               // btnAccountEffect_Top.Visible = false;
                //Grid New Code
                ViewState["CustomerCreditNoteID"] = 0;
                
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                //ViewState["Set_Edit_Delete_Column"] = true;
                hdfEffectiveFrom.Value = "";
                hdfEffectiveTo.Value = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";
                txtSalesOrderDispatcnNumber.Enabled = true;
                imgbtnInvoiceChargesNumber.Enabled = true;
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                //dtpEntryDate.SelectedDate = null;
                //dtpSaleOrderDispatchDate.SelectedDate = null;
                dtpCustomerInvoiceDate.SelectedDate = null;
                txtSaleOrderNo.Text = "";
                //dtpStartDate.SelectedDate = null;
                //dtpEndDate.SelectedDate = null;

                
                txtInvoiceNo.Text = "";
                txtReferenceEntryNumber.Text = "";
                txtcustomer.Text = "";
                txtSalesPerson.Text = "";

                txtcustomercode.Text = "";
                txtcustomer.Text = "";
                hdfSalesPersonID.Value = "0";
                txtSalesPersoncode.Text = "";
                txtSalesPerson.Text = "";
                txtSaleOrderNo.Text = "";

                cmbDeliveryMode.SelectedValue = "0";
                Fill_Combo();
                txtOutgoingcourier.Text = "";
                hdfoutgoingcourierid.Value = "0";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";

                txtDeliveryBoyEMPCode.Text = "";
                hdfDeliveryBoyEMPID.Value = "0";
                txtDeliveryBoyEMP.Text = "";
                txtMobileNo.Text = "";


                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                btnAccountEffect_Top.Visible = false;
                btnAccountEffect.Visible = false;
               // btnGetdetail.Enabled = true;
                
                txtInvoiceNo.Enabled = true;
                imgbtnInvoiceNo.Enabled = true;
                dtpRefDocDate.Enabled = true;
                ViewState["StatusID"] = 0;
                //statusChanged();
                // ActivateRelatedButtons();
                if (hdfOrganizationunitID.Value != "")
                {
                    txtInvoiceNo.Enabled = true;
                    imgbtnInvoiceNo.Enabled = true;
                    dtpRefDocDate.Enabled = true;
                }
                else
                {
                    txtInvoiceNo.Enabled = false;
                    imgbtnInvoiceNo.Enabled = false;
                    dtpRefDocDate.Enabled = false;

                }

                Session["TsaleOrder_DataAdapter"] = null;
                ViewState["TSaleOrderDispatch_DataSet"] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch)] = null;
               // Set_Focus_To_Next_Control(txtOrganizationunitcode);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #region Text changed code

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            if (txtRecord_Top.Text != "")
            {
                txtRecord.Text = txtRecord_Top.Text;
            }
            else
            {
                txtRecord_Top.Text = "";
            }
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            if (txtRecord.Text != "")
            {
                txtRecord_Top.Text = txtRecord.Text;
            }
            else
            {
                txtRecord.Text = "";
            }
        }

        #endregion

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);

            
        }
        protected void Set_Combo_Value_OnTextChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfOrganizationunitID.Value != "")
            {
                // *************this code is commented as numbering system for this page will not be dependent on note type....

                //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                //}
                //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
                //{
                //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                //}

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

            }
        }


        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbDeliveryMode.SelectedValue = objLogin_Information.LoginCompanyCode == "IDL" ? Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)) : Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier));
            // cmbCurrency.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            //cmbNoteType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage);

            dtpSaleOrderDispatchDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(dtpNoteDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            //cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
            
            //cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationunitcode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
                txtOrganizationunitcode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();

                }
                else
                {
                    txtNumberingDescription.Text = "";
                    cmbNumberingType.Items.Clear();
                }

            }
            else
            {
                txtOrganizationunitcode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationunitID.Value = "";
                txtOrganizationunitcode.ReadOnly = false;
                imgbtnOrganizationunit.Enabled = true;
            }
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            bool varIsApplicableform = false;
            //if (hdfOrganizationunitID.Value != "")
            //{
            //    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_OU"] = true;
            //    return;
            //}
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationunitcode.ID, out My_DataRow);
            hdfOrganizationunitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationunitcode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            hdfLoginOULegacyCode.Value = My_DataRow["LegacyCode"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationunitID.Value != "")
            {

                txtInvoiceNo.Enabled = true;
                dtpRefDocDate.Enabled = true;
                imgbtnInvoiceNo.Enabled = true;
                ViewState["OrganizationUnit"] = txtOrganizationunitcode.Text;


                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), true);
                varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? "0" : hdfOrganizationunitID.Value));
                if (varIsApplicableform)
                {
                    ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                    hdfOrganizationunitID.Value = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationunitcode.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                    return;
                }
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingDescription.Text = "";
                }
                Set_Numbering_System_ViewState();
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            }

            txtInvoiceNo.Text = "";
            hdfInvoiceID.Value = "0";
            hdfInvoiceRefID.Value = "0";
            hdfCustomerID.Value = "0";
            hdfSalesPersonID.Value = "0";
            dtpRefDocDate.SelectedDate = null;
            ClearInvoiceINfo();

        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, txtSalesOrderDispatcnNumber, txtSalesOrderDispatcnNumber.ID, imgbtnInvoiceChargesNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationunitcode, txtOrganizationunitcode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier, txtOutgoingcourier.ID, imgbtnCourier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyEMPCode, txtDeliveryBoyEMPCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, txtInvoiceNo, txtInvoiceNo.ID, imgbtnInvoiceNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, txtInvoiceNo, txtInvoiceNo.ID, imgbtnInvoiceNo.ID, "", 0, "");
            
        }

        protected void imgbtnInvoiceChargesNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSalesOrderDispatcnNumber_TextChanged(sender, e);
        }

        protected void txtSalesOrderDispatcnNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
           
            DataRow My_DataRow;
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, txtSalesOrderDispatcnNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrderDispatcnNumber.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtSalesOrderDispatcnNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrderDispatcnNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtSalesOrderDispatcnNumber.Text.Trim(), "", 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfSaleOrderDispatchID.Value = My_DataRow["ID"].ToString();
                txtSalesOrderDispatcnNumber.Text = My_DataRow["TransactionNumber"].ToString();
                dtpSaleOrderDispatchDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                ViewState["Search_From_TextChange"] = true;
                if (txtSalesOrderDispatcnNumber.Text != "")
                {
                    btnSearch_Click(sender, e);
                }
                else
                {
                    ajxmngr.Alert("No Record Found.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                }
                
                
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
            }
        }

        protected void imgbtnInvoiceNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInvoiceNo_TextChanged(sender, e);
        }
        protected void txtInvoiceNo_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationunitID.Value == "0" || hdfOrganizationunitID.Value == "")
            {
                ajxmngr.Alert("Please Provide Organization Unit .");
                txtInvoiceNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                return;
            }
           

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtInvoiceNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, Convert.ToInt32(cmbUsageAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsageAccountType.SelectedValue),
            //   objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtInvoiceNo.Text.Trim(), Convert.ToInt32(0), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_SituationID.Thirteen);

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtInvoiceNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, objLogin_Information.OrganizationLanguageID,
            //    0,
            //  objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtInvoiceNo.Text.Trim(), Convert.ToInt32(0), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_SituationID.Thirteen);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, 
                (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, txtInvoiceNo.Text.Trim(), 
                true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow,
                       objLogin_Information.LoginCompanyID,
                       Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                       Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 
                       Convert.ToString((byte)BL_Common.Common.Enum_Common_Status.Authorize), 1, 
                       Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), "", txtInvoiceNo.Text.Trim(), 6);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["TransactionNumber"].ToString() != "")
            {

                txtInvoiceNo.Text = My_DataRow["TransactionNumber"].ToString();
                hdfInvoiceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceRefID.Value = My_DataRow["ReferenceID"].ToString();
                dtpRefDocDate.SelectedDate = Convert.ToDateTime(My_DataRow["Transactiondate"].ToString());
                hdfCustomerID.Value = My_DataRow["CustomerID"].ToString();
                txtcustomercode.Text = My_DataRow["CustomerCode"].ToString();
                txtcustomer.Text = My_DataRow["Customer"].ToString();
                hdfSalesPersonID.Value = My_DataRow["SalesPersonID"].ToString();
                txtSalesPersoncode.Text = My_DataRow["SalePersonCode"].ToString();
                txtSalesPerson.Text = My_DataRow["SalesPerson"].ToString();
                txtSaleOrderNo.Text = My_DataRow["SaleOrderNo"].ToString();                
            }
            else
            {

                ClearInvoiceINfo();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }  
        
            

        }


       
        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                bool varIsApplicableform = false;
                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["StatusID"] = 0;
                    ViewState["cmbDeliveryMode_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCustomerDebitCreditNote);
                    Set_Validator_Error_Message();
                    Fill_Combo();

                    

                    ViewState["StatusID"] = 0;
                    //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    
                    
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    btnAccountEffect_Top.Visible = false;
                    btnAccountEffect.Visible = false;
                    Set_Default_Value_In_Controls();
                    Set_Combo_Value_OnTextChange();
                    DeliveryModeChange();
                    //statusChanged();
                    //ActivateRelatedButtons();
                    
                   // BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountingInformation, null);
                    
                    ViewState["Set_Edit_Delete_Column_Invoice_TCD"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Operation_Button();
                    if (objLogin_Information.LoginOrganizationUnitID != 0)
                    {
                        varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(objLogin_Information.LoginOrganizationUnitID == 0 ? 0 : objLogin_Information.LoginOrganizationUnitID);
                        if (varIsApplicableform)
                        {
                            ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                            hdfOrganizationunitID.Value = "";
                            txtOrganizationUnit.Text = "";
                            txtOrganizationunitcode.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                        }
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);

                   

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtSalesOrderDispatcnNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }

                    if(hdfOrganizationunitID.Value !="")
                    {
                        txtInvoiceNo.Enabled = true;
                        imgbtnInvoiceNo.Enabled = true;
                        dtpRefDocDate.Enabled = true;
                    }
                    else
                    {
                        txtInvoiceNo.Enabled = false;
                        imgbtnInvoiceNo.Enabled = false;
                        dtpRefDocDate.Enabled = false;

                    }
                    

                    // dtpNoteDate_SelectedDateChanged(null, null);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                }
                finally
                {
                    //objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

    
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (RequiredFieldValidation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if(dtpEntryDate.SelectedDate !=null )
                {
                    if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
               

                if (BL_Common.Form_Common_Method.TransactionNumber_Validation(Session, ajxmngr, Convert.ToInt32(txtSalesOrderDispatcnNumber.Text.Trim().Length), Convert.ToInt32(cmbNumberingType.SelectedValue), Convert.ToBoolean(ViewState["ScreenInEditMode"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpSaleOrderDispatchDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleOrderDispatchDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

              

                DateTime RefDocDate = Convert.ToDateTime(dtpRefDocDate.SelectedDate);
                DateTime SaleOrderDispatchDate = Convert.ToDateTime(dtpSaleOrderDispatchDate.SelectedDate);
                if (SaleOrderDispatchDate < RefDocDate)
                {
                    ajxmngr.Alert("Transaction date Date Should not be less than RefDoc  Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleOrderDispatchDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
              
                if(cmbDeliveryMode.SelectedValue=="0" || cmbDeliveryMode.SelectedValue == "")
                {
                    ajxmngr.Alert("Please Select Delivery Mode");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbDeliveryMode.SelectedValue != "0" || cmbDeliveryMode.SelectedValue != "")
                {
                    if (cmbDeliveryMode.Text == "Courier")
                    {
                        if (txtOutgoingCourierAWBNo.Text == "" && txtOutgoingcourier.Text == "")
                        {
                            txtOutgoingcourier.Text = "";
                            ajxmngr.Alert("Please provide Out. courier and Tracking no.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (txtOutgoingCourierAWBNo.Text == "")
                        {
                            txtOutgoingCourierAWBNo.Text = "";
                            ajxmngr.Alert("Please provide Tracking no.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (txtOutgoingcourier.Text == "")
                        {
                            txtOutgoingcourier.Text = "";
                            ajxmngr.Alert("Please provide Out. courier.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                    else if (cmbDeliveryMode.Text == "Delivery Person" && txtDeliveryBoyEMPCode.Text == "")
                    {
                        txtDeliveryBoyEMPCode.Text = "";
                        ajxmngr.Alert("Please provide Delivery person.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

           
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RequiredFieldValidation()
        {
            if (hdfOrganizationunitID.Value == "")
            {
                ajxmngr.Alert("Please Provide Org Unit");
              
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            }
            
            if (cmbNumberingType.SelectedValue == "" || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert("Please Provide Numbering Type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && txtSalesOrderDispatcnNumber.Text == "")
            {
                // ajxmngr.Alert((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                ajxmngr.Alert("Please Provide Transaction  Number");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (dtpSaleOrderDispatchDate.SelectedDate == null)
            {
                // ajxmngr.Alert((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                ajxmngr.Alert("Please Provide Transaction  Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleOrderDispatchDate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }



            if (dtpEntryDate.SelectedDate == null)
            {
                //ajxmngr.Alert((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                ajxmngr.Alert("Please Provide Entry Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LoginUserID == 0)
                {
                    ajxmngr.Alert("Session Expired !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return;
                }

                if(txtMobileNo.Text.Trim().Length !=0 )
                {
                   if(txtMobileNo.Text.Contains("."))
                    {
                        txtMobileNo.Text = "";
                        ajxmngr.Alert("Mobile No. is not valid, Please Enter 10 Digit Mobile No.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMobileNo);
                        return;
                    }
                    if (txtMobileNo.Text.Trim().Length < 10 || txtMobileNo.Text.Trim().Length > 10)
                    {
                        txtMobileNo.Text = "";
                        ajxmngr.Alert("Mobile No. is not valid, Please Enter 10 Digit Mobile No.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMobileNo);
                        return;

                    }
                }
               

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    string varInvoiceChargesTransactionNumber;
                        int varSaleOrderDispatchID;
                        int varInvoiceChargesReferenceID;

                        int varError_Number = 0;
                        try
                        {
                           
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {

                                
                                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                                
                                //*** Screen wise changes for parameters
                                varError_Number = objWS_SalesDistribution.SalesOrderDispatch_Update(
                                    BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch,
                                    Convert.ToInt32(hdfSaleOrderDispatchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrderDispatchID.Value),
                                    Convert.ToInt32(hdfSaleOrderDispatchReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrderDispatchReferenceID.Value),
                                    txtSalesOrderDispatcnNumber.Text.Trim(), Convert.ToDateTime(dtpSaleOrderDispatchDate.SelectedDate == null ? objLogin_Information.NullDate : dtpSaleOrderDispatchDate.SelectedDate),
                                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                    Convert.ToInt32(cmbDeliveryMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryMode.SelectedValue),
                                     Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value),
                                    txtOutgoingCourierAWBNo.Text,
                                    Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyEMPID.Value),
                                     txtMobileNo.Text, objLogin_Information.LoginUserID,
                                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]));

                            if(varError_Number==0)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString());
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);

                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                                }
                                else if (varError_Number == BL_Common.Common.Account_Not_Defined_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AccountInformation_NotProvided_Customer]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                                }
                            }
                                
                          }

                            //$$$ If Screen is in insert mode then insert record
                            else
                            {
                                //*** Screen wise changes for parameters                    
                                varError_Number = objWS_SalesDistribution.SalesOrderDispatch_Insert(
                                    BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, 
                                    Convert.ToByte(objLogin_Information.LoginRoleTypeID),
                                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginReferenceID,
                                    objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                    txtSalesOrderDispatcnNumber.Text.Trim(), Convert.ToDateTime(dtpSaleOrderDispatchDate.SelectedDate == null ? objLogin_Information.NullDate : dtpSaleOrderDispatchDate.SelectedDate),
                                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                        Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale),
                                     Convert.ToInt32(hdfInvoiceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceID.Value),
                                      Convert.ToInt32(hdfInvoiceRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceRefID.Value),
                                       Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                        Convert.ToInt32(hdfSalesPersonID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalesPersonID.Value),
                                        txtSaleOrderNo.Text,
                                      Convert.ToInt32(cmbDeliveryMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryMode.SelectedValue),
                                     Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value),
                                     txtOutgoingCourierAWBNo.Text,
                                     Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyEMPID.Value),
                                     txtMobileNo.Text,
                                      objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                    out varInvoiceChargesTransactionNumber, out varSaleOrderDispatchID, out varInvoiceChargesReferenceID);
                                ViewState["varCustomerInvoiceTransactionNumber"] = varInvoiceChargesTransactionNumber;

                                if (varError_Number == 0)
                                {
                                    //Neha
                                    ViewState["InvoiceNo"] = varInvoiceChargesTransactionNumber;
                                    //  ExporttoDisk(varCustomerInvoiceReferenceID, varCustomerInvoiceID);
                                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                    ViewState["ConfirmationPostBack_Save"] = true;

                                    //Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varInvoiceChargesTransactionNumber;
                                }
                                //$$$ If insert into database is not sucessful
                                else
                                {
                                    //$$$ If Unique Key Violation 
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                    }
                                    else if (varError_Number == BL_Common.Common.Account_Not_Defined_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AccountInformation_NotProvided_Customer]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                    }
                                    //$$$ If Other than Unique Key Violation 
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        finally
                        {
                            objWS_ProductionPlanning.Dispose();
                           // objWS_General.Dispose();

                        }
                    }
                
            }
        }
        protected void btnRefresh_Click(object sender, EventArgs e)
         {
             DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["TsaleOrder_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["TSaleOrderDispatch_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        if (objLogin_Information.LoginCompanyCode == "IDL")
                        {
                            cmbDeliveryMode.SelectedValue = "2";
                        }
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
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
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {

               

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_SalesDistribution.SalesOrderDispatchSearch(
                    
                   BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginRoleTypeID,
                       0,
                        Convert.ToInt16(objLogin_Information.LoginUserID),
                    0,
                    objLogin_Information.LoginReferenceID,
                      0,
                     txtSalesOrderDispatcnNumber.Text.Trim(),
                     objLogin_Information.NullDate,
                      objLogin_Information.NullDate,
                    0,
                     0,
                      0,
                      0,
                    "",
                      0,
                       "",
                        false,
                     objLogin_Information.NullDate,
                     objLogin_Information.NullDate,
                     0,
                       objLogin_Information.NullDate,
                      out Sql_MyDataSet, out SQL_MyDataAdapter

                        );
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_SalesDistribution.SalesOrderDispatchSearch(

                        BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                        Convert.ToInt16(objLogin_Information.LoginUserID),
                    Convert.ToInt32(hdfSaleOrderDispatchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrderDispatchID.Value),
                    objLogin_Information.LoginReferenceID,
                      Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                      txtSalesOrderDispatcnNumber.Text.Trim(),
                      Convert.ToDateTime(dtpSaleOrderDispatchDate.SelectedDate == null ? objLogin_Information.NullDate : dtpSaleOrderDispatchDate.SelectedDate),
                       Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                      Convert.ToInt32(hdfInvoiceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceID.Value),
                      Convert.ToInt32(hdfInvoiceRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceRefID.Value),
                      Convert.ToInt32(cmbDeliveryMode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliveryMode.SelectedValue),
                      Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value),

                      txtOutgoingCourierAWBNo.Text,
                       Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryBoyEMPID.Value),
                        txtMobileNo.Text,
                        false,
                     objLogin_Information.NullDate,
                     objLogin_Information.NullDate,
                     0,
                     Convert.ToDateTime(dtpRefDocDate.SelectedDate == null ? objLogin_Information.NullDate : dtpRefDocDate.SelectedDate),
                      out Sql_MyDataSet, out SQL_MyDataAdapter); ;

                }

               
                      
                     

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["TSaleOrderDispatch_DataSet"] = Sql_MyDataSet;
                    Session["TsaleOrder_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    btnGetdetail.Enabled = false;
                    txtInvoiceNo.Enabled = false;
                    dtpRefDocDate.Enabled = false;
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
            }
            finally
            {
                objWS_ProductionPlanning.Dispose();
                objWS_Finance.Dispose();
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }


        }
        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                lblMessage.Text = ex.Message;
                varReturnVal = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);

            }
            return varReturnVal;
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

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

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["TSaleOrderDispatch_DataSet"];

                    //Sql_MyDataSet = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet);
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count;
                    int varDeletedCustomerChargeInvoiceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["SaleOrderDispatchID"]);
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);
                    //string filName = (string)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["FilePath"];
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {

                        varError_Number = objWS_SalesDistribution.SalesOrderDispatch_Delete(varDeletedCustomerChargeInvoiceID, varDeletedReferenceID);
                        //if (File.Exists(filName))
                        //    File.Delete(filName);
                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["TSaleOrderDispatch_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString();
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString();
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                    Sql_MyDataSet = null;
                }
            }
        }



        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

     
                hdfSaleOrderDispatchID.Value = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["SaleOrderDispatchID"].ToString();
                hdfSaleOrderDispatchReferenceID.Value = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationunitID.Value = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationunitcode.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationunitcode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;

                hdfOUCalendarStartingDate.Value = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                cmbNumberingType.Items.Clear();
                if (Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
                }
                Set_Numbering_System_ViewState();
                txtNumberingDescription.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                cmbNumberingType.SelectedValue = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                cmbNumberingType.Enabled = false;
                
                txtSalesOrderDispatcnNumber.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpSaleOrderDispatchDate.SelectedDate = Convert.ToDateTime((ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]);

                if ((ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["EntryDate"] == DBNull.Value
                    || Convert.ToDateTime((ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["EntryDate"]) ==objLogin_Information.NullDate)
                {
                    dtpEntryDate.SelectedDate = null;
                }
                else
                {
                    dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                }

                lblCreatedBy.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();



                txtInvoiceNo.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["RefDocNumber"].ToString();
                hdfInvoiceID.Value = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfInvoiceRefID.Value = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["RefDocIDReferenceID"].ToString();
                txtcustomer.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
           
              
               
                //hdfCurrencyID.Value= (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                hdfCustomerID.Value = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                
                txtcustomercode.Text=(ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString(); ;
                txtcustomer.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Customer"].ToString(); ;
                hdfSalesPersonID.Value = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["SalePersonID"].ToString();
                txtSalesPersoncode.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["SalesPersonCode"].ToString(); ;
                txtSalesPerson.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["SalesPerson"].ToString(); ;
                txtSaleOrderNo.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["SalesOrderNo"].ToString(); ;
                
                cmbDeliveryMode.SelectedValue= (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["JobDeliveryModeID"].ToString(); 
                //Fill_Combo();
                hdfoutgoingcourierid.Value = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();
                txtOutgoingcourier.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                txtOutgoingdescription.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CourierDesc"].ToString();
                txtOutgoingCourierAWBNo.Text= (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["OutgoingCourierAWBNo"].ToString();

                txtDeliveryBoyEMPCode.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["DeliveryPersonCode"].ToString();
                hdfDeliveryBoyEMPID.Value = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["DeliveryPersonID"].ToString();
                txtDeliveryBoyEMP.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["DeliveryPersonDesc"].ToString();
                txtMobileNo.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["MobileNumber"].ToString();

                dtpRefDocDate.SelectedDate = Convert.ToDateTime((ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["RefDocDate"].ToString());



                DeliveryModeChange();
                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count.ToString();
                btnAccountEffect_Top.Visible = false;
                btnAccountEffect.Visible = false;
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count.ToString();
                
                // objWS_General.Dispose();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["TSaleOrderDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        //Grid New Code
      

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.Items.Count > 0)
            {
                txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                }
            }
        }
        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvtxtOrganizationunitcode.ErrorMessage = "Please Provide Organization Unit";
                rqfvNumberingType.ErrorMessage = "Please Provide Numbering Sysytem";
                //rqfvtxtSalesOrderDispatcnNumber.ErrorMessage= "Please Provide Transaction Number";
                rqfvdtpSaleOrderDispatchDate.ErrorMessage = "Please Provide Transaction Date";
                rqfvcmbRefDocType.ErrorMessage = "Please Provide Ref Doc Type";
                rqfvtxtInvoiceNo.ErrorMessage = "Please Provide Ref Doc No";
                rqfvdtpRefDocDate.ErrorMessage = "Please Provide Ref Doc Date";
                rqfvDeliveryMode.ErrorMessage = "Please Provide Delivery Mode";
                //*** Screen wise changes
                //rqfvOrganizationUnitCode.ErrorMessage = (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                // rqfvNumberingType.ErrorMessage = (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvInvoiceNo.ErrorMessage = (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //rqfvdtpInvoiceDate.ErrorMessage = (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                // rqfvBillingBranchCode.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString();
                //rqfvEntryDate.ErrorMessage = (ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                // rqfvCustomer.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //  rqfvCurrency.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                //  rqfvExchangeRate.ErrorMessage = (ViewState["PP_TCustomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                //$$$ If code generation setting is automatic.

                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }


        private void Set_Numbering_System_ViewState()
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                lblInvoiceChargeNumber.Font.Bold = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                lblInvoiceChargeNumber.Font.Bold = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
            }

            if ((Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) ||
               cmbNumberingType.SelectedValue == "0"))
            {
                txtSalesOrderDispatcnNumber.Enabled = true;
                imgbtnInvoiceChargesNumber.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
            }
            else
            {
                txtSalesOrderDispatcnNumber.Enabled = false;
                imgbtnInvoiceChargesNumber.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpSaleOrderDispatchDate);
            }
            //if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)))
            //{
            //    ViewState["AutomaticNumberingSystem"] = false;
            //    rqfvInvoiceNo.Enabled = true;
            //    lblInvoiceChargeNumber.Font.Bold = true;
            //    lblInvoiceChargeNumber.Font.Italic = true;
            //}
            //else
            //{
            //    ViewState["AutomaticNumberingSystem"] = true;
            //    rqfvInvoiceNo.Enabled = false;
            //    lblInvoiceChargeNumber.Font.Bold = false;
            //    lblInvoiceChargeNumber.Font.Italic = false;
            //}
            //Set_Focus_To_Next_Control(txtOrganizationunitcode);
        }


        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
           
           
        }
     


        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                if (cmbNumberingType.Items.Count == 1 && cmbNumberingType.Items[0].Text == "")
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGeneralLedgerAccount))
                {
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAccountingInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        //txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        //txtGeneralaccount_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountingInformation_GeneralLedgerAccount].Controls[0] as TextBox), e);
                    }
                }
                
                ViewState["SearchComponentButtonClicked"] = false;
            }
        }

        protected void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
           
            
            
          
        }

       

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note))
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Credit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
            //}
            //else if (Convert.ToInt16(cmbNoteType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note))
            //{
            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomer_Debit_Note, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
            //}

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingDescription.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                
            }
        }
        #endregion


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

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
                            //BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice);
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch);

                            hdfSoftwareSubComponentID.Value = "";
                            return;
                        }
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                        {

                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                            {
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                    txtSalesOrderDispatcnNumber.Text = ViewState["InvoiceNo"].ToString();
                                    ViewState["Search_From_TextChange"] = true;
                                    btnSearch_Click(sender, e);
                                   
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["InvoiceNo"];
                                }
                                else
                                {
                                    Clear_Page_Control(true);
                                    Set_Operation_Button();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["InvoiceNo"];
                                }
                                ViewState["InvoiceNo"] = "";
                                ViewState["ConfirmationPostBack_Save"] = false;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                            {
                                if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                                {
                                  //  Set_Grid_Value_From_DataSet(0, 0, false, false);
                                    txtOrganizationUnitCode_TextChanged(sender, e);
                                   // BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdInvoiceInformation.ID.ToString(), false);
                                }
                                else
                                {
                                    txtOrganizationunitcode.Text = ViewState["OrganizationUnit"].ToString();
                                }
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationunitcode.ID.ToString(), false);
                                ViewState["ConfirmationPostBack_OU"] = false;
                            }
                            //else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                            //{
                               
                            //}
                            //else if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefCustomer"]) == true)
                            //{
                               

                            //    ViewState["ConfirmationPostBack_RefCustomer"] = false;
                            //}
                        }
                        break;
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
                                    
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfInvoiceID);
                                                varControlArrayList.Add(hdfInvoiceRefID);
                                                varControlArrayList.Add(txtInvoiceNo);
                                                varControlArrayList.Add(dtpRefDocDate);
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtcustomercode);
                                                varControlArrayList.Add(txtcustomer);
                                                varControlArrayList.Add(hdfSalesPersonID);
                                                varControlArrayList.Add(txtSalesPersoncode);
                                                varControlArrayList.Add(txtSalesPerson);
                                                varControlArrayList.Add(txtSaleOrderNo);
                                               

                                                // varControlArrayList.Add(dtpInvoiceDate);
                                                //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.None);
                                                if (txtInvoiceNo.Text != "")
                                                {
                                                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);

                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                                }
                                              //  ClearInvoiceINfo();
                                            }
                                            if (varSearchComponent[2].ToString() == txtSalesOrderDispatcnNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSaleOrderDispatchID);
                                                varControlArrayList.Add(hdfSaleOrderDispatchReferenceID);
                                                varControlArrayList.Add(txtSalesOrderDispatcnNumber);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                if (txtSalesOrderDispatcnNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                                                }

                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            bool varIsApplicableform = false;
                                            if (varSearchComponent[2].ToString() == txtOrganizationunitcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationunitID);
                                                varControlArrayList.Add(txtOrganizationunitcode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);
                                                varControlArrayList.Add(hdfLoginOULegacyCode);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfOrganizationunitID.Value != "")
                                                {
                                                    ViewState["OrganizationUnit"] = txtOrganizationunitcode.Text;
                                                    txtInvoiceNo.Enabled = true;
                                                    imgbtnInvoiceNo.Enabled = true;
                                                    dtpRefDocDate.Enabled = true;
                                                    varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(Convert.ToInt32(hdfOrganizationunitID.Value == "" ? "0" : hdfOrganizationunitID.Value));
                                                    if (varIsApplicableform)
                                                    {
                                                        ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                                                        hdfOrganizationunitID.Value = "";
                                                        txtOrganizationUnit.Text = "";
                                                        txtOrganizationunitcode.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                                                        return;
                                                    }
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                        {
                                                            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                            Set_Numbering_System_ViewState();
                                                            if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            txtNumberingDescription.Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    txtInvoiceNo.Enabled = false;
                                                    imgbtnInvoiceNo.Enabled = false;
                                                    dtpRefDocDate.Enabled = false;
                                                    cmbNumberingType.Items.Clear();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOutgoingcourier.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfoutgoingcourierid);
                                                varControlArrayList.Add(txtOutgoingcourier);
                                                varControlArrayList.Add(txtOutgoingdescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfoutgoingcourierid.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
                                                }
                                            }
                                        }
                                        break;


                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {
                                            
                                            if (varSearchComponent[2].ToString() == txtDeliveryBoyEMPCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDeliveryBoyEMPID);
                                                varControlArrayList.Add(txtDeliveryBoyEMPCode);
                                                varControlArrayList.Add(txtDeliveryBoyEMP);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);//Result_Pattern_1
                                                if (hdfDeliveryBoyEMPID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMobileNo);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
            }

        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        // case when payment to custmomer

        protected void lnkbtnCostCenter_Click(object sender, EventArgs e)
        {

           
            Page page = HttpContext.Current.CurrentHandler as Page;
           // ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(-1," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch) + "," + Convert.ToInt32(ViewState["CustomerCreditNoteID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((txtCustomerDescription.Text.Trim() == "" ? txtCustomerName.Text.Trim() : txtCustomerDescription.Text.Trim())).Replace("'", "\\'") + "','" + Convert.ToDecimal("0" == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, "0".Trim())) + "',0,false)", true);
        }


        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrderDispatch, txtSalesOrderDispatcnNumber.Text, 0);
                grdAccountEffect.DataSource = SQL_MyDataSet_Detail_Information;
               // grdCostCenterEffect.DataSource = SQL_MyDataSet_Detail_Information.Tables[1];

                //if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
                //{
                //    Label6.Attributes.Add("style", "display:block");
                //    grdItemReturn.Attributes.Add("style", "display:block");
                //    grdItemReturn.DataSource = SQL_MyDataSet_Detail_Information.Tables[2];
                //}
                //else
                //{
                //    grdItemReturn.Attributes.Add("style", "display:none");
                //    Label6.Attributes.Add("style", "display:none");
                //}

                DataTable table, table1;
                table = SQL_MyDataSet_Detail_Information.Tables[0];
                table1 = SQL_MyDataSet_Detail_Information.Tables[1];

                object sumObject, sumObject1, costCenterCredit, costCenterDebit;

                sumObject = table.Compute("Sum(LocalAmount)", "LocalAmount<0");
                sumObject1 = table.Compute("Sum(LocalAmount)", "LocalAmount>0");
                txtgrdTotalCreditAmount.Text = (Math.Round(Convert.ToDecimal(sumObject.ToString() == "" ? "0" : sumObject), 2)).ToString();
                txtgrdTotalDebitAmount.Text = (Math.Round(Convert.ToDecimal(sumObject1.ToString() == "" ? "0" : sumObject1), 2)).ToString();


                if (table1.Rows.Count != 0)
                {
                    costCenterCredit = table1.Compute("Sum(LocalAmount)", "LocalAmount<0");
                    costCenterDebit = table1.Compute("Sum(LocalAmount)", "LocalAmount>0");
                    txtgrdCostCenterCreditAmount.Text = Math.Round(Convert.ToDecimal(costCenterCredit.ToString() == "" ? "0" : costCenterCredit), 2).ToString();
                    txtgrdCostCenterDebitAmount.Text = Math.Round(Convert.ToDecimal(costCenterDebit.ToString() == "" ? "0" : costCenterDebit), 2).ToString();
                }

               // grdCostCenterEffect.DataBind();
                grdAccountEffect.DataBind();

                //if (Convert.ToInt32(cmbReferencedocumenttype.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale))
                //{
                //    Label6.Attributes.Add("style", "display:block");
                //    grdItemReturn.Attributes.Add("style", "display:block");
                //    grdItemReturn.DataBind();
                //}
                //else
                //{
                //    Label6.Attributes.Add("style", "display:none");
                //    grdItemReturn.Attributes.Add("style", "display:none");
                //}

                tltpAccountEffect.Visible = true;
                tltpAccountEffect.Show();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }



       
        
        public void ClearInvoiceINfo()
        {
            txtInvoiceNo.Text ="";
            hdfInvoiceID.Value ="0";
            hdfInvoiceRefID.Value = "";
            //dtpEntryDate.SelectedDate = null;
            hdfCustomerID.Value = "";
            txtcustomercode.Text = "";
            txtcustomer.Text = "";
            hdfSalesPersonID.Value = "";
            txtSalesPersoncode.Text = "";
            txtSalesPerson.Text = "";
            txtSaleOrderNo.Text = "";
            dtpRefDocDate.SelectedDate = null;


        }
        private void DeliveryModeChange()
        {
            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                imgbtnCourier.Enabled = true;
                txtOutgoingcourier.Enabled = true;
                txtOutgoingCourierAWBNo.Enabled = true;
                

                
                imgbtnDeliveryBoyEMP.Enabled = false;
                txtDeliveryBoyEMPCode.Enabled = false;
                txtMobileNo.Enabled = false;

                 //btnChangeTrackingNo.Enabled = true; 
                 SearchDefaultCourier();
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                imgbtnCourier.Enabled = false;
                txtOutgoingcourier.Enabled = false;
                txtOutgoingCourierAWBNo.Enabled = false;



                imgbtnDeliveryBoyEMP.Enabled = true;
                txtDeliveryBoyEMPCode.Enabled = true;
                txtMobileNo.Enabled = true;
            }
            else
            {
                imgbtnCourier.Enabled = false;
                txtOutgoingcourier.Enabled = false;
                txtOutgoingCourierAWBNo.Enabled = false;



                imgbtnDeliveryBoyEMP.Enabled = false;
                txtDeliveryBoyEMPCode.Enabled = false;
                txtMobileNo.Enabled = false;
            }
        }

        private void SearchDefaultCourier()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            SearchResult = objWS_ProductionPlanning.PP_MCourier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", "", "", true, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                hdfoutgoingcourierid.Value = Sql_MyDataSet.Tables[0].Rows[0]["CourierID"].ToString();
                txtOutgoingcourier.Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                txtOutgoingdescription.Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
            }
            objWS_ProductionPlanning.Dispose();
        }

        protected void cmbDeliveryMode_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
           
            //if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            //{
            //    hdfDeliveryBoyEMPID.Value = "";
            //    txtMobileNo.Text = "";
            //    txtDeliveryBoyEMPCode.Text = "";
            //    txtDeliveryBoyEMP.Text = "";
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
            //}
            //else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            //{
            //    hdfoutgoingcourierid.Value = "";
            //    txtOutgoingcourier.Text = "";
            //    txtOutgoingdescription.Text = "";
            //    txtOutgoingCourierAWBNo.Text = "";
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            //}
            //else
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                txtMobileNo.Text = "";
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";

                DeliveryModeChange();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
            }

         

        }

        protected void imgbtnCourier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOutgoingcourier_TextChanged(sender, e);
        }

        protected void imgbtnDeliveryBoyEMP_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryBoyEMPCode_TextChanged(sender, e);
        }
        protected void txtOutgoingcourier_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOutgoingcourier.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfoutgoingcourierid.Value = My_DataRow["ID"].ToString();
            txtOutgoingcourier.Text = My_DataRow["Code"].ToString();
            txtOutgoingdescription.Text = My_DataRow["Description"].ToString();

            if (hdfoutgoingcourierid.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
            }
        }

        protected void txtDeliveryBoyEMPCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDeliveryBoyEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyEMPCode.ID, out My_DataRow
             , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
             );

            ViewState["ImageButtonClicked"] = false;
            hdfDeliveryBoyEMPID.Value = My_DataRow["ID"].ToString();
            txtDeliveryBoyEMPCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryBoyEMP.Text = My_DataRow["Description"].ToString();

            if (hdfDeliveryBoyEMPID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtMobileNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }


        }

        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalesOrderDispatcnNumber);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

    }
}
