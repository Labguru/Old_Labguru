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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Drawing.Printing;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MJobDelivery_New : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TJobDelivery = 0;
        const byte pconstDataSet_Table_PP_TJobDeliveryDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        ////Grid New Code
        ////*** Changes required grid column uniquename constants
        const string pconst_grdJobDelivery_Edit = "Edit";
        const string pconst_grdJobDelivery_Delete = "Delete";
        const string pconst_grdJobDelivery_JobDeliveryDetailID = "JobDeliveryDetailID";
        const string pconst_grdJobDelivery_ReferenceID = "ReferenceID";
        const string pconst_grdJobDelivery_JobDeliveryID = "JobDeliveryID";
        const string pconst_grdJobDelivery_JobEntryID = "JobEntryID";
        const string pconst_grdJobDelivery_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdJobDelivery_JobEntryNo = "JobEntryNo";
        const string pconst_grdJobDelivery_TransactionDate = "TransactionDate";

        const string pconst_grdJobDelivery_OrgUnit = "OrgUnit";
        const string pconst_grdJobDelivery_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdJobDelivery_NumberingSystem = "NumberingSystem";
        const string pconst_grdJobDelivery_NumberingsystemDetailID = "NumberingsystemDetailID";

        const string pconst_grdJobDelivery_CustomerID = "CustomerID";
        const string pconst_grdJobDelivery_CustomerCode = "CustomerCode";
        const string pconst_grdJobDelivery_Customer = "Customer";
        const string pconst_grdJobDelivery_CurrencyID = "CurrencyID";
        const string pconst_grdJobDelivery_Currency = "Currency";
        const string pconst_grdJobDelivery_ExchangeRate = "ExchangeRate";


        const string pconst_grdJobDelivery_JobDeliveryModeID = "JobDeliveryModeID";
        const string pconst_grdJobDelivery_JobDeliveryModeTypeID = "JobDeliveryModeID";
        const string pconst_grdJobDelivery_JobDeliveryMode = "JobDeliveryMode";
        const string pconst_grdJobDelivery_CourierIDComp = "CourierID";
        const string pconst_grdJobDelivery_CourierID = "CourierID";
        const string pconst_grdJobDelivery_CourierCode = "CourierCode";
        const string pconst_grdJobDelivery_Courier = "Courier";
        const string pconst_grdJobDelivery_OutgoingCourierAWBNo = "OutgoingCourierAWBNo";

        const string pconst_grdJobDelivery_DeliveryBoyEmployeeID = "DeliveryBoyEmployeeID";
        const string pconst_grdJobDelivery_DeliveryBoyEmployeeCode = "DeliveryBoyEmployeeCode";
        const string pconst_grdJobDelivery_DeliveryBoyEmployee = "DeliveryBoyEmployee";


        const string pconst_grdJobDelivery_EmployeeID = "EmployeeID";
        const string pconst_grdJobDelivery_EmployeeCode = "EmployeeCode";
        const string pconst_grdJobDelivery_Employee = "Employee";

        const string pconst_grdJobDelivery_ProductID = "ProductID";
        const string pconst_grdJobDelivery_ProductCode = "ProductCode";
        const string pconst_grdJobDelivery_Product = "Product";
        const string pconst_grdJobDelivery_JobDesignID = "JobDesignID";
        const string pconst_grdJobDelivery_JobDesignCode = "JobDesignCode";
        const string pconst_grdJobDelivery_JobDesign = "JobDesign";
        const string pconst_grdJobDelivery_JobDesignComp = "JobDesign";
        const string pconst_grdJobDelivery_MobileNumber = "MobileNumber";
        const string pconst_grdJobDelivery_DeliveryConfirmed = "DeliveryConfirmed";
        const string pconst_grdJobDelivery_Remark = "Remark";
        const string pconst_grdJobDelivery_Remark1 = "Remark1";



        const string pconst_grdJobDelivery_Createdby = "Createdby";
        const string pconst_grdJobDelivery_CreationDate = "CreationDate";
        const string pconst_grdJobDelivery_ModifyBy = "ModifyBy";
        const string pconst_grdJobDelivery_ModificationDate = "ModificationDate";

        const string pconst_grdJobDelivery_Source = "Source";

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes                     
                //    rqfvOrganizationUnit.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //    rqfvNumberingType.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //    rqfvJobDeliveryNo.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //    rqfvJobDate.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //    rqfvEntryDate.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                //    //rqfvOutgoingCourierNo.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //    //rqfvTrackingNo.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                //    //rqfvTotalweight.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                //    //rqfvDeliveryMode.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                //    //rqfvDeliveryModeGetDetail.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();
                //    //rqfvOutgoingCourierNo.Enabled = false; 

                //    rqfvOrganizationUnitSearch.ErrorMessage = (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        //protected void Set_Navigate_Button() NP
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_TJobDelivery_DataSet"] as DataSet) == null ? null : (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
        //    }
        //    catch (Exception ex)
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                //Set_Navigate_Button(); NP
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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
                ViewState["JobDeliveryID"] = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["JobDeliveryID"].ToString();
                ViewState["ReferenceID"] = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                //hdfNumberingSystemID.Value = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                hdfOrganizationUnitID.Value = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;


                cmbNumberingType.Items.Clear();
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                }
                Set_Numbering_System_ViewState();
                cmbNumberingType.SelectedValue = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                txtNumberingTypeDescription.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                cmbNumberingType.Enabled = false;

                txtEmployeeCode.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtEmployeeDescription.Text = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                hdfEmployeeID.Value = (Session["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();

                txtJobDeliveryNo.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                dtpJobDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                txtReferenceEntryNo.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                //txtTotalweight.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TotalWeight"].ToString();
                //txtOutgoingcourier.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                //txtOutgoingdescription.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Courier"].ToString();
                //txtOutgoingCourierAWBNo.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OutgoingCourierAWBNo"].ToString();
                //hdfoutgoingcourierid.Value = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();



                lblCreatedBy.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                //txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString(); NP
                //lblRecord.Text = (ViewState["PP_TJobDelivery_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count.ToString();


                //BL_Common.Grid_Common_Function.Clear_Grid(grdJobDelivery);
                // Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), false, false);

            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        //#region Search_Detail_Information//Grid New Code

        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_JobDelivery(int varJobDeliveryID, bool varFromPageLoad, bool varGetDetail)
        //{
        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
        //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
        //    try
        //    {
        //        BL_Common.Grid_Common_Function.Clear_Grid(grdJobDelivery);
        //        if (varFromPageLoad == true && varJobDeliveryID == 0)
        //        {
        //            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobDelivery);
        //            ViewState["PP_TJobDelivery_Detail_New"] = SQL_MyDataSet_Detail_Information;
        //            ViewState["PP_TJobDelivery_Detail_Original"] = (ViewState["PP_TJobDelivery_Detail_New"] as DataSet).Copy();
        //        }
        //        else if (varFromPageLoad == false && varJobDeliveryID == 0 && varGetDetail == false)
        //        {
        //            (ViewState["PP_TJobDelivery_Detail_New"] as DataSet).Tables[0].Rows.Clear();
        //            ViewState["PP_TJobDelivery_Detail_Original"] = (ViewState["PP_TJobDelivery_Detail_New"] as DataSet).Copy();
        //        }
        //        else if (varFromPageLoad == false && varGetDetail == true)
        //        {
        //            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


        //            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varJobDeliveryID,
        //                0, false, false, objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToByte(cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? "0" : hdfoutgoingcourierid.Value), Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? "0" : hdfDeliveryBoyEMPID.Value), txtOutgoingCourierAWBNo.Text, varGetDetail);
        //            //}
        //            ViewState["PP_TJobDelivery_Detail_New"] = SQL_MyDataSet_Detail_Information;
        //            ViewState["PP_TJobDelivery_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        //        }
        //        else
        //        {
        //            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
        //            //*** Screen wise changes for parameter
        //            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["ReferenceID"]), varJobDeliveryID, 0, false, false, objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, txtOutgoingCourierAWBNo.Text, varGetDetail);
        //            //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDelivery_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varJobDeliveryID, 0, false, false, objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToByte(cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? "0" : hdfoutgoingcourierid.Value), Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? "0" : hdfDeliveryBoyEMPID.Value), txtOutgoingCourierAWBNo.Text, varGetDetail);
        //            ViewState["PP_TJobDelivery_Detail_New"] = SQL_MyDataSet_Detail_Information;
        //            ViewState["PP_TJobDelivery_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
        //        }
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //    }
        //    catch
        //    {
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Detail_Information = null;
        //    }
        //    return returnVal;
        //}
        //#endregion

        //#region Set_Grid_Value_From_DataSet

        //private void Set_Grid_Value_From_DataSet_JobDelivery(int varJobDeliveryID, bool varFromPageLoad, bool varGetDetail)
        //{
        //    try
        //    {

        //        if (Search_Detail_Information_JobDelivery(varJobDeliveryID, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            grdJobDelivery.DataSource = (DataSet)ViewState["PP_TJobDelivery_Detail_New"];
        //            grdJobDelivery.VirtualItemCount = (ViewState["PP_TJobDelivery_Detail_New"] as DataSet).Tables[0].Rows.Count;
        //            grdJobDelivery.Rebind();

        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
        //    }
        //}
        //#endregion

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                    varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                    if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblJobDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpJobDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }

                for (int i = 0; i < (ViewState["ds"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    //if (Convert.ToBoolean((ViewState["ds"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                    //{
                    if ((ViewState["ds"] as DataSet).Tables[0].Columns.Contains("Transactiondate"))
                    {
                        DateTime varImpressionDate = Convert.ToDateTime((ViewState["ds"] as DataSet).Tables[0].Rows[i]["Transactiondate"]);
                        string varImpNo = (ViewState["ds"] as DataSet).Tables[0].Rows[i]["JobEntryNo"].ToString();

                        if (Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate) < varImpressionDate)
                        {
                            ajxmngr.Alert("Job Delivery Date can not be less than Impression Date" + "(" + varImpressionDate.ToShortDateString() + ")" + " for Impression No. " + varImpNo);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                    }
                    // }
                }
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (ViewState["PP_TJobDelivery_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);


                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"] = Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailCode"] = cmbNumberingType.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"] = txtNumberingTypeDescription.Text.Trim();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtJobDeliveryNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpJobDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtEmployeeCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Employee"] = txtEmployeeDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["EmployeeID"] = hdfEmployeeID.Value;

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["JobDeliveryTypeID"] = Convert.ToInt32(cmbDeliverytype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliverytype.SelectedValue);
                ////Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["TotalWeight"] = txtTotalweight.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CourierID"] = Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value);

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["CourierCode"] = txtOutgoingcourier.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["Courier"] = txtOutgoingdescription.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[pvarDataSet_RowCounter]["OutgoingCourierAWBNo"] = txtOutgoingCourierAWBNo.Text;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_TJobDelivery_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                //cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtJobDeliveryNo.Text = "";
                txtNumberingTypeDescription.Text = "";
                txtReferenceEntryNo.Text = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                txtOutgoingdescription.Text = "";
                txtImpressionNo.Text = "";

                cmbDeliveryMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                //txtRemarks.Text = "";
                //txtTotalweight.Text = "";
                //txtCustomerDescription.Text = "";
                //txtCustomerCode.Text = "";
                hdfEmployeeID.Value = "";
                txtEmployeeDescription.Text = "";
                txtEmployeeCode.Text = "";
                dtpJobDate.SelectedDate = null;
                dtpEntryDate.SelectedDate = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                hdfoutgoingcourierid.Value = "";
                hdfSoftwareSubComponentID.Value = "";
                hdfJobDeliveryNo.Value = "";
                //hdfOrganizationunitIdSearch.Value = "";
                hdfoutgoingcourierid.Value = "";


                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                //Set_Numbering_System_ViewState();
                cmbNumberingType.Enabled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


                DeliveryModeChange();
                //GridColumnChange();
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    hdfNumberingTypeID.Value = "";
                    cmbNumberingType.Items.Clear();
                    txtNumberingTypeDescription.Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }


                ViewState["cmbDeliveryMode_Old"] = cmbDeliveryMode.SelectedValue;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_TJobDelivery_DataAdapter"] = null;
                ViewState["PP_TJobDelivery_DataSet"] = null;
                ViewState["JobDeliveryID"] = 0;
                ViewState["ReferenceID"] = 0;

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobDelivery);
                ViewState["PP_TJobDelivery_Detail_New"] = SQL_MyDataSet_Detail_Information;
                grdJobDelivery.DataSource = SQL_MyDataSet_Detail_Information;
                grdJobDelivery.DataBind();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                //grdJobDelivery.DataSource = (ViewState["PP_TJobDelivery_Detail_New"] as DataSet);
                //grdJobDelivery.DataBind();
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            txtDeliveryBoyEMPCode.ReadOnly = false;
            imgbtnDeliveryBoyEMP.Enabled = true;
            Set_Value_To_DateTime_Controls();
            cmbDeliveryMode.SelectedValue = objLogin_Information.LoginCompany == "Illusion" ? Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)) : Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier));
            // Set_Control_DeliveryType_Wise();
            Set_Default_OU_Value();

        }

        #endregion

        #region Set_Control_DeliveryType_Wise

        protected void Set_Control_DeliveryType_Wise()
        {

        }

        #endregion

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpJobDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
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
                trjd1.Visible = true;
                tr2.Visible = true;
                //cmbNumberingType.Items.Clear();
                //cmbNumberingType.DataBind();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    //Set_Numbering_System_ViewState();                    
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                Set_Numbering_System_ViewState();
                ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                ViewState["NumberingType"] = 0;
                trjd1.Visible = false;
                tr2.Visible = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliveryMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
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

        #region Set_Numbering_System_ViewState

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupCustomerCode);
            }
        }

        #endregion

        //protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        //{
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    try
        //    {
        //        if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //        {
        //            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobDelivery_Detail_New"];
        //            DataRow DataSet_Row = null;
        //            string varCompulsary_Column_UniqueName;

        //            if (e.Item.OwnerTableView.IsItemInserted)
        //            {
        //                if (e.Item.OwnerGridID == grdJobDelivery.ID)
        //                {
        //                    DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].NewRow();
        //                }
        //            }
        //            else
        //            {
        //                if (e.Item.OwnerGridID == grdJobDelivery.ID)
        //                {
        //                    DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex];
        //                }
        //            }


        //            BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

        //            if (varCompulsary_Column_UniqueName != "")
        //            {
        //                //  Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
        //                e.Canceled = true;
        //            }
        //            else
        //            {
        //                if (e.Canceled == false) ///New added @@@@@@@@
        //                {
        //                    if (e.Item.OwnerTableView.IsItemInserted)
        //                    {
        //                        if (e.Item.OwnerGridID == grdJobDelivery.ID)
        //                        {
        //                            DataSet_Row[pconst_grdJobDelivery_Delete] = false;
        //                            DataSet_Row[pconst_grdJobDelivery_JobDeliveryDetailID] = 0;
        //                            DataSet_Row[pconst_grdJobDelivery_JobDeliveryID] = Convert.ToInt32(ViewState["JobDeliveryID"]);
        //                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows.Add(DataSet_Row);
        //                        }
        //                        ViewState["PP_TJobDelivery_Detail_New"] = SQL_MyDataSet_Detail_Information;
        //                        grdJobDelivery.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows.Count;
        //                    }
        //                    else
        //                    {
        //                        if (e.Item.OwnerGridID == grdJobDelivery.ID)
        //                        {
        //                            DataSet_Row[pconst_grdJobDelivery_Edit] = true;
        //                        }
        //                        ViewState["PP_TJobDelivery_Detail_New"] = SQL_MyDataSet_Detail_Information;
        //                    }
        //                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdJobDelivery.Items.Count + " );", true);
        //                }
        //            }
        //        }
        //        else if (e.CommandName == RadGrid.DeleteCommandName)
        //        {
        //            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobDelivery_Detail_New"];
        //            if (e.Item.OwnerGridID == grdJobDelivery.ID)
        //            {
        //                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex][pconst_grdJobDelivery_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex][pconst_grdJobDelivery_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TJobDeliveryDetail].Rows[e.Item.ItemIndex][pconst_grdJobDelivery_Delete].ToString()));
        //            }
        //            ViewState["PP_TJobDelivery_Detail_New"] = SQL_MyDataSet_Detail_Information;
        //        }

        //    }
        //    catch
        //    {
        //        e.Canceled = true;
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Detail_Information = null;
        //    }
        //}


        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, txtJobDeliveryNo, txtJobDeliveryNo.ID, imgbtnJobdeliveryno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtOutgoingcourier, txtOutgoingcourier.ID, imgbtnCourier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliveryBoyEMPCode, txtDeliveryBoyEMPCode.ID, imgbtnDeliveryBoyEMP.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, hlnkHelp);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //for Page Load Warning Message
                    string LiveUrl = new BL_Common.Form_Common_Method().Get_LiveUrl();

                    if (LiveUrl != "")
                    {
                        HyperLiveUrl.Text = LiveUrl;
                        HyperLiveUrl.NavigateUrl = LiveUrl;
                        tltpPageLoadMessage.Show();
                    }


                    ViewState["RefDocReferenceID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn_JobDelivery"] = true;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["ConfirmationPostBack_DeliveryMode"] = false;

                    ViewState["cmbDeliverytype_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["cmbDeliveryMode_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["GridColumnVisible"] = true;
                    ViewState["JobDeliveryID"] = 0;
                    ViewState["ReferenceID"] = 0;

                    Fill_Combo();

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Value_In_Controls();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    if (objLogin_Information.LoginCompanyCode == "IDL")
                    {
                        cmbDeliveryMode.SelectedValue = "2";
                    }
                    DeliveryModeChange();
                    Set_Operation_Button();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobDelivery);
                    ViewState["PP_TJobDelivery_Detail_New"] = SQL_MyDataSet_Detail_Information;
                    grdJobDelivery.DataSource = SQL_MyDataSet_Detail_Information;
                    grdJobDelivery.DataBind();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    ViewState["InvoiceInformation_Edit_Row"] = true;


                    //French Language - 24/10/2017
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMJobDelivery);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMJobDelivery , 3112, 2, "", "labguru", "Common_I18N_New", 0);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
        }

        private bool RequiredFieldValidation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                if (hdfOrganizationUnitID.Value == "")
                {
                    ajxmngr.Alert("Please Provide OU");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return false;

                }

                if (cmbNumberingType.SelectedValue == "" || cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert("Please select Numbering System.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                    return false;
                }
            }

            if (cmbNumberingType.SelectedValue != "")
            {
                if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual) && txtJobDeliveryNo.Text == "")
                {
                    ajxmngr.Alert("Please Provide Job Delivery No.");

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                    return false;
                }
            }

            if (dtpJobDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Job Delivery Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                return false;
            }
            if (dtpEntryDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Entry Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                return false;
            }
            return true;
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan.rpt"));
                    try
                    {
                        string vaOUCode = txtOrganizationUnitCode.Text.Trim(), LogoFolderPath = "";
                        LogoFolderPath = "/OULogo/";
                        myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + LogoFolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";
                    }
                    catch (Exception)
                    {

                    }
                    ReportDocument myReportDocument1 = new ReportDocument();
                    if (objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan_Bulk(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, Convert.ToInt32(ViewState["JobDeliveryID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDeliveryID"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["ReferenceID"]), "", "", false, 0, 0, (null as DataSet), out myReportDocument1) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        return;
                    }

                    // PageMargins margins;

                    // // Get the PageMargins structure and set the 
                    // // margins for the report.
                    // margins = myReportDocument1.PrintOptions.PageMargins;
                    // margins.bottomMargin = 350;
                    // margins.leftMargin = 350;
                    // margins.rightMargin = 350;
                    // margins.topMargin = 350;
                    // // Apply the page margins.
                    // myReportDocument1.PrintOptions.ApplyPageMargins(margins);

                    // // Select the printer.
                    // myReportDocument1.PrintOptions.PrinterName = cmbPrinter.SelectedItem.Text ;

                    // // Print the report. Set the startPageN and endPageN
                    // // parameters to 0 to print all pages.
                    //// myReportDocument1.PrintToPrinter(1, false, 0, 0);
                    // myReportDocument1.PrintToPrinter(1,true, 0, 0);
                    objWS_ProductionPlanning.Dispose();
                }
                catch (Exception ex)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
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
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["PP_TJobDelivery_Detail_New"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        string varJobDeliveryTransactionNumber;
                        int varJobDeliveryID;
                        int varError_Number = 0;
                        int varJobDeliveryReferenceID;
                        DataSet ds = new DataSet();

                        try
                        {
                            if (objLogin_Information.NatureOfBusinessID == (byte)BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing)
                            {
                                varError_Number = objWS_ProductionPlanning.PP_TJobDelivery_Bulk_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                Convert.ToInt16(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate), txtReferenceEntryNo.Text,
                                Convert.ToDateTime(dtpEntryDate.SelectedDate), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID,

                                Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (DataSet)ViewState["PP_TJobDelivery_Detail_New"],
                                out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, out ds);

                               // if (objLogin_Information.LoginCompanyCode == "IDL")
                                {
                                    ExportToPDF(ds);// tp save chalan pdf
                                }
                            }
                            else
                            {
                                varError_Number = objWS_ProductionPlanning.PP_TJobDelivery_ClientService_Insert_Bulk(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery,
                               Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                               Convert.ToInt16(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                               txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate), txtReferenceEntryNo.Text,
                               Convert.ToDateTime(dtpEntryDate.SelectedDate), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID,

                               Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (DataSet)ViewState["PP_TJobDelivery_Detail_New"],
                               out varJobDeliveryTransactionNumber, out varJobDeliveryID, out varJobDeliveryReferenceID, out ds);
                            }
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {


                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varJobDeliveryTransactionNumber;
                                if (ds != null) // && dt.Rows.Count == 1
                                {
                                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                                    ReportDocument myReportDocument = new ReportDocument();
                                    ReportDocument myReportDocument1 = new ReportDocument();
                                    bool ReportStatus = false;
                                    var ReportName = "/Reports/rpt_pp_Delivery_Challan_Bulk.rpt";
                                    ReportStatus = objWS_ProductionPlanning.DefaultReportStatus(objLogin_Information.LoginCompanyID, 0,
                                           (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkDelivery, ReportName);
                                    //if (objLogin_Information.LoginCompanyCode == "IDL")
                                    if (ReportStatus)
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~" + ReportName));
                                    }
                                    else
                                    {
                                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan.rpt"));

                                        try
                                        {
                                            string vaOUCode = txtOrganizationUnitCode.Text.Trim(), LogoFolderPath = "";
                                            LogoFolderPath = "/OULogo/";
                                            myReportDocument.DataDefinition.FormulaFields["Location"].Text = "\"" + (Context.Server.MapPath(Context.Request.ApplicationPath + LogoFolderPath) + (vaOUCode).ToUpper() + ".JPG") + "\"";
                                        }
                                        catch (Exception)
                                        {

                                        }
                                    }
                                    if (objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan_Bulk(Session, this, myReportDocument,
                                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID,
                                        objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        objLogin_Information.LoginUserID,
                                        varJobDeliveryID, objLogin_Information.LoginCompanyID,
                                        varJobDeliveryReferenceID,
                                        Convert.ToString(ds.DataSetName),
                                        Convert.ToString(ds.Tables[0].TableName),
                                        false, 0, 0, ds, out myReportDocument1) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                        return;
                                    }
                                }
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
                            objWS_ProductionPlanning.Dispose();
                        }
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
                //*** Screen wise changes for parameter                
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobDelivery_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtJobDeliveryNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate, 0);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TJobDelivery_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                        0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate, 0);
                }
                //$$$ If in search system found records

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_TJobDelivery_DataSet"] = Sql_MyDataSet;
                    Session["PP_TJobDelivery_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_ProductionPlanning.Dispose();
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
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TJobDelivery_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_TJobDelivery_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobDelivery].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                    //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    //{
                    //    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    //}
                    //else
                    //{
                    //    cmbNumberingType.SelectedValue = "-1";
                    //}
                }
            }
            catch (Exception ex)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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

            if (hdfOrganizationUnitID.Value != "")
            {
                cmbNumberingType.Items.Clear();
                //  cmbNumberingType.DataBind();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                    txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    txtNumberingTypeDescription.Text = "";
                }
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingTypeDescription.Text = "";
                hdfNumberingTypeID.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtJobDeliveryNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, txtJobDeliveryNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobDeliveryNo.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtJobDeliveryNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobDeliveryNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtJobDeliveryNo.Text.Trim(), "", 0, 0, 0, 0);

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfJobDeliveryNo.Value = My_DataRow["ID"].ToString();
                txtJobDeliveryNo.Text = My_DataRow["TransactionNumber"].ToString();
                dtpJobDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                if (txtJobDeliveryNo.Text != "")
                {
                    if (dtpJobDate.SelectedDate != null)
                    {
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpJobDate);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
            }

        }

        //protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        //{
        //    if (hdfOrganizationUnitID.Value != "")
        //    {
        //        if (cmbDeliverytype.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //        {
        //            DataRow My_DataRow;

        //            if (cmbDeliverytype.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer)))
        //            {
        //                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.ToString(),false, true, false, 0, 0);
        //            }
        //            else
        //            {
        //                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.ToString(),false, false, false, 0, 0);
        //            }
        //            ViewState["ImageButtonClicked"] = false;
        //            hdfCustomerID.Value = My_DataRow["ID"].ToString();
        //            txtCustomerCode.Text = My_DataRow["Code"].ToString();
        //            txtCustomerDescription.Text = My_DataRow["Description"].ToString();

        //            if (hdfCustomerID.Value != "")
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        //            }
        //        }
        //        else
        //        {
        //            ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverytype);
        //        }
        //    }
        //    else
        //    {
        //        ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //    }
        //}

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
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDeliveryBoyEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyEMPCode.ID, out My_DataRow
            // , (byte)BL_Common.Common.Enum_SituationID.Five, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 
            // objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID
            // );
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee_QuickSearch, txtDeliveryBoyEMPCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryBoyEMPCode.ID, out My_DataRow
                , (byte)BL_Common.Common.Enum_SituationID.TwentyOne, 0, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginCompanyID);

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

        protected void cmbNumberingType_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
            if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
        }

        protected void cmbDeliveryMode_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            DeliveryModeChange();

            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtMobileNo.Text = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
            }
            else
            {
                hdfDeliveryBoyEMPID.Value = "";
                txtDeliveryBoyEMPCode.Text = "";
                txtDeliveryBoyEMP.Text = "";
                hdfoutgoingcourierid.Value = "";
                txtOutgoingcourier.Text = "";
                txtOutgoingdescription.Text = "";
                txtOutgoingCourierAWBNo.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
            }

            //if (((cmbDeliveryMode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
            //    || (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))) && ((grdJobDelivery.Items.Count != 0) || (grdJobDelivery.MasterTableView.IsItemInserted == true)))
            //{
            //    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
            //    ViewState["ConfirmationPostBack_DeliveryMode"] = true;
            //    return;
            //}
            //else
            //{
            //    DeliveryModeChange();
            //    //GridColumnChange();
            //    ViewState["cmbDeliveryMode_Old"] = cmbDeliveryMode.SelectedValue;
            //}

        }

        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {

            if (RequiredFieldValidation())
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (txtImpressionNo.Text.Trim() == "")
                {
                    txtImpressionNo.Text = "";
                    ajxmngr.Alert("Please provide Impression no.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    return;
                }
                //if (hdfOrganizationUnitID.Value != "")
                //{
                DataRow[] drExisting = (ViewState["PP_TJobDelivery_Detail_New"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "' and delete = false");
                if (drExisting.Length > 0)
                {
                    txtImpressionNo.Text = "";
                    ajxmngr.Alert("Provided Impression no. already exists.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                    return;
                }
                if (cmbDeliveryMode.Text != "")
                {
                    if (txtEmployeeCode.Text == "")
                    {
                        ajxmngr.Alert("Please Provide Generated By.");
                        txtImpressionNo.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                        return;
                    }
                    if (cmbDeliveryMode.Text == "Courier" ? txtOutgoingcourier.Text != "" && txtOutgoingCourierAWBNo.Text != "" : txtDeliveryBoyEMPCode.Text != "")
                    {
                        #region OLD CODE

                        DataRow dr = (ViewState["PP_TJobDelivery_Detail_New"] as DataSet).Tables[0].NewRow();
                        string CaseNotAvailable = "";

                        DataSet ds = new DataSet();
                        ds = new BL_Common.Form_Common_Method().Get_MM_Common_JobDeliveryProcessCompleted(objLogin_Information.LoginUserID,
                            objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            txtImpressionNo.Text.Trim(), 0,
                            Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate),
                            out CaseNotAvailable);

                        ViewState["ds"] = ds;

                        if (CaseNotAvailable != "")
                        {
                            ajxmngr.Alert(CaseNotAvailable);
                            txtImpressionNo.Text = "";
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            return;
                        }
                        else
                        {
                            if (ds != null && ds.Tables[0].Rows.Count > 0)
                            {

                                dr[pconst_grdJobDelivery_JobEntryNo] = ds.Tables[0].Rows[0]["JobEntryNo"].ToString();

                                txtImpressionNo.Text = ds.Tables[0].Rows[0]["JobEntryNo"].ToString();

                                dr[pconst_grdJobDelivery_JobEntryID] = ds.Tables[0].Rows[0]["JobEntryID"].ToString();
                                dr["DeliveryType"] = ds.Tables[0].Rows[0]["DeliveryType"].ToString();
                                dr["DeliveryTypeID"] = ds.Tables[0].Rows[0]["DeliveryTypeID"].ToString();
                                dr[pconst_grdJobDelivery_JobEntryReferenceID] = ds.Tables[0].Rows[0]["JobEntryReferenceID"].ToString();

                                dr[pconst_grdJobDelivery_CustomerID] = ds.Tables[0].Rows[0]["CustomerID"].ToString();
                                dr[pconst_grdJobDelivery_CustomerCode] = ds.Tables[0].Rows[0]["CustomerCode"].ToString();
                                dr[pconst_grdJobDelivery_Customer] = ds.Tables[0].Rows[0]["Customer"].ToString();
                                dr[pconst_grdJobDelivery_ProductID] = ds.Tables[0].Rows[0]["ProductID"].ToString();
                                dr[pconst_grdJobDelivery_ProductCode] = ds.Tables[0].Rows[0]["ProductCode"].ToString();
                                dr[pconst_grdJobDelivery_Product] = ds.Tables[0].Rows[0]["Product"].ToString();
                                dr[pconst_grdJobDelivery_JobDesignID] = ds.Tables[0].Rows[0]["JobDesignID"].ToString();
                                dr[pconst_grdJobDelivery_JobDesignCode] = ds.Tables[0].Rows[0]["JobDesignCode"].ToString();
                                dr[pconst_grdJobDelivery_JobDesign] = ds.Tables[0].Rows[0]["JobDesign"].ToString();

                                dr[pconst_grdJobDelivery_OrgUnit] = ds.Tables[0].Rows[0]["OrgUnit"].ToString();
                                dr[pconst_grdJobDelivery_OrganizationUnitID] = ds.Tables[0].Rows[0]["OrganizationUnitID"].ToString();
                                dr[pconst_grdJobDelivery_NumberingSystem] = ds.Tables[0].Rows[0]["NumberingSystem"].ToString();
                                dr[pconst_grdJobDelivery_NumberingsystemDetailID] = ds.Tables[0].Rows[0]["NumberingsystemDetailID"].ToString();
                                dr[pconst_grdJobDelivery_JobDeliveryMode] = ds.Tables[0].Rows[0]["TransactionDate"].ToString();
                                //added by sudhir 
                                dr[pconst_grdJobDelivery_CurrencyID] = ds.Tables[0].Rows[0]["CurrencyID"].ToString();
                                dr[pconst_grdJobDelivery_Currency] = ds.Tables[0].Rows[0]["Currency"].ToString();

                                if (ds.Tables[0].Rows[0]["CurrencyID"].ToString() != "" && ds.Tables[0].Rows[0]["CurrencyID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                {
                                    if (Convert.ToByte(ds.Tables[0].Rows[0]["CurrencyID"]) == objLogin_Information.LocalCurrencyID)
                                    {
                                        dr[pconst_grdJobDelivery_ExchangeRate] = "1";
                                    }
                                    else
                                    {
                                        dr[pconst_grdJobDelivery_ExchangeRate] = Convert.ToString(BL_Common.Form_Common_Method.Get_ExchangeRate(Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), Convert.ToByte(ds.Tables[0].Rows[0]["CurrencyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ds.Tables[0].Rows[0]["CurrencyID"].ToString()), Convert.ToByte(objLogin_Information.LocalCurrencyID)));
                                    }
                                }
                                //sudhir
                                dr[pconst_grdJobDelivery_Edit] = false;
                                dr[pconst_grdJobDelivery_Delete] = false;
                                dr[pconst_grdJobDelivery_JobDeliveryDetailID] = 0;
                                dr[pconst_grdJobDelivery_ReferenceID] = 0;
                                dr[pconst_grdJobDelivery_JobDeliveryID] = 0;

                                dr[pconst_grdJobDelivery_JobDeliveryModeID] = cmbDeliveryMode.SelectedValue;
                                dr[pconst_grdJobDelivery_JobDeliveryMode] = cmbDeliveryMode.SelectedItem.Text;

                                dr[pconst_grdJobDelivery_EmployeeID] = hdfEmployeeID.Value;
                                dr[pconst_grdJobDelivery_EmployeeCode] = txtEmployeeCode.Text;
                                dr[pconst_grdJobDelivery_Employee] = txtEmployeeDescription.Text;

                                if (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier))
                                {
                                    dr[pconst_grdJobDelivery_CourierIDComp] = hdfoutgoingcourierid.Value;
                                    dr[pconst_grdJobDelivery_CourierCode] = txtOutgoingcourier.Text;
                                    dr[pconst_grdJobDelivery_Courier] = txtOutgoingdescription.Text;
                                    dr[pconst_grdJobDelivery_OutgoingCourierAWBNo] = txtOutgoingCourierAWBNo.Text;
                                    dr[pconst_grdJobDelivery_DeliveryBoyEmployeeID] = 0;


                                }
                                else if (Convert.ToByte(cmbDeliveryMode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy))
                                {

                                    dr[pconst_grdJobDelivery_DeliveryBoyEmployeeID] = hdfDeliveryBoyEMPID.Value;
                                    dr[pconst_grdJobDelivery_DeliveryBoyEmployeeCode] = txtDeliveryBoyEMPCode.Text;
                                    dr[pconst_grdJobDelivery_DeliveryBoyEmployee] = txtDeliveryBoyEMP.Text;
                                    dr[pconst_grdJobDelivery_CourierIDComp] = 0;


                                }
                                dr[pconst_grdJobDelivery_Source] = ds.Tables[0].Rows[0]["Source"].ToString();

                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);

                                (ViewState["PP_TJobDelivery_Detail_New"] as DataSet).Tables[0].Rows.Add(dr);
                                grdJobDelivery.DataSource = (ViewState["PP_TJobDelivery_Detail_New"] as DataSet);
                                grdJobDelivery.DataBind();
                                txtImpressionNo.Text = "";
                                //  btnSave_Click(null, null);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                ViewState["InvoiceInformation_Edit_Row"] = true;
                            }
                            else
                            {
                                txtImpressionNo.Text = "";
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            }
                        }
                        ViewState["ImageButtonClicked"] = false;
                        #endregion
                    }
                    else
                    {
                        txtImpressionNo.Text = "";
                        if (cmbDeliveryMode.Text == "Courier")
                        {
                            if (txtOutgoingCourierAWBNo.Text == "" && txtOutgoingcourier.Text == "")
                            {
                                txtOutgoingcourier.Text = "";
                                ajxmngr.Alert("Please provide Out. courier and Tracking no.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                            }
                            else if (txtOutgoingCourierAWBNo.Text == "")
                            {
                                txtOutgoingCourierAWBNo.Text = "";
                                ajxmngr.Alert("Please provide Tracking no.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingCourierAWBNo);
                            }
                            else if (txtOutgoingcourier.Text == "")
                            {
                                txtOutgoingcourier.Text = "";
                                ajxmngr.Alert("Please provide Out. courier.");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOutgoingcourier);
                            }

                        }
                        else if (cmbDeliveryMode.Text == "Delivery Person" && txtDeliveryBoyEMPCode.Text == "")
                        {
                            txtDeliveryBoyEMPCode.Text = "";
                            ajxmngr.Alert("Please provide QC Person.");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryBoyEMPCode);
                        }
                    }
                }
                else
                {
                    cmbDeliveryMode.Text = "";
                    ajxmngr.Alert("Please provide Delivery mode.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliveryMode);
                }
                //}
                //else
                //{
                //    ajxmngr.Alert((ViewState["PP_TJobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //}
            }
        }

        private void DeliveryModeChange()
        {
            if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)))
            {
                txtOutgoingcourier.ReadOnly = false;
                imgbtnCourier.Enabled = true;
                txtOutgoingCourierAWBNo.ReadOnly = false;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;
                txtMobileNo.ReadOnly = true;
                //btnChangeTrackingNo.Enabled = true; NP
                SearchDefaultCourier();
            }
            else if (cmbDeliveryMode.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)))
            {
                txtOutgoingcourier.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtOutgoingCourierAWBNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.ReadOnly = false;
                imgbtnDeliveryBoyEMP.Enabled = true;
                txtMobileNo.ReadOnly = false;
                //btnChangeTrackingNo.Enabled = false; NP
            }
            else
            {
                txtOutgoingcourier.ReadOnly = true;
                imgbtnCourier.Enabled = false;
                txtOutgoingCourierAWBNo.ReadOnly = true;
                txtDeliveryBoyEMPCode.ReadOnly = true;
                imgbtnDeliveryBoyEMP.Enabled = false;
                txtMobileNo.ReadOnly = true;
                //btnChangeTrackingNo.Enabled = false; NP
            }
        }


        //protected void imgbtnOrganizationunitSearch_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtOrganizationUnitSearch_TextChanged(sender, e);
        //}
        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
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

        protected void imgbtnJobdeliveryno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobDeliveryNo_TextChanged(sender, e);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            try
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery);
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
                                            if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfEmployeeID);
                                                varControlArrayList.Add(txtEmployeeCode);
                                                varControlArrayList.Add(txtEmployeeDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfEmployeeID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                                                }
                                            }
                                            break;
                                        }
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
                                                    cmbNumberingType.Items.Clear();
                                                    cmbNumberingType.DataBind();


                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                        {
                                                            hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                                                            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                            Set_Numbering_System_ViewState();
                                                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                        }
                                                        else
                                                        {
                                                            txtNumberingTypeDescription.Text = "";
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        txtNumberingTypeDescription.Text = "";
                                                    }
                                                    ViewState["NumberingType"] = cmbNumberingType.SelectedIndex;
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    ViewState["NumberingType"] = 0;
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }

                                            }
                                        }
                                        break;

                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtJobDeliveryNo.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfJobDeliveryNo);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtJobDeliveryNo);
                                                varControlArrayList.Add(dtpJobDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                                if (txtJobDeliveryNo.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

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
        protected void grdJobDelivery_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["InvoiceInformation_Edit_Row"] == true)
            {
                for (int i = 0; i < grdJobDelivery.Items.Count; i++)
                {
                    grdJobDelivery.Items[i].Edit = true;
                }
                grdJobDelivery.Rebind();
                ViewState["InvoiceInformation_Edit_Row"] = false;
            }
        }
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["PP_TJobDelivery_Detail_New"] as DataSet);
                for (int i = 0; i < grdJobDelivery.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobDelivery.PageSize * grdJobDelivery.CurrentPageIndex) + i][pconst_grdJobDelivery_ExchangeRate] = (grdJobDelivery.Items[i][pconst_grdJobDelivery_ExchangeRate].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobDelivery.PageSize * grdJobDelivery.CurrentPageIndex) + i][pconst_grdJobDelivery_OutgoingCourierAWBNo] = (grdJobDelivery.Items[i][pconst_grdJobDelivery_OutgoingCourierAWBNo].Controls[0] as TextBox).Text;
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["PP_TJobDelivery_Detail_New"] = SQL_MyDataSet_Detail_Information;

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
        }

        private void ExportToPDF(DataSet ds)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();

            try
            {
                bool ReportStatus = false;
                var ReportName = "/Reports/rpt_pp_Delivery_Challan_Bulk.rpt";
                ReportStatus = objWS_ProductionPlanning.DefaultReportStatus(objLogin_Information.LoginCompanyID, 0,
                       (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkDelivery, ReportName);
                //if (objLogin_Information.LoginCompanyCode == "IDL")
                if(ReportStatus)
                {
                    myReportDocument.Load(Server.MapPath(@"~" + ReportName));
                }
                else
                {
                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan.rpt"));
                }

                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.JobDelivery);
                string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();

                string CurrentMonth = Convert.ToDateTime(dtpJobDate.SelectedDate).ToString("MMMM");
                string CurrentYear = Convert.ToDateTime(dtpJobDate.SelectedDate).ToString("yyyy");
                string CurrentDate = Convert.ToDateTime(dtpJobDate.SelectedDate).ToString("dd");
                int JobDeliveryID;
                int ReferenceID;
                string filName = "";
                string AzurePath = "";
                string JobDeliveryTransactionNumber = "";
                int varError_Number;
                string PhysicalfolderPath = Path.Combine(folderPath, CurrentYear, CurrentMonth, CurrentDate);
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    JobDeliveryID = Convert.ToInt32(ds.Tables[0].Rows[i]["JobDeliveryID"]);
                    ReferenceID = Convert.ToInt32(ds.Tables[0].Rows[i]["ReferenceID"]);
                    JobDeliveryTransactionNumber = Convert.ToString(ds.Tables[0].Rows[i]["JobDeliveryTransactionNumber"]);

                    if (JobDeliveryTransactionNumber.Trim().Contains("/") == false)
                    {
                        filName = PhysicalfolderPath + "/" + JobDeliveryTransactionNumber.ToUpper() + ".PDF";
                        AzurePath = Path.Combine(CurrentYear, CurrentMonth, CurrentDate);

                        // myReportDocument = objWS_ProductionPlanning.Export_RPT_PP_TJobDelivery(Session, this, myReportDocument,
                        //    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                        //    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, Convert.ToInt32(JobDeliveryID),
                        //    objLogin_Information.LoginCompanyID, Convert.ToInt32(ReferenceID), "", "", false, 0, 0, (null as DataSet), (null as DataSet));


                        DataSet dsNew = new DataSet();
                        DataTable dtNew = new DataTable();
                        dtNew.Columns.Add("JobDeliveryID", typeof(int));
                        dtNew.Columns.Add("ReferenceID", typeof(int));
                        dtNew.Columns.Add("JobDeliveryTransactionNumber", typeof(string));
                        dsNew.Tables.Add(dtNew);
                        dsNew.Tables[0].TableName = "Challan";

                        DataRow dr = dtNew.NewRow();
                        dr["JobDeliveryID"] = JobDeliveryID;
                        dr["ReferenceID"] = ReferenceID;
                        dr["JobDeliveryTransactionNumber"] = JobDeliveryTransactionNumber;

                        dtNew.Rows.Add(dr);

                        myReportDocument = objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan_Bulk_Export(Session, this, myReportDocument,
                                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID,
                                        objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        objLogin_Information.LoginUserID,
                                        JobDeliveryID, objLogin_Information.LoginCompanyID,
                                        ReferenceID,
                                        Convert.ToString(dsNew.DataSetName),
                                        Convert.ToString(dsNew.Tables[0].TableName),
                                        false, 0, 0, dsNew);


                        if (File.Exists(filName))
                            File.Delete(filName);

                        if (!System.IO.Directory.Exists(PhysicalfolderPath))
                        {
                            System.IO.Directory.CreateDirectory(PhysicalfolderPath);
                        }

                        myReportDocument.Refresh();
                        myReportDocument.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, filName);

                        new BL_Common.AzureStorage().UploadFileOnAzure((int)BL_Common.Common.Enum_FolderID.JobDelivery, filName, AzurePath, "");

                        string varPassword = Guid.NewGuid().ToString();// System.Web.Security.Membership.GeneratePassword(6, 3);                    

                        varError_Number = objWS_ProductionPlanning.PP_TCustomerInvoice_Bill_Insert(JobDeliveryTransactionNumber, filName, varPassword, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, (int)BL_Common.Common.Enum_FolderID.JobDelivery);
                    }

                }
                myReportDocument.Close();
                myReportDocument.Dispose();
            }

            catch (Exception ex)
            {
                myReportDocument.Close();
                myReportDocument.Dispose();
            }



        }
    }
}
