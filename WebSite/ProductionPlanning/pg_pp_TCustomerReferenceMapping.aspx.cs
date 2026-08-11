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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TCustomerReferenceMapping : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_PP_TCustomerReferenceMapping = 0;

        const byte pconstDataSet_Table_PP_TCustomerReferenceMappingdetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_grdMapCustomerReferencenNo_Edit = "Edit";
        const string pconst_grdMapCustomerReferencenNo_Delete = "Delete";
        const string pconst_grdMapCustomerReferencenNo_CustomerReferenceMappingDetailID = "CustomerReferenceMappingDetailID";
        const string pconst_grdMapCustomerReferencenNo_ReferenceID = "ReferenceID";
        const string pconst_grdMapCustomerReferencenNo_CustomerReferenceMappingID = "CustomerReferenceMappingID";
        const string pconst_grdMapCustomerReferencenNo_JobEntryID = "JobEntryID";
        const string pconst_grdMapCustomerReferencenNo_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdMapCustomerReferencenNo_JobEntryNo = "JobEntryNo#";
        const string pconst_grdMapCustomerReferencenNo_ReferenceEntryNo = "ReferenceEntryNo#";
        const string pconst_grdMapCustomerReferencenNo_ReferenceEntryNo1 = "ReferenceEntryNo1";
        const string pconst_grdMapCustomerReferencenNo_Createdby = "CreatedBy";
        const string pconst_grdMapCustomerReferencenNo_CreationDate = "CreationDate";




        const int pconst_grdMapCustomerReferencenNo_ColIndex_Edit = 0;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_Delete = 1;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_CustomerReferenceMappingDetailID = 2;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_ReferenceID = 3;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_CustomerReferenceMappingID = 4;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_JobEntryID = 5;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_JobEntryReferenceID = 6;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_JobEntryNo = 7;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_ReferenceEntryNo = 8;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_ReferenceEntryNo1 = 9;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_Createdby = 10;
        const int pconst_grdMapCustomerReferencenNo_ColIndex_CreationDate = 11;

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet) == null ? null : (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button


        private void Set_Operation_Button()
        {
            try
            {
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PP_TStageWiseJobIn_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                //BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);

                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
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
                ViewState["CustomerReferenceMappingID"] = 0;
                ViewState["ReferenceID"] = 0;
                dtpEntryDate.SelectedDate = null;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnitCode.ReadOnly = false;

                }
                hdfCustomerID.Value = "";
                txtCustomercode.Text = "";
                txtCustomer.Text = "";
                dtpFromdate.SelectedDate = null;
                dtpTodate.SelectedDate = null;
                hdfCourierID.Value = "";
                hdfOrganizationUnitID.Value = "";
                txtIncomingCourierCode.Text = "";
                txtIncomingCourier.Text = "";
                txtIncomingCourierAWBNo.Text = "";
                txtCustomer.Text = "";
                txtCustomercode.Text = "";

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {

                    Set_Default_Value_In_Controls();

                }
                Set_Grid_Value_From_DataSet_CustomerReferenceMapping(Convert.ToInt32(ViewState["CustomerReferenceMappingID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerReferenceMappingDetailID"]), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate), Convert.ToDateTime(dtpTodate.SelectedDate == null ? objLogin_Information.NullDate : dtpTodate.SelectedDate), true, false);
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_TCustomerReferenceMapping_DataAdapter"] = null;
                Session["PP_TCustomerReferenceMapping_DataSet"] = null;
                (Session["PP_TCustomerReferenceMapping_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                (Session["PP_TCustomerReferenceMapping_Detail_DataSet_Origional"] as DataSet).Tables[0].Rows.Clear();

                //grdMapCustomerReferencenNo.DataSource = (Session["PP_TCustomerReferenceMapping_Detail_DataSet"] as DataSet);
                //grdMapCustomerReferencenNo.DataBind();



            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet_CustomerReferenceMapping(int varCustomerReferenceMappingID, int varReferenceID, int varCustomerReferenceMappingDetailID, int varCustomerID, DateTime varFromDate, DateTime varToDate, bool varFromPageLoad, bool varGetdetail)
        {
            try
            {
                if (Search_Detail_Information_CustomerReferenceMapping(varCustomerReferenceMappingID, varReferenceID, varCustomerReferenceMappingDetailID, varFromPageLoad, varGetdetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdMapCustomerReferencenNo);
                    grdMapCustomerReferencenNo.DataSource = (DataSet)Session["PP_TCustomerReferenceMapping_Detail_DataSet"];
                    grdMapCustomerReferencenNo.VirtualItemCount = (Session["PP_TCustomerReferenceMapping_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdMapCustomerReferencenNo.CurrentPageIndex = 0;
                    grdMapCustomerReferencenNo.Rebind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }
        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_CustomerReferenceMapping(int varCustomerReferenceMappingID, int varReferenceID, int varCustomerReferenceMappingDetailID, bool varFromPageLoad, bool varGetdetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdMapCustomerReferencenNo);
                if (varFromPageLoad == true && varCustomerReferenceMappingID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdMapCustomerReferencenNo);
                    Session["PP_TCustomerReferenceMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TCustomerReferenceMapping_Detail_DataSet_Origional"] = (Session["PP_TCustomerReferenceMapping_Detail_DataSet"] as DataSet).Copy();
                }

                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TCustomerReferenceMapping_Search_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerReferenceMapping, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, varCustomerReferenceMappingID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate), Convert.ToDateTime(dtpTodate.SelectedDate == null ? objLogin_Information.NullDate : dtpTodate.SelectedDate), varGetdetail);
                    Session["PP_TCustomerReferenceMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TCustomerReferenceMapping_Detail_DataSet_Origional"] = SQL_MyDataSet_Detail_Information.Copy();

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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if ((grdMapCustomerReferencenNo.EditItems.Count != 0) || (grdMapCustomerReferencenNo.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdMapCustomerReferencenNo.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_TCustomerReferenceMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMappingdetail], pconst_grdMapCustomerReferencenNo_CustomerReferenceMappingDetailID, pconst_grdMapCustomerReferencenNo_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdMapCustomerReferencenNo.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdMapCustomerReferencenNo,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TCustomerReferenceMapping_Detail_DataSet"] as DataSet).Tables[0], pconst_grdMapCustomerReferencenNo_ColIndex_CustomerReferenceMappingDetailID, pconst_grdMapCustomerReferencenNo_ColIndex_Delete, false, pconst_grdMapCustomerReferencenNo_ColIndex_CustomerReferenceMappingID, pconst_grdMapCustomerReferencenNo_ColIndex_JobEntryNo) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdMapCustomerReferencenNo.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (dtpEntryDate.SelectedDate < objLogin_Information.LoginFinYearStartingDate || dtpEntryDate.SelectedDate > objLogin_Information.CompanyFinYearEndingDate)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                    dtpEntryDate.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvCustomercode.ErrorMessage = (ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvFromDate.ErrorMessage = (ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvToDate.ErrorMessage = (ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvIncomingCourierNo.ErrorMessage = (ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["PP_TCustomerReferenceMapping_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes


                Sql_MyDataSet.AcceptChanges();
                Session["PP_TCustomerReferenceMapping_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
            return varReturnVal;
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
                ViewState["CustomerReferenceMappingID"] = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["CustomerReferenceMappingID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                hdfOrganizationUnitID.Value = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                txtOrganizationUnit.Text = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfCourierID.Value = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["CourierID"].ToString();
                txtIncomingCourierCode.Text = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["CourierCode"].ToString();
                txtIncomingCourier.Text = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["Courier"].ToString();
                txtIncomingCourierAWBNo.Text = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["IncomingAWBNo"].ToString();


                Set_Grid_Value_From_DataSet_CustomerReferenceMapping(Convert.ToInt32(ViewState["CustomerReferenceMappingID"]), Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate), Convert.ToDateTime(dtpTodate.SelectedDate == null ? objLogin_Information.NullDate : dtpTodate.SelectedDate), false, false);

                //*** Screen wise changes
                lblCreatedBy.Text = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows.Count.ToString();
                txtOrganizationUnitCode.Focus();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
            }
            else
            {

                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                txtOrganizationUnitCode.Focus();

            }

        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomercode, txtCustomercode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtIncomingCourierCode, txtIncomingCourierCode.ID, imgbtnIncomingCourierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerReferenceMapping, hlnkHelp);

        }

        protected void Page_PreLoad(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] = null;
                Session["PP_TCustomerReferenceMapping_DataSet"] = null;
                Session["PP_TCustomerReferenceMapping_Detail_DataSet"] = null;
                Session["PP_TCustomerReferenceMapping_DataAdapter"] = null;

            }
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

                    dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    dtpFromdate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    dtpTodate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerReferenceMapping, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["CustomerReferenceMappingID"] = 0;
                    ViewState["ReferenceID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Value_In_Controls();
                    Set_Grid_Value_From_DataSet_CustomerReferenceMapping(Convert.ToInt32(ViewState["CustomerReferenceMappingID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerReferenceMappingDetailID"]), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate), Convert.ToDateTime(dtpTodate.SelectedDate == null ? objLogin_Information.NullDate : dtpTodate.SelectedDate), true, false);
                    Set_Operation_Button();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMapCustomerReferencenNo, null);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch(Exception ex)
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
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    int varError_Number = 0;
                    int varCustomerReferenceMappingID;
                    int varCustomerReferenceMappingReferenceID;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_ProductionPlanning.PP_TCustomerReferenceMapping_Insert((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerReferenceMapping, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, Convert.ToDateTime(dtpEntryDate.SelectedDate), txtIncomingCourierAWBNo.Text, Convert.ToInt32(hdfCourierID.Value == "" ? "0" : hdfCourierID.Value), (short)objLogin_Information.LoginUserID, (DataSet)Session["PP_TCustomerReferenceMapping_Detail_DataSet"], out varCustomerReferenceMappingID, out varCustomerReferenceMappingReferenceID);

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {

                            Clear_Page_Control();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();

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
                            txtOrganizationUnitCode.Focus();
                        }
                    }

                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        txtOrganizationUnitCode.Focus();
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }

        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {

            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Set_Grid_Value_From_DataSet_CustomerReferenceMapping(Convert.ToInt32(ViewState["CustomerReferenceMappingID"]), Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(ViewState["CustomerReferenceMappingDetailID"]), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToDateTime(dtpFromdate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromdate.SelectedDate), Convert.ToDateTime(dtpTodate.SelectedDate == null ? objLogin_Information.NullDate : dtpTodate.SelectedDate), false, true);
                Set_Operation_Button();
                if (grdMapCustomerReferencenNo.VirtualItemCount == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                //*** Screen wise changes for parameter
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_TCustomerReferenceMapping_Search((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerReferenceMapping, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, Convert.ToByte(objLogin_Information.LoginReferenceID), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), txtIncomingCourierAWBNo.Text, Convert.ToInt32(hdfCourierID.Value == "" ? "0" : hdfCourierID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TCustomerReferenceMapping_Search((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerReferenceMapping, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, Convert.ToByte(objLogin_Information.LoginReferenceID), Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), txtIncomingCourierAWBNo.Text, Convert.ToInt32(hdfCourierID.Value == "" ? "0" : hdfCourierID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Get_detail"] = false;

                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_TCustomerReferenceMapping_DataSet"] = Sql_MyDataSet;
                    Session["PP_TCustomerReferenceMapping_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    txtOrganizationUnitCode.Focus();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                txtOrganizationUnitCode.Focus();
            }
            finally
            {
                objWS_ProductionPlanning = null;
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
                dtpEntryDate.SelectedDate = null;

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                txtOrganizationUnitCode.Focus();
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                txtOrganizationUnitCode.Focus();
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                txtOrganizationUnitCode.Focus();
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TCustomerReferenceMapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMapping].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                    txtRecord.Focus();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                txtOrganizationUnitCode.Focus();
            }
        }

        protected void grdMapCustomerReferencenNo_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdMapCustomerReferencenNo.DataSource = (Session["PP_TCustomerReferenceMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMappingdetail];
            }
        }

        protected void grdMapCustomerReferencenNo_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdMapCustomerReferencenNo.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdMapCustomerReferencenNo, (Session["PP_TCustomerReferenceMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TCustomerReferenceMappingdetail], pconst_grdMapCustomerReferencenNo_Edit, pconst_grdMapCustomerReferencenNo_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdMapCustomerReferencenNo_ItemDataBound(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdMapCustomerReferencenNo, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdMapCustomerReferencenNo, e);



            }
        }

        protected void grdMapCustomerReferencenNo_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //Session["ItemCommon"] = e;
                Session["grdMapCustomerReferencenNo_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdMapCustomerReferencenNo.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdMapCustomerReferencenNo_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdMapCustomerReferencenNo.ID);


                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdMapCustomerReferencenNo.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdMapCustomerReferencenNo_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdMapCustomerReferencenNo.ID);


                }
            }
        }

        protected void grdMapCustomerReferencenNo_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)

               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PP_TCustomerReferenceMapping_Detail_DataSet"] = null;
                Session["PP_TCustomerReferenceMapping_Detail_DataSet"] = (Session["PP_TCustomerReferenceMapping_Detail_DataSet_Origional"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)

                )
            {
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    //if (e.Item.OwnerTableView.IsItemInserted == true)
                    //{
                    //    e.Canceled = true;
                    //}
                    //else
                    //{
                    //    ViewState["Set_Edit_Delete_Column"] = true;
                    //    grdMapCustomerReferencenNo.Rebind();
                    //}

                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    ViewState["CustomerReferenceMappingID"] = (grdMapCustomerReferencenNo.Items[e.Item.ItemIndex][pconst_grdMapCustomerReferencenNo_CustomerReferenceMappingID]).Text;

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TCustomerReferenceMapping_Detail_DataSet"];

                    if (Convert.ToInt32(ViewState["CustomerReferenceMappingID"]) != 0)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    }
                    else
                    {
                        e.Canceled = false;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdMapCustomerReferencenNo.EditItems.Count != 0) || (grdMapCustomerReferencenNo.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdMapCustomerReferencenNo.Rebind();
                    }
                }
            }

        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomercode.Text, false, true, txtCustomercode.ID, out My_DataRow);
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomercode.Text = My_DataRow["Code"].ToString();
            txtCustomer.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                txtCustomercode.Focus();
            }
            else
            {
                txtCustomer.Focus();
            }

        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (short)objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), "", txtOrganizationUnitCode.Text.Trim(), 0, objLogin_Information.LoginLanguageID, 0, true);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() == "")
            {
                txtOrganizationUnitCode.Focus();
            }
            else
            {
                dtpEntryDate.Focus();
            }
        }

        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdMapCustomerReferencenNo_JobEntryNo.ToString()), out My_DataRow);

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdMapCustomerReferencenNo_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToByte(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, (sender as TextBox).Text.ToString(), 0, 0, 0, 1);
            (varGridEditableItem[pconst_grdMapCustomerReferencenNo_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdMapCustomerReferencenNo_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
            (varGridEditableItem[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();

            ViewState["JobEntryID"] = My_DataRow["ID"].ToString();
            ViewState["JobEntryReferenceID"] = My_DataRow["ReferenceID"].ToString();


            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtIncomingCourierCode_TextChanged(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet = new DataSet();
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtIncomingCourierCode.Text, false, true, txtIncomingCourierCode.ID, out My_DataRow);
            hdfCourierID.Value = My_DataRow["ID"].ToString();
            txtIncomingCourierCode.Text = My_DataRow["Code"].ToString();
            txtIncomingCourier.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                txtIncomingCourierCode.Focus();
            }
            else
            {
                txtIncomingCourier.Focus();
            }

        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void imgbtnIncomingCourierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIncomingCourierCode_TextChanged(sender, e);
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdMapCustomerReferencenNo_JobEntryNo)
                {
                    ajxmngr.Alert((ViewState["PP_TCustomerReferenceMapping_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdMapCustomerReferencenNo, varItemIndex, pconst_grdMapCustomerReferencenNo_JobEntryNo);

                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TCustomerReferenceMapping_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdMapCustomerReferencenNo.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerReferenceMappingdetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdMapCustomerReferencenNo.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerReferenceMappingdetail].Rows[e.Item.ItemIndex];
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
                                if (e.Item.OwnerGridID == grdMapCustomerReferencenNo.ID)
                                {
                                    DataSet_Row[pconst_grdMapCustomerReferencenNo_Delete] = false;
                                    DataSet_Row[pconst_grdMapCustomerReferencenNo_CustomerReferenceMappingDetailID] = 0;
                                    DataSet_Row[pconst_grdMapCustomerReferencenNo_CustomerReferenceMappingID] = Convert.ToInt32(ViewState["CustomerReferenceMappingID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerReferenceMappingdetail].Rows.Add(DataSet_Row);
                                }
                                Session["PP_TCustomerReferenceMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdMapCustomerReferencenNo.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerReferenceMappingdetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdMapCustomerReferencenNo.ID)
                                {
                                    DataSet_Row[pconst_grdMapCustomerReferencenNo_Edit] = true;
                                }
                                Session["PP_TCustomerReferenceMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TCustomerReferenceMapping_Detail_DataSet"];
                    if (e.Item.OwnerGridID == grdMapCustomerReferencenNo.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerReferenceMappingdetail].Rows[(grdMapCustomerReferencenNo.CurrentPageIndex * grdMapCustomerReferencenNo.PageSize) + e.Item.ItemIndex][pconst_grdMapCustomerReferencenNo_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerReferenceMappingdetail].Rows[(grdMapCustomerReferencenNo.CurrentPageIndex * grdMapCustomerReferencenNo.PageSize) + e.Item.ItemIndex][pconst_grdMapCustomerReferencenNo_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCustomerReferenceMappingdetail].Rows[(grdMapCustomerReferencenNo.CurrentPageIndex * grdMapCustomerReferencenNo.PageSize) + e.Item.ItemIndex][pconst_grdMapCustomerReferencenNo_Delete].ToString()));
                    }
                    Session["PP_TCustomerReferenceMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdMapCustomerReferencenNo_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();


            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            switch (Convert.ToInt16(varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                    {
                        if (hdfSearchComponent.Value != "")
                        {
                            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                            if (varSearchComponent_Grid[2] == grdMapCustomerReferencenNo.ID)
                            {
                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdMapCustomerReferencenNo_Row"];
                                if (varSearchComponent[1].ToString() == pconst_grdMapCustomerReferencenNo_JobEntryNo)
                                {
                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryID].Controls[0] as RadNumericTextBox);
                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox);
                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                    //varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);                                        
                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                    if (((e1.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox).Text == "")
                                    {
                                        ((e1.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_JobEntryNo].Controls[0] as TextBox).Focus();
                                    }
                                    else
                                    {
                                        ((e1.Item as GridEditableItem)[pconst_grdMapCustomerReferencenNo_ReferenceEntryNo].Controls[0] as TextBox).Focus();
                                    }
                                    Session["grdMapCustomerReferencenNo_Row"] = null;
                                    hdfSearchComponent.Value = "";
                                }
                                Session["grdMapCustomerReferencenNo_Row"] = null;

                            }

                        }

                    }
                    break;


                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                    {
                        if (varSearchComponent[1].ToString() == txtOrganizationUnitCode.ID.ToString())
                        {
                            varControlArrayList.Add(hdfOrganizationUnitID);
                            varControlArrayList.Add(txtOrganizationUnitCode);
                            varControlArrayList.Add(txtOrganizationUnit);

                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                            if (hdfOrganizationUnitID.Value == "")
                            {
                                txtOrganizationUnitCode.Focus();
                            }
                            else
                            {
                                dtpEntryDate.Focus();
                            }
                        }
                    }

                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                    {
                        if (varSearchComponent[1].ToString() == txtIncomingCourierCode.ID.ToString())
                        {
                            varControlArrayList.Add(hdfCourierID);
                            varControlArrayList.Add(txtIncomingCourierCode);
                            varControlArrayList.Add(txtIncomingCourier);

                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                            if (hdfOrganizationUnitID.Value == "")
                            {
                                txtIncomingCourierCode.Focus();
                            }
                            else
                            {
                                txtIncomingCourierAWBNo.Focus();
                            }
                        }
                    }

                    break;

                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                    {

                        if (varSearchComponent[1].ToString() == txtCustomercode.ID.ToString())
                        {
                            varControlArrayList.Add(hdfCustomerID);
                            varControlArrayList.Add(txtCustomercode);
                            varControlArrayList.Add(txtCustomer);

                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                            if (hdfCustomerID.Value == "")
                            {

                                txtCustomercode.Focus();
                            }
                            else
                            {
                                dtpFromdate.Focus();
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
