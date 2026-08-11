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

namespace DentaSoft.Account
{
    public partial class pg_rm_acc_TCustomeCreditNote_InvoiceCharges : System.Web.UI.Page
    {



        #region Set_Validator_Message
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_MetaCube.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_TCustomerCreditNoteInvoice = 0;
        #endregion

        #region Set_MultiLanguage_Attribute
        //protected void Set_MultiLanguage_Attribute(short varSSCF)
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges) + ",'" + ViewState["CustomerCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSSCF + "')");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges) + ",'" + ViewState["CustomerCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true,'" + varSSCF + "')");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
           
            //if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            //{
            //    varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            //}

            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges) + ",'" + ViewState["CustomerCreditNoteID"].ToString() + "','" + ViewState["ReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }

        #endregion


        #region Set_Navigate_Button
        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet) == null ? null : (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet) == null ? null : (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                
                txtInvoiceChargesNumber.Text = "";
                hdfInvoiceChargesID.Value = "0";
                hdfInvoiceChargesReferenceID.Value ="0";
                txtInvoiceNo.Text = "";
                hdfInvoiceID.Value = "0";
                hdfInvoiceRefID.Value = "0";
                
                hdfCustomerID.Value = "0";
                hdfCurrencyID.Value = "0";

                dtpEntryDate.SelectedDate = null;
                dtpInvoiceChargesDate.SelectedDate = null;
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
                txtInvoiceChargesNumber.Enabled = true;
                imgbtnInvoiceChargesNumber.Enabled = true;
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";

                //dtpEntryDate.SelectedDate = null;
                //dtpInvoiceChargesDate.SelectedDate = null;
                dtpCustomerInvoiceDate.SelectedDate = null;
                txtInvoiceBalanceAmount.Text = "";
                //dtpStartDate.SelectedDate = null;
                //dtpEndDate.SelectedDate = null;

                cmbUsageAccountType.SelectedIndex = 0;
                txtInvoiceNo.Text = "";
                txtReferenceEntryNumber.Text = "";
                txtcustomer.Text = "";
                txtUsageAmount.Text = "";
                txtInvoiceAmount.Text = "";
                txtUsageBalAmount.Text = "";
                txtCurrency.Text = "";
                txtExchangeRate.Text = "";
                txtCreditNoteAmount.Text = "";
                txtRemark.Text = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                btnAccountEffect_Top.Visible = false;
                btnAccountEffect.Visible = false;
                btnGetdetail.Enabled = true;
                cmbUsageAccountType.Enabled = true;
                txtInvoiceNo.Enabled = true;
                ViewState["StatusID"] = 0;
                //statusChanged();
                // ActivateRelatedButtons();

                Session["PP_TCustomer_CreditNote_Invoice_DataAdapter"] = null;
                ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges)] = null;
                Session[BL_Common.Common.Const_Common_CostCenterDetail_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges)] = null;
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

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges), objLogin_Information.LoginLanguageID, true);
           // BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNoteType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.CustomerDebitCreditNote_NoteType, false, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferencedocumenttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbcategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.auto_fi_Acc_Creditnotecategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbcategory.SelectedValue);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbUsageAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.fi_acc_Miscellaneous_Account_Defination, BL_Common.Common.Enum_ComboListType.Clt_Boundid,true,1);
          // BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsUsageAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.fi_acc_Miscellaneous_Account_Defination);
            //BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsRefDocSoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.LoginLanguageID, true);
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

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

            }
        }


        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
           // cmbCurrency.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Onetimeregular);
            //cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            //cmbNoteType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage);
          
            dtpInvoiceChargesDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            //Set_Calendar_Property(dtpNoteDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            //Set_Calendar_Property(dtpEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            //cmbReferencedocumenttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
            
            //cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationunitcode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationunitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
                txtOrganizationunitcode.ReadOnly = true;
                imgbtnOrganizationunit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);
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
                ViewState["OrganizationUnit"] = txtOrganizationunitcode.Text;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), true);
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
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
        }





        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, txtInvoiceChargesNumber, txtInvoiceChargesNumber.ID, imgbtnInvoiceChargesNumber.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationunitcode, txtOrganizationunitcode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, txtInvoiceNo, txtInvoiceNo.ID, imgbtnInvoiceNo.ID, "", 0, "");
             BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, txtInvoiceNo, txtInvoiceNo.ID, imgbtnInvoiceNo.ID, "", 0, "");
            
        }

        protected void imgbtnInvoiceChargesNumber_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtInvoiceChargesNumber_TextChanged(sender, e);
        }

        protected void txtInvoiceChargesNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
           
            DataRow My_DataRow;
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, txtInvoiceChargesNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceChargesNumber.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtInvoiceChargesNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceChargesNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtInvoiceChargesNumber.Text.Trim(), "", 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfInvoiceChargesID.Value = My_DataRow["ID"].ToString();
                txtInvoiceChargesNumber.Text = My_DataRow["TransactionNumber"].ToString();
                dtpInvoiceChargesDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"]);
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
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
            if (cmbUsageAccountType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Usage Type");
                txtInvoiceNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUsageAccountType);
                return;
            }

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtInvoiceNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, objLogin_Information.OrganizationLanguageID, Convert.ToInt32(cmbUsageAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsageAccountType.SelectedValue),
            //   objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtInvoiceNo.Text.Trim(), Convert.ToInt32(0), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_SituationID.Thirteen);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch, txtInvoiceNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtInvoiceNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.OrganizationLanguageID, Convert.ToInt32(cmbUsageAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsageAccountType.SelectedValue),
              objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtInvoiceNo.Text.Trim(), Convert.ToInt32(0), 0, 0, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_SituationID.Thirteen);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["TransactionDate"].ToString() != "")
            {
                hdfInvoiceID.Value = My_DataRow["ID"].ToString();
                hdfInvoiceRefID.Value = My_DataRow["ReferenceID"].ToString();
                txtInvoiceNo.Text = My_DataRow["Code"].ToString();
            }
            else
            {
                if (txtInvoiceNo.Text != "")
                {
                    if(hdfInvoiceID.Value == "" )
                    {
                        txtInvoiceNo.Text = "";
                    }
                    else if(hdfInvoiceID.Value == "0")
                    {
                        txtInvoiceNo.Text = "";
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
                }
                else
                {
                    txtInvoiceNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
            }
            ClearInvoiceINfo();

        }









        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (txtInvoiceNo.Text=="")
                {
                    ajxmngr.Alert("Please Provide  Invoice No.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                    return;
                }else
               if (hdfOrganizationunitID.Value == "0" || hdfOrganizationunitID.Value == "")
                {
                    ajxmngr.Alert("Please Provide Organization Unit .");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                    return;
                }





                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                try
                {
                    SearchResult = objWS_ProductionPlanning.PP_TCustomer_CreditNote_GetInvoiceData
                        (Convert.ToInt32(hdfInvoiceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceID.Value),
                        Convert.ToInt32(hdfInvoiceRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceRefID.Value),
                        Convert.ToInt32(cmbUsageAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsageAccountType.SelectedValue),
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value),
                         txtInvoiceNo.Text.Trim(),
                          out Sql_MyDataSet, out SQL_MyDataAdapter);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ViewState["PP_TCustomer_Invoice_DataSet"] = Sql_MyDataSet;
                        Session["PP_TCustomer_Invoice_DataAdapter"] = SQL_MyDataAdapter;

                        //ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        //ViewState["ScreenInEditMode"] = true;


                        txtcustomer.Text = (ViewState["PP_TCustomer_Invoice_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                        txtUsageAmount.Text = (ViewState["PP_TCustomer_Invoice_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["UsageAmount"].ToString();
                        txtInvoiceAmount.Text = (ViewState["PP_TCustomer_Invoice_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["InvoiceAmount"].ToString();
                        txtUsageBalAmount.Text = (ViewState["PP_TCustomer_Invoice_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["UsageBalanceAmount"].ToString();
                        txtCurrency.Text = (ViewState["PP_TCustomer_Invoice_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["Currency"].ToString();
                        txtExchangeRate.Text = (ViewState["PP_TCustomer_Invoice_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                        hdfCustomerID.Value = (ViewState["PP_TCustomer_Invoice_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                        hdfCurrencyID.Value = (ViewState["PP_TCustomer_Invoice_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                        dtpCustomerInvoiceDate.SelectedDate= Convert.ToDateTime((ViewState["PP_TCustomer_Invoice_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                        txtInvoiceBalanceAmount.Text= (ViewState["PP_TCustomer_Invoice_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["InvoiceBalanceAmount"].ToString();
                        
                        // btnGetDetails.Enabled = false;
                        //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        txtInvoiceNo.Text = "";
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                    objWS_Finance.Dispose();
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["StatusID"] = 0;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCustomerDebitCreditNote);
                     Set_Validator_Error_Message();
                    Fill_Combo();
                    cmbUsageAccountType.Items.Remove(1);
                    cmbUsageAccountType.Items.Remove(1);
                    //cmbUsageAccountType.Items.Remove(3);




                    ViewState["StatusID"] = 0;
                    //ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    
                    
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    btnAccountEffect_Top.Visible = false;
                    btnAccountEffect.Visible = false;
                    Set_Default_Value_In_Controls();
                    Set_Combo_Value_OnTextChange();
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
                        txtInvoiceChargesNumber.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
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

                if (hdfCustomerID.Value == "0" || hdfCustomerID.Value == "")
                {
                    ajxmngr.Alert("Please Get Details First.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (cmbUsageAccountType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Usage Type");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUsageAccountType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (txtInvoiceNo.Text == "")
                {
                    ajxmngr.Alert("Please Provide Customer Invoice No");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtCreditNoteAmount.Text == "")
                {
                    ajxmngr.Alert("Please Provide Credit Note Amount");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditNoteAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                double CreditNoteAmount, UsageBalAmount, Difference;
                double.TryParse(txtCreditNoteAmount.Text, out CreditNoteAmount);
                double.TryParse(txtUsageBalAmount.Text, out UsageBalAmount);
                Difference = CreditNoteAmount- UsageBalAmount;
                if(Difference >0)
                {
                    ajxmngr.Alert("Credit Note Amount Should be less than or equal to Usage balance Amount");
                    txtCreditNoteAmount.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditNoteAmount);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                
                //    if (double.Parse(txtCreditNoteAmount.Text) < double.Parse(txtUsageBalAmount.Text)
                //   || (double.Parse(txtCreditNoteAmount.Text) != double.Parse(txtUsageBalAmount.Text)))
                //{
                //    ajxmngr.Alert("Credit Note Amount Should be less than or equal to Usage balance Amount");
                //    txtCreditNoteAmount.Text = "";
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditNoteAmount);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (BL_Common.Form_Common_Method.TransactionNumber_Validation(Session, ajxmngr, Convert.ToInt32(txtInvoiceChargesNumber.Text.Trim().Length), Convert.ToInt32(cmbNumberingType.SelectedValue), Convert.ToBoolean(ViewState["ScreenInEditMode"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblInvoiceDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpInvoiceChargesDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceChargesDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DateTime InvoiceDate = Convert.ToDateTime(dtpCustomerInvoiceDate.SelectedDate);
                DateTime InvoiceChargesDate = Convert.ToDateTime(dtpInvoiceChargesDate.SelectedDate);
                if (InvoiceDate > InvoiceChargesDate)
                {
                    ajxmngr.Alert("Customer Credit note Date Should not be less than Invoice Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceChargesDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                objWS_Finance = new WS_DentaSoft.WS_Finance();
                if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                    Convert.ToDateTime(dtpInvoiceChargesDate.SelectedDate),
                    Convert.ToByte(cmbUsageAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsageAccountType.SelectedValue),
                    Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value)
                    ) == false)
                {
                    ajxmngr.Alert((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if(double.Parse(txtInvoiceBalanceAmount.Text)== 0)
                {
                    ajxmngr.Alert("Can not Save Record Invoice Balance Amount Should not be zero ");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if ((bool)ViewState["ScreenInEditMode"] == false)
                //{
                //    if ((Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)
                //        && (txtInvoiceChargesNumber.Text != "")))
                //    {
                //        string CheckUniqueKeyMessage = new BL_Common.Form_Common_Method().Fn_CheckUniqueKey_Transaction(txtInvoiceChargesNumber.Text.Trim(), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges));
                //        if (CheckUniqueKeyMessage != "")
                //        {
                //            ajxmngr.Alert(CheckUniqueKeyMessage);
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }

                //    }
                //}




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
                ajxmngr.Alert((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
              
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            }
            
            if (cmbNumberingType.SelectedValue == "" || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && txtInvoiceChargesNumber.Text == "")
            {
                // ajxmngr.Alert((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                ajxmngr.Alert("Please Provide Transaction  Number");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (dtpInvoiceChargesDate.SelectedDate == null)
            {
                // ajxmngr.Alert((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                ajxmngr.Alert("Please Provide Transaction  Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceChargesDate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (dtpEntryDate.SelectedDate == null)
            {
                ajxmngr.Alert((ViewState["PP_TCustomerInvoiceCharges_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
               
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        protected bool Save()
        {
            if (Page.IsValid)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (objLogin_Information.LoginUserID == 0)
                {
                    ajxmngr.Alert("Session Expired !");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return false;
                }
                               
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.LoginRoleTypeID == 2 &&
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) != 0 &&
                        Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value) !=
                        objLogin_Information.LoginOrganizationUnitID &&
                        BL_Common.Common.const_CheckSession == true)
                {
                    ajxmngr.Alert("It seems that you are using Labguru in Multiple Tabs which is not allowed on this page.Kindly re-start Labguru in Single Tab only and proceed.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    return false;
                }

                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varInvoiceChargesTransactionNumber;
                    int varInvoiceChargesID;
                    int varInvoiceChargesReferenceID;

                    int varError_Number = 0;
                    try
                    {

                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {


                            pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_TCustomer_CridetNote_InvoiceCharges_Update(
                                BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges,
                                Convert.ToInt32(hdfInvoiceChargesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceChargesID.Value),
                                Convert.ToInt32(hdfInvoiceChargesReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceChargesReferenceID.Value),
                                txtInvoiceChargesNumber.Text.Trim(), Convert.ToDateTime(dtpInvoiceChargesDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceChargesDate.SelectedDate),
                                txtReferenceEntryNumber.Text,
                                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                Convert.ToString(txtCreditNoteAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditNoteAmount.Text),
                                txtRemark.Text, objLogin_Information.LoginUserID,
                                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]));

                            if (varError_Number == 0)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString());
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);

                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
                                }
                                else if (varError_Number == BL_Common.Common.Account_Not_Defined_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AccountInformation_NotProvided_Customer]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
                                }
                            }

                        }

                        //$$$ If Screen is in insert mode then insert record
                        else
                        {
                            //*** Screen wise changes for parameters                    
                            varError_Number = objWS_ProductionPlanning.PP_TCustomercreditNote_InvoiceCharges_Insert(
                                BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges,
                                Convert.ToByte(objLogin_Information.LoginRoleTypeID),
                                Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.LoginReferenceID,
                                objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                txtInvoiceChargesNumber.Text.Trim(), Convert.ToDateTime(dtpInvoiceChargesDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceChargesDate.SelectedDate), txtReferenceEntryNumber.Text,
                                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                               Convert.ToInt32(cmbUsageAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsageAccountType.SelectedValue),
                                 Convert.ToInt32(hdfInvoiceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceID.Value),
                                  Convert.ToInt32(hdfInvoiceRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceRefID.Value),
                                   Convert.ToDecimal(txtCreditNoteAmount.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCreditNoteAmount.Text),
                                   Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                    Convert.ToInt32(hdfCurrencyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCurrencyID.Value),
                                    Convert.ToDecimal(txtExchangeRate.Text.Trim()),
                                txtRemark.Text, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                out varInvoiceChargesTransactionNumber, out varInvoiceChargesID, out varInvoiceChargesReferenceID);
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
            return false;
        }
        protected void btnRefresh_Click(object sender, EventArgs e)
         {
             DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TCustomer_CreditNote_Invoice_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] = Sql_MyDataSet;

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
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
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            try
            {

                //if (dtpStartDate.SelectedDate != null || dtpEndDate.SelectedDate != null)
                //{
                //    if (dtpStartDate.SelectedDate == null)
                //    {
                //        ajxmngr.Alert("Both date should be selected.");
                //        dtpStartDate.Focus();
                //        return;
                //    }
                //    if (dtpEndDate.SelectedDate == null)
                //    {
                //        ajxmngr.Alert("Both date should be selected.");
                //        dtpEndDate.Focus();
                //        return;
                //    }

                //}

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TCustomer_CreditNote_Invoice_Search(
                    BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 
                    0, Convert.ToInt16(objLogin_Information.LoginUserID),
                   0, objLogin_Information.LoginReferenceID,
                      0,
                      txtInvoiceChargesNumber.Text.Trim(),
                       objLogin_Information.NullDate,
                      "",  objLogin_Information.NullDate,
                     0,
                     0,
                      Convert.ToInt32(cmbUsageAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsageAccountType.SelectedValue),
                      "", true,objLogin_Information.NullDate ,
                       objLogin_Information.NullDate,
                      out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TCustomer_CreditNote_Invoice_Search(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), Convert.ToInt16(objLogin_Information.LoginUserID),
                    Convert.ToInt32(hdfInvoiceChargesID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceChargesID.Value), objLogin_Information.LoginReferenceID,
                      Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                      txtInvoiceNo.Text.Trim(),
                      Convert.ToDateTime(dtpInvoiceChargesDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceChargesDate.SelectedDate),
                      txtReferenceEntryNumber.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                      Convert.ToInt32(hdfInvoiceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceID.Value),
                      Convert.ToInt32(hdfInvoiceRefID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfInvoiceRefID.Value),
                      Convert.ToInt32(cmbUsageAccountType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUsageAccountType.SelectedValue),
                      txtRemark.Text, true,
                     objLogin_Information.NullDate ,
                     objLogin_Information.NullDate,
                      out Sql_MyDataSet, out SQL_MyDataAdapter);

                }

               
                      
                     

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] = Sql_MyDataSet;
                    Session["PP_TCustomer_CreditNote_Invoice_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    btnGetdetail.Enabled = false;
                    cmbUsageAccountType.Enabled = false;
                    txtInvoiceNo.Enabled = false;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);

            }
            return varReturnVal;
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
          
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
                    Sql_MyDataSet = (DataSet)ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"];

                    //Sql_MyDataSet = (ViewState["PP_TCustomerInvoice_DataSet"] as DataSet);
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count;
                    int varDeletedCustomerChargeInvoiceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["InvoiceChargesID"]);
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);
                    //string filName = (string)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[(int)ViewState["DataSet_RowCounter"]]["FilePath"];
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {

                        varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_CreditNotCharges_Delete(varDeletedCustomerChargeInvoiceID, varDeletedReferenceID);
                        //if (File.Exists(filName))
                        //    File.Delete(filName);
                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] = Sql_MyDataSet;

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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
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

     
                hdfInvoiceChargesID.Value = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["InvoiceChargesID"].ToString();
                hdfInvoiceChargesReferenceID.Value = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationunitID.Value = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationunitcode.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                
                txtNumberingDescription.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), true);
                cmbNumberingType.SelectedValue = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                Set_Numbering_System_ViewState();
                cmbNumberingType.Enabled = false;
                
                txtInvoiceChargesNumber.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                dtpInvoiceChargesDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                cmbUsageAccountType.SelectedValue = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["AccountDefinationUsageTypeID"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                txtCurrency.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Currency"].ToString();
                txtExchangeRate.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["ExchangeRate"].ToString();
                txtCreditNoteAmount.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CreditAmount"].ToString();
                txtRemark.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                lblCreatedBy.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                txtReferenceEntryNumber.Text= (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();


                txtInvoiceNo.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CustomerInvoiceNumber"].ToString();
                hdfInvoiceID.Value = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CustomerInvoiceID"].ToString();
                hdfInvoiceRefID.Value = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CustomerInvoiceReferenceID"].ToString();
                txtcustomer.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Customer"].ToString();
                txtUsageAmount.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["UsageAmount"].ToString();
                txtInvoiceAmount.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CustomerInvoiceAmount"].ToString();
                txtUsageBalAmount.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["UsageBalanceAmount"].ToString();
                dtpCustomerInvoiceDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CustomerInvoiceTransactionDate"]);
                txtInvoiceBalanceAmount.Text= (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["InvoiceBalanceAmount"].ToString();
                hdfCurrencyID.Value= (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                hdfCustomerID.Value = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                lblStatusSet.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["Status"].ToString();
                ViewState["StatusID"] = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();


                txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_Top.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count.ToString();
                btnAccountEffect_Top.Visible = true;
                btnAccountEffect.Visible = true;
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count.ToString();
                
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_TCustomer_CreditNote_Invoice_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerCreditNoteInvoice].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
                }
            }
        }
        private void Set_Validator_Error_Message()
        {
            try
            {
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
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
                txtInvoiceChargesNumber.Enabled = true;
                imgbtnInvoiceChargesNumber.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
            }
            else
            {
                txtInvoiceChargesNumber.Enabled = false;
                imgbtnInvoiceChargesNumber.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceChargesDate);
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), 0, 0, 0, true, true);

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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges);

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
                                    txtInvoiceChargesNumber.Text = ViewState["InvoiceNo"].ToString();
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtInvoiceNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfInvoiceID);
                                                varControlArrayList.Add(hdfInvoiceRefID);
                                                varControlArrayList.Add(txtInvoiceNo);
                                                varControlArrayList.Add(null);

                                                // varControlArrayList.Add(dtpInvoiceDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                if (txtInvoiceNo.Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
                                                    
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceNo);
                                                }
                                                ClearInvoiceINfo();
                                            }
                                            if (varSearchComponent[2].ToString() == txtInvoiceChargesNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfInvoiceChargesID);
                                                varControlArrayList.Add(hdfInvoiceChargesReferenceID);
                                                varControlArrayList.Add(txtInvoiceChargesNumber);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                if (txtInvoiceChargesNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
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
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                        {
                                                            txtNumberingDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                            Set_Numbering_System_ViewState();
                                                            if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceChargesNumber);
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
                                                    cmbNumberingType.Items.Clear();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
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
           // ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_CostCenterDetailWindow(-1," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges) + "," + Convert.ToInt32(ViewState["CustomerCreditNoteID"]) + "," + Convert.ToInt32(ViewState["ReferenceID"]) + "," + 0 + ",'" + Server.UrlEncode(txtCustomerCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode((txtCustomerDescription.Text.Trim() == "" ? txtCustomerName.Text.Trim() : txtCustomerDescription.Text.Trim())).Replace("'", "\\'") + "','" + Convert.ToDecimal("0" == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, "0".Trim())) + "',0,false)", true);
        }


        protected void btnAccountEffect_Click(object sender, EventArgs e)//04/09/2017 Vivek
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_AccountEffect_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.pg_rm_acc_TCustomeCreditNote_InvoiceCharges, txtInvoiceChargesNumber.Text, 0);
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









        private void CalculateBaseAmount(DataSet SQL_MyDataSet_Detail_Information, decimal varTotalBaseAmount)
        {
            //object sumObject;
            //DataTable table;
            //table = SQL_MyDataSet_Detail_Information.Tables[0];

            //sumObject = table.Compute("Sum(Units)", "Units<0");
            Decimal varTotalofBalanceCNAmount = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].AsEnumerable().Sum(x => x.Field<Decimal>("BalanceAmount")).ToString());
            //if (varBalanceAmount == 0)
            //{
            //    varBalanceAmount = 1;
            //}

          
            ViewState["Rm_acc_TCustomerCreditNote_HSNDetail"] = SQL_MyDataSet_Detail_Information;
        }

        protected void cmbUsageAccountType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbUsageAccountType.SelectedValue != "0")
            {
                txtInvoiceNo.Enabled = true;
                imgbtnInvoiceNo.Enabled = true; ;
            }
            txtInvoiceNo.Text = "";
        }
        
        public void ClearInvoiceINfo()
        {
            txtcustomer.Text = "";
            txtUsageAmount.Text = "";
            txtInvoiceAmount.Text = "";
            txtUsageBalAmount.Text = "";
            txtCurrency.Text = "";
            txtExchangeRate.Text = "";
            hdfCustomerID.Value = "";
            hdfCurrencyID.Value = "";
            dtpCustomerInvoiceDate.SelectedDate = null;
            txtInvoiceBalanceAmount.Text = "";

        }
    }
}
