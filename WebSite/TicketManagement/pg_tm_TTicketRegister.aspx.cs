using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using System.IO;
using System.Drawing;
using Newtonsoft.Json;
using BL_Common;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Blob;
using RestSharp;

namespace DentaSoft.TicketManagement
{
    public partial class pg_tm_TTicketRegister : System.Web.UI.Page
    {
        //*** Replace TM_MTicketType With the your table name
        //*** Replace WS_TicketManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration
        const byte pconstDataSet_Table_TM_MTicketType = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
        int pvarDataSet_RowCounter;
        const string pconst_grdChecklist_Select = "Select";
        const int pconst_grdChecklist_ColIndex_Select = 0;
        //WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion


        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["TM_MTicketType_DataSet"] as DataSet) == null ? null : (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["TM_MTicketType_DataSet"] as DataSet) == null ? null : (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_top);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["TM_MTicketType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["TM_MTicketType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["TM_MTicketType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["TM_MTicketType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_top, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                //*** Screen wise changes

                ViewState["TicketRegisterID"] = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketRegisterID"].ToString();
                ViewState["ReferenceID"] = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                cmbNumberingType.SelectedValue = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["NumberingSystemDetailID"].ToString();
                dtpInvoiceDate.SelectedDate = Convert.ToDateTime((ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Transactiondate"]);
                //dtpDuedate.SelectedDate = Convert.ToDateTime((ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["DueDateTime"]);

                txtTicketNo.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();

                lnkbtnAttachments.Attributes.Add("OnClick", "Open_TicketAttachments(" + Convert.ToInt32(ViewState["TicketRegisterID"]) + " ," + Convert.ToInt32(ViewState["ReferenceID"]) + ")");
                lnkbtnAttachments_top.Attributes.Add("OnClick", "Open_TicketAttachments(" + Convert.ToInt32(ViewState["TicketRegisterID"]) + " ," + Convert.ToInt32(ViewState["ReferenceID"]) + ")");


                //txtReferenceEntryNo.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                //dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["EntryDate"]);


                hdfImpressionNo.Value = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["JobEntryID"].ToString();
                hdfImpressinReferenceID.Value = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["JobEntryReferenceID"].ToString();
                txtImpressionNo.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["JobEntry"].ToString();
                txtSubject.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Subject"].ToString();



                hdfCustomerID.Value = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["CustomerID"].ToString();
                txtCustomerCode.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["CustomerCode"].ToString();
                txtCustomer.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Customer"].ToString();


                txtCustomerOffice.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Branch"].ToString();
                txtPateint.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Patient"].ToString();
                txtAlternateNo.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["ReferenceEntryNo"].ToString();
                txtDeliveryDate.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["ExpectedDeliveryDate"].ToString();
                txtDoctor.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Doctor"].ToString();
                //Neha
                hdfDoctorID.Value = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["DoctorID"].ToString();
                hdfCustomerOffice.Value = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["branchid"].ToString();

                txtChecklistRemarks.Content = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["CheckListRemark"].ToString();

                //hdfTicketTypeID.Value = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketTypeId"].ToString();
                //txtTicketTypecode.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketTypeCode"].ToString();
                // txtTicketType.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketType"].ToString();

                //  hdfTicketSourceID.Value = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketSourceID"].ToString();
                //  txtTicketSourcecode.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketSourceCode"].ToString();
                //  txtTicketSource.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketSource"].ToString();

                hdfAgentID.Value = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                txtAgentcode.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtAgent.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                chkProcess.Checked = Convert.ToBoolean((ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["RestrictProcess"]);
                cmbPriority.SelectedValue = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["PriorityID"].ToString();
                cmbDepartment.SelectedValue = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["DepartmentID"].ToString();
                hdfAuthEmployeeID.Value = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["AuthorizerequeryEmpID"].ToString();
                txtAuthEmployeeCode.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["AuthoEmployee"].ToString();
                cmbStatus.SelectedValue = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                cmbQueryAction.SelectedValue = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["QueryActionID"].ToString();
                txtNumberingTypeDescription.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["NumberingSystemDetail"].ToString();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                Set_Numbering_System_ViewState();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                cmbNumberingType.Enabled = false;
                Set_Grid_Value_From_DataSet(false);
                Set_Grid_Value_From_DataSet(0, false);
                //*** Screen wise changes
                lblCreatedBy.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count.ToString();

                txtRecord_top.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord_top.Text = (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count.ToString();


                //  string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode(Convert.ToInt32(hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value), 0, objLogin_Information.LoginFinancialYearID);

                // ViewState["DBCode"] = varDBCode;
                Fill_Combo_RX(Convert.ToInt32(hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value));
                cmbRXID.SelectedValue = (BL_Common.Form_Common_Method.Get_SelectedRXID(Convert.ToInt32(hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value), "")).ToString();
                if (cmbRXID.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbRXID.SelectedIndex = 1;
                }
                ViewState["ModuleID"] = cmbRXID.SelectedValue;
                if (cmbRXID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnView.Enabled = true;
                    ActivateRelatedButtons();
                }
                else
                {
                    btnView.Enabled = false;
                }
                chkProcess_CheckedChanged(null, null);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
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
                Sql_MyDataSet = (DataSet)ViewState["TM_MTicketType_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                //*** Screen wise changes
                //*** Screen wise changes
                Sql_MyDataSet.AcceptChanges();
                ViewState["TM_MTicketType_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                varReturnVal = false;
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

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                grdAttemptInfo.DataSource = null;
                grdAttemptInfo.DataBind();

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.Text = "";
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNumberingType.Items.Clear();
                    cmbNumberingType.Enabled = true;
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;


                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                }

                cmbNumberingType.Enabled = true;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtTicketNo.Text = "";
                txtNumberingTypeDescription.Text = "";
                txtReferenceEntryNo.Text = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtImpressionNo.Text = "";
                txtSubject.Text = "";
                // txtTicketTypecode.Text = "";
                // txtTicketType.Text = "";
                // txtTicketSourcecode.Text = "";
                // txtTicketSource.Text = "";
                txtAgentcode.Text = "";
                txtAgent.Text = "";
                //  txtDeliveryDayscode.Text = "";
                txtRemarks.Text = "";
                hdfCustomerID.Value = "";
                hdfImpressionNo.Value = "";
                hdfImpressinReferenceID.Value = "";
                //hdfTicketTypeID.Value = "";
                // hdfTicketSourceID.Value = "";
                hdfAgentID.Value = "";
                //  hdfDeliveryDaysID.Value = "";
                cmbPriority.SelectedValue = "0";
                cmbQueryAction.SelectedValue = "0";
                cmbStatus.SelectedValue = "0";
                chkProcess.Checked = false;
                // dtpDuedate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;
                dtpInvoiceDate.SelectedDate = null;
                // lblHrs.Text = "";
                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblRecord_top.Text = "";
                txtRecord_top.Text = "";

                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                txtCustomerOffice.Text = "";
                txtPateint.Text = "";
                txtAlternateNo.Text = "";
                txtDeliveryDate.Text = "";
                txtDoctor.Text = "";

                //Neha
                hdfDoctorID.Value = "";
                lblMsg.Text = "";

                //
                chkVoid.Enabled = true;
                chkRepeatImpression.Enabled = true;
                chkMesial.Enabled = true;
                chkDistal.Enabled = true;
                chkBuccal.Enabled = true;
                chkLingual.Enabled = true;
                chkPrepAdjustment.Enabled = true;
                chkLabial.Enabled = true;
                ChkLingual1.Enabled = true;
                ChkLineangles.Enabled = true;
                ChkAllwalls.Enabled = true;
                ChkBlockthecavity.Enabled = true;
                ChkUseasretention.Enabled = true;
                ChkMesial1.Enabled = true;
                ChkDistal1.Enabled = true;
                ChkReduceaspermarking.Enabled = true;


                lblMessage.Text = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query");


                chkOut_or_Arch.Checked = true;
                chkChange_Product.Checked = true;
                chkProductConfirm.Checked = true;
                chkNeedModels.Checked = true;
                chkExtraAlloy.Checked = true;
                chkCallDr.Checked = true;
                chkKeepCloseDiastema.Checked = true;
                chkMaintainTheDiastema.Checked = true;
                chkExtraPrep.Checked = true;
                chkOtherQuery.Checked = true;


                chkAdjustOpposing.Enabled = true;
                chkMetalSpot.Enabled = true;
                chkMetalOcclusionOnly.Enabled = true;
                chkFacing.Enabled = true;
                chkAbutment.Enabled = true;
                chkAnalog.Enabled = true;
                chkMetalTryIn.Enabled = true;
                chkReductionCoping.Enabled = true;
                chkAdjPrepMarkRed.Enabled = true;
                chkUcRepeatImpression.Enabled = true;
                chkShade.Enabled = true;
                chkStumpShade.Enabled = true;
                chkRedoReason.Enabled = true;
                chkPhotosRequired.Enabled = true;
                chkConfirmPreperation.Enabled = true;
                chkConfirmBiteRegistration.Enabled = true;
                chkBiteRegistrationNeeded.Enabled = true;
                //

                lnkbtnviewPreference.Visible = false;

                txtChecklistRemarks.Content = "";

                chkEmailEnabled.Checked = false;
                chkSMSEnabled.Checked = false;

                lblEmailSource.Text = "";
                lblSMSSource.Text = "";

                imgEmailEnabled.ImageUrl = "";
                imgEmailEnabled.AlternateText = "";
                imgEmailEnabled.ToolTip = "";

                imgSMSEnabled.ImageUrl = "";
                imgSMSEnabled.AlternateText = "";
                imgSMSEnabled.ToolTip = "";
                cmbDepartment.SelectedValue = "";
                hdfAuthEmployeeID.Value = "";
                txtAuthEmployeeCode.Text = "";
                txtAuthEmployeeCode.Enabled = false;
                lblAuthBy.Font.Bold = false;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["TM_TTicketRegister_DataAdapter"] = null;
                ViewState["TM_MTicketType_DataSet"] = null;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if (ViewState["AutomaticNumberingSystem"] != null && (bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
                chkProcess_CheckedChanged(null, null);
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Clear();
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                grdAttachments.DataSource = SQL_MyDataSet_Detail_Information;
                grdAttachments.DataBind();
                Set_Grid_Value_From_DataSet(0, true);
                ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                btnView.Enabled = false;
                cmbRXID.Items.Clear();
                foreach (Control ctrl in (pnlDetails as Panel).Controls)
                {
                    if (ctrl is CheckBox)
                    {
                        (ctrl as CheckBox).Checked = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPriority, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Priority, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDepartment, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbQueryAction, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_TM_QueryType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, txtAuthEmployeeCode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_Authorizer, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                  

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_TicketManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["TM_MTicketType_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();
                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    Fill_Combo();
                    Set_Default_Value_In_Controls();
                    Set_Operation_Button();
                    ViewState["SetReadOnlyColumn_Attachment"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Set_Grid_Value_From_DataSet(0, true);
                    Set_Grid_Value_From_DataSet(true);
                    //string jscript = "function UploadComplete(){" + ClientScript.GetPostBackEventReference(LinkButton1, "") + "};";
                    //Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "FileCompleteUpload", jscript, true);
                    txtChecklistRemarks.Content = "";
                    chkProcess_CheckedChanged(null, null);
                    // txtAuthEmployeeCode.Attributes.Add("type", "ThePassword");
                    // RadTextBox1.Attributes.Add("type", "password");

                    Session["PageNameForUploadFiles"] = "pg_tm_TTicketRegister";
                    Session["PageID"] = (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration;

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
                finally
                {
                    objWS_TicketManagement = null;
                }
            }
        }


        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpInvoiceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            SetLoginOrganizationUnitDetail();
            cmbStatus.SelectedValue = "1";
            cmbPriority.SelectedValue = "1";
            cmbDepartment.SelectedValue = "0";

            chkProcess.Checked = true;
            imgEmailEnabled.ImageUrl = "";
            imgEmailEnabled.AlternateText = "";
            imgEmailEnabled.ToolTip = "";

            imgSMSEnabled.ImageUrl = "";
            imgSMSEnabled.AlternateText = "";
            imgSMSEnabled.ToolTip = "";

        }

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
            }
        }


        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, txtTicketNo, txtTicketNo.ID, imgbtnInvoiceNo.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtImpressionNo, txtImpressionNo.ID, imgbtnImpressionNo.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType, txtTicketTypecode, txtTicketTypecode.ID, imgbtnTicketType.ID, "", 0, "");
            //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketSource, txtTicketSourcecode, txtTicketSourcecode.ID, imgbtnTicketSource.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtAgentcode, txtAgentcode.ID, imgbtnAgent.ID, "", 0, "");
            //  BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, BL_Common.Common.Enum_SoftwareSubComponent.TM_MDueTime, txtDeliveryDayscode, txtDeliveryDayscode.ID, imgbtnDeliveryDays.ID, "", 0, "");
        }

        #endregion
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if (chkVoid.Checked == false && chkRepeatImpression.Checked == false && chkMesial.Checked == false && chkDistal.Checked == false && chkBuccal.Checked == false && chkLingual.Checked == false && chkPrepAdjustment.Checked == false && chkAdjustOpposing.Checked == false && chkMetalSpot.Checked == false && chkMetalOcclusionOnly.Checked == false && chkFacing.Checked == false && chkMetalTryIn.Checked == false &&
                   chkReductionCoping.Checked == false && chkAdjPrepMarkRed.Checked == false && chkUcRepeatImpression.Checked == false && chkAbutment.Checked == false && chkAnalog.Checked == false && chkShade.Checked == false && chkStumpShade.Checked == false && chkRedoReason.Checked == false && chkPhotosRequired.Checked == false &&
                   chkConfirmPreperation.Checked == false && chkConfirmBiteRegistration.Checked == false && chkBiteRegistrationNeeded.Checked == false && chkLabial.Checked == false && ChkLingual1.Checked == false && ChkLineangles.Checked == false && ChkAllwalls.Checked == false && ChkBlockthecavity.Checked == false && ChkUseasretention.Checked == false && ChkMesial1.Checked == false && ChkDistal1.Checked == false &&
                   ChkReduceaspermarking.Checked == false && chkOut_or_Arch.Checked == false && chkChange_Product.Checked == false &&
                   chkProductConfirm.Checked == false && chkNeedModels.Checked == false && chkExtraAlloy.Checked == false &&
                   chkCallDr.Checked == false && chkKeepCloseDiastema.Checked == false && chkMaintainTheDiastema.Checked == false && chkExtraPrep.Checked == false &&
                   chkOtherQuery.Checked == false)
                {
                    ajxmngr.Alert("Please select atleast one option for Query and click arrow button to add text in query");

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnAdd);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                           objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID,
                           Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                           0,
                           "",
                           objLogin_Information.NullDate,
                           0,
                           Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value),
                           Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value),
                           "",
                           0,
                           0,
                           0,
                           0,
                           0,
                           0,
                           "", true, false, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate,
                           "", "", "", Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue), "", 0, -1, 0, 0, 0,0,"", out SQL_MyDataAdapter);
                if (txtChecklistRemarks.Content == "")
                {
                    ajxmngr.Alert("No Query Content to Save.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnAdd);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    //if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["StatusID"]) != 5)
                    //{
                    //    ajxmngr.Alert("There is already a query raised for this impression which is not yet resolved.");
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    //}

                    if (!VerifyAuthorizedUser() && rqfvAuthEmployeeCode.Visible == true)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }
                }

                if (Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value) != 0 && Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value) != 0)
                {
                    bool varResult = objWS_TicketManagement.CheckForExistingQuery(Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value));
                    if (varResult)
                    {
                        ajxmngr.Alert("There is already a query raised for this impression which is not yet resolved.");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (chkProcess.Checked == false)
                {
                    if ((Session["RestrictProcessDTO"] as List<RestrictProcessDTO>) == null)
                    {
                        //ajxmngr.Alert("Please Select Product and Process for the Impression no.");
                        ajxmngr.Alert("Please select any Product and Process to restrict,click button 'Product & Process'.");
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (cmbQueryAction.SelectedValue == "" || cmbQueryAction.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please select Query Action");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbQueryAction);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

        }

        protected void btnSaveWithEmail_Click(object sender, EventArgs e)
        {
            Save_Click(true);
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            Save_Click(false);
        }

        void Save_Click(bool MailToSend)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] != null))
                    {
                        objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                        string varTicketTypeCode;
                        int varError_Number = 0;
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        try
                        {
                            SaveFilesToServer((DataSet)ViewState["PP_TicketAttachments_DataSet"]);

                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                                //*** Screen wise changes for parameters
                                //varError_Number = objWS_TicketManagement.TM_MTicketType_Update(
                                //    Convert.ToInt32((ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows[pvarDataSet_RowCounter]["TicketTypeID"].ToString()), txtTicketNo.Text.Trim(), txtDescription.Text.Trim(), objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"]);

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {
                                        Set_Control_Value_From_DataSet();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                    }
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                                }
                                //$$$ If update into database is not sucessful
                                else
                                {
                                    //$$$ If Unique Key Violation 
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    }
                                    //$$$ If Other than Unique Key Violation 
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                                }
                            }
                            //$$$ If Screen is in insert mode then insert record
                            else
                            {
                                //Assigning Other Info Checkbox value to DTO
                                BL_Common.TM_TTicketRegister_OtherInfoDTO tm_TTicketRegister_OtherInfoDTO = new BL_Common.TM_TTicketRegister_OtherInfoDTO();
                                tm_TTicketRegister_OtherInfoDTO.Void = chkVoid.Checked;
                                tm_TTicketRegister_OtherInfoDTO.RepeatImpression = chkRepeatImpression.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Mesial = chkMesial.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Distal = chkDistal.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Buccal = chkBuccal.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Lingual = chkLingual.Checked;
                                tm_TTicketRegister_OtherInfoDTO.PrepAdjustment = chkPrepAdjustment.Checked;
                                tm_TTicketRegister_OtherInfoDTO.AdjustOpposing = chkAdjustOpposing.Checked;
                                tm_TTicketRegister_OtherInfoDTO.MetalSpot = chkMetalSpot.Checked;
                                tm_TTicketRegister_OtherInfoDTO.MetalOcclusionOnly = chkMetalOcclusionOnly.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Facing = chkFacing.Checked;
                                tm_TTicketRegister_OtherInfoDTO.MetalTryIn = chkMetalTryIn.Checked;
                                tm_TTicketRegister_OtherInfoDTO.ReductionCoping = chkReductionCoping.Checked;
                                tm_TTicketRegister_OtherInfoDTO.AdjPrepMarkRed = chkAdjPrepMarkRed.Checked;
                                tm_TTicketRegister_OtherInfoDTO.ucRepeatImpression = chkUcRepeatImpression.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Abutment = chkAbutment.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Analog = chkAnalog.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Shade = chkShade.Checked;
                                tm_TTicketRegister_OtherInfoDTO.StumpShade = chkStumpShade.Checked;
                                tm_TTicketRegister_OtherInfoDTO.RedoReason = chkRedoReason.Checked;
                                tm_TTicketRegister_OtherInfoDTO.PhotosRequired = chkPhotosRequired.Checked;
                                tm_TTicketRegister_OtherInfoDTO.ConfirmPreperation = chkConfirmPreperation.Checked;
                                tm_TTicketRegister_OtherInfoDTO.ConfirmBiteRegistration = chkConfirmBiteRegistration.Checked;
                                tm_TTicketRegister_OtherInfoDTO.BiteRegistrationNeeded = chkBiteRegistrationNeeded.Checked;
                                //<<<<<<<<<<<<<<<<<<------------ViVeK-------->>>>>>>>>>>>>>>>>>>>>
                                tm_TTicketRegister_OtherInfoDTO.Labial = chkLabial.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Lingual1 = ChkLingual1.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Lineangles = ChkLineangles.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Allwalls = ChkAllwalls.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Blockthecavity = ChkBlockthecavity.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Useasretention = ChkUseasretention.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Mesial1 = ChkMesial1.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Distal1 = ChkDistal1.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Reduceaspermarking = ChkReduceaspermarking.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Out_or_Arch = chkOut_or_Arch.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Change_Product = chkChange_Product.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Product_Confirm = chkProductConfirm.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Need_Models = chkNeedModels.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Extra_Alloy = chkExtraAlloy.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Call_Dr = chkCallDr.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Keep_Close_Diastema = chkKeepCloseDiastema.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Maintain_The_Diastema = chkMaintainTheDiastema.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Extra_Prep = chkExtraPrep.Checked;
                                tm_TTicketRegister_OtherInfoDTO.Other_Query = chkOtherQuery.Checked;

                                //*** Screen wise changes for parameters
                                varError_Number = objWS_TicketManagement.TM_TTicketRegister_Insert(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                                    objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOrganizationUnitID.Value),
                                    objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID,
                                    Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                      txtTicketNo.Text.Trim(),
                                      Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                                       Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                       Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value),
                                       Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value),
                                       txtSubject.Text, 0,
                                       Convert.ToInt32(cmbPriority.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPriority.SelectedValue),
                                       Convert.ToInt32(cmbDepartment.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDepartment.SelectedValue),
                                       // Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                       1, 0,
                                      Convert.ToInt32(hdfAgentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAgentID.Value), 0,
                                      txtRemarks.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID,
                                     (bool)ViewState["AutomaticNumberingSystem"], chkProcess.Checked, txtChecklistRemarks.Content, objLogin_Information.NullDate, txtImpressionNo.Text.Trim(),
                                     (DataSet)ViewState["PP_TicketAttachments_DataSet"],
                                     (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] as DataSet), tm_TTicketRegister_OtherInfoDTO, MailToSend, Convert.ToInt32(hdfAuthEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthEmployeeID.Value), out varTicketTypeCode,
                                         (((Session["RestrictProcessDTO"] as List<RestrictProcessDTO>) == null ? null : Session["RestrictProcessDTO"] as List<RestrictProcessDTO>)),
                                         txtAlternateNo.Text, txtOrganizationUnit.Text,
                                          Convert.ToInt32(cmbQueryAction.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbQueryAction.SelectedValue)
                                     );

                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                                    //{
                                    //    try
                                    //    {
                                    //        FireBaseActivity(varTicketTypeCode, "ChatPage", "", 9005, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                                           
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        ajxmngr.Alert(ex.Message);
                                    //        //
                                    //        throw;
                                    //    }
                                    //}
                                    if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                                    {
                                        try
                                        {

                                            Cometchat_Activity(txtImpressionNo.Text.Trim(), 9005);
                                        }
                                        catch (Exception ex)
                                        {
                                            ajxmngr.Alert(ex.Message);
                                            //
                                            throw;
                                        }
                                    }
                                    Clear_Page_Control(true);
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varTicketTypeCode;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                                }
                                //$$$ If insert into database is not sucessful
                                else
                                {
                                    //$$$ If Unique Key Violation 
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    }
                                    //$$$ If Other than Unique Key Violation 
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                    }
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                ajxmngr.Alert(ex.Message);
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert(ex.Message);
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                        }
                        finally
                        {
                            objWS_TicketManagement = null;
                        }
                    }
                }
            }
        }

        private void SaveFilesToServer(DataSet AttachmentsDataSet)
        {
            //Get the Folder path
            string FolderPath;
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Cases_Communication);
            if (dsServerPath != null)
            {
                FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                string CurrentMonth = DateTime.Now.ToString("MMMM");
                string CurrentYear = DateTime.Now.ToString("yyyy");
                string ImpNo = txtImpressionNo.Text;
                if (ImpNo != "")
                {
                    FolderPath = FolderPath + CurrentYear + "/" + CurrentMonth + "/" + ImpNo + "/";
                }
                else
                {
                    FolderPath = FolderPath + CurrentYear + "/" + CurrentMonth + "/";
                }

                int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);

                string ContainerName = Convert.ToString(dsServerPath.Tables[0].Rows[0]["ContainerName"]);
                string AzureFolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["FolderPath"]);

                if (ImpNo != "")
                {
                    AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, CurrentYear, CurrentMonth, ImpNo);
                }
                else
                {
                    AzureFolderPath = System.IO.Path.Combine(AzureFolderPath, CurrentYear, CurrentMonth);
                }



                string StorageConnectionString = Convert.ToString(dsServerPath.Tables[0].Rows[0]["StorageConnectionString"]);


                AttachmentsDataSet.Tables[0].Rows.Cast<DataRow>().ToList().ForEach(r => r.SetField("PhysicalFilePath", FolderPath));
                ViewState["PP_TicketAttachments_DataSet"] = AttachmentsDataSet;

                //Save files to server
                foreach (DataRow drow in AttachmentsDataSet.Tables[0].Rows)
                {
                    if (Convert.ToBoolean(drow["delete"]) == false)
                    {
                        string FileType = Convert.ToString(drow["FileType"]).ToUpper();
                        string FileName = Convert.ToString(drow["FileName"]).ToUpper();


                        if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                        {
                            if (!System.IO.Directory.Exists(FolderPath))
                            {
                                System.IO.Directory.CreateDirectory(FolderPath);
                            }

                            byte[] imageBytes = (byte[])drow["FileContent"];
                            if (imageBytes != null)
                            {
                                System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;

                                using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imageBytes))
                                {
                                    if (FileType.ToUpper() == "GIF" ||
                                        FileType.ToUpper() == "PNG" ||
                                        FileType.ToUpper() == "JPG" ||
                                        FileType.ToUpper() == "JPEG")
                                    {
                                        if (FileType.ToUpper().Equals("JPG") || FileType.ToUpper().Equals("JPEG"))
                                            format = System.Drawing.Imaging.ImageFormat.Jpeg;
                                        if (FileType.ToUpper().Equals("PNG"))
                                            format = System.Drawing.Imaging.ImageFormat.Png;
                                        if (FileType.ToUpper().Equals("GIF"))
                                            format = System.Drawing.Imaging.ImageFormat.Gif;

                                        System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
                                        if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                        {
                                            try
                                            {
                                                img.Save(FolderPath + FileName + "." + FileType, format);

                                                //Orginal FileName Save
                                                // string OrgFileName = FolderPath + FileName + "." + FileType;

                                                //Change Formate in 160 Pixel 
                                                //byte[] ImageByte_new;
                                                //byte[] ImageByte_new1;
                                                //string varFileName1 = OrgFileName + "_160" + "." + FileType;
                                                //System.Drawing.Image x1 = (Bitmap)((new ImageConverter()).ConvertFrom(imageBytes));
                                                //ImageByte_new = BL_Common.ImageHelper.ResizeByteArraytoImage(x1, 160, 160);

                                                //System.IO.MemoryStream ms1 = new System.IO.MemoryStream(ImageByte_new);
                                                //System.Drawing.Image img1 = System.Drawing.Image.FromStream(ms1);
                                                //img1.Save(varFileName1, format);

                                                //Change Formate in 360 Pixel

                                                //string varFileName2 = OrgFileName + "_360" + "." + FileType;
                                                //System.Drawing.Image x2 = (Bitmap)((new ImageConverter()).ConvertFrom(imageBytes));
                                                //ImageByte_new1 = BL_Common.ImageHelper.ResizeByteArraytoImage(x2, 360, 360);

                                                //System.IO.MemoryStream ms2 = new System.IO.MemoryStream(ImageByte_new1);
                                                //System.Drawing.Image img2 = System.Drawing.Image.FromStream(ms2);
                                                //img2.Save(varFileName2, format);
                                            }
                                            catch (Exception ex)
                                            {
                                                ajxmngr.Alert(ex.Message);
                                                //
                                            }
                                        }

                                    }
                                    else
                                    {
                                        if (FileType.ToUpper().Equals("PDF"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                        if (FileType.ToUpper().Equals("DOC") || FileType.ToUpper().Equals("DOCX"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                            {
                                                byte[] wordContent = imageBytes;

                                                var tmpFile = FolderPath + FileName + "." + FileType;
                                                var tmpFileStream = File.OpenWrite(tmpFile);
                                                tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                                tmpFileStream.Close();
                                            }
                                        }
                                        if (FileType.ToUpper().Equals("XLS") || FileType.ToUpper().Equals("XLSX"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                        if (FileType.ToUpper().Equals("MP3") || FileType.ToUpper().Equals("WAV") || FileType.ToUpper().Equals("OGG") || FileType.ToUpper().Equals("3GPP") || FileType.ToUpper().Equals("3GP"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                        if (FileType.ToUpper().Equals("RAR") || FileType.ToUpper().Equals("RAR"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                        if (FileType.ToUpper().Equals("ZIP") || FileType.ToUpper().Equals("ZIP"))
                                        {
                                            if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                                File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                        }
                                    }
                                }

                            }
                        }
                        else
                        {
                            try
                            {
                                #region Cloud storage code...
                                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(StorageConnectionString);
                                CloudBlobClient bc = storageAccount.CreateCloudBlobClient();
                                CloudBlobContainer container = bc.GetContainerReference(System.IO.Path.Combine(ContainerName, AzureFolderPath));
                                //container.CreateIfNotExists();

                                string fullpath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query/" + FileName + "." + FileType);
                                string key = Path.GetFileName(fullpath);
                                new BL_Common.AzureStorage().UploadBlob(container, key, fullpath);

                                //Delte temp file 
                                if (File.Exists(fullpath))
                                    File.Delete(fullpath);

                                #endregion
                            }
                            catch (Exception ex)
                            {
                                ajxmngr.Alert(ex.Message);
                                lblMessage.Text = ex.Message;
                            }
                        }
                    }
                }

                DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query"));
                FileInfo[] args = dinfo.GetFiles();

                for (int j = 0; j < args.Length; j++)
                {
                    args[j].Delete();
                }
            }
        }

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                //SQL_MyDataSet_Detail_Information = (DataSet)ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"];

                //for (int i = 0; i < grdChecklist.Items.Count; i++)
                //{
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] = (grdChecklist.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"] = (grdChecklist.Items[i]["Remarks"].Controls[0] as TextBox).Text;
                //}
                //ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    Sql_MyDataSet = objWS_TicketManagement.TM_TTicketRegister_Search(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                                objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID,
                                0,
                                0,
                                txtTicketNo.Text.Trim(),
                                  objLogin_Information.NullDate,
                                  0, 0, 0, "", 0, 0, 0, 0, 0, 0, "", true, false, objLogin_Information.NullDate, 
                                  objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate, "", "", "", 
                                  Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue), "", 0, -1, 0, 0, 0,0,"", out SQL_MyDataAdapter); ViewState["Search_From_TextChange"] = false;
                }

                //Search_Component
                else
                {
                    //*** Screen wise changes for parameter
                    Sql_MyDataSet = objWS_TicketManagement.TM_TTicketRegister_Search(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                                objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                txtTicketNo.Text.Trim(),
                                  Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpInvoiceDate.SelectedDate)),
                                   Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                   Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value),
                                   Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value),
                                   txtSubject.Text,

                                   0,
                                   Convert.ToInt32(cmbPriority.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPriority.SelectedValue),


                                   Convert.ToInt32(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                   0,
                                  Convert.ToInt32(hdfAgentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAgentID.Value),
                                  0,
                                  txtRemarks.Text.Trim(), true, false, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate, "", "", "", Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue), "", 0, -1, 0, 0,
                                   Convert.ToInt32(cmbQueryAction.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbQueryAction.SelectedValue),0,"", out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                {
                    ViewState["TM_MTicketType_DataSet"] = Sql_MyDataSet;
                    Session["TM_TTicketRegister_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    GetOtherInformation();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
            finally
            {
                objWS_TicketManagement = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }


        private void GetOtherInformation()
        {
            try
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                List<BL_Common.TM_TTicketRegister_OtherInfoDTO> tm_TTicketRegister_OtherInfoDTOList = new List<BL_Common.TM_TTicketRegister_OtherInfoDTO>();
                DataSet dsOtherInfo = objWS_TicketManagement.TM_TTicketRegister_Search_Other_Information(txtTicketNo.Text.Trim());
                tm_TTicketRegister_OtherInfoDTOList = BL_Common.Helper.DataTableToList<BL_Common.TM_TTicketRegister_OtherInfoDTO>(dsOtherInfo.Tables[0]);
                if (tm_TTicketRegister_OtherInfoDTOList != null && tm_TTicketRegister_OtherInfoDTOList.Count > 0)
                {
                    BL_Common.TM_TTicketRegister_OtherInfoDTO tm_TTicketRegister_OtherInfoDTO = tm_TTicketRegister_OtherInfoDTOList[0];
                    chkVoid.Checked = tm_TTicketRegister_OtherInfoDTO.Void;
                    chkRepeatImpression.Checked = tm_TTicketRegister_OtherInfoDTO.RepeatImpression;
                    chkMesial.Checked = tm_TTicketRegister_OtherInfoDTO.Mesial;
                    chkDistal.Checked = tm_TTicketRegister_OtherInfoDTO.Distal;
                    chkBuccal.Checked = tm_TTicketRegister_OtherInfoDTO.Buccal;
                    chkLingual.Checked = tm_TTicketRegister_OtherInfoDTO.Lingual;
                    chkPrepAdjustment.Checked = tm_TTicketRegister_OtherInfoDTO.PrepAdjustment;
                    chkAdjustOpposing.Checked = tm_TTicketRegister_OtherInfoDTO.AdjustOpposing;
                    chkMetalSpot.Checked = tm_TTicketRegister_OtherInfoDTO.MetalSpot;
                    chkMetalOcclusionOnly.Checked = tm_TTicketRegister_OtherInfoDTO.MetalOcclusionOnly;
                    chkFacing.Checked = tm_TTicketRegister_OtherInfoDTO.Facing;
                    chkMetalTryIn.Checked = tm_TTicketRegister_OtherInfoDTO.MetalTryIn;
                    chkReductionCoping.Checked = tm_TTicketRegister_OtherInfoDTO.ReductionCoping;
                    chkAdjPrepMarkRed.Checked = tm_TTicketRegister_OtherInfoDTO.AdjPrepMarkRed;
                    chkUcRepeatImpression.Checked = tm_TTicketRegister_OtherInfoDTO.ucRepeatImpression;
                    chkAbutment.Checked = tm_TTicketRegister_OtherInfoDTO.Abutment;
                    chkAnalog.Checked = tm_TTicketRegister_OtherInfoDTO.Analog;
                    chkShade.Checked = tm_TTicketRegister_OtherInfoDTO.Shade;
                    chkStumpShade.Checked = tm_TTicketRegister_OtherInfoDTO.StumpShade;
                    chkRedoReason.Checked = tm_TTicketRegister_OtherInfoDTO.RedoReason;
                    chkPhotosRequired.Checked = tm_TTicketRegister_OtherInfoDTO.PhotosRequired;
                    chkConfirmPreperation.Checked = tm_TTicketRegister_OtherInfoDTO.ConfirmPreperation;
                    chkConfirmBiteRegistration.Checked = tm_TTicketRegister_OtherInfoDTO.ConfirmBiteRegistration;
                    chkBiteRegistrationNeeded.Checked = tm_TTicketRegister_OtherInfoDTO.BiteRegistrationNeeded;
                    ////<<<<<<<<<<<<<<<<<<------------ViVeK-------->>>>>>>>>>>>>>>>>>>>>
                    chkLabial.Checked = tm_TTicketRegister_OtherInfoDTO.Labial;
                    ChkLingual1.Checked = tm_TTicketRegister_OtherInfoDTO.Lingual1;
                    ChkLineangles.Checked = tm_TTicketRegister_OtherInfoDTO.Lineangles;
                    ChkAllwalls.Checked = tm_TTicketRegister_OtherInfoDTO.Allwalls;
                    ChkBlockthecavity.Checked = tm_TTicketRegister_OtherInfoDTO.Blockthecavity;
                    ChkUseasretention.Checked = tm_TTicketRegister_OtherInfoDTO.Useasretention;
                    ChkMesial1.Checked = tm_TTicketRegister_OtherInfoDTO.Mesial1;
                    ChkDistal1.Checked = tm_TTicketRegister_OtherInfoDTO.Distal1;
                    ChkReduceaspermarking.Checked = tm_TTicketRegister_OtherInfoDTO.Reduceaspermarking;

                    chkOut_or_Arch.Checked = tm_TTicketRegister_OtherInfoDTO.Out_or_Arch;
                    chkChange_Product.Checked = tm_TTicketRegister_OtherInfoDTO.Change_Product;
                    chkProductConfirm.Checked = tm_TTicketRegister_OtherInfoDTO.Product_Confirm;
                    chkNeedModels.Checked = tm_TTicketRegister_OtherInfoDTO.Need_Models;
                    chkExtraAlloy.Checked = tm_TTicketRegister_OtherInfoDTO.Extra_Alloy;
                    chkCallDr.Checked = tm_TTicketRegister_OtherInfoDTO.Call_Dr;
                    chkKeepCloseDiastema.Checked = tm_TTicketRegister_OtherInfoDTO.Keep_Close_Diastema;
                    chkMaintainTheDiastema.Checked = tm_TTicketRegister_OtherInfoDTO.Maintain_The_Diastema;
                    chkExtraPrep.Checked = tm_TTicketRegister_OtherInfoDTO.Extra_Prep;
                    chkOtherQuery.Checked = tm_TTicketRegister_OtherInfoDTO.Other_Query;
                }
                foreach (Control ctrl in (pnlDetails as Panel).Controls)
                {
                    if (ctrl is CheckBox)
                    {
                        (ctrl as CheckBox).Enabled = false;
                    }
                }
            }
            catch (Exception ex) { ajxmngr.Alert(ex.Message); }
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
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["TM_MTicketType_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count;
                    int varDeletedTicketID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows[(int)ViewState["DataSet_RowCounter"]]["TicketRegisterID"].ToString());
                    int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"].ToString());

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_TicketManagement.TM_TTicketRegister_Delete(varDeletedTicketID, varDeletedReferenceID, txtTicketNo.Text.Trim());

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["TM_MTicketType_DataSet"] = Sql_MyDataSet;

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
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                }
                finally
                {
                    objWS_TicketManagement = null;
                    Sql_MyDataSet = null;
                }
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["TM_TTicketRegister_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["TM_MTicketType_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
            finally
            {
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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["TM_MTicketType_DataSet"] as DataSet).Tables[pconstDataSet_Table_TM_MTicketType].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent.Length > 2)
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTicketNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtTicketNo);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            if (txtTicketNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Numbering_System_ViewState();
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    txtNumberingTypeDescription.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                }
                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                txtNumberingTypeDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                            if (txtCustomerCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_TM:
                                    {
                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNo);
                                            varControlArrayList.Add(hdfImpressinReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            varControlArrayList.Add(txtCustomerOffice);
                                            varControlArrayList.Add(txtPateint);
                                            varControlArrayList.Add(txtAlternateNo);
                                            varControlArrayList.Add(txtDeliveryDate);
                                            varControlArrayList.Add(txtDoctor);
                                            varControlArrayList.Add(chkSMSEnabled);
                                            varControlArrayList.Add(chkEmailEnabled);
                                            varControlArrayList.Add(lblEmailSource);
                                            varControlArrayList.Add(lblSMSSource);
                                            varControlArrayList.Add(hdfDoctorID);
                                            varControlArrayList.Add(hdfQueryNotAllowed);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (txtImpressionNo.Text != "")
                                            {
                                                if (txtImpressionNo.Text != "")
                                                {
                                                    //if (ImpressionResolved() == false)
                                                    //{
                                                    //    return;
                                                    //}
                                                }
                                                //ajxmngr.Alert("Query Is Not Allowed For Provided Impression No.'s Doctor.");
                                                DoNotAllowQueries(hdfQueryNotAllowed.Value.ToString().Split(new Char[] { ',' }));

                                                //string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode(Convert.ToInt32(hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value), 0, objLogin_Information.LoginFinancialYearID);

                                                // ViewState["DBCode"] = varDBCode;
                                                Fill_Combo_RX(Convert.ToInt32(hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value));
                                                cmbRXID.SelectedValue = (BL_Common.Form_Common_Method.Get_SelectedRXID(Convert.ToInt32(hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value), "")).ToString();
                                                if (cmbRXID.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    cmbRXID.SelectedIndex = 1;
                                                }
                                                ViewState["ModuleID"] = cmbRXID.SelectedValue;
                                                if (cmbRXID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                {
                                                    btnView.Enabled = true;
                                                    ActivateRelatedButtons();
                                                }
                                                else
                                                {
                                                    btnView.Enabled = false;
                                                }


                                                //Email Notification Checking...

                                                if (chkEmailEnabled.Checked)
                                                {
                                                    lblEmailSource.Text = "Source - " + lblEmailSource.Text;

                                                    imgEmailEnabled.ImageUrl = "../Image/mail_tick.png";
                                                    imgEmailEnabled.AlternateText = "Enabled";
                                                    imgEmailEnabled.ToolTip = "Email Notification enabled.";
                                                }
                                                else
                                                {
                                                    imgEmailEnabled.ImageUrl = "../Image/mail_cross.png";
                                                    imgEmailEnabled.AlternateText = "Not Enabled";
                                                    imgEmailEnabled.ToolTip = "Email Notification is not enabled.";
                                                }

                                                if (chkSMSEnabled.Checked)
                                                {
                                                    imgSMSEnabled.ImageUrl = "../Image/SMSEnabled.png";
                                                    imgSMSEnabled.AlternateText = "Enabled";
                                                    imgSMSEnabled.ToolTip = "SMS Notification enabled.";
                                                }
                                                else
                                                {
                                                    imgSMSEnabled.ImageUrl = "../Image/SMSDisabled.png";
                                                    imgSMSEnabled.AlternateText = "Not Enabled";
                                                    imgSMSEnabled.ToolTip = "SMS Notification is not enabled.";
                                                }


                                                DataSet dsTicketRegInfo = new BL_Common.Form_Common_Method().Get_TicketRegisterInfo(txtImpressionNo.Text);
                                                if (dsTicketRegInfo != null && dsTicketRegInfo.Tables[0].Rows.Count > 0)
                                                {
                                                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                                                    objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                                                    SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_Attempt_Information(
                                                        (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                                                                   Convert.ToInt32(dsTicketRegInfo.Tables[0].Rows[0]["TicketRegisterID"]),
                                                                   Convert.ToInt32(dsTicketRegInfo.Tables[0].Rows[0]["ReferenceID"]), 0,
                                                                   Convert.ToString(dsTicketRegInfo.Tables[0].Rows[0]["TicketNo"]),
                                                                   objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID);

                                                    if ((SQL_MyDataSet_Detail_Information as DataSet).Tables[0].Rows.Count != 0)
                                                    {
                                                        ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
                                                        txtAuthEmployeeCode.Enabled = true;
                                                        lblAuthBy.Font.Bold = true;
                                                        rqfvAuthEmployeeCode.Visible = true;
                                                    }
                                                    else
                                                    {
                                                        txtAuthEmployeeCode.Enabled = false;
                                                        lblAuthBy.Font.Bold = false;
                                                        rqfvAuthEmployeeCode.Visible = false;
                                                    }
                                                    grdAttemptInfo.DataSource = SQL_MyDataSet_Detail_Information;
                                                    grdAttemptInfo.DataBind();
                                                    ViewState["grdAttemptInfo"] = SQL_MyDataSet_Detail_Information;
                                                }
                                                else
                                                {
                                                    grdAttemptInfo.DataSource = null;
                                                    grdAttemptInfo.DataBind();
                                                }

                                                ScriptManager.RegisterStartupScript(this, this.GetType(), "SuppressHeight", "SuppressHeight();", true);

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSubject);
                                            }
                                            else
                                            {
                                                cmbRXID.Items.Clear();
                                                ViewState["ModuleID"] = 0;
                                                btnView.Enabled = false;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAgentcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAgentID);
                                            varControlArrayList.Add(txtAgentcode);
                                            varControlArrayList.Add(txtAgent);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAgentID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAgentcode);
                                            }
                                            else
                                            {
                                                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryDayscode);
                                            }
                                        }
                                    }
                                    break;
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketSource:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtTicketSourcecode.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfTicketSourceID);
                                    //            varControlArrayList.Add(txtTicketSourcecode);
                                    //            varControlArrayList.Add(txtTicketSource);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            if (hdfTicketSourceID.Value == "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketSourcecode);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAgentcode);
                                    //            }
                                    //        }
                                    //    }
                                    //    break;

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtTicketTypecode.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfTicketTypeID);
                                    //            varControlArrayList.Add(txtTicketTypecode);
                                    //            varControlArrayList.Add(txtTicketType);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            if (hdfTicketTypeID.Value == "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketTypecode);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriority);
                                    //            }
                                    //        }
                                    //    }
                                    //    break;

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MDueTime:
                                    //    {
                                    //        if (varSearchComponent[2].ToString() == txtDeliveryDayscode.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(hdfDeliveryDaysID);
                                    //            varControlArrayList.Add(txtDeliveryDayscode);
                                    //            varControlArrayList.Add(null);
                                    //            varControlArrayList.Add(lblHrs);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                    //            if (hdfDeliveryDaysID.Value == "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryDayscode);
                                    //            }
                                    //            else
                                    //            {
                                    //                dtpDuedate.SelectedDate = objLogin_Information.ServerDate.AddHours(Convert.ToDouble(lblHrs.Text));
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDuedate);
                                    //            }
                                    //        }
                                    //    }
                                    //    break;

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void txtTicketNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtTicketNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTicketNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtTicketNo.Text.Trim(), "", 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Transactionnumber"].ToString() != "")
            {
                txtTicketNo.Text = My_DataRow["Transactionnumber"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            txtImpressionNo.Text = "";
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }

        }

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketNo);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }

            if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvTicketNo.Enabled = true;
                lblInvoiceNo.Font.Bold = true;
                lblInvoiceNo.Font.Italic = true;
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvTicketNo.Enabled = false;
                lblInvoiceNo.Font.Bold = false;
                lblInvoiceNo.Font.Italic = false;
            }

        }

        protected void imgbtnInvoiceNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTicketNo_TextChanged(sender, e);
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, true, true, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }

            }


        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void DoNotAllowQueries(string[] QueryTypes)
        {
            chkVoid.Checked = false;
            chkRepeatImpression.Checked = false;
            chkMesial.Checked = false;
            chkDistal.Checked = false;
            chkBuccal.Checked = false;
            chkLingual.Checked = false;
            chkPrepAdjustment.Checked = false;
            chkAdjustOpposing.Checked = false;
            chkMetalSpot.Checked = false;
            chkMetalOcclusionOnly.Checked = false;
            chkFacing.Checked = false;
            chkAbutment.Checked = false;
            chkAnalog.Checked = false;
            chkMetalTryIn.Checked = false;
            chkReductionCoping.Checked = false;
            chkAdjPrepMarkRed.Checked = false;
            chkUcRepeatImpression.Checked = false;
            chkShade.Checked = false;
            chkStumpShade.Checked = false;
            chkRedoReason.Checked = false;
            chkPhotosRequired.Checked = false;
            chkConfirmPreperation.Checked = false;
            chkConfirmBiteRegistration.Checked = false;
            chkBiteRegistrationNeeded.Checked = false;
            txtChecklistRemarks.Content = "";

            chkVoid.Enabled = true;
            chkRepeatImpression.Enabled = true;
            chkMesial.Enabled = true;
            chkDistal.Enabled = true;
            chkBuccal.Enabled = true;
            chkLingual.Enabled = true;
            chkPrepAdjustment.Enabled = true;
            chkAdjustOpposing.Enabled = true;
            chkMetalSpot.Enabled = true;
            chkMetalOcclusionOnly.Enabled = true;
            chkFacing.Enabled = true;
            chkAbutment.Enabled = true;
            chkAnalog.Enabled = true;
            chkMetalTryIn.Enabled = true;
            chkReductionCoping.Enabled = true;
            chkAdjPrepMarkRed.Enabled = true;
            chkUcRepeatImpression.Enabled = true;
            chkShade.Enabled = true;
            chkStumpShade.Enabled = true;
            chkRedoReason.Enabled = true;
            chkPhotosRequired.Enabled = true;
            chkConfirmPreperation.Enabled = true;
            chkConfirmBiteRegistration.Enabled = true;
            chkBiteRegistrationNeeded.Enabled = true;
            txtChecklistRemarks.Content = "";


            chkOut_or_Arch.Checked = false;
            chkChange_Product.Checked = false;
            chkProductConfirm.Checked = false;
            chkNeedModels.Checked = false;
            chkExtraAlloy.Checked = false;
            chkCallDr.Checked = false;
            chkKeepCloseDiastema.Checked = false;
            chkMaintainTheDiastema.Checked = false;
            chkExtraPrep.Checked = false;
            chkOtherQuery.Checked = false;

            chkOut_or_Arch.Enabled = true;
            chkChange_Product.Enabled = true;
            chkProductConfirm.Enabled = true;
            chkNeedModels.Enabled = true;
            chkExtraAlloy.Enabled = true;
            chkCallDr.Enabled = true;
            chkKeepCloseDiastema.Enabled = true;
            chkMaintainTheDiastema.Enabled = true;
            chkExtraPrep.Enabled = true;
            chkOtherQuery.Enabled = true;

            chkConfirmBiteRegistration.Enabled = true;

            //New Requirement
            //  string[] QueryTypes = My_DataRow["QueryNotAllowed"].ToString().Split(new Char[] { ',' });
            if (QueryTypes.Contains("1"))
                lblMsg.Text = "Doctor Has Denied Query Generation For Disabled Query Preferences.";
            else
                lblMsg.Text = "";

            if (QueryTypes.Length > 1)
            {
                if (QueryTypes[0] == "1")//Imp. not Clear
                {
                    chkVoid.Enabled = false;
                    chkRepeatImpression.Enabled = false;
                }
                else
                {
                    chkVoid.Enabled = true;
                    chkRepeatImpression.Enabled = true;
                }

                if (QueryTypes[1] == "1")//Margin
                {
                    chkMesial.Enabled = false;
                    chkDistal.Enabled = false;
                    chkBuccal.Enabled = false;
                    chkLingual.Enabled = false;
                }
                else
                {
                    chkMesial.Enabled = true;
                    chkDistal.Enabled = true;
                    chkBuccal.Enabled = true;
                    chkLingual.Enabled = true;
                }

                if (QueryTypes[2] == "1")//Occlusal Clearance
                {
                    chkPrepAdjustment.Enabled = false;
                    chkAdjustOpposing.Enabled = false;
                    chkMetalSpot.Enabled = false;
                    chkMetalOcclusionOnly.Enabled = false;
                    chkFacing.Enabled = false;
                }
                else
                {
                    chkPrepAdjustment.Enabled = true;
                    chkAdjustOpposing.Enabled = true;
                    chkMetalSpot.Enabled = true;
                    chkMetalOcclusionOnly.Enabled = true;
                    chkFacing.Enabled = true;
                }

                if (QueryTypes[3] == "1")//Implant Parts Needed
                {
                    chkAbutment.Enabled = false;
                    chkAnalog.Enabled = false;
                }
                else
                {
                    chkAbutment.Enabled = true;
                    chkAnalog.Enabled = true;
                }

                if (QueryTypes[4] == "1")//Path Of Insertion(Undercut)
                {
                    chkMetalTryIn.Enabled = false;
                    chkReductionCoping.Enabled = false;
                    chkAdjPrepMarkRed.Enabled = false;
                    chkUcRepeatImpression.Enabled = false;
                }
                else
                {
                    chkMetalTryIn.Enabled = true;
                    chkReductionCoping.Enabled = true;
                    chkAdjPrepMarkRed.Enabled = true;
                    chkUcRepeatImpression.Enabled = true;
                }

                if (QueryTypes[5] == "1")//Shade
                    chkShade.Enabled = false;
                else
                    chkShade.Enabled = true;

                if (QueryTypes[6] == "1")//Stump Shade
                    chkStumpShade.Enabled = false;
                else
                    chkStumpShade.Enabled = true;

                if (QueryTypes[7] == "1")//Redo Reason
                    chkRedoReason.Enabled = false;
                else
                    chkRedoReason.Enabled = true;

                if (QueryTypes[8] == "1")//Photos Required
                    chkPhotosRequired.Enabled = false;
                else
                    chkPhotosRequired.Enabled = true;

                if (QueryTypes[9] == "1")//Confirm Prep.
                    chkConfirmPreperation.Enabled = false;
                else
                    chkConfirmPreperation.Enabled = true;

                if (QueryTypes[10] == "1")//Confirm Bite Reg.
                    chkConfirmBiteRegistration.Enabled = false;
                else
                    chkConfirmBiteRegistration.Enabled = true;


                if (QueryTypes[11] == "1")//Bite Reg. Needed
                    chkBiteRegistrationNeeded.Enabled = false;
                else
                    chkBiteRegistrationNeeded.Enabled = true;
            }
        }

        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value) == 0)
            {
                txtImpressionNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert("Please Provide Organization Unit");
                return;
            }
            //DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_TM,
            //txtImpressionNo.Text.Trim(),
            //false,
            //Convert.ToBoolean(ViewState["ImageButtonClicked"]),
            //txtImpressionNo.ID, out My_DataRow,
            //txtImpressionNo.Text.Trim(),
            //0,
            //Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));

            try
            {
                DataSet Ds = new BL_Common.Form_Common_Method().Get_PP_TJobEntry_TM(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                objLogin_Information.LoginUserID, txtImpressionNo.Text.Trim(), 0);

                if (Ds != null && Ds.Tables[0].Rows.Count != 0)
                {
                    txtImpressionNo.Text = Ds.Tables[0].Rows[0]["TransactionNumber"].ToString();
                    hdfImpressionNo.Value = Ds.Tables[0].Rows[0]["JobEntryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Ds.Tables[0].Rows[0]["JobEntryID"].ToString();
                    hdfImpressinReferenceID.Value = Ds.Tables[0].Rows[0]["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Ds.Tables[0].Rows[0]["ReferenceID"].ToString();

                    if (txtImpressionNo.Text != "")
                    {
                        //if (ImpressionResolved() == false)
                        //{
                        //    return;
                        //}

                        if (Convert.ToInt32(Ds.Tables[0].Rows[0]["QueryStatusID"].ToString() == "" ? "0" : Ds.Tables[0].Rows[0]["QueryStatusID"]) != 5 && Convert.ToInt32(Ds.Tables[0].Rows[0]["QueryStatusID"].ToString() == "" ? "0" : Ds.Tables[0].Rows[0]["QueryStatusID"]) != 0)
                        {
                            txtImpressionNo.Text = "";
                            ajxmngr.Alert("There is already a query raised for this impression which is not yet resolved.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            return;
                        }
                    }


                    string Message = "";
                    Message = new BL_Common.Form_Common_Method().fn_Check_PP_TJobInquiry_CaseHold(
                        Convert.ToInt32(Ds.Tables[0].Rows[0]["JobEntryID"]),
                         Convert.ToInt32(Ds.Tables[0].Rows[0]["JobEntryReferenceID"]));

                    if(Message=="")
                    {
                        hdfCustomerID.Value = Ds.Tables[0].Rows[0]["CustomerID"].ToString();
                        txtCustomerCode.Text = Ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                        txtCustomer.Text = Ds.Tables[0].Rows[0]["Customer"].ToString(); ;
                        txtCustomerOffice.Text = Ds.Tables[0].Rows[0]["Branch"].ToString(); ;
                        txtPateint.Text = Ds.Tables[0].Rows[0]["Patient"].ToString(); ;
                        txtAlternateNo.Text = Ds.Tables[0].Rows[0]["ReferenceEntryNo"].ToString(); ;
                        txtDeliveryDate.Text = Ds.Tables[0].Rows[0]["ExpectedDeliveryDate"].ToString(); ;
                        txtDoctor.Text = Ds.Tables[0].Rows[0]["Doctor"].ToString();

                        hdfDoctorID.Value = Ds.Tables[0].Rows[0]["DoctorID"].ToString();
                        hdfCustomerOffice.Value = Ds.Tables[0].Rows[0]["branchid"].ToString();

                        DoNotAllowQueries(Ds.Tables[0].Rows[0]["QueryNotAllowed"].ToString().Split(new Char[] { ',' }));


                        //Neha
                        if (hdfCustomerID.Value != "" && hdfCustomerOffice.Value != "" && hdfDoctorID.Value != "")
                        {
                            lblViewPreference.Visible = true;
                            lnkbtnviewPreference.Visible = true;
                        }


                        chkEmailEnabled.Checked = Convert.ToBoolean(Ds.Tables[0].Rows[0]["IsEmailEnabled"].ToString() == "" ? false : Convert.ToBoolean(Ds.Tables[0].Rows[0]["IsEmailEnabled"]));
                        chkSMSEnabled.Checked = Convert.ToBoolean(Ds.Tables[0].Rows[0]["IsEmailEnabled"].ToString() == "" ? false : Convert.ToBoolean(Ds.Tables[0].Rows[0]["IsSMSEnabled"]));

                        if (chkEmailEnabled.Checked)
                        {
                            lblEmailSource.Text = "Source - " + Ds.Tables[0].Rows[0]["EmailSource"].ToString();

                            imgEmailEnabled.ImageUrl = "../Image/mail_tick.png";
                            imgEmailEnabled.AlternateText = "Enabled";
                            imgEmailEnabled.ToolTip = "Email Notification enabled.";
                        }
                        else
                        {
                            lblEmailSource.Text = "";
                            imgEmailEnabled.ImageUrl = "../Image/mail_cross.png";
                            imgEmailEnabled.AlternateText = "Not Enabled";
                            imgEmailEnabled.ToolTip = "Email Notification is not enabled.";
                        }

                        if (chkSMSEnabled.Checked)
                        {
                            lblSMSSource.Text = "Source - " + Ds.Tables[0].Rows[0]["ContactSource"].ToString();
                            imgSMSEnabled.ImageUrl = "../Image/SMSEnabled.png";
                            imgSMSEnabled.AlternateText = "Enabled";
                            imgSMSEnabled.ToolTip = "SMS Notification enabled.";
                        }
                        else
                        {
                            lblSMSSource.Text = "";
                            imgSMSEnabled.ImageUrl = "../Image/SMSDisabled.png";
                            imgSMSEnabled.AlternateText = "Not Enabled";
                            imgSMSEnabled.ToolTip = "SMS Notification is not enabled.";
                        }

                       
                    }
                    else
                    {
                        txtImpressionNo.Text = "";
                        ajxmngr.Alert(Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                        return;

                    }

                }
                else
                {
                    ajxmngr.Alert("No Records Found .");
                    txtImpressionNo.Text = "";
                    Clear_Page_Control();
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
            }
            catch (Exception ex)
            {
                imgEmailEnabled.ImageUrl = "";
                imgEmailEnabled.AlternateText = "";
                imgEmailEnabled.ToolTip = "";
                imgSMSEnabled.ImageUrl = "";
                imgSMSEnabled.AlternateText = "";
                imgSMSEnabled.ToolTip = "";
                lblSMSSource.Text = "";
                lblEmailSource.Text = "";
                ajxmngr.Alert(ex.Message);
            }
            if (txtImpressionNo.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSubject);
                // string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode(Convert.ToInt32(hdfImpressionNo.Value), Convert.ToInt32(hdfImpressinReferenceID.Value), 0, objLogin_Information.LoginFinancialYearID);

                // ViewState["DBCode"] = varDBCode;
                Fill_Combo_RX(Convert.ToInt32(hdfImpressionNo.Value==""?"0": hdfImpressionNo.Value),
                    Convert.ToInt32(hdfImpressinReferenceID.Value==""?"0": hdfImpressinReferenceID.Value));
                cmbRXID.SelectedValue = (BL_Common.Form_Common_Method.Get_SelectedRXID(Convert.ToInt32(hdfImpressionNo.Value==""?"0": hdfImpressionNo.Value), 
                    Convert.ToInt32(hdfImpressinReferenceID.Value==""?"0": hdfImpressinReferenceID.Value), "")).ToString();
                if (cmbRXID.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbRXID.SelectedIndex = 1;
                }
                ViewState["ModuleID"] = cmbRXID.SelectedValue;
                if (cmbRXID.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    btnView.Enabled = true;
                    ActivateRelatedButtons();
                }
                else
                {
                    btnView.Enabled = false;
                }

                DataSet dsTicketRegInfo = new BL_Common.Form_Common_Method().Get_TicketRegisterInfo(txtImpressionNo.Text);
                if (dsTicketRegInfo != null && dsTicketRegInfo.Tables[0].Rows.Count > 0)
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                    SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_Attempt_Information(
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                                   Convert.ToInt32(dsTicketRegInfo.Tables[0].Rows[0]["TicketRegisterID"]),
                                   Convert.ToInt32(dsTicketRegInfo.Tables[0].Rows[0]["ReferenceID"]), 0,
                                   Convert.ToString(dsTicketRegInfo.Tables[0].Rows[0]["TicketNo"]),
                                   objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID);

                    if ((SQL_MyDataSet_Detail_Information as DataSet).Tables[0].Rows.Count != 0)
                    {

                        txtAuthEmployeeCode.Enabled = true;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
                        lblAuthBy.Font.Bold = true;
                        rqfvAuthEmployeeCode.Visible = true;
                    }
                    else
                    {
                        txtAuthEmployeeCode.Enabled = false;
                        lblAuthBy.Font.Bold = false;
                        rqfvAuthEmployeeCode.Visible = false;
                    }
                    grdAttemptInfo.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAttemptInfo.DataBind();
                    ViewState["grdAttemptInfo"] = SQL_MyDataSet_Detail_Information;
                }
                else
                {
                    grdAttemptInfo.DataSource = null;
                    grdAttemptInfo.DataBind();
                }

                ScriptManager.RegisterStartupScript(this, this.GetType(), "SuppressHeight", "SuppressHeight();", true);

            }
            else
            {
                cmbRXID.Items.Clear();
                ViewState["ModuleID"] = 0;
                btnView.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }

            ViewState["ImageButtonClicked"] = false;
            Session["RestrictProcessDTO"] = null;
        }
        protected void Fill_Combo_RX(int varModuleID, int varModuleReferenceId)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill_ScanClass(Session, cmbRXID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_RXID, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(objLogin_Information.OrganizationLanguageID), Convert.ToByte(objLogin_Information.LoginLanguageID), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry), varModuleID, varModuleReferenceId, true);
        }


        protected void imgbtnImpressionNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionNo_TextChanged(sender, e);
        }

        protected void txtTicketTypecode_TextChanged(object sender, EventArgs e)
        {

            //DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketType, txtTicketTypecode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTicketTypecode.ID, out My_DataRow);
            //ViewState["ImageButtonClicked"] = false;
            //txtTicketTypecode.Text = My_DataRow["Code"].ToString();
            //txtTicketType.Text = My_DataRow["Description"].ToString();
            //hdfTicketTypeID.Value = My_DataRow["ID"].ToString();
            //if (My_DataRow["Code"].ToString() != "")
            //{

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPriority);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketTypecode);
            //}

        }

        protected void imgbtnTicketType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTicketTypecode_TextChanged(sender, e);
        }

        protected void imgbtnTicketSource_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTicketSourcecode_TextChanged(sender, e);
        }

        protected void txtTicketSourcecode_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketSource, txtTicketSourcecode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTicketSourcecode.ID, out My_DataRow);
            //ViewState["ImageButtonClicked"] = false;
            //hdfTicketSourceID.Value = My_DataRow["ID"].ToString();
            //txtTicketSourcecode.Text = My_DataRow["Code"].ToString();
            //txtTicketSource.Text = My_DataRow["Description"].ToString();

            //if (My_DataRow["Code"].ToString() != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAgentcode);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTicketSourcecode);
            //}

        }

        protected void txtAgentcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtAgentcode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAgentcode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfAgentID.Value = My_DataRow["ID"].ToString();
            txtAgentcode.Text = My_DataRow["Code"].ToString();
            txtAgent.Text = My_DataRow["Description"].ToString();

            if (hdfAgentID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAgentcode);
            }
            else
            {
                // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryDayscode);
            }
        }

        protected void imgbtnAgent_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAgentcode_TextChanged(sender, e);
        }

        protected void imgbtnDeliveryDays_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryDayscode_TextChanged(sender, e);
        }

        protected void txtDeliveryDayscode_TextChanged(object sender, EventArgs e)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            //DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MDueTime, txtDeliveryDayscode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryDayscode.ID, out My_DataRow);
            //ViewState["ImageButtonClicked"] = false;
            //txtDeliveryDayscode.Text = My_DataRow["Code"].ToString();
            //hdfDeliveryDaysID.Value = My_DataRow["ID"].ToString();
            //lblHrs.Text = My_DataRow["TotalDueTimeHrs"].ToString();
            //if (My_DataRow["Code"].ToString() != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpDuedate);
            //    dtpDuedate.SelectedDate = objLogin_Information.ServerDate.AddHours(Convert.ToDouble(lblHrs.Text));
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryDayscode);
            //}

        }



        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_Detail_Information(
                    0, Convert.ToInt32(ViewState["TicketRegisterID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, txtTicketNo.Text);
                ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                ViewState["PP_TicketAttachments_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                ViewState["Set_Edit_Delete_Column"] = true;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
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

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAttachments.DataSource = (ViewState["PP_TicketAttachments_DataSet"] as DataSet);
                    grdAttachments.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);

            }
        }

        #endregion


        protected void grdAttachments_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAttachments.DataSource = (ViewState["PP_TicketAttachments_DataSet"] as DataSet);
            }
        }

        protected void grdAttachments_PreRender(object sender, EventArgs e)
        {

            if ((bool)ViewState["SetReadOnlyColumn_Attachment"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                for (int i = 0; i < grdAttachments.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAttachments, (ViewState["PP_TicketAttachments_DataSet"] as DataSet).Tables[0], "Edit", "Delete", i);
                }
                ViewState["SetReadOnlyColumn_Attachment"] = false;
            }
        }




        //protected void LinkButton1_Click(object sender, EventArgs e)
        //{
        //    SetImageAvailableNew();
        //}


        protected void btnUploadFiles_Click(object sender, EventArgs e)
        {
            string ImpNo = txtImpressionNo.Text;
            string FileName = ImpNo + "_" + System.DateTime.Now.ToString("hhmmss");
            string varResult = new BL_Common.Form_Common_Method().Save_Files_Repository(fluploadRx, Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query"), "", "", (int)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, FileName);
            if (varResult == "")
            {
                SetImageAvailableNew();
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUploadFiles);
                ajxmngr.Alert(varResult);
            }

        }

        private void SetImageAvailableNew()
        {

            DirectoryInfo dinfo = new DirectoryInfo(Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query"));
            lblMessage.Text = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query");
            FileInfo[] args = dinfo.GetFiles();

            if (args.Length == 0)
            {
                ajxmngr.Alert("Please Select File To Upload.");
                return;
            }
            //string path = "";
            //for (int j = 0; j < args.Length; j++)
            //{
            //    try
            //    {
            //        if (args[j].Name.Trim().Replace(" ", "") != args[j].Name)
            //        {
            //            path = args[j].DirectoryName + "/" + args[j].Name.Trim().Replace(" ", "");
            //            args[j].MoveTo(path);
            //        }
            //    }
            //    catch (Exception)
            //    {


            //    }
            //}

            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.Cases_Communication);

            DataSet SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];


            if (dsServerPath != null)
            {
                int DocumentslocationID = Convert.ToInt32(dsServerPath.Tables[0].Rows[0]["Documents_location"].ToString() == "" ? "0" : dsServerPath.Tables[0].Rows[0]["Documents_location"]);
                ///DataRow[] dr;
                if (SQL_MyDataSet_Detail_Information != null)
                {
                    string varFileName, varFileType;
                    string varFileNameWithoutExtension;
                    long varFileLength;
                    string varFilePath = "";
                    string Filecollection = "";
                    varFilePath = Context.Server.MapPath(Context.Request.ApplicationPath + "/Repository/Query");
                    for (int j = 0; j < args.Length; j++)
                    {
                        varFileName = args[j].Name; //varFileName = args[j].Name.Trim().Replace(" ", ""); --commented by sanjay to keep sync  file saving part at all places
                        varFileLength = args[j].Length;
                        varFileNameWithoutExtension = varFileName.Substring(0, varFileName.LastIndexOf('.'));
                        varFileType = varFileName.Substring(varFileName.LastIndexOf('.') + 1);

                        DataRow dr_NewRow = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                        byte[] varImageArray = new byte[varFileLength];
                        if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                        {

                            BinaryReader binReader = new BinaryReader(args[j].Open(FileMode.Open));
                            int varResult = binReader.Read(varImageArray, 0, (int)varFileLength);
                            dr_NewRow["FileContent"] = varImageArray;
                            binReader.Close();
                        }

                        dr_NewRow["FileName"] = varFileNameWithoutExtension;
                        dr_NewRow["FileType"] = varFileType;
                        dr_NewRow["FileSize"] = varFileLength;
                        dr_NewRow["Edit"] = false;
                        dr_NewRow["Delete"] = false;
                        dr_NewRow["TicketFileID"] = 0;

                        SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(dr_NewRow);
                        Filecollection = Filecollection + "," + varFileName;



                    }

                    if (DocumentslocationID == (int)BL_Common.Common.Enum_Document_Location.Physical_Location)
                    {
                        for (int j = 0; j < args.Length; j++)
                        {
                            args[j].Delete();
                        }
                    }
                    else
                    {
                        Session["Repository_Path"] = varFilePath;
                        Session["Repository_Files"] = Filecollection.Substring(1);
                    }

                }
            }

            ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
            grdAttachments.DataSource = SQL_MyDataSet_Detail_Information;
            grdAttachments.DataBind();
        }
        protected void imgbtnRemove_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];

            try
            {
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.RemoveAt(item.ItemIndex);
                    SQL_MyDataSet_Detail_Information.AcceptChanges();
                    ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                    grdAttachments.DataSource = SQL_MyDataSet_Detail_Information;
                    grdAttachments.DataBind();
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }
        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                    if (e.Item.OwnerGridID == grdAttachments.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex]["Delete"].ToString()));
                    }
                    ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdAttachments_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                ViewState["SetReadOnlyColumn_Attachment"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Attachment"] = true;
                        grdAttachments.Rebind();
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdAttachments.EditItems.Count != 0 || grdAttachments.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                }
            }

            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TicketAttachments_DataSet"];
                ViewState["PP_TicketAttachments_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }


        #region Search_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
            int varID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search_Checklist_Information(
                    0, Convert.ToInt32(ViewState["TicketRegisterID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, txtTicketNo.Text);
                ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        protected void grdChecklist_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdChecklist.DataSource = (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] as DataSet).Tables[0];
            }
        }
        protected void grdChecklist_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdChecklist, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdChecklist);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
            }
        }

        #region Grid Events


        protected void grdChecklist_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdChecklist.Rebind();
            ViewState["Checklist_Detail_DataSet_Edit_Row"] = true;
        }

        protected void grdChecklist_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdChecklist_ToggleSelectedState(object sender, EventArgs e)
        {
            try
            {
                if ((sender as CheckBox).Checked)
                {
                    if (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] != null)
                    {
                        foreach (DataRow row in (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] as DataSet).Tables[0].Rows)
                        {
                            row[pconst_grdChecklist_Select] = true;
                        }

                    }
                    foreach (GridDataItem dataItem in grdChecklist.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
                else
                {
                    if (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] != null)
                    {
                        foreach (DataRow row in (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] as DataSet).Tables[0].Rows)
                        {
                            row[pconst_grdChecklist_Select] = false;
                        }
                    }

                    foreach (GridDataItem dataItem in grdChecklist.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(" Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
            }
        }

        //New Added Code
        protected void grdChecklist_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Checklist_Detail_DataSet_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdChecklist.Items.Count; i++)
                {
                    grdChecklist.Items[i].Edit = true;
                }
                grdChecklist.Rebind();
                ViewState["Checklist_Detail_DataSet_Edit_Row"] = false;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdChecklist.DataSource = (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] as DataSet).Tables[0];
                    // grdChecklist.VirtualItemCount = (ViewState["TM_TTicketRegister_Checklist_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdChecklist.DataBind();
                    ViewState["Checklist_Detail_DataSet_Edit_Row"] = true;

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString() + " Error Message: " + ex.Message + " StackTrace: " + ex.StackTrace);
                throw ex;
            }
        }

        #endregion

        protected void cmbRXID_SelectedIndexChanged(object sender, EventArgs e)
        {
            ViewState["ModuleID"] = cmbRXID.SelectedValue;
            ActivateRelatedButtons();
        }

        private void ActivateRelatedButtons()
        {
            short varModuleSoftwareSubComponentID = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry);

            if (btnView.Enabled == true)
            {
                btnView.Attributes.Add("OnClick", "Open_ImageDetailWindow_New('" + txtImpressionNo.Text + "','" + Convert.ToInt32(ViewState["ModuleID"].ToString()) + "','" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry) + "')");
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            pnlAddAttachement.Visible = !pnlAddAttachement.Visible;

        }

        protected void imgbtnAdd_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (chkVoid.Checked == false && chkRepeatImpression.Checked == false && chkMesial.Checked == false && chkDistal.Checked == false && chkBuccal.Checked == false && chkLingual.Checked == false && chkPrepAdjustment.Checked == false && chkAdjustOpposing.Checked == false && chkMetalSpot.Checked == false && chkMetalOcclusionOnly.Checked == false && chkFacing.Checked == false && chkMetalTryIn.Checked == false &&
                    chkReductionCoping.Checked == false && chkAdjPrepMarkRed.Checked == false && chkUcRepeatImpression.Checked == false && chkAbutment.Checked == false && chkAnalog.Checked == false && chkShade.Checked == false && chkStumpShade.Checked == false && chkRedoReason.Checked == false && chkPhotosRequired.Checked == false &&
                    chkConfirmPreperation.Checked == false && chkConfirmBiteRegistration.Checked == false && chkBiteRegistrationNeeded.Checked == false && chkLabial.Checked == false && ChkLingual1.Checked == false && ChkLineangles.Checked == false && ChkAllwalls.Checked == false && ChkBlockthecavity.Checked == false && ChkUseasretention.Checked == false && ChkMesial1.Checked == false && ChkDistal1.Checked == false &&
                    ChkReduceaspermarking.Checked == false && chkOut_or_Arch.Checked == false && chkChange_Product.Checked == false &&
                    chkProductConfirm.Checked == false && chkNeedModels.Checked == false && chkExtraAlloy.Checked == false &&
                    chkCallDr.Checked == false && chkKeepCloseDiastema.Checked == false && chkMaintainTheDiastema.Checked == false && chkExtraPrep.Checked == false &&
                    chkOtherQuery.Checked == false)
                {
                    ajxmngr.Alert("Please select atleast one option for Query");
                    txtChecklistRemarks.Content = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, imgbtnAdd);
                    return;
                }
                BL_Common.TM_TTicketRegister_OtherInfoDTO tm_TTicketRegister_OtherInfoDTO = new BL_Common.TM_TTicketRegister_OtherInfoDTO();
                tm_TTicketRegister_OtherInfoDTO.Void = chkVoid.Checked;
                tm_TTicketRegister_OtherInfoDTO.RepeatImpression = chkRepeatImpression.Checked;
                tm_TTicketRegister_OtherInfoDTO.Mesial = chkMesial.Checked;
                tm_TTicketRegister_OtherInfoDTO.Distal = chkDistal.Checked;
                tm_TTicketRegister_OtherInfoDTO.Buccal = chkBuccal.Checked;
                tm_TTicketRegister_OtherInfoDTO.Lingual = chkLingual.Checked;
                tm_TTicketRegister_OtherInfoDTO.PrepAdjustment = chkPrepAdjustment.Checked;
                tm_TTicketRegister_OtherInfoDTO.AdjustOpposing = chkAdjustOpposing.Checked;
                tm_TTicketRegister_OtherInfoDTO.MetalSpot = chkMetalSpot.Checked;
                tm_TTicketRegister_OtherInfoDTO.MetalOcclusionOnly = chkMetalOcclusionOnly.Checked;
                tm_TTicketRegister_OtherInfoDTO.Facing = chkFacing.Checked;
                tm_TTicketRegister_OtherInfoDTO.MetalTryIn = chkMetalTryIn.Checked;
                tm_TTicketRegister_OtherInfoDTO.ReductionCoping = chkReductionCoping.Checked;
                tm_TTicketRegister_OtherInfoDTO.AdjPrepMarkRed = chkAdjPrepMarkRed.Checked;
                tm_TTicketRegister_OtherInfoDTO.ucRepeatImpression = chkUcRepeatImpression.Checked;
                tm_TTicketRegister_OtherInfoDTO.Abutment = chkAbutment.Checked;
                tm_TTicketRegister_OtherInfoDTO.Analog = chkAnalog.Checked;
                tm_TTicketRegister_OtherInfoDTO.Shade = chkShade.Checked;
                tm_TTicketRegister_OtherInfoDTO.StumpShade = chkStumpShade.Checked;
                tm_TTicketRegister_OtherInfoDTO.RedoReason = chkRedoReason.Checked;
                tm_TTicketRegister_OtherInfoDTO.PhotosRequired = chkPhotosRequired.Checked;
                tm_TTicketRegister_OtherInfoDTO.ConfirmPreperation = chkConfirmPreperation.Checked;
                tm_TTicketRegister_OtherInfoDTO.ConfirmBiteRegistration = chkConfirmBiteRegistration.Checked;
                tm_TTicketRegister_OtherInfoDTO.BiteRegistrationNeeded = chkBiteRegistrationNeeded.Checked;
                ////<<<<<<<<<<<<<<<<<<------------ViVeK-------->>>>>>>>>>>>>>>>>>>>>
                tm_TTicketRegister_OtherInfoDTO.Labial = chkLabial.Checked;
                tm_TTicketRegister_OtherInfoDTO.Lingual1 = ChkLingual1.Checked;
                tm_TTicketRegister_OtherInfoDTO.Lineangles = ChkLineangles.Checked;
                tm_TTicketRegister_OtherInfoDTO.Allwalls = ChkAllwalls.Checked;
                tm_TTicketRegister_OtherInfoDTO.Blockthecavity = ChkBlockthecavity.Checked;
                tm_TTicketRegister_OtherInfoDTO.Useasretention = ChkUseasretention.Checked;
                tm_TTicketRegister_OtherInfoDTO.Mesial1 = ChkMesial1.Checked;
                tm_TTicketRegister_OtherInfoDTO.Distal1 = ChkDistal1.Checked;
                tm_TTicketRegister_OtherInfoDTO.Reduceaspermarking = ChkReduceaspermarking.Checked;

                tm_TTicketRegister_OtherInfoDTO.Out_or_Arch = chkOut_or_Arch.Checked;
                tm_TTicketRegister_OtherInfoDTO.Change_Product = chkChange_Product.Checked;
                tm_TTicketRegister_OtherInfoDTO.Product_Confirm = chkProductConfirm.Checked;
                tm_TTicketRegister_OtherInfoDTO.Need_Models = chkNeedModels.Checked;
                tm_TTicketRegister_OtherInfoDTO.Extra_Alloy = chkExtraAlloy.Checked;
                tm_TTicketRegister_OtherInfoDTO.Call_Dr = chkCallDr.Checked;
                tm_TTicketRegister_OtherInfoDTO.Keep_Close_Diastema = chkKeepCloseDiastema.Checked;
                tm_TTicketRegister_OtherInfoDTO.Maintain_The_Diastema = chkMaintainTheDiastema.Checked;
                tm_TTicketRegister_OtherInfoDTO.Extra_Prep = chkExtraPrep.Checked;
                tm_TTicketRegister_OtherInfoDTO.Other_Query = chkOtherQuery.Checked;
                ShowEmailPreview(tm_TTicketRegister_OtherInfoDTO);
            }
        }

        private void ShowEmailPreview(BL_Common.TM_TTicketRegister_OtherInfoDTO tm_TTicketRegister_OtherInfoDTO)
        {
            #region New Email Code - Vikash

            SqlCommand SQL_MyCommand;
            SqlTransaction SQL_MyTran;
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();

            int varJobEntryID = Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value);
            int varJobEntryReferenceID = Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string varPatient = txtPateint.Text;

            #endregion
            //string EmailMessageTemplate = "Dear <<DOCTOR>>,<br><br>A query has been raised regarding your case for Patient - <<PATIENT_NAME>>. Please find the details below:<br><<IMPRESSION_NOT_CLEAR>> <<OCCLUSAL_CLEARANCE>> <<IMPLANT_PARTS_NEEDED>> <<UNDERCUT>> <<SHADES>> <<REDO_REASON>> <<PHOTOS_REQUIRED>> <<CONFIRM_PREPERATION>> <<CONFIRM_BITE_REGISTRATION>> <<BITE_REGISTRATION_NEEDED>> <<ATT_IMG>> <br><br>Kindly respond promptly to avoid any delays with the case.<br><br>Thank you for being a valued member of <<OU_NAME>>.";
            string EmailMessageTemplate = new BL_Common.Form_Common_Method().GetEmailMessageText((short)BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration, SQL_MyTran);
            if (!String.IsNullOrEmpty(EmailMessageTemplate))
            {
                bool tagAttImgToShow = false;
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<DOCTOR>>", "Doctor");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<PATIENT_NAME>>", varPatient);
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<OU_NAME>>", objLogin_Information.LoginOrganizationUnit);

                EmailMessageTemplate = EmailMessageTemplate.Replace("<<FOR_INDIRECT_IMPLANT_CASES>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<STAGE_ON_DEMAND>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<MAINTAINTHEDIASTEMA>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<TOCLOSETHEDIASTEMA>>", "");

                if (tm_TTicketRegister_OtherInfoDTO.Void || tm_TTicketRegister_OtherInfoDTO.RepeatImpression || tm_TTicketRegister_OtherInfoDTO.Mesial || tm_TTicketRegister_OtherInfoDTO.Distal || tm_TTicketRegister_OtherInfoDTO.Buccal || tm_TTicketRegister_OtherInfoDTO.Lingual)
                {
                    tagAttImgToShow = true;
                    //Impression not clear case 
                    string strMargin = " / Margin not readable <<Mesial>><<Distal>><<Buccal>><<Lingual>>";
                    string strImpNotClear = "<ul><li>Impression not clear - has a <<Void>><<RepeatImpression>><<Margin>>, please provide a new impression.</li></ul>";
                    strImpNotClear = (tm_TTicketRegister_OtherInfoDTO.Void) ? strImpNotClear.Replace("<<Void>>", "Void") : strImpNotClear.Replace("<<Void>>", "");
                    strImpNotClear = (tm_TTicketRegister_OtherInfoDTO.RepeatImpression) ? strImpNotClear.Replace("<<RepeatImpression>>", " / Repeat Impression") : strImpNotClear.Replace("<<RepeatImpression>>", "");
                    if (tm_TTicketRegister_OtherInfoDTO.Mesial || tm_TTicketRegister_OtherInfoDTO.Distal || tm_TTicketRegister_OtherInfoDTO.Buccal || tm_TTicketRegister_OtherInfoDTO.Lingual)
                    {
                        strMargin = (tm_TTicketRegister_OtherInfoDTO.Mesial) ? strMargin.Replace("<<Mesial>>", "M") : strMargin.Replace("<<Mesial>>", "");
                        strMargin = (tm_TTicketRegister_OtherInfoDTO.Distal) ? strMargin.Replace("<<Distal>>", "-D") : strMargin.Replace("<<Distal>>", "");
                        strMargin = (tm_TTicketRegister_OtherInfoDTO.Buccal) ? strMargin.Replace("<<Buccal>>", "-B") : strMargin.Replace("<<Buccal>>", "");
                        strMargin = (tm_TTicketRegister_OtherInfoDTO.Lingual) ? strMargin.Replace("<<Lingual>>", "-L") : strMargin.Replace("<<Lingual>>", "");
                        strImpNotClear = strImpNotClear.Replace("<<Margin>>", strMargin);
                    }
                    else
                    {
                        strImpNotClear = strImpNotClear.Replace("<<Margin>>", "");
                    }
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<IMPRESSION_NOT_CLEAR>>", strImpNotClear);// + "<br>");

                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<IMPRESSION_NOT_CLEAR>>", "");
                }
                if (tm_TTicketRegister_OtherInfoDTO.PrepAdjustment || tm_TTicketRegister_OtherInfoDTO.AdjustOpposing || tm_TTicketRegister_OtherInfoDTO.MetalSpot || tm_TTicketRegister_OtherInfoDTO.MetalOcclusionOnly || tm_TTicketRegister_OtherInfoDTO.Facing)
                {
                    tagAttImgToShow = true;
                    //Occlusal Clearance case
                    string strSelOcclusal = "<ol style='list-style-type: circle'><<PrepAdjustment>><<AdjustOpposing>><<MetalSpot>><<MetalOcclusionOnly>><<Facing>></ol>";
                    string strOcclusalClearCase = "<ul><li>Occlusal clearance is insufficient. Given below are the options available to resolve the issue:<br><<Occlusal>></li></ul> ";
                    strSelOcclusal = (tm_TTicketRegister_OtherInfoDTO.PrepAdjustment) ? strSelOcclusal.Replace("<<PrepAdjustment>>", "<li>Prep adjustment with Reduction coping</li>") : strSelOcclusal.Replace("<<PrepAdjustment>>", "");
                    strSelOcclusal = (tm_TTicketRegister_OtherInfoDTO.AdjustOpposing) ? strSelOcclusal.Replace("<<AdjustOpposing>>", "<li>Adjust Opposing</li>") : strSelOcclusal.Replace("<<AdjustOpposing>>", "");
                    strSelOcclusal = (tm_TTicketRegister_OtherInfoDTO.MetalSpot) ? strSelOcclusal.Replace("<<MetalSpot>>", "<li>Metal Spot</li>") : strSelOcclusal.Replace("<<MetalSpot>>", "");
                    strSelOcclusal = (tm_TTicketRegister_OtherInfoDTO.MetalOcclusionOnly) ? strSelOcclusal.Replace("<<MetalOcclusionOnly>>", "<li>Metal Occlusion Only</li>") : strSelOcclusal.Replace("<<MetalOcclusionOnly>>", "");
                    strSelOcclusal = (tm_TTicketRegister_OtherInfoDTO.Facing) ? strSelOcclusal.Replace("<<Facing>>", "<li>Facing (Porcelain Buccal Only)</li>") : strSelOcclusal.Replace("<<Facing>>", "");
                    strOcclusalClearCase = strOcclusalClearCase.Replace("<<Occlusal>>", strSelOcclusal);
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<OCCLUSAL_CLEARANCE>>", strOcclusalClearCase);// + "<br>");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<OCCLUSAL_CLEARANCE>>", "");
                }

                //Start<<<<<<<<<<<<<<<<<<------------ViVeK-------->>>>>>>>>>>>>>>>>>>>>
                if (tm_TTicketRegister_OtherInfoDTO.Labial || tm_TTicketRegister_OtherInfoDTO.Lingual1)
                {
                    //tagAttImgToShow = true;
                    //Occlusal Clearance case
                    string strSelSurface = "<ol style='list-style-type: circle'><<Labial>><<Lingual>></ol>";
                    string strSurfaceReduction = "<ul><li>Need Surface Reduction. Given below are the options available to resolve the issue:<br><<Surface>></li></ul> ";
                    strSelSurface = (tm_TTicketRegister_OtherInfoDTO.Labial) ? strSelSurface.Replace("<<Labial>>", "<li>Labial</li>") : strSelSurface.Replace("<<Labial>>", "");
                    strSelSurface = (tm_TTicketRegister_OtherInfoDTO.Lingual1) ? strSelSurface.Replace("<<Lingual>>", "<li>Lingual</li>") : strSelSurface.Replace("<<Lingual>>", "");
                    strSurfaceReduction = strSurfaceReduction.Replace("<<Surface>>", strSelSurface);
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<SURFACE_REDUCTION>>", strSurfaceReduction);// + "<br>");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<SURFACE_REDUCTION>>", "");
                }
                //==
                if (tm_TTicketRegister_OtherInfoDTO.Lineangles || tm_TTicketRegister_OtherInfoDTO.Allwalls)
                {
                    tagAttImgToShow = true;
                    //Occlusal Clearance case
                    string strSelPreparation = "<ol style='list-style-type: circle'><<Lineangles>><<Allwalls>></ol>";
                    string strPreparation_Roundn = "<ul><li>Need Preparation Round-off. Given below are the options available to resolve the issue:<br><<Preparation>></li></ul> ";
                    strSelPreparation = (tm_TTicketRegister_OtherInfoDTO.Lineangles) ? strSelPreparation.Replace("<<Lineangles>>", "<li>Line angles</li>") : strSelPreparation.Replace("<<Lineangles>>", "");
                    strSelPreparation = (tm_TTicketRegister_OtherInfoDTO.Allwalls) ? strSelPreparation.Replace("<<Allwalls>>", "<li>All walls</li>") : strSelPreparation.Replace("<<Allwalls>>", "");
                    strPreparation_Roundn = strPreparation_Roundn.Replace("<<Preparation>>", strSelPreparation);
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<PREPARATION_ROUND_OFF>>", strPreparation_Roundn);// + "<br>");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<PREPARATION_ROUND_OFF>>", "");
                }
                //==
                if (tm_TTicketRegister_OtherInfoDTO.Blockthecavity || tm_TTicketRegister_OtherInfoDTO.Useasretention)
                {
                    //tagAttImgToShow = true;
                    //Occlusal Clearance case
                    string strSelPreparation = "<ol style='list-style-type: circle'><<Blockthecavity>><<Useasretention>></ol>";
                    string strPreparation_Roundn = "<ul><li>Cavity Present. Given below are the options available to resolve the issue:<br><<Cavity>></li></ul> ";
                    strSelPreparation = (tm_TTicketRegister_OtherInfoDTO.Blockthecavity) ? strSelPreparation.Replace("<<Blockthecavity>>", "<li>Block the Cavity</li>") : strSelPreparation.Replace("<<Blockthecavity>>", "");
                    strSelPreparation = (tm_TTicketRegister_OtherInfoDTO.Useasretention) ? strSelPreparation.Replace("<<Useasretention>>", "<li>Use as Retention</li>") : strSelPreparation.Replace("<<Useasretention>>", "");
                    strPreparation_Roundn = strPreparation_Roundn.Replace("<<Cavity>>", strSelPreparation);
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CAVITY_PRESENT>>", strPreparation_Roundn);// + "<br>");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CAVITY_PRESENT>>", "");
                }

                // if (tm_TTicketRegister_OtherInfoDTO.Mesial1 || tm_TTicketRegister_OtherInfoDTO.Distal1 || tm_TTicketRegister_OtherInfoDTO.Reduceaspermarking)
                // {
                //tagAttImgToShow = true;
                ////Occlusal Clearance case
                //string strSelPreparation = "<ol style='list-style-type: circle'><<Mesial>><<Distal>><<Reduceaspermarking>></ol>";
                //string strPreparation_Roundn = "<ul><li>Udercut. Given below are the options available to resolve the issue:<br><<Undercut>></li></ul> ";
                //strSelPreparation = (tm_TTicketRegister_OtherInfoDTO.Mesial1) ? strSelPreparation.Replace("<<Mesial>>", "<li>Mesial</li>") : strSelPreparation.Replace("<<Mesial>>", "");
                //strSelPreparation = (tm_TTicketRegister_OtherInfoDTO.Distal1) ? strSelPreparation.Replace("<<Distal>>", "<li>Distal</li>") : strSelPreparation.Replace("<<Distal>>", "");
                //strSelPreparation = (tm_TTicketRegister_OtherInfoDTO.Reduceaspermarking) ? strSelPreparation.Replace("<<Reduceaspermarking>>", "<li>Reduce as Per Marking</li>") : strSelPreparation.Replace("<<Reduceaspermarking>>", "");

                //strPreparation_Roundn = strPreparation_Roundn.Replace("<<UNdercut>>", strSelPreparation);
                //EmailMessageTemplate = EmailMessageTemplate.Replace("<<UNDERCUT_PRESENT>>", strPreparation_Roundn);// + "<br>");
                //}
                // else
                // {
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<UNDERCUT_PRESENT>>", "");
                // }
                //End


                if (tm_TTicketRegister_OtherInfoDTO.Abutment || tm_TTicketRegister_OtherInfoDTO.Analog)
                {
                    //Implants Parts needed
                    string strImplants = "<ul><li>Please provide appropriate <<Abutment>> <<ABSPLIT>> <<Analog>> for the case. If you would like us to order the same for you kindly let us know.</li></ul>";
                    strImplants = (tm_TTicketRegister_OtherInfoDTO.Abutment) ? strImplants.Replace("<<Abutment>>", "Abutment") : strImplants.Replace("<<Abutment>>", "");
                    strImplants = (tm_TTicketRegister_OtherInfoDTO.Analog) ? strImplants.Replace("<<Analog>>", "Analog") : strImplants.Replace("<<Analog>>", "");
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<IMPLANT_PARTS_NEEDED>>", strImplants);// + "<br>");
                    if (tm_TTicketRegister_OtherInfoDTO.Abutment && tm_TTicketRegister_OtherInfoDTO.Analog)
                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<ABSPLIT>>", "/");
                    else
                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<ABSPLIT>>", "");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<IMPLANT_PARTS_NEEDED>>", "");
                }

                if (tm_TTicketRegister_OtherInfoDTO.MetalTryIn ||
                    tm_TTicketRegister_OtherInfoDTO.ReductionCoping ||
                    tm_TTicketRegister_OtherInfoDTO.AdjPrepMarkRed ||
                    tm_TTicketRegister_OtherInfoDTO.ucRepeatImpression ||
                    tm_TTicketRegister_OtherInfoDTO.Mesial1 ||
                    tm_TTicketRegister_OtherInfoDTO.Distal1 ||
                    tm_TTicketRegister_OtherInfoDTO.Reduceaspermarking
                    )
                {
                    tagAttImgToShow = true;
                    //Path of insertion (Undercut)
                    string strSelUndercut = "<ol style='list-style-type: circle'><<MetalTryIn>><<ReductionCoping>><<AdjPrepMarkRed>><<ucRepeatImpression>><<Mesial>><<Distal>><<Reduceaspermarking>></ol>";
                    string strUndercut = "<ul><li>The preparations have undercuts and we are unable to create an appropriate path of insertion. Given below are the options available to resolve the issue:<br><<Undercut>></li></ul>";
                    strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.MetalTryIn) ? strSelUndercut.Replace("<<MetalTryIn>>", "<li>Metal Try-In</li>") : strSelUndercut.Replace("<<MetalTryIn>>", "");
                    strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.ReductionCoping) ? strSelUndercut.Replace("<<ReductionCoping>>", "<li>Reduction Coping</li>") : strSelUndercut.Replace("<<ReductionCoping>>", "");
                    strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.AdjPrepMarkRed) ? strSelUndercut.Replace("<<AdjPrepMarkRed>>", "<li>Adjust Preparation & Mark in Red</li>") : strSelUndercut.Replace("<<AdjPrepMarkRed>>", "");
                    strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.ucRepeatImpression) ? strSelUndercut.Replace("<<ucRepeatImpression>>", "<li>Repeat Impression</li>") : strSelUndercut.Replace("<<ucRepeatImpression>>", "");
                    strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.Mesial1) ? strSelUndercut.Replace("<<Mesial>>", "<li>Mesially</li>") : strSelUndercut.Replace("<<Mesial>>", "");
                    strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.Distal1) ? strSelUndercut.Replace("<<Distal>>", "<li>Distally</li>") : strSelUndercut.Replace("<<Distal>>", "");
                    strSelUndercut = (tm_TTicketRegister_OtherInfoDTO.Reduceaspermarking) ? strSelUndercut.Replace("<<Reduceaspermarking>>", "<li>Reduce as Per Marking</li>") : strSelUndercut.Replace("<<Reduceaspermarking>>", "");

                    strUndercut = strUndercut.Replace("<<Undercut>>", strSelUndercut);
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<UNDERCUT>>", strUndercut);// + "<br>");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<UNDERCUT>>", "");
                }
                if (tm_TTicketRegister_OtherInfoDTO.Shade || tm_TTicketRegister_OtherInfoDTO.StumpShade)
                {

                    //Shade or Stump Shade
                    string strShades = "<ul><li>Please provide appropriate <<Shade>> <<SHSPLIT>> <<StumpShade>> for the case.</li></ul>";
                    strShades = (tm_TTicketRegister_OtherInfoDTO.Shade) ? strShades.Replace("<<Shade>>", "Shade") : strShades.Replace("<<Shade>>", "");
                    strShades = (tm_TTicketRegister_OtherInfoDTO.StumpShade) ? strShades.Replace("<<StumpShade>>", "Stump Shade") : strShades.Replace("<<StumpShade>>", "");
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<SHADES>>", strShades);// + "<br>");
                    if (tm_TTicketRegister_OtherInfoDTO.Shade && tm_TTicketRegister_OtherInfoDTO.StumpShade)
                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<SHSPLIT>>", "/");
                    else
                        EmailMessageTemplate = EmailMessageTemplate.Replace("<<SHSPLIT>>", "");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<SHADES>>", "");
                }
                if (tm_TTicketRegister_OtherInfoDTO.RedoReason)
                {
                    //Redo Reason
                    //string strRedoReason = "<ul><li>Please provide appropriate Redo reason for the case.</li></ul>";
                    string strRedoReason = "<ul><li>Need to know reason on remake as we got case back for remake. <br> If you could help us with more information as to check for the issue to ensure care is taken to resolve remake issue while redoing new crown.<br> Please provide redo reason for the case as we would like to make sure we correct it. <br></li></ul>";
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<REDO_REASON>>", strRedoReason);// + "<br>");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<REDO_REASON>>", "");
                }
                if (tm_TTicketRegister_OtherInfoDTO.PhotosRequired)
                {
                    //Photos Required
                    string strPhotosReq = "<ul><li>Please provide photos for the case.</li></ul>";
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<PHOTOS_REQUIRED>>", strPhotosReq);// + "<br>");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<PHOTOS_REQUIRED>>", "");
                }
                if (tm_TTicketRegister_OtherInfoDTO.ConfirmPreperation)
                {
                    //Confirm preperation 
                    tagAttImgToShow = true;
                    string strConfirmPrep = "<ul><li>Kindly confirm the tooth number to be fabricated, as we see an additional tooth prepped which has not been mentioned on the Rx.</li></ul>";
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CONFIRM_PREPERATION>>", strConfirmPrep);// + "<br>");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CONFIRM_PREPERATION>>", "");
                }
                if (tm_TTicketRegister_OtherInfoDTO.ConfirmBiteRegistration)
                {
                    //Confirm Bite Registration
                    //string strConfirmBiteReg = "<ul><li>Please view the attached pictures and confirm the mounting as per the bite registration provided for the case.</li></ul>";
                    string strConfirmBiteReg = "<ul><li>Need to confirm bite of patient as we have articulated models using bite registration provided with case. Please check for pictures and let us know if articulation done is correct to process further ahead.   </li></ul>";
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CONFIRM_BITE_REGISTRATION>>", strConfirmBiteReg);// + "<br>");
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CONFIRM_BITE_REGISTRATION>>", "");
                }
                if (tm_TTicketRegister_OtherInfoDTO.BiteRegistrationNeeded)
                {
                    //Bite registration needed
                    //string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                    string strBiteRegNeeded = "<ul><li>Need to confirm the bite of patient as we find OPEN BITE / CLASS III BITE / CROSS BITE.We have articulated as per the bite registration , Please confirm if this is the correct bite of the patient to proceed further or will you send us new bite registration.</li></ul>";
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<BITE_REGISTRATION_NEEDED>>", strBiteRegNeeded);// + "<br>");
                    tagAttImgToShow = true;
                }
                else
                {
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<BITE_REGISTRATION_NEEDED>>", "");
                }
                /////Comment For Add New Options
                //if (tm_TTicketRegister_OtherInfoDTO.Out_or_Arch)
                //{
                //    //Bite registration needed
                //    string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<OUT_OR_ARCH>>", strBiteRegNeeded);// + "<br>");
                //}
                //else
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<OUT_OR_ARCH>>", "");
                //}
                //if (tm_TTicketRegister_OtherInfoDTO.Change_Product)
                //{
                //    //Bite registration needed
                //    string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CHANGE_PRODUCT>>", strBiteRegNeeded);// + "<br>");
                //}
                //else
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CHANGE_PRODUCT>>", "");
                //}

                //if (tm_TTicketRegister_OtherInfoDTO.Product_Confirm)
                //{
                //    //Bite registration needed
                //    string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<PRODUCT_CONFIRM>>", strBiteRegNeeded);// + "<br>");
                //}
                //else
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<PRODUCT_CONFIRM>>", "");
                //}
                //if (tm_TTicketRegister_OtherInfoDTO.Need_Models)
                //{
                //    //Bite registration needed
                //    string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<NEED_MODELS>>", strBiteRegNeeded);// + "<br>");
                //}
                //else
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<NEED_MODELS>>", "");
                //}
                //if (tm_TTicketRegister_OtherInfoDTO.Extra_Alloy)
                //{
                //    //Bite registration needed
                //    string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<EXTRA_ALLOY>>", strBiteRegNeeded);// + "<br>");
                //}
                //else
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<EXTRA_ALLOY>>", "");
                //}
                //if (tm_TTicketRegister_OtherInfoDTO.Call_Dr)
                //{
                //    //Bite registration needed
                //    string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CALL_DR>>", strBiteRegNeeded);// + "<br>");
                //}
                //else
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<CALL_DR>>", "");
                //}
                //if (tm_TTicketRegister_OtherInfoDTO.Keep_Close_Diastema)
                //{
                //    //Bite registration needed
                //    string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<KEEP_CLOSE_DIASTEMA>>", strBiteRegNeeded);// + "<br>");
                //}
                //else
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<KEEP_CLOSE_DIASTEMA>>", "");
                //}
                //if (tm_TTicketRegister_OtherInfoDTO.Maintain_The_Diastema)
                //{
                //    //Bite registration needed
                //    string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<MAINTAIN_THE_DIASTEMA>>", strBiteRegNeeded);// + "<br>");
                //}
                //else
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<MAINTAIN_THE_DIASTEMA>>", "");
                //}
                //if (tm_TTicketRegister_OtherInfoDTO.Extra_Prep)
                //{
                //    //Bite registration needed
                //    string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<EXTRA_PREP>>", strBiteRegNeeded);// + "<br>");
                //}
                //else
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<EXTRA_PREP>>", "");
                //}
                //if (tm_TTicketRegister_OtherInfoDTO.Other_Query)
                //{
                //    //Bite registration needed
                //    string strBiteRegNeeded = "<ul><li>Please provide appropriate Bite registration for the case.</li></ul>";
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<OTHER_QUERY>>", strBiteRegNeeded);// + "<br>");
                //}
                //else
                //{
                //    EmailMessageTemplate = EmailMessageTemplate.Replace("<<OTHER_QUERY>>", "");
                //}

                EmailMessageTemplate = EmailMessageTemplate.Replace("<<OUT_OR_ARCH>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<CHANGE_PRODUCT>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<PRODUCT_CONFIRM>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<NEED_MODELS>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<EXTRA_ALLOY>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<CALL_DR>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<KEEP_CLOSE_DIASTEMA>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<MAINTAIN_THE_DIASTEMA>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<EXTRA_PREP>>", "");
                EmailMessageTemplate = EmailMessageTemplate.Replace("<<OTHER_QUERY>>", "");

                ///end

                if (tagAttImgToShow)
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<ATT_IMG>>", "Kindly refer to the attached photos and let us know how would you like us to proceed.");
                else
                    EmailMessageTemplate = EmailMessageTemplate.Replace("<<ATT_IMG>>", "");

            }
            //Start Added By Sudhir For Solve the <> <> This Sign Add Exatra 
            EmailMessageTemplate = EmailMessageTemplate.Replace("<<REQUEST>>", "");
            EmailMessageTemplate = EmailMessageTemplate.Replace("<<UNDERCUT_PRESENT>>", "");
            EmailMessageTemplate = EmailMessageTemplate.Replace("<<NA>>", "");
            //End Added By Sudhir For Solve the <> <> This Sign Add Exatra 

            txtChecklistRemarks.Content = EmailMessageTemplate;

        }

        protected void lnkbtnviewPreference_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton imgbtnview = sender as LinkButton;
                //GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
                int varViewPref, varCustomerID, varCustomerBranchID, varDoctorID;
                int varViewOnly = 1;
                varViewPref = 1;
                varCustomerID = Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value);//Convert.ToInt32(item["CustomerID"].Text);
                varCustomerBranchID = Convert.ToInt32(hdfCustomerOffice.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOffice.Value);
                varDoctorID = Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value);

                if (varDoctorID > 0 && varCustomerBranchID > 0 && varCustomerID > 0)
                {
                    Page page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_Doctor_Preference(" + varViewPref + "," + varCustomerID + "," + varCustomerBranchID + "," + varDoctorID + "," + varViewOnly + ");", true);
                }
                else
                {
                    ajxmngr.Alert("Not Applicable.");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        protected void txtAuthEmployeeCode_TextChanged(object sender, EventArgs e)
        {

            DataSet DS = new DataSet();
            string varMessage = "";
            DS = new BL_Common.Form_Common_Method().SearchRedoProcessAuthorizer(txtAuthEmployeeCode.Text.Trim(),
                0, 0, 1, out varMessage);

            if (varMessage != "")
            {
                txtAuthEmployeeCode.Text = "";
                ajxmngr.Alert(varMessage);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthEmployeeCode);
                return;
            }
            else
            {
                if (DS.Tables[0].Rows.Count == 0)
                {
                    txtAuthEmployeeCode.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthEmployeeCode);
                    return;
                }
                else
                {
                    txtAuthEmployeeCode.Text = DS.Tables[0].Rows[0]["Code"].ToString();
                    //txtAuthEmployee.Text = DS.Tables[0].Rows[0]["Employee"].ToString();
                    hdfAuthEmployeeID.Value = DS.Tables[0].Rows[0]["EmployeeID"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                }
            }
        }
        private bool VerifyAuthorizedUser()
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
            DataSet DS = new DataSet();
            string varMessage = "";
            DS = new BL_Common.Form_Common_Method().SearchRedoProcessAuthorizer(txtAuthEmployeeCode.Text.Trim(),
                0, 0, 1, out varMessage);

            if (varMessage != "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
                txtAuthEmployeeCode.Text = "";
                ajxmngr.Alert(varMessage);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthEmployeeCode);
                return false;
            }
            else
            {
                if (DS.Tables[0].Rows.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
                    txtAuthEmployeeCode.Text = "";
                    ajxmngr.Alert("Provide Authorized By User Is Not Valid!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthEmployeeCode);
                    return false;
                }
                else
                {
                    txtAuthEmployeeCode.Text = DS.Tables[0].Rows[0]["Code"].ToString();
                    //txtAuthEmployee.Text = DS.Tables[0].Rows[0]["Employee"].ToString();
                    hdfAuthEmployeeID.Value = DS.Tables[0].Rows[0]["EmployeeID"].ToString();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "CheckScanner", "CheckScanner();", true);
                    return true;
                }
            }
        }
        private bool ImpressionResolved()
        {
            {
                try
                {
                    objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    //SQL_MyDataSet_Detail_Information = objWS_TicketManagement.TM_TTicketRegister_Search(BL_Common.Common.Enum_SoftwareSubComponent.TM_MTicketRegistration,
                    //           objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginReferenceID,
                    //           Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                    //           0,
                    //           "",
                    //           objLogin_Information.NullDate,
                    //           0,
                    //           Convert.ToInt32(hdfImpressionNo.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNo.Value),
                    //           Convert.ToInt32(hdfImpressinReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressinReferenceID.Value),
                    //           "",
                    //           0,
                    //           0,
                    //           0,
                    //           0,
                    //           0,
                    //           0,
                    //           "", true, false, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate, objLogin_Information.NullDate,
                    //           "", "", "", Convert.ToInt32(cmbDepartment.SelectedValue == "0" ? "0" : cmbDepartment.SelectedValue), "", 0, -1, out SQL_MyDataAdapter);


                    SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_PP_TJobEntry_TM(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value),
                                objLogin_Information.LoginUserID, txtImpressionNo.Text.Trim(), 3);

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["StatusID"]) != 5)
                        {
                            txtImpressionNo.Text = "";
                            ajxmngr.Alert("There is already a query raised for this impression which is not yet resolved.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            return false;
                        }

                    }
                    return true;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    return false;
                }
            }
        }
        public void FireBaseActivity(string varQueryNo, string varRoute, string varTransactionNo, int SSCID, int varCustomerID1)
        {
            DataSet NewQueryrRegistration_Mobile = new BL_Common.Form_Common_Method().NewQueryrRegistration_Mobile(Convert.ToString(varQueryNo), varCustomerID1, null);
            for (int j = 0; j < NewQueryrRegistration_Mobile.Tables[0].Rows.Count; j++)
            {
                if (NewQueryrRegistration_Mobile != null && NewQueryrRegistration_Mobile.Tables[0].Rows.Count != 0)
                {
                    string varQuery1 = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Query"].ToString();
                    string varImpressionNo = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["ImpressionNo"].ToString();
                    string varCreatedby = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Createdby"].ToString();
                    string varQuerybyID = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["CreatedbyID"].ToString();
                    varQuerybyID = varQuerybyID + "-0";
                    string varQueryDate = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["QueryDate"].ToString();
                    DateTimeOffset dateOffsetValue = DateTimeOffset.Parse(varQueryDate.ToString());

                    string Message = NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Message"].ToString();

                    long milliseconds = dateOffsetValue.ToUnixTimeMilliseconds();

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    varQuerybyID = objLogin_Information.LoginUserID + "-0";
                    string varUrl1 = "";

                    new BL_Common.Form_Common_Method().Set_Query_Firebase_Update_Message(Message, Message, "Post", varImpressionNo, Message, varQuerybyID, varCreatedby, milliseconds, null, "Text", false);

                    DataSet NewQueryrRegistration_Att = new BL_Common.Form_Common_Method().NewQueryrRegistration_Attachments(Convert.ToString(varQueryNo), null);

                    for (int i = 0; i < NewQueryrRegistration_Att.Tables[0].Rows.Count; i++)
                    {
                        string varMessageType = "Image";//NewQueryrRegistration_Att.Tables[0].Rows[0]["FileType"].ToString();
                        string varURL = NewQueryrRegistration_Att.Tables[0].Rows[i]["VirtualFilePath"].ToString();
                        string varMessage = "";
                        milliseconds = milliseconds + 1;
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Query" + i.ToString(), "Set_Query_Firebase('" + varMessage + "','" + varMessage + "','" + varImpressionNo + "','" + varMessage + "'," + milliseconds + ",'" + varMessageType + "',true,'" + objLogin_Information.LoginUserDescription + "','" + varQuerybyID + "','" + varURL + "');", true);
                    }

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "NewQuery", "NewQuery_OnFirebase(" + Convert.ToInt32(NewQueryrRegistration_Mobile.Tables[0].Rows[0]["BranchID"].ToString()) + ",'" + varQuerybyID + "','" + NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Doctor"].ToString() + "','" + NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Patient"].ToString() + "','" + NewQueryrRegistration_Mobile.Tables[0].Rows[0]["ReferenceEntryNo"].ToString() + "','" + NewQueryrRegistration_Mobile.Tables[0].Rows[0]["Transactionnumber"].ToString() + "','" + NewQueryrRegistration_Mobile.Tables[0].Rows[0]["ImpressionNo"].ToString() + "');", true);


                    //Activity 2
                    DataSet PendingNotification_Mobile = new BL_Common.Form_Common_Method().PendingNotification_Mobile(Convert.ToString(varImpressionNo), SSCID, 0, "", null, "");
                    if (PendingNotification_Mobile != null && PendingNotification_Mobile.Tables[0].Rows.Count != 0)
                    {
                        string Languages = PendingNotification_Mobile.Tables[0].Rows[0]["AllLanguage"].ToString();
                        var French_T = "";
                        var Spenish_T = "";
                        if (Languages.Contains("fr"))
                        {
                            string French = new BL_Common.Form_Common_Method().Transalate_API("en", "fr", varQuery1.ToString());
                            French_T = JsonConvert.DeserializeXmlNode(French).InnerText;
                            French_T = French_T.Replace("\n", String.Empty);
                            French_T = French_T.Replace("\r", String.Empty);
                            French_T = French_T.Replace("\t", String.Empty);
                        }
                        else if (Languages.Contains("es"))
                        {
                            string Spenish = new BL_Common.Form_Common_Method().Transalate_API("en", "es", varQuery1.ToString());
                            Spenish_T = JsonConvert.DeserializeXmlNode(Spenish).InnerText;
                            Spenish_T = Spenish_T.Replace("\n", String.Empty);
                            Spenish_T = Spenish_T.Replace("\r", String.Empty);
                            Spenish_T = Spenish_T.Replace("\t", String.Empty);
                        }

                        //ScriptManager.RegisterStartupScript(this, this.GetType(), "Set_Query" + j.ToString(), "Set_Query_Firebase('" + French_T + "','" + Spenish_T + "', '" + varImpressionNo + "','" + varQuery1 + "'," + milliseconds + ",'Text' , 'false','" + objLogin_Information.LoginUserDescription + "','" + varQuerybyID + "','" + varUrl1 + "');", true);

                        //new BL_Common.Form_Common_Method().Set_Query_Firebase_Update_Message(French_T, Spenish_T, "Post", varImpressionNo, varQuery1, milliseconds);


                        for (int i = 0; i < PendingNotification_Mobile.Tables[0].Rows.Count; i++)
                        {
                            try
                            {
                                BL_Common.Message_DTP Message_DTP_new = new BL_Common.Message_DTP();
                                Message_DTP_new.ServerKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["ServerKey"]);
                                Message_DTP_new.To = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["PlayersID"]);
                                Message_DTP_new.Page = varRoute;
                                Message_DTP_new.Params = Convert.ToString(varQueryNo);
                                Message_DTP_new.Params1 = Convert.ToString(varImpressionNo);

                                if (PendingNotification_Mobile.Tables[0].Rows[i]["MyLanguage"].ToString() == "fr")
                                {
                                    string French = new BL_Common.Form_Common_Method().Transalate_API("en", "fr", Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"].ToString()));
                                    French_T = JsonConvert.DeserializeXmlNode(French).InnerText;
                                    Message_DTP_new.Text = French_T;
                                }
                                else if (PendingNotification_Mobile.Tables[0].Rows[i]["MyLanguage"].ToString() == "es")
                                {
                                    string Spenish = new BL_Common.Form_Common_Method().Transalate_API("en", "es", Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"].ToString()));
                                    Spenish_T = JsonConvert.DeserializeXmlNode(Spenish).InnerText;
                                    Message_DTP_new.Text = Spenish_T;
                                }
                                else
                                {
                                    Message_DTP_new.Text = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Message"]);

                                }
                                Message_DTP_new.Badge = 0;
                                Message_DTP_new.Title = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Title"]);
                                Message_DTP_new.OnlyData = false;
                                Message_DTP_new.Sound = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Sound"]);
                                Message_DTP_new.DeviceOS = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["DeviceOS"]);
                                Message_DTP_new.URL = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["URL"]);
                                Message_DTP_new.OneSignalAppID = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["OneSignalAppID"]);
                                Message_DTP_new.RESTAPIKey = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["RESTAPIKey"]);

                                int varLoginTypeID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["LoginTypeID"]);
                                string varParent = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Parent"]);
                                string varChild = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Child"]);
                                int varBranchID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["BranchID"]);
                                string varDoctor = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["Doctor"]);
                                int varQuery = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Query"]);
                                int varPickup = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Pickup"]);
                                int varCase = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Case"]);
                                int varTotal = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["Total"]);
                                int varUserID = Convert.ToInt32(PendingNotification_Mobile.Tables[0].Rows[i]["UserID"]);
                                //string varReferenceEntryNo = Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[i]["ReferenceEntryNo"]);
                                //ScriptManager.RegisterStartupScript(this, this.GetType(), "FireBase", "SSSS('" + varChild + "');", true);
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Badge" + i.ToString(), "Set_Badge_Count('Query','" + varChild + "'," + varPickup + "," + varQuery + "," + varCase + "," + varTotal + ");", true);
                                if (varLoginTypeID != 1)
                                {
                                    DataSet DS12 = new BL_Common.Form_Common_Method().GET_DASHBOARDNOTIFICATIONCOUNT(varUserID, 0, 0, varLoginTypeID, 1, varBranchID, null);
                                    if (DS12 != null && DS12.Tables[0].Rows.Count != 0)
                                    {
                                        for (int k = 0; k < DS12.Tables[0].Rows.Count; k++)
                                        {
                                            int varCaseSearch_BranchCount = Convert.ToInt32(DS12.Tables[0].Rows[k]["CaseSearch_BranchCount"]);
                                            int varCommunication_BranchCount = Convert.ToInt32(DS12.Tables[0].Rows[k]["Communication_BranchCount"]);
                                            int varCustomerID = Convert.ToInt32(DS12.Tables[0].Rows[k]["CustomerID"]);
                                            string varCustomerName = Convert.ToString(DS12.Tables[0].Rows[k]["CustomerName"]);

                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Office" + (i + k).ToString(), "Set_OfficeList_Count('" + varChild + "'," + varBranchID + "," + varCaseSearch_BranchCount + "," + varCommunication_BranchCount + "," + varCustomerID + ",'" + varCustomerName + "');", true);
                                        }
                                    }
                                }


                                if (Message_DTP_new.To != "" && Convert.ToBoolean(PendingNotification_Mobile.Tables[0].Rows[i]["Alert_Communication"].ToString()) == true)
                                {
                                    //<<<<<< one signal
                                    try
                                    {
                                        Message_DTP_new.Badge = varTotal;
                                        string responseLine1 = new BL_Common.Form_Common_Method().OneSignal_notification(Message_DTP_new);
                                    }
                                    catch (Exception ex)
                                    {
                                        ajxmngr.Alert(ex.Message);
                                    }
                                }
                                //if (Message_DTP_new.To != "")
                                //{
                                //    if (Message_DTP_new.DeviceOS.ToUpper() == "ANDROID")
                                //    {
                                //        Message_DTP_new.Badge = varTotal;
                                //        try
                                //        {
                                //            Message_DTP_new.OnlyData = true;
                                //            new BL_Common.MobileApp().SendNotification_badge(Message_DTP_new);
                                //        }
                                //        catch (Exception)
                                //        {
                                //        }

                                //        try
                                //        {
                                //            Message_DTP_new.OnlyData = false;
                                //            new BL_Common.MobileApp().SendNotification_Message(Message_DTP_new);
                                //        }
                                //        catch (Exception)
                                //        {
                                //        }
                                //    }
                                //    else
                                //    {
                                //        try
                                //        {
                                //            Message_DTP_new.Badge = varTotal;
                                //            Message_DTP_new.OnlyData = false;
                                //            new BL_Common.MobileApp().SendNotification_Message_IOS(Message_DTP_new);
                                //        }
                                //        catch (Exception)
                                //        {
                                //        }
                                //    }
                                //}
                                //Activity
                                // new BL_Common.Form_Common_Method().ChatEvent_OnFirebase("Query_Plus", "NewChatEvent", varTicketRegisterTransactionNumber,
                                //               Convert.ToString(PendingNotification_Mobile.Tables[0].Rows[j]["Child"]), "CommunicationCount", 1);
                            }
                            catch (Exception ex)
                            {
                                ajxmngr.Alert(ex.Message);
                            }
                        }
                    }
                }
            }

        }


        public void Cometchat_Activity(string varImpNo, int SSCID)
        {
            // Comet chat API call
            var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"])+ "/Mobile/Cometchat_Chat");
           //  var client = new RestClient(Convert.ToString("https://localhost:44354/api") + "/Mobile/Cometchat_Chat");

            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AlwaysMultipartFormData = true;
            request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + varImpNo + "\",\"SSCID\":\"" + SSCID + "\",\"Notify\":\"" + true + "\"}");
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);  
        }

        protected void lnkbtnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtImpressionNo.Text.Trim() == "")
                {
                    ajxmngr.Alert("Please Provide Impression No.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    return;
                }
                Page page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "OpenWindow", "Open_ImpressionNo('" + txtImpressionNo.Text.Trim() + "');", true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void chkProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (chkProcess.Checked == false)
            {
                lnkbtnProcess.Enabled = true;
            }
            else
            {
                lnkbtnProcess.Enabled = false;
            }
        }

        protected void txtRecord_top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_top.Text;
        }
        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_top.Text = txtRecord.Text;
        }
    }
}