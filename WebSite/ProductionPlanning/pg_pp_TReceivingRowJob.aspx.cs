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
using System.IO;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TReceivingRowJob : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TReceivingRowJob = 0;
        const byte pconstDataSet_Table_PP_TReceivingRowJobDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        ////Grid New Code
        ////*** Changes required grid column uniquename constants
        const string pconst_grdReceivingRowJob_Edit = "Edit";
        const string pconst_grdReceivingRowJob_Delete = "Delete";
        const string pconst_grdReceivingRowJob_ReceivingRowJobDetailID = "ReceivingRowJobDetailID";
        const string pconst_grdReceivingRowJob_ReferenceID = "ReferenceID";
        const string pconst_grdReceivingRowJob_ReceivingRowJobID = "ReceivingRowJobID";
        const string pconst_grdReceivingRowJob_CustomerID = "CustomerID#";
        const string pconst_grdReceivingRowJob_CustomerCode = "CustomerCode";
        const string pconst_grdReceivingRowJob_Customer = "Customer";
        const string pconst_grdReceivingRowJob_CustomerBranchID = "CustomerBranchID#";
        const string pconst_grdReceivingRowJob_CustomerBranchCode = "CustomerBranchCode";
        const string pconst_grdReceivingRowJob_CustomerBranch = "CustomerBranch";
        const string pconst_grdReceivingRowJob_DeliveryBoyEmployeeID = "DeliveryBoyEmployeeID";
        const string pconst_grdReceivingRowJob_DeliveryBoyEmployeeID_comp = "DeliveryBoyEmployeeID#";
        const string pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode = "DeliveryBoyEmployeeCode@";
        const string pconst_grdReceivingRowJob_DeliveryBoyEmployee = "DeliveryBoyEmployee$";
        const string pconst_grdReceivingRowJob_CourierID = "CourierID";
        const string pconst_grdReceivingRowJob_CourierID_comp = "CourierID#";
        const string pconst_grdReceivingRowJob_CourierCode = "CourierCode@";
        const string pconst_grdReceivingRowJob_Courier = "Courier$";
        const string pconst_grdReceivingRowJob_IncomingCourierTrackingNo = "IncomingCourierTrackingNo";
        const string pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp = "IncomingCourierTrackingNo#";

        const string pconst_grdReceivingRowJob_NoOfCases = "NoOfCases";
        const string pconst_grdReceivingRowJob_NoOfCasesSent = "NoOfCasesSent";
        const string pconst_grdReceivingRowJob_ShippingCharges = "ShippingCharges";
        const string pconst_grdReceivingRowJob_Weight = "Weight";
        const string pconst_grdReceivingRowJob_Rate = "Rate";
        const string pconst_grdReceivingRowJob_Amount = "Amount";


        const string pconst_grdReceivingRowJob_Remark = "Remark";
        const string pconst_grdReceivingRowJob_Remark1 = "Remark1";
        const string pconst_grdReceivingRowJob_Createdby = "Createdby";
        const string pconst_grdReceivingRowJob_CreationDate = "CreationDate";
        const string pconst_grdReceivingRowJob_ModifyBy = "ModifyBy";
        const string pconst_grdReceivingRowJob_ModificationDate = "ModificationDate";
        const string pconst_grdReceivingRowJob_RateFix = "RateFix";
        const string pconst_grdReceivingRowJob_RatePerShipment = "RatePerShipment";
        const string pconst_grdReceivingRowJob_ShipmentRateSheetID = "ShipmentRateSheetID";
        const string pconst_grdReceivingRowJob_ShippingChargeApply = "ShippingChargeApply";


        ////*** Changes required grid column index constants
        const int pconst_grdReceivingRowJob_ColIndex_Edit = 0;
        const int pconst_grdReceivingRowJob_ColIndex_Delete = 1;
        const int pconst_grdReceivingRowJob_ColIndex_ReceivingRowJobDetailID = 2;
        const int pconst_grdReceivingRowJob_ColIndex_ReferenceID = 3;
        const int pconst_grdReceivingRowJob_ColIndex_ReceivingRowJobID = 4;

        const int pconst_grdReceivingRowJob_ColIndex_IncomingCourierTrackingNo = 5;
        const int pconst_grdReceivingRowJob_ColIndex_CourierID = 6;
        const int pconst_grdReceivingRowJob_ColIndex_CourierCode = 7;
        const int pconst_grdReceivingRowJob_ColIndex_Courier = 8;
        const int pconst_grdReceivingRowJob_ColIndex_CustomerID = 9;
        const int pconst_grdReceivingRowJob_ColIndex_CustomerCode = 10;
        const int pconst_grdReceivingRowJob_ColIndex_Customer = 11;
        const int pconst_grdReceivingRowJob_ColIndex_CustomerBranchID = 12;
        const int pconst_grdReceivingRowJob_ColIndex_CustomerBranchCode = 13;
        const int pconst_grdReceivingRowJob_ColIndex_CustomerBranch = 14;
        const int pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployeeID = 15;
        const int pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployeeCode = 16;
        const int pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployee = 17;
        const int pconst_grdReceivingRowJob_ColIndex_ScanRx_ = 18;
        const int pconst_grdReceivingRowJob_ColIndex_NoOfCases = 19;
        const int pconst_grdReceivingRowJob_ColIndex_NoOfCasesSent = 20;
        const int pconst_grdReceivingRowJob_ColIndex_ShippingCharges = 21;
        const int pconst_grdReceivingRowJob_ColIndex_Weight = 22;
        const int pconst_grdReceivingRowJob_ColIndex_Rate = 23;
        const int pconst_grdReceivingRowJob_ColIndex_Amount = 24;
        const int pconst_grdReceivingRowJob_ColIndex_Remark = 25;
        const int pconst_grdReceivingRowJob_ColIndex_Remark1 = 26;
        const int pconst_grdReceivingRowJob_ColIndex_Createdby = 27;
        const int pconst_grdReceivingRowJob_ColIndex_CreationDate = 28;
        const int pconst_grdReceivingRowJob_ColIndex_ModifyBy = 29;
        const int pconst_grdReceivingRowJob_ColIndex_ModificationDate = 30;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes                     
                rqfvOrganizationUnit.ErrorMessage = (ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvReceivingJobNo.ErrorMessage = (ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvReceivingJobDate.ErrorMessage = (ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvReceivingMode.ErrorMessage = (ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();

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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TReceivingRowJob_DataSet"] as DataSet) == null ? null : (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["ReceivingRowJobID"] = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["ReceivingRowJobID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfOrganizationUnitID.Value = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                cmbNumberingType.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);

                cmbNumberingType.SelectedValue = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                txtNumberingTypeDescription.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                cmbNumberingType.Enabled = false;
                Set_Numbering_System_ViewState();

                txtReceivingJobNo.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpReceivingJobDate.SelectedDate = Convert.ToDateTime((Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                txtReferenceEntryNo.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["EntryDate"]);

                cmbReceivingMode.SelectedValue = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["IssuingReceivingModeID"].ToString();

                ReceivingModeChange();
                GridColumnChange();
                cmbReceivingMode.Enabled = false;

                txtRemarks.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                lblCreatedBy.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows.Count.ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(ViewState["ReceivingRowJobID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                Session[BL_Common.Common.Const_ScanRx] = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingJobNo);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varCustomerID, int varReceivingRowJobID, int varReferenceID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varCustomerID, varReceivingRowJobID, varReferenceID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdReceivingRowJob);

                    grdReceivingRowJob.DataSource = (DataSet)Session["PP_TReceivingRowJob_Detail"];
                    grdReceivingRowJob.VirtualItemCount = (Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdReceivingRowJob.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerID, int varReceivingRowJobID, int varReferenceID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varReceivingRowJobID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdReceivingRowJob);
                    Session["PP_TReceivingRowJob_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_TReceivingRowJob_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varReceivingRowJobID == 0 && varFromPageLoad == false)
                {
                    (Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_TReceivingRowJob_Detail_Original"] = (Session["PP_TReceivingRowJob_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TReceivingRowJob_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, varReferenceID, varReceivingRowJobID, varCustomerID);
                    Session["PP_TReceivingRowJob_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TReceivingRowJob_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Date Validations ***
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblReceivingJobDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpReceivingJobDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceivingJobDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //*** Date Validation End *** 

                if ((grdReceivingRowJob.EditItems.Count != 0) || (grdReceivingRowJob.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceivingRowJob);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail], pconst_grdReceivingRowJob_CustomerID, pconst_grdReceivingRowJob_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceivingRowJob);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdReceivingRowJob, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[0], pconst_grdReceivingRowJob_ColIndex_ReceivingRowJobDetailID, pconst_grdReceivingRowJob_ColIndex_Delete, false, pconst_grdReceivingRowJob_ColIndex_CustomerID, pconst_grdReceivingRowJob_ColIndex_CustomerBranchID, pconst_grdReceivingRowJob_ColIndex_IncomingCourierTrackingNo) == false)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceivingRowJob);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }
                else
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdReceivingRowJob, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[0], pconst_grdReceivingRowJob_ColIndex_ReceivingRowJobDetailID, pconst_grdReceivingRowJob_ColIndex_Delete, false, pconst_grdReceivingRowJob_ColIndex_CustomerID, pconst_grdReceivingRowJob_ColIndex_CustomerBranchID, pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployeeID) == false)
                    {
                        // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceivingRowJob);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingJobNo);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["PP_TReceivingRowJob_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["ReceivingRowJobID"] = ViewState["ReceivingRowJobID"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"] = cmbNumberingType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"] = txtNumberingTypeDescription.Text;
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtReceivingJobNo.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpReceivingJobDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNo.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["IssuingReceivingModeID"] = cmbReceivingMode.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TReceivingRowJob_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                cmbReceivingMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                GridColumnChange();

                txtReceivingJobNo.Text = "";
                dtpReceivingJobDate.SelectedDate = null;
                txtReferenceEntryNo.Text = "";
                dtpEntryDate.SelectedDate = null;
                hdfReceivingJobNo.Value = "";
                txtRemarks.Text = "";
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";

                txtCourierCode.Text = "";
                txtCourierDescription.Text = "";
                hdfCourierID.Value = "";
                txtDeliveryBoyCode.Text = "";
                txtDeliveryBoyDescription.Text = "";
                hdfDeliveryBoyID.Value = "";
                txtTrackingNo.Text = "";

                chkDefaultValue.Checked = false;

                cmbNumberingType.Enabled = true;

                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                txtCourierCode.ReadOnly = true;
                imgbtnCourierCode.Enabled = false;
                txtTrackingNo.ReadOnly = true;

                txtDeliveryBoyCode.ReadOnly = true;
                imgbtnDeliveryBoyCode.Enabled = false;

                ViewState["ReceivingRowJobID"] = 0;
                ViewState["ReferenceID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["cmbReceivingMode_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_OU_Value();
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingTypeDescription.Text = "";
                }

                Session[BL_Common.Common.Const_ScanRx] = null;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_TReceivingRowJob_DataAdapter"] = null;
                Session["PP_TReceivingRowJob_DataSet"] = null;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(ViewState["ReceivingRowJobID"]), Convert.ToInt32(ViewState["ReferenceID"]), false);
                hdfSearchComponent.Value = "";
                cmbReceivingMode.Enabled = true;
                dtpStartDate.SelectedDate = null;
                dtpEndDate.SelectedDate = null;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }


        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            Set_Value_To_DateTime_Controls();
            Set_Default_OU_Value();

            txtCourierCode.ReadOnly = true;
            imgbtnCourierCode.Enabled = false;
            txtTrackingNo.ReadOnly = true;

            txtDeliveryBoyCode.ReadOnly = true;
            imgbtnDeliveryBoyCode.Enabled = false;

            cmbReceivingMode.SelectedValue = Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier);
            ReceivingModeChange();
            GridColumnChange();
        }

        #endregion

        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                cmbNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                Set_Numbering_System_ViewState();
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingJobNo);
                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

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

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpReceivingJobDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceivingMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingType.SelectedValue == Convert.ToString(Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual)) || (Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue) == 0))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                rqfvReceivingJobNo.Enabled = true;
            }
            else
            {
                ViewState["AutomaticNumberingSystem"] = true;
                rqfvReceivingJobNo.Enabled = false;
            }
        }

        #endregion

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TReceivingRowJob_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdReceivingRowJob.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdReceivingRowJob.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail].Rows[e.Item.ItemIndex];
                        }
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdReceivingRowJob.ID)
                                {
                                    DataSet_Row[pconst_grdReceivingRowJob_Delete] = false;
                                    DataSet_Row[pconst_grdReceivingRowJob_ReceivingRowJobDetailID] = 0;
                                    DataSet_Row[pconst_grdReceivingRowJob_ReceivingRowJobID] = Convert.ToInt32(ViewState["ReceivingRowJobID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail].Rows.Add(DataSet_Row);
                                }
                                Session["PP_TReceivingRowJob_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdReceivingRowJob.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdReceivingRowJob.ID)
                                {
                                    DataSet_Row[pconst_grdReceivingRowJob_Edit] = true;
                                }
                                Session["PP_TReceivingRowJob_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdReceivingRowJob.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {

                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TReceivingRowJob_Detail"];
                    if (e.Item.OwnerGridID == grdReceivingRowJob.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail].Rows[e.Item.ItemIndex][pconst_grdReceivingRowJob_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail].Rows[e.Item.ItemIndex][pconst_grdReceivingRowJob_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail].Rows[e.Item.ItemIndex][pconst_grdReceivingRowJob_Delete].ToString()));
                    }
                    Session["PP_TReceivingRowJob_Detail"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)

            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceivingRowJob);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (varColumnUniqueName == pconst_grdReceivingRowJob_CustomerID)
                {
                    ajxmngr.Alert((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, pconst_grdReceivingRowJob_CustomerCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, pconst_grdReceivingRowJob_Customer);
                    }
                }

                if (varColumnUniqueName == pconst_grdReceivingRowJob_CustomerBranchID)
                {
                    ajxmngr.Alert((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, pconst_grdReceivingRowJob_CustomerBranchCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, pconst_grdReceivingRowJob_CustomerBranch);
                    }
                }

                if (varColumnUniqueName == pconst_grdReceivingRowJob_CourierID_comp)
                {
                    ajxmngr.Alert((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    if ((objLogin_Information.MultiLanguageSupported == true))
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, pconst_grdReceivingRowJob_CourierCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, pconst_grdReceivingRowJob_Courier);
                    }
                }


                if (varColumnUniqueName == pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp)
                {
                    ajxmngr.Alert((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp);
                }

                if (varColumnUniqueName == pconst_grdReceivingRowJob_DeliveryBoyEmployeeID_comp)
                {
                    ajxmngr.Alert((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    if ((objLogin_Information.MultiLanguageSupported == true))
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, pconst_grdReceivingRowJob_DeliveryBoyEmployee);
                    }
                }
                if (varColumnUniqueName == pconst_grdReceivingRowJob_NoOfCases)
                {
                    ajxmngr.Alert("Please Provide No. of cases");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, pconst_grdReceivingRowJob_NoOfCases);
                }
                if (varColumnUniqueName == "Weight#")
                {
                    ajxmngr.Alert("Please Provide Weight");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, "Weight#");
                }
                if (varColumnUniqueName == "Rate#")
                {
                    ajxmngr.Alert("Please Provide Rate");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceivingRowJob, varItemIndex, "Rate#");
                }

            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceivingRowJob);
            }
        }
        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, txtReceivingJobNo, txtReceivingJobNo.ID, imgbtnReceivingJobno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCourierCode, txtCourierCode.ID, imgbtnCourierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyCode, txtDeliveryBoyCode.ID, imgbtnDeliveryBoyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, hlnkHelp);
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
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Fill_Combo();

                    Set_Validator_Error_Message();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ReceivingRowJobID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["ConfirmationPostBack_CollectingMode"] = false;
                    ViewState["RowIndex"] = 0;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(ViewState["ReceivingRowJobID"]), Convert.ToInt32(ViewState["ReferenceID"]), true);

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdReceivingRowJob, null);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_Remark1].Visible = false;
                    }

                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    Session[BL_Common.Common.Const_ScanRx] = null;

                    //French Language - 24/10/2017
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                    {
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTCollectNewJob);
                        grdReceivingRowJob.Rebind();
                    }
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTCollectNewJob, 3084, 4, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varReceivingRowJobTransactionNumber;
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                            varError_Number = objWS_ProductionPlanning.PP_TReceivingRowJob_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, Convert.ToInt32(ViewState["ReceivingRowJobID"]), Convert.ToInt32(ViewState["ReferenceID"]), txtReceivingJobNo.Text, Convert.ToDateTime(dtpReceivingJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToByte(cmbReceivingMode.SelectedValue), txtRemarks.Text, (short)objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (Session[BL_Common.Common.Const_ScanRx]) as DataSet, (Session["PP_TReceivingRowJob_Detail"]) as DataSet);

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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters                             

                            varError_Number = objWS_ProductionPlanning.PP_TReceivingRowJob_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt32(cmbNumberingType.SelectedValue), txtReceivingJobNo.Text, Convert.ToDateTime(dtpReceivingJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToByte(cmbReceivingMode.SelectedValue), txtRemarks.Text, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (Session[BL_Common.Common.Const_ScanRx]) as DataSet, (Session["PP_TReceivingRowJob_Detail"]) as DataSet, out varReceivingRowJobTransactionNumber);
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varReceivingRowJobTransactionNumber;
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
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
                //Start Date and EndDate both should be selected if any otherwise OK
                if (dtpStartDate.SelectedDate != null || dtpEndDate.SelectedDate != null)
                {
                    if (dtpStartDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Both date should be selected.");
                        dtpStartDate.Focus();
                        return;
                    }
                    if (dtpEndDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Both date should be selected.");
                        dtpEndDate.Focus();
                        return;
                    }

                }

                //*** Screen wise changes for parameter                
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    //SearchResult = objWS_ProductionPlanning.PP_TReceivingRowJob_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtReceivingJobNo.Text.Trim(), Convert.ToDateTime(dtpReceivingJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReceivingJobDate.SelectedDate), "", objLogin_Information.NullDate, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    SearchResult = objWS_ProductionPlanning.PP_TReceivingRowJob_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob,
                        Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginRoleTypeID, 0, (short)objLogin_Information.LoginUserID, 0,
                        objLogin_Information.LoginReferenceID, 0, txtReceivingJobNo.Text.Trim(),
                        Convert.ToDateTime(dtpReceivingJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReceivingJobDate.SelectedDate), "",
                        objLogin_Information.NullDate, 0, "", 0, out Sql_MyDataSet, out SQL_MyDataAdapter,
                        objLogin_Information.NullDate, objLogin_Information.NullDate);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //SearchResult = objWS_ProductionPlanning.PP_TReceivingRowJob_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtReceivingJobNo.Text, Convert.ToDateTime(dtpReceivingJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReceivingJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToByte(cmbReceivingMode.SelectedValue), txtRemarks.Text, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    SearchResult = objWS_ProductionPlanning.PP_TReceivingRowJob_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtReceivingJobNo.Text, Convert.ToDateTime(dtpReceivingJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpReceivingJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToByte(cmbReceivingMode.SelectedValue), txtRemarks.Text, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value)
                     , out Sql_MyDataSet, out SQL_MyDataAdapter, Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate), Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate));
                }
                //$$$ If in search system found records

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_TReceivingRowJob_DataSet"] = Sql_MyDataSet;
                    Session["PP_TReceivingRowJob_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();


                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                    Sql_MyDataSet = (DataSet)Session["PP_TReceivingRowJob_DataSet"];
                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows.Count;
                    int varDeletedReceivingRowJobID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["ReceivingRowJobID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_TReceivingRowJob_Delete(varDeletedReceivingRowJobID, varReferenceID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_TReceivingRowJob_DataSet"] = Sql_MyDataSet;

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

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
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

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);


                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
                catch (Exception ex)

                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TReceivingRowJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdReceivingRowJob);
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TReceivingRowJob_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TReceivingRowJob_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceivingRowJob].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void grdReceivingRowJob_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdReceivingRowJob.DataSource = (Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail];

            }
        }

        protected void grdReceivingRowJob_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdReceivingRowJob.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdReceivingRowJob, (Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail], pconst_grdReceivingRowJob_Edit, pconst_grdReceivingRowJob_Delete, i);
                    if ((grdReceivingRowJob.Items[i]["CreditGiven"].Controls[0] as CheckBox).Checked == true)
                    {
                        (grdReceivingRowJob.Items[i][pconst_grdReceivingRowJob_Edit].Controls[0] as ImageButton).Enabled = false;
                        (grdReceivingRowJob.Items[i][pconst_grdReceivingRowJob_Delete].Controls[0] as ImageButton).Enabled = false;
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

        }

        protected void grdReceivingRowJob_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdReceivingRowJob, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdReceivingRowJob, e);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                GridColumnChange();

                if (chkDefaultValue.Checked == true)
                {
                    if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                    {
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CourierID_comp].Controls[0] as RadNumericTextBox).Text = Convert.ToString(hdfCourierID.Value);
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox).Text = Convert.ToString(txtCourierCode.Text);
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox).Text = Convert.ToString(txtCourierDescription.Text);
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp].Controls[0] as TextBox).Text = Convert.ToString(txtTrackingNo.Text);
                    }
                    else
                    {
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeID_comp].Controls[0] as RadNumericTextBox).Text = Convert.ToString(hdfDeliveryBoyID.Value);
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = Convert.ToString(txtDeliveryBoyCode.Text);
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox).Text = Convert.ToString(txtDeliveryBoyDescription.Text);
                    }
                }
                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Amount].Controls[0] as RadNumericTextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Amount].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReceivingRowJob, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp].Controls[0] as TextBox), (item[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReceivingRowJob, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox), (item[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));
                }
                ViewState["RowIndex"] = grdReceivingRowJob.Items.Count;

            }
            if (e.Item is GridCommandItem)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    hdfItemCommandLabelName.Value = pconst_grdReceivingRowJob_CustomerCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfItemCommandLabelName.Value = pconst_grdReceivingRowJob_Customer + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }

        }

        protected void grdReceivingRowJob_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdReceivingRowJob_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCodeGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_CustomerCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceivingRowJob.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtBranchGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_CustomerBranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceivingRowJob.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCourierCodeGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_CourierCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceivingRowJob.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceivingRowJob.ID);

                    //Neha
                    if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                    {
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp].Controls[0] as TextBox).AutoPostBack = true;
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp].Controls[0] as TextBox).TextChanged += new EventHandler(txtTrackingNo_TextChanged);
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceivingRowJob.ID);
                    }
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerCodeGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_Customer.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceivingRowJob.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtBranchGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_CustomerBranch.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceivingRowJob.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox).TextChanged += new EventHandler(txtCourierCodeGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_Courier.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceivingRowJob.ID);

                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_DeliveryBoyEmployee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceivingRowJob.ID);

                    //Neha
                    if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                    {
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp].Controls[0] as TextBox).AutoPostBack = true;
                        ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp].Controls[0] as TextBox).TextChanged += new EventHandler(txtTrackingNo_TextChanged);
                        BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceivingRowJob.ID);
                    }
                }
                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_ShippingCharges].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_ShippingCharges].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkShippingCharges_TextChanged);



                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtWeight_TextChanged);

                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_NoOfCases].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdReceivingRowJob_NoOfCases].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtNoOfCases_TextChanged);


            }
        }

        protected void grdReceivingRowJob_ItemCommand(object source, GridCommandEventArgs e)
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
                Session["PP_TReceivingRowJob_Detail"] = null;
                Session["PP_TReceivingRowJob_Detail"] = (Session["PP_TReceivingRowJob_Detail_Original"] as DataSet).Copy();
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


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (txtOrganizationUnitCode.Text == "")
                    {
                        ajxmngr.Alert((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }

                    else if (cmbReceivingMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        ajxmngr.Alert((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceivingMode);
                    }
                    else
                    {
                        if (grdReceivingRowJob.EditItems.Count != 0 || grdReceivingRowJob.MasterTableView.IsItemInserted == true)
                        {
                            e.Canceled = true;
                        }
                    }

                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TReceivingRowJob_Detail"];
                Session["PP_TReceivingRowJob_Detail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        private void GridColumnChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
            {
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdReceivingRowJob_DeliveryBoyEmployeeID;
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_CourierID].UniqueName = pconst_grdReceivingRowJob_CourierID_comp;
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_IncomingCourierTrackingNo].UniqueName = pconst_grdReceivingRowJob_IncomingCourierTrackingNo_comp;

            }
            else if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
            {

                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployeeID].UniqueName = pconst_grdReceivingRowJob_DeliveryBoyEmployeeID_comp;
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_CourierID].UniqueName = pconst_grdReceivingRowJob_CourierID;
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_IncomingCourierTrackingNo].UniqueName = pconst_grdReceivingRowJob_IncomingCourierTrackingNo;

            }

            if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_CourierCode].Visible = true;
                }
                else
                {
                    grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_CourierCode].Visible = false;
                }

                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_Courier].Visible = true;
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_IncomingCourierTrackingNo].Visible = true;

                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployeeCode].Visible = false;
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployee].Visible = false;

            }
            else if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployeeCode].Visible = true;
                }
                else
                {
                    grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployeeCode].Visible = false;
                }
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployee].Visible = true;

                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_CourierCode].Visible = false;
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_Courier].Visible = false;
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_IncomingCourierTrackingNo].Visible = false;

            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployeeCode].Visible = true;
                    grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_CourierCode].Visible = true;
                }
                else
                {
                    grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployeeCode].Visible = false;
                    grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_CourierCode].Visible = false;
                }
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_DeliveryBoyEmployee].Visible = true;
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_Courier].Visible = true;
                grdReceivingRowJob.Columns[pconst_grdReceivingRowJob_ColIndex_IncomingCourierTrackingNo].Visible = true;

            }

        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (grdReceivingRowJob.MasterTableView.Items.Count > 0)
            {
                if ((string)ViewState["OrganizationUnitID_Old"] != hdfOrganizationUnitID.Value)
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_OrganizationUnit"] = true;
                }
            }
            else
            {
                ViewState["OrganizationUnitID_Old"] = hdfOrganizationUnitID.Value;
                ViewState["OrganizationUnitCode_Old"] = txtOrganizationUnitCode.Text;
                ViewState["OrganizationUnit_Old"] = txtOrganizationUnit.Text;
                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                        if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingJobNo);
                        }
                    }
                    else
                    {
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
        }

        protected void txtCourierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCourierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCourierCode.ID, out My_DataRow);
            hdfCourierID.Value = My_DataRow["ID"].ToString();
            txtCourierCode.Text = My_DataRow["Code"].ToString();
            txtCourierDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfCourierID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
            }
        }

        protected void txtDeliveryBoyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDeliveryBoyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyCode.ID, out My_DataRow
                , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            ViewState["ImageButtonClicked"] = false;
            hdfDeliveryBoyID.Value = My_DataRow["ID"].ToString();
            txtDeliveryBoyCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryBoyDescription.Text = My_DataRow["Description"].ToString();
            if (hdfDeliveryBoyID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDefaultValue);
            }
        }

        protected void txtReceivingJobNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, txtReceivingJobNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingJobNo.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtReceivingJobNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingJobNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtReceivingJobNo.Text.Trim(), txtTrackingNo.Text.Trim(), 0, 0, 0, 0);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfReceivingJobNo.Value = My_DataRow["ID"].ToString();
                txtReceivingJobNo.Text = My_DataRow["TransactionNumber"].ToString();
                dtpReceivingJobDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceivingJobDate);
            }
            else
            {
                if (txtReceivingJobNo.Text != "")
                {
                    if (dtpReceivingJobDate.SelectedDate != null && dtpEntryDate.SelectedDate != null && Convert.ToByte(cmbReceivingMode.SelectedValue) == 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                    }
                    else if (dtpReceivingJobDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpReceivingJobDate);
                    }
                    else if (dtpEntryDate.SelectedDate == null)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    }
                    else if (Convert.ToByte(cmbReceivingMode.SelectedValue) == 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceivingMode);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingJobNo);
                }
            }

        }

        protected void cmbNumberingType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
            if ((bool)ViewState["AutomaticNumberingSystem"] == true)
            {
                if (Convert.ToByte(cmbReceivingMode.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
                }
                else if (Convert.ToByte(cmbReceivingMode.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceivingMode);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingJobNo);
            }
        }

        protected void cmbReceivingMode_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (((cmbReceivingMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                || (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))) && ((grdReceivingRowJob.Items.Count != 0) || (grdReceivingRowJob.MasterTableView.IsItemInserted == true)))
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_CollectingMode"] = true;
            }
            else
            {

                ReceivingModeChange();
                GridColumnChange();
                ViewState["cmbReceivingMode_Old"] = cmbReceivingMode.SelectedValue;
                if (Convert.ToByte(cmbReceivingMode.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
                }
                else if (Convert.ToByte(cmbReceivingMode.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceivingMode);
                }
            }
        }

        private void ReceivingModeChange()
        {
            hdfCourierID.Value = "";
            txtCourierCode.Text = "";
            txtCourierDescription.Text = "";
            txtTrackingNo.Text = "";

            hdfDeliveryBoyID.Value = "";
            txtDeliveryBoyCode.Text = "";
            txtDeliveryBoyDescription.Text = "";

            if (cmbReceivingMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                txtCourierCode.ReadOnly = false;
                imgbtnCourierCode.Enabled = true;
                txtTrackingNo.ReadOnly = false;

                txtDeliveryBoyCode.ReadOnly = true;
                imgbtnDeliveryBoyCode.Enabled = false;

            }
            else if (cmbReceivingMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                txtDeliveryBoyCode.ReadOnly = false;
                imgbtnDeliveryBoyCode.Enabled = true;

                txtCourierCode.ReadOnly = true;
                imgbtnCourierCode.Enabled = false;
                txtTrackingNo.ReadOnly = true;
            }
            else
            {
                txtCourierCode.ReadOnly = true;
                imgbtnCourierCode.Enabled = false;
                txtTrackingNo.ReadOnly = true;

                txtDeliveryBoyCode.ReadOnly = true;
                imgbtnDeliveryBoyCode.Enabled = false;

            }
        }

        //protected void btnChange_Click(object sender, EventArgs e)
        //{


        //}

        protected void txtCourierCodeGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_CourierCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdReceivingRowJob_CourierID_comp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdReceivingRowJob_CourierID_comp].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }

        }

        protected void txtCustomerCodeGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_CustomerCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, (sender as TextBox).Text.ToString(), false, false, true, 0, 0);
            (varGridEditableItem[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["BranchID"].ToString();
            (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).Text = My_DataRow["BranchCode"].ToString();
            (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox).Text = My_DataRow["Branch"].ToString();

            (varGridEditableItem[pconst_grdReceivingRowJob_RateFix].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["RateFix"].ToString() == "" ? "false" : My_DataRow["RateFix"].ToString());
            (varGridEditableItem[pconst_grdReceivingRowJob_RatePerShipment].Controls[0] as RadNumericTextBox).Text = My_DataRow["RatePerShipment"].ToString();
            (varGridEditableItem[pconst_grdReceivingRowJob_ShipmentRateSheetID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ShipmentRateSheetID"].ToString();
            (varGridEditableItem[pconst_grdReceivingRowJob_ShippingChargeApply].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["ShippingChargeApply"].ToString() == "" ? "false" : My_DataRow["ShippingChargeApply"].ToString());

            if ((varGridEditableItem[pconst_grdReceivingRowJob_ShippingChargeApply].Controls[0] as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdReceivingRowJob_ShippingCharges].Controls[0] as CheckBox).Checked = true;
                SetCustomerShippingDetails((varGridEditableItem[pconst_grdReceivingRowJob_ShippingCharges].Controls[0] as CheckBox), varGridEditableItem);
                if ((varGridEditableItem[pconst_grdReceivingRowJob_RateFix].Controls[0] as CheckBox).Checked == true)
                {
                    (varGridEditableItem[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).Enabled = false;
                }
                else
                    (varGridEditableItem[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).Enabled = true;
            }
            else
            {
                (varGridEditableItem[pconst_grdReceivingRowJob_ShippingCharges].Controls[0] as CheckBox).Checked = false;
                SetCustomerShippingDetails((varGridEditableItem[pconst_grdReceivingRowJob_ShippingCharges].Controls[0] as CheckBox), varGridEditableItem);

            }
            ViewState["ImageButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox));
                }
            }
            // 28.03.2016 done by VivEK for Deactivated Customer
            if (My_DataRow["ID"].ToString() != "" && My_DataRow["ID"].ToString() != "0")
            {

                int CustomerID;
                CustomerID = Convert.ToInt32(My_DataRow["ID"].ToString() == "" ? "0" : My_DataRow["ID"].ToString());

                if (objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block(CustomerID, objLogin_Information.LoginCompanyID) == true)
                {
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text = "0";
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = "0";
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox).Text = "";

                    ajxmngr.Alert("Customer is Deactivated. Please Contact administrator for More Information");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox));
                    return;
                }
            }

            int varReceivingJobDetailID = Convert.ToInt32((varGridEditableItem["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((varGridEditableItem["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text)));
            int varCustomerID = Convert.ToInt32((varGridEditableItem["CustomerID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((varGridEditableItem["CustomerID#"].Controls[0] as RadNumericTextBox).Text)));
            int varOfficeID = Convert.ToInt32((varGridEditableItem["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((varGridEditableItem["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text)));

            if (varCustomerID != 0 && varOfficeID != 0)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ScanRx('" + Convert.ToInt32(ViewState["ReceivingRowJobID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varReceivingJobDetailID + "','" + varCustomerID + "','" + varOfficeID + "','" + Convert.ToInt32(ViewState["RowIndex"]) + "');", true);
            }

        }

        protected void txtTrackingNo_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            if ((sender as TextBox).Text != "")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SearchResult = new DataSet();

                SearchResult = objWS_ProductionPlanning.PP_TScanRx(0, 0, 0, 0, 0, (sender as TextBox).Text.Trim(), 2);


                if (SearchResult.Tables[0].Rows.Count > 0)
                {
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text = SearchResult.Tables[0].Rows[0]["CustomerID"].ToString();
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox).Text = SearchResult.Tables[0].Rows[0]["CustCode"].ToString();
                    (varGridEditableItem[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox).Text = SearchResult.Tables[0].Rows[0]["Customer"].ToString();

                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = SearchResult.Tables[0].Rows[0]["CustomerBranchID"].ToString();
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).Text = SearchResult.Tables[0].Rows[0]["OfficeCode"].ToString();
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox).Text = SearchResult.Tables[0].Rows[0]["Office"].ToString();

                    (varGridEditableItem[pconst_grdReceivingRowJob_CourierID_comp].Controls[0] as RadNumericTextBox).Text = SearchResult.Tables[0].Rows[0]["CourierID"].ToString();
                    (varGridEditableItem[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox).Text = SearchResult.Tables[0].Rows[0]["CourierCode"].ToString();
                    (varGridEditableItem[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox).Text = SearchResult.Tables[0].Rows[0]["Courier"].ToString();

                }
                else
                {
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text = "0";
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = "0";
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdReceivingRowJob_CourierID_comp].Controls[0] as RadNumericTextBox).Text = "0";
                    (varGridEditableItem[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox).Text = "";
                }


                int varReceivingJobDetailID = Convert.ToInt32((varGridEditableItem["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((varGridEditableItem["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text)));
                int varCustomerID = Convert.ToInt32((varGridEditableItem["CustomerID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((varGridEditableItem["CustomerID#"].Controls[0] as RadNumericTextBox).Text)));
                int varOfficeID = Convert.ToInt32((varGridEditableItem["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((varGridEditableItem["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text)));

                //// int varGridIndex = item.RowIndex;
                //if (varCustomerID == 0)
                //{
                //    ajxmngr.Alert("Please Provide Code.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox));
                //    return;
                //}

                //if (varOfficeID == 0)
                //{
                //    ajxmngr.Alert("Please Provide Code.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox));
                //    return;
                //}

                if (varCustomerID != 0 && varOfficeID != 0)
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ScanRx('" + Convert.ToInt32(ViewState["ReceivingRowJobID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varReceivingJobDetailID + "','" + varCustomerID + "','" + varOfficeID + "','" + Convert.ToInt32(ViewState["RowIndex"]) + "');", true);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox));
                }
            }
            else
            {
                (varGridEditableItem[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox).Text = "";

                (varGridEditableItem[pconst_grdReceivingRowJob_CourierID_comp].Controls[0] as RadNumericTextBox).Text = "0";
                (varGridEditableItem[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox).Text = "";
            }
        }

        protected void txtDeliveryBoyGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode.ToString()), out My_DataRow
                , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);
            (varGridEditableItem[pconst_grdReceivingRowJob_DeliveryBoyEmployeeID_comp].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdReceivingRowJob_DeliveryBoyEmployeeID_comp].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox));
                }
            }

        }

        protected void txtBranchGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Convert.ToInt32((varGridEditableItem[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReceivingRowJob_CustomerBranchCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32((varGridEditableItem[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text), 0, "", (sender as TextBox).Text.ToString(), 0, false, 0, true);
                (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if ((varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox).Text != "")
                {

                    int varReceivingJobDetailID = Convert.ToInt32((varGridEditableItem["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((varGridEditableItem["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text)));
                    int varCustomerID = Convert.ToInt32((varGridEditableItem["CustomerID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((varGridEditableItem["CustomerID#"].Controls[0] as RadNumericTextBox).Text)));
                    int varOfficeID = Convert.ToInt32((varGridEditableItem["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((varGridEditableItem["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text)));

                    if (varCustomerID != 0 && varOfficeID != 0)
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ScanRx('" + Convert.ToInt32(ViewState["ReceivingRowJobID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varReceivingJobDetailID + "','" + varCustomerID + "','" + varOfficeID + "','" + Convert.ToInt32(ViewState["RowIndex"]) + "');", true);
                    }

                    if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox));
                        }
                    }
                    else
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox));
                        }
                    }
                }
                else
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_NoOfCases].Controls[0] as RadNumericTextBox));

                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox));
                }

            }
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnCourierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCourierCode_TextChanged(sender, e);
        }

        protected void imgbtnReceivingJobno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceivingJobNo_TextChanged(sender, e);
        }

        protected void imgbtnDeliveryBoyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryBoyCode_TextChanged(sender, e);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {


            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


            if (varSearchComponent[1] == "6")
            {
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceivingRowJob_Row"];
                if (e1 != null)
                {
                    if (Session[BL_Common.Common.Const_ScanRx] != null && (Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables.Contains(ViewState["RowIndex"].ToString()) == true)
                    {
                        ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_NoOfCases].Controls[0] as RadNumericTextBox).Text = ((Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[Convert.ToInt32(ViewState["RowIndex"]).ToString()].Select("Delete = false").Length).ToString();
                        ((e1.Item as GridEditableItem)["NoOfCasesSent"].Controls[0] as RadNumericTextBox).Text = ((Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[Convert.ToInt32(ViewState["RowIndex"]).ToString()].Select("Delete = false").Length).ToString();

                        //Disable "No. Of Cases Received" and "No. Of Cases Sent" columns so that user cannot change its value once entered.
                        if (((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_NoOfCases].Controls[0] as RadNumericTextBox).Text != "0" &&
                            ((e1.Item as GridEditableItem)["NoOfCasesSent"].Controls[0] as RadNumericTextBox).Text != "0")
                        {
                            ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_NoOfCases].Controls[0] as RadNumericTextBox).Enabled = false;
                            ((e1.Item as GridEditableItem)["NoOfCasesSent"].Controls[0] as RadNumericTextBox).Enabled = false;
                        }
                        else
                        {
                            ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_NoOfCases].Controls[0] as RadNumericTextBox).Enabled = true;
                            ((e1.Item as GridEditableItem)["NoOfCasesSent"].Controls[0] as RadNumericTextBox).Enabled = true;
                        }


                        hdfSoftwareSubComponentID.Value = "";
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdReceivingRowJob.ID.ToString(), false);
                    }
                }
            }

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
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OrganizationUnit"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID, false);
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdReceivingRowJob.ID, false);
                            if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                            {
                                BL_Common.Grid_Common_Function.Clear_Grid(grdReceivingRowJob);
                                if ((Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail].Rows.Count > 0)
                                {
                                    (Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TReceivingRowJobDetail].Rows.Clear();
                                    grdReceivingRowJob.Rebind();
                                }
                                ViewState["ConfirmationPostBack_OrganizationUnit"] = false;

                                ViewState["OrganizationUnitID_Old"] = hdfOrganizationUnitID.Value;
                                ViewState["OrganizationUnitCode_Old"] = txtOrganizationUnitCode.Text;
                                ViewState["OrganizationUnit_Old"] = txtOrganizationUnit.Text;
                            }
                            else
                            {
                                hdfOrganizationUnitID.Value = (string)ViewState["OrganizationUnitID_Old"];
                                txtOrganizationUnitCode.Text = (string)ViewState["OrganizationUnitCode_Old"];
                                txtOrganizationUnit.Text = (string)ViewState["OrganizationUnit_Old"];
                            }
                            if (hdfOrganizationUnitID.Value != "")
                            {
                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobProcess, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                {
                                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                    Set_Numbering_System_ViewState();
                                    if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                                    }
                                    else
                                    {
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingJobNo);
                                    }
                                }
                                else
                                {
                                    txtNumberingTypeDescription.Text = "";
                                    Set_Numbering_System_ViewState();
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

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CollectingMode"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbReceivingMode.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[0].Rows.Clear();
                                BL_Common.Grid_Common_Function.Clear_Grid(grdReceivingRowJob);
                                grdReceivingRowJob.Rebind();

                                ReceivingModeChange();
                                GridColumnChange();
                            }
                            else
                            {
                                cmbReceivingMode.SelectedValue = ViewState["cmbReceivingMode_Old"].ToString();
                            }
                            ViewState["ConfirmationPostBack_CollectingMode"] = false;
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            if (varSearchComponent.Length > 2)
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
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReceivingJobNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReceivingJobNo);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtReceivingJobNo);
                                            varControlArrayList.Add(dtpReceivingJobDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            if (txtReceivingJobNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingJobNo);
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

                                            if (grdReceivingRowJob.MasterTableView.Items.Count > 0)
                                            {
                                                if ((string)ViewState["OrganizationUnitID_Old"] != hdfOrganizationUnitID.Value)
                                                {
                                                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TReceivingRowJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                                    ViewState["ConfirmationPostBack_OrganizationUnit"] = true;
                                                }
                                            }
                                            else
                                            {
                                                ViewState["OrganizationUnitID_Old"] = hdfOrganizationUnitID.Value;
                                                ViewState["OrganizationUnitCode_Old"] = txtOrganizationUnitCode.Text;
                                                ViewState["OrganizationUnit_Old"] = txtOrganizationUnit.Text;
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        Set_Numbering_System_ViewState();
                                                        if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingJobNo);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        txtNumberingTypeDescription.Text = "";
                                                        Set_Numbering_System_ViewState();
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
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdReceivingRowJob.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceivingRowJob_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdReceivingRowJob_CourierCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CourierID_comp].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CourierID_comp].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox));
                                                        }

                                                    }

                                                }
                                                Session["grdReceivingRowJob_Row"] = null;
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtCourierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCourierID);
                                            varControlArrayList.Add(txtCourierCode);
                                            varControlArrayList.Add(txtCourierDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCourierID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch:                                    
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdReceivingRowJob.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceivingRowJob_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeID_comp].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeID_comp].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdReceivingRowJob_Row"] = null;
                                            }
                                        }


                                        if (varSearchComponent[2].ToString() == txtDeliveryBoyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDeliveryBoyID);
                                            varControlArrayList.Add(txtDeliveryBoyCode);
                                            varControlArrayList.Add(txtDeliveryBoyDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (hdfDeliveryBoyID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDefaultValue);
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
                                            varControlArrayList.Add(txtCustomerDescription);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null); // PRODUCT
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }

                                        if (varSearchComponent_Grid.Length > 1)
                                        {
                                            if (varSearchComponent_Grid[2] == grdReceivingRowJob.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceivingRowJob_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdReceivingRowJob_CustomerCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox);

                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_RateFix].Controls[0] as CheckBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_RatePerShipment].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_ShipmentRateSheetID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_ShippingChargeApply].Controls[0] as CheckBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_14, varSearchComponent.Length);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_ShippingChargeApply].Controls[0] as CheckBox).Checked == true)
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_ShippingCharges].Controls[0] as CheckBox).Checked = true;
                                                        SetCustomerShippingDetails(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_ShippingCharges].Controls[0] as CheckBox), (e1.Item as GridEditableItem));
                                                        if (((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_RateFix].Controls[0] as CheckBox).Checked == true)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).Enabled = false;
                                                        }
                                                        else
                                                            ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).Enabled = true;
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_ShippingCharges].Controls[0] as CheckBox).Checked = false;
                                                        SetCustomerShippingDetails(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_ShippingCharges].Controls[0] as CheckBox), (e1.Item as GridEditableItem));

                                                    }

                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox));
                                                        }


                                                        int CustomerID;
                                                        CustomerID = Convert.ToInt32(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text);
                                                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                                        if (objWS_ProductionPlanning.Check_SD_MCustomer_Credit_Block(CustomerID, objLogin_Information.LoginCompanyID) == true)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerID].Controls[0] as RadNumericTextBox).Text = "0";
                                                            ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox).Text = "";

                                                            ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = "0";
                                                            ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox).Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox));
                                                            ajxmngr.Alert("Customer is Deactivated. Please contact Administrator for More Information.");
                                                            return;
                                                        }

                                                        int varReceivingJobDetailID = Convert.ToInt32(((e1.Item as GridEditableItem)["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32(((e1.Item as GridEditableItem)["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text)));
                                                        int varCustomerID = Convert.ToInt32(((e1.Item as GridEditableItem)["CustomerID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32(((e1.Item as GridEditableItem)["CustomerID#"].Controls[0] as RadNumericTextBox).Text)));
                                                        int varOfficeID = Convert.ToInt32(((e1.Item as GridEditableItem)["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32(((e1.Item as GridEditableItem)["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text)));

                                                        if (varCustomerID != 0 && varOfficeID != 0)
                                                        {
                                                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ScanRx('" + Convert.ToInt32(ViewState["ReceivingRowJobID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varReceivingJobDetailID + "','" + varCustomerID + "','" + varOfficeID + "','" + Convert.ToInt32(ViewState["RowIndex"]) + "');", true);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox));
                                                        }
                                                    }

                                                }
                                                Session["grdReceivingRowJob_Row"] = null;
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent_Grid[2] == grdReceivingRowJob.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceivingRowJob_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdReceivingRowJob_CustomerBranchCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (Convert.ToByte(cmbReceivingMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_NoOfCases].Controls[0] as RadNumericTextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_NoOfCases].Controls[0] as RadNumericTextBox));
                                                        }

                                                        int varReceivingJobDetailID = Convert.ToInt32(((e1.Item as GridEditableItem)["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32(((e1.Item as GridEditableItem)["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text)));
                                                        int varCustomerID = Convert.ToInt32(((e1.Item as GridEditableItem)["CustomerID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32(((e1.Item as GridEditableItem)["CustomerID#"].Controls[0] as RadNumericTextBox).Text)));
                                                        int varOfficeID = Convert.ToInt32(((e1.Item as GridEditableItem)["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32(((e1.Item as GridEditableItem)["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text)));

                                                        if (varCustomerID != 0 && varOfficeID != 0)
                                                        {
                                                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ScanRx('" + Convert.ToInt32(ViewState["ReceivingRowJobID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varReceivingJobDetailID + "','" + varCustomerID + "','" + varOfficeID + "','" + Convert.ToInt32(ViewState["RowIndex"]) + "');", true);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                else
                                                {

                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_NoOfCases].Controls[0] as RadNumericTextBox));

                                                }
                                            }
                                            Session["grdReceivingRowJob_Row"] = null;
                                        }
                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceivingRowJob_Row"];

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdReceivingRowJob_CustomerCode.ToString()))
                        {
                            txtCustomerCodeGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox), e);
                        }

                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdReceivingRowJob_CustomerBranchCode.ToString()))
                        {
                            txtBranchGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdReceivingRowJob_Customer.ToString()))
                        {
                            txtCustomerCodeGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_Customer].Controls[0] as TextBox), e);
                        }

                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdReceivingRowJob_CustomerBranch.ToString()))
                        {
                            txtBranchGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CustomerBranch].Controls[0] as TextBox), e);
                        }
                    }

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceivingRowJob_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCourierCodeGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_CourierCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCourierCodeGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_Courier].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    ViewState["ImageButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceivingRowJob_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceivingRowJob_DeliveryBoyEmployee].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void chkShippingCharges_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((sender as CheckBox).Checked == true)
            {
                (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).Text = "";

                if ((varGridEditableItem[pconst_grdReceivingRowJob_RateFix].Controls[0] as CheckBox).Checked == true)
                {
                    (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = (varGridEditableItem[pconst_grdReceivingRowJob_RatePerShipment].Controls[0] as RadNumericTextBox).Text;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));

                }
                else
                {
                    (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox));
                }

            }
            else
            {
                (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));
            }

        }


        private void SetCustomerShippingDetails(CheckBox chkShippingCharges, GridEditableItem varGridEditableItem)
        {
            if (chkShippingCharges.Checked == true)
            {
                (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).Text = "";

                if ((varGridEditableItem[pconst_grdReceivingRowJob_RateFix].Controls[0] as CheckBox).Checked == true)
                {
                    (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = (varGridEditableItem[pconst_grdReceivingRowJob_RatePerShipment].Controls[0] as RadNumericTextBox).Text;

                }
                else
                {
                    (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).Text = "";
                }

            }
            else
            {
                (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdReceivingRowJob_Weight].Controls[0] as RadNumericTextBox).Text = "";
            }
        }

        protected void txtWeight_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if ((sender as RadNumericTextBox).Text != "")
            {
                if (Convert.ToInt32((varGridEditableItem[pconst_grdReceivingRowJob_ShipmentRateSheetID].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                    (varGridEditableItem[pconst_grdReceivingRowJob_ShipmentRateSheetID].Controls[0] as RadNumericTextBox).Text) == 0)
                {
                    (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = "0";
                    ajxmngr.Alert("Shipment Rate Sheet Not Defined For Selected Customer");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));
                }
                else
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MShipmentRateSheet_DetailSearch(Session, Convert.ToInt32((varGridEditableItem[pconst_grdReceivingRowJob_ShipmentRateSheetID].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                    (varGridEditableItem[pconst_grdReceivingRowJob_ShipmentRateSheetID].Controls[0] as RadNumericTextBox).Text), objLogin_Information.ServerDate.Date, 0);

                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                    {
                        DataRow[] dr;
                        dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Weight = " + Convert.ToDecimal((sender as RadNumericTextBox).Text) + "");
                        if (dr.Length > 0)
                        {
                            (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = dr[0]["Rate"].ToString(); ;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));
                        }
                        else
                        {
                            (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = "0";
                            ajxmngr.Alert("Shipment Rate Not Available For Provided Weight");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));
                        }
                    }
                    else
                    {
                        (varGridEditableItem[pconst_grdReceivingRowJob_Rate].Controls[0] as RadNumericTextBox).Text = "0";
                        ajxmngr.Alert("Shipment Rate Not Available For Provided Weight");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));
                    }
                }

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_Remark].Controls[0] as TextBox));
            }
        }

        protected void txtNoOfCases_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            //(Session[BL_Common.Common.Const_ScanRx] as DataSet).Tables[0].
            (varGridEditableItem[pconst_grdReceivingRowJob_NoOfCasesSent].Controls[0] as RadNumericTextBox).Text = (sender as RadNumericTextBox).Text;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_NoOfCasesSent].Controls[0] as RadNumericTextBox));
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
            {
                DataTable dt = new DataTable();
                dt = (Session["PP_TReceivingRowJob_Detail"] as DataSet).Tables[0].Copy();
                dt.Columns.Remove(pconst_grdReceivingRowJob_Edit);
                dt.Columns.Remove(pconst_grdReceivingRowJob_Delete);
                dt.Columns.Remove(pconst_grdReceivingRowJob_ReceivingRowJobDetailID);
                dt.Columns.Remove(pconst_grdReceivingRowJob_ReceivingRowJobID);
                dt.Columns.Remove(pconst_grdReceivingRowJob_ModifyBy);
                dt.Columns.Remove(pconst_grdReceivingRowJob_ModificationDate);
                dt.Columns.Remove(pconst_grdReceivingRowJob_Createdby);
                dt.Columns.Remove(pconst_grdReceivingRowJob_CreationDate);
                dt.Columns.Remove(pconst_grdReceivingRowJob_ReferenceID);

                dt.Columns.Remove("CustomerBranchID");
                dt.Columns.Remove("CustomerID");
                dt.Columns.Remove("DeliveryBoyEmployeeID");
                dt.Columns.Remove("CourierID");
                dt.Columns.Remove("IncomingCourierTrackingNo1");
                dt.Columns.Remove(pconst_grdReceivingRowJob_Remark1);

                dt.Columns.Remove("DeliveryBoyEmployeeCode");
                dt.Columns.Remove("DeliveryBoyEmployee");
                dt.Columns.Remove("Courier");
                dt.Columns.Remove("TransactionDate");
                dt.Columns.Remove("Month");
                dt.Columns.Remove("CreditGiven");
                dt.Columns.Remove("CreditGivenOn");
                dt.Columns.Remove("RateFix");
                dt.Columns.Remove("RatePerShipment");
                dt.Columns.Remove("ShipmentRateSheetID");
                dt.Columns.Remove(pconst_grdReceivingRowJob_ShippingChargeApply);
                dt.Columns.Remove("Amount");

                //dt.Columns.Remove(pconst_grdReceivingRowJob_ItemID.Remove(pconst_grdReceivingRowJob_ItemID.IndexOf("#")));
                string FileName = "CollectJob";

                string attachment = "attachment; filename=" + FileName + ".xls";
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                foreach (DataColumn dc in dt.Columns)
                {
                    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
                int i;
                foreach (DataRow dr in dt.Rows)
                {
                    sTab = "";
                    for (i = 0; i < dt.Columns.Count; i++)
                    {
                        HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                }
                HttpContext.Current.Response.End();
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);


            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
        }

        protected void lnkbtnCaseDetails_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem varGridEditableItem = (sender as LinkButton).NamingContainer as GridEditableItem;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            int varReceivingJobDetailID = Convert.ToInt32((item["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((item["ReceivingRowJobDetailID"].Controls[0] as RadNumericTextBox).Text)));
            int varCustomerID = Convert.ToInt32((item["CustomerID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((item["CustomerID#"].Controls[0] as RadNumericTextBox).Text)));
            int varOfficeID = Convert.ToInt32((item["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value : (Convert.ToInt32((item["CustomerBranchID#"].Controls[0] as RadNumericTextBox).Text)));
            // int varGridIndex = item.RowIndex;
            if (varCustomerID == 0)
            {
                ajxmngr.Alert("Please Provide Code.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CustomerCode].Controls[0] as TextBox));
                return;
            }

            if (varOfficeID == 0)
            {
                ajxmngr.Alert("Please Provide Code.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdReceivingRowJob_CustomerBranchCode].Controls[0] as TextBox));
                return;
            }

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "err_msg1", "Open_ScanRx('" + Convert.ToInt32(ViewState["ReceivingRowJobID"]) + "','" + Convert.ToInt32(ViewState["ReferenceID"]) + "','" + varReceivingJobDetailID + "','" + varCustomerID + "','" + varOfficeID + "','" + Convert.ToInt32(ViewState["RowIndex"]) + "');", true);
        }

    }
}
