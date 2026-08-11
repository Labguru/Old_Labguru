using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TReceivedFinishedJob : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TReceiveFinishJobDetail = 0;
        const byte pconstDataSet_Table_PP_TReceiveFinishedJob = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        //const string pconst_grdReceiveFinishedJobDetail_Edit = "Edit";
        //const string pconst_grdReceiveFinishedJobDetail_Delete = "Delete";
        const string pconst_grdReceiveFinishedJobDetail_Select = "Select";
        const string pconst_grdReceiveFinishedJobDetail_ReceivedFinishJobDetailID = "ReceivedFinishJobDetailID";
        const string pconst_grdReceiveFinishedJobDetail_ReferenceID = "ReferenceID";
        const string pconst_grdReceiveFinishedJobDetail_ReceivedFinishJobID = "ReceivedFinishJobID";
        const string pconst_grdReceiveFinishedJobDetail_RefDocSoftwareSubComponentID = "RefDocSoftwareSubComponentID";
        const string pconst_grdReceiveFinishedJobDetail_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdReceiveFinishedJobDetail_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdReceiveFinishedJobDetail_JobEntryID = "JobEntryID#";
        const string pconst_grdReceiveFinishedJobDetail_JobEntryReferenceID = "JobEntryReferenceID#";
        const string pconst_grdReceiveFinishedJobDetail_JobEntryNo = "JobEntryNo#";
        const string pconst_grdReceiveFinishedJobDetail_Createdby = "Createdby";
        const string pconst_grdReceiveFinishedJobDetail_CreationDate = "CreationDate";
        const string pconst_grdReceiveFinishedJobDetail_ModifyBy = "ModifyBy";
        const string pconst_grdReceiveFinishedJobDetail_ModificationDate = "ModificationDate";

        const string pconst_grdReceiveFinishedJobDetail_CaseID = "JobEntryID";
        const string pconst_grdReceiveFinishedJobDetail_CaseReferenceID = "JobEntryReferenceID";

        //const int pconst_grdReceiveFinishedJobDetail_ColIndex_Edit = 0;
        //const int pconst_grdReceiveFinishedJobDetail_ColIndex_Delete = 1;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_Select = 0;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_ReceivedFinishJobDetailID = 1;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_ReferenceID = 2;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_ReceivedFinishJobID = 3;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_RefDocSoftwareSubComponentID = 4;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_RefDocDetailID = 5;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_RefDocReferenceID = 6;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_JobEntryID = 7;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_JobEntryReferenceID = 8;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_JobEntryNo = 9;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_Createdby = 10;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_CreationDate = 11;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_ModifyBy = 12;
        const int pconst_grdReceiveFinishedJobDetail_ColIndex_ModificationDate = 13;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes                
                rqfvOrganizationUnit.ErrorMessage = (ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvNumberingType.ErrorMessage = (ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvTransactionNo.ErrorMessage = (ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvTransactionDate.ErrorMessage = (ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvRefDocNo.ErrorMessage = (ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //                rqfvRefDocNo.ErrorMessage = (ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_TReceiveFinishedJob_DataSet"] as DataSet) == null ? null : (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Navigation Button Clicks....
        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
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
        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varReceiveFinishedJobID, bool varFromPageLoad, bool varGetDetail)
        {
            try
            {
                if (Search_Detail_Information(varReceiveFinishedJobID, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    lblRecordCount.Visible = true;
                    lblRecordCount.Text = "No of Record(s) : " + (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdReceiveFinishedJobDetail.DataSource = (DataSet)Session["PP_TReceiveFinishedJob_Detail"];
                    grdReceiveFinishedJobDetail.VirtualItemCount = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdReceiveFinishedJobDetail.CurrentPageIndex = 0;
                    grdReceiveFinishedJobDetail.DataBind();
                    ViewState["SetReadOnlyColumn_ReceiveFinishedJob"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        #endregion

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpTransactionDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            dtpEntryDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
        }

        #endregion

        #region Set_Default_Value_In_Controls

        private void Set_Default_OU_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;
                rqfvOrganizationUnit.Enabled = false;
                cmbNumberingType.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                }
                else
                {
                    txtNumberingType.Text = "";
                }
                Set_Numbering_System_ViewState();
                if (cmbNumberingType.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                }
                //txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                ViewState["NumberingSyatem_DefaultValue"] = cmbNumberingType.SelectedValue;
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void Set_Default_Value_In_Controls()
        {
            Set_Value_To_DateTime_Controls();
            Set_Default_OU_Value();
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
                //ViewState["DirectSaleID"] = 0;
                //ViewState["ModuleReferenceID"] = 0;



                txtTransactionNo.Text = "";
                hdfTransactionNo.Value = "";
                dtpTransactionDate.SelectedDate = null;

                txtReferenceEntryNo.Text = "";
                dtpEntryDate.SelectedDate = null;
                hdfGroupCustomerID.Value = "";
                txtRemarks.Text = "";

                txtRefDocNo.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                hdfRefDocSoftwaresubComponentID.Value = "";

                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";

                hdfCustomerOfficeID.Value = "";
                txtCustomerOfficeCode.Text = "";
                txtCustomerOffice.Text = "";

                hdfIncomingCourierID.Value = "";
                txtIncomingCourierCode.Text = "";
                txtIncomingCourier.Text = "";

                txtTrackingNo.Text = "";
                dtpDeliveryDate.SelectedDate = null;

                ViewState["ReceiveFinishedJobID"] = 0;
                ViewState["ReferenceID"] = "";

                cmbNumberingType.Enabled = true;
                cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingType.Text = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                lblRecordCount.Text = "";
                lblRecordCount.Visible = false;
                //*** Screen wise changes
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    Set_Default_OU_Value();
                    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtNumberingType.Text = "";
                }

                txtRefDocNo.Enabled = true;
                btnGetdetail.Enabled = true;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                cmbNumberingType.Enabled = true;
                //txtOrganizationUnitCode.ReadOnly = false;
                //imgbtnOrganizationUnitCode.Enabled = true;

                ViewState["IsGetDetailClicked"] = false;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_TReceiveFinishedJob_DataSet"] = null;
                Session["PP_TReceiveFinishedJob_DataAdapter"] = null;

                (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Rows.Clear();

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                Set_Grid_Value_From_DataSet(0, false, false);
                hdfSearchComponent.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                dtpStartDate.SelectedDate = null;
                dtpEndDate.SelectedDate = null;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {

            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, txtTransactionNo, txtTransactionNo.ID, imgbtnTransactionNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, txtRefDocNo, txtRefDocNo.ID, lmgbtnRefDocNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtIncomingCourierCode, txtIncomingCourierCode.ID, imgbtncourier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode, txtCustomerOfficeCode.ID, imgbtnCustomerOfficeCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, hlnkHelp);
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtTrackingNo, txtTrackingNo.ID,imgbtnTrackingNo.ID, "", 0, "");

        }
        #endregion

        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
            }
            else
            {
                //hdfEffectiveFrom.Value = (cmbNumberingType_.Items[cmbNumberingType_.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType_.Items[cmbNumberingType_.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                //hdfEffectiveTo.Value = (cmbNumberingType_.Items[cmbNumberingType_.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType_.Items[cmbNumberingType_.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                rqfvTransactionNo.Enabled = false;
            }
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion


        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet);
                for (int i = 0; i < grdReceiveFinishedJobDetail.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[(grdReceiveFinishedJobDetail.PageSize * grdReceiveFinishedJobDetail.CurrentPageIndex) + i][pconst_grdReceiveFinishedJobDetail_Select] = (grdReceiveFinishedJobDetail.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["PP_TReceiveFinishedJob_Detail"] = SQL_MyDataSet_Detail_Information;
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
        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varReceiveFinishedJobID, bool varFromPageLoad, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true && varReceiveFinishedJobID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdReceiveFinishedJobDetail);
                    Session["PP_TReceiveFinishedJob_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TReceiveFinishedJob_Detail_Original"] = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varReceiveFinishedJobID == 0 && varGetDetail == false)
                {
                    (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_TReceiveFinishedJob_Detail_Original"] = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varGetDetail == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter
                    //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobReceivedForProcessing_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobReceivedForProcessing, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobIssueForProcessing), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), true,"");
                    //Session["PP_TReceiveFinishedJob_Detail"] = SQL_MyDataSet_Detail_Information;
                    //Session["PP_TReceiveFinishedJob_Detail"] = SQL_MyDataSet_Detail_Information.Copy();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TReceiveFinishedJob_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), "");
                    Session["PP_TReceiveFinishedJob_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TReceiveFinishedJob_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    if ((Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert("No Record(s) Found.");
                    }
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TReceiveFinishedJob_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["ReferenceID"]), varReceiveFinishedJobID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), "");
                    Session["PP_TReceiveFinishedJob_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TReceiveFinishedJob_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["ReceiveFinishedJobID"] = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ReceivedFinishJobID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                //hdfNumberingSystemID.Value = (Session["PP_TReceiveJobForProcessing_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                hdfOrganizationUnitID.Value = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                hdfOUCalendarStartingDate.Value = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["OUCalendarStartingDate"].ToString();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                ViewState["NumberingSyatem_DefaultValue"] = cmbNumberingType.SelectedValue;

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    hdfNumberingTypeID.Value = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                    cmbNumberingType.SelectedValue = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                    txtNumberingType.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                    cmbNumberingType.Enabled = false;
                    Set_Numbering_System_ViewState();
                }
                txtTransactionNo.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["TransactionNumber"].ToString();
                hdfTransactionNo.Value = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ReceivedFinishJobID"].ToString();
                dtpTransactionDate.SelectedDate = Convert.ToDateTime((Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["TransactionDate"]);
                txtReferenceEntryNo.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();
                dtpEntryDate.SelectedDate = Convert.ToDateTime((Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["EntryDate"]);
                txtRemarks.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                //*** Screen wise changes

                hdfRefDocID.Value = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferenceID.Value = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                hdfRefDocSoftwaresubComponentID.Value = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["RefDocSoftwareSubComponentID"].ToString();
                txtRefDocNo.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();
                dtpDeliveryDate.SelectedDate = Convert.ToDateTime((Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["RefDocDate"]);
                txtTrackingNo.Text = "";



                lblCreatedBy.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows.Count.ToString();

                //ActivateRelatedButtons();
                //BL_Common.Grid_Common_Function.Clear_Grid(grdJobDelivery);
                //Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobReceivedForProcessingID"]), false, false);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReceiveFinishedJobID"]), false, false);
                if ((objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)) && (bool)ViewState["ScreenInEditMode"] == true)
                {
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnitCode.Enabled = false;
                }
                else
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitCode.Enabled = true;
                }

                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                }
                Set_Numbering_System_ViewState();

                //cmbNumberingType.SelectedValue = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"].ToString();
                //txtNumberingType.Text = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"].ToString();
                cmbNumberingType.Enabled = false;
                txtRefDocNo.Enabled = false;
                btnGetdetail.Enabled = false;


            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //                    Fill_Combo();

                    //int test = Convert.ToInt16(BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Local);


                    ViewState["RefDocReferenceID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn_ReceiveFinishedJob"] = true;
                    ViewState["ReceiveFinishedJob"] = 0;
                    ViewState["IsGetDetailClicked"] = false;
                    ViewState["GridColumnVisible"] = true;
                    ViewState["CustomerOfficeCode"] = "";
                    Set_Validator_Error_Message();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReceiveFinishedJob"]), true, false);
                    Set_Operation_Button();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdReceiveFinishedJobDetail, null);


                    if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    {
                        ViewState["AutomaticNumberingSystem"] = true;
                    }
                    else
                    {
                        ViewState["AutomaticNumberingSystem"] = false;
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    //French Language - 24/10/2017
                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTReceiveFinishedJob);
                    // BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmTReceiveFinishedJob, 3090, 4, "", "labguru", "Common_I18N_New", 0);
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

        #region Button Click Events........
        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                varEffectiveFrom = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblTransactionDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpTransactionDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value)), Convert.ToInt32(cmbNumberingType.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation(Session, ajxmngr, lblEntryDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(dtpEntryDate.SelectedDate), Convert.ToDateTime(hdfOUCalendarStartingDate.Value == "" ? objLogin_Information.NullDate : Convert.ToDateTime(hdfOUCalendarStartingDate.Value))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDateTime(dtpDeliveryDate.SelectedDate).Date > Convert.ToDateTime(dtpTransactionDate.SelectedDate).Date)
                {
                    ajxmngr.Alert((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishJobDetail], pconst_grdReceiveFinishedJobDetail_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReceiveFinishedJobDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataSet My_DataSet_TReceiveFinishedJob = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet);
                if (My_DataSet_TReceiveFinishedJob.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < My_DataSet_TReceiveFinishedJob.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(My_DataSet_TReceiveFinishedJob.Tables[0].Rows[i][pconst_grdReceiveFinishedJobDetail_Select]) == false && Convert.ToInt32(My_DataSet_TReceiveFinishedJob.Tables[0].Rows[i][pconst_grdReceiveFinishedJobDetail_ReceivedFinishJobDetailID]) != 0)
                        {
                            int varJobEntryID, varJobEntryreferenceID;
                            varJobEntryID = Convert.ToInt32(My_DataSet_TReceiveFinishedJob.Tables[0].Rows[i][pconst_grdReceiveFinishedJobDetail_CaseID]);
                            varJobEntryreferenceID = Convert.ToInt32(My_DataSet_TReceiveFinishedJob.Tables[0].Rows[i][pconst_grdReceiveFinishedJobDetail_CaseReferenceID]);
                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob,
                                varJobEntryID, varJobEntryreferenceID, 1) == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion
        #region Update_Into_DataSet //notdone

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["PP_TReceiveFinishedJob_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);


                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailID"] = Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetailCode"] = cmbNumberingType.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["NumberingsystemDetail"] = txtNumberingType.Text.Trim();
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["TransactionNumber"] = txtTransactionNo.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["TransactionDate"] = dtpTransactionDate.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferenceEntryNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["EntryDate"] = dtpEntryDate.SelectedDate;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text.Trim();

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["JobIssueForProcessingTypeID"] = Convert.ToInt32(cmbDeliverytype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDeliverytype.SelectedValue);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["TotalWeight"] =txtTotalweight.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["CourierID"] =Convert.ToInt32(hdfoutgoingcourierid.Value== "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfoutgoingcourierid.Value);

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["CourierCode"] = txtOutgoingcourier.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["Courier"] = txtOutgoingdescription.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TJobIssueForProcessing].Rows[pvarDataSet_RowCounter]["OutgoingCourierAWBNo"] = txtOutgoingCourierAWBNo.Text;


                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_TJobIssueForProcessing_DataSet"] = Sql_MyDataSet;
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

        protected void btnGetdetail_Click(object sender, EventArgs e)
        {
            ViewState["IsGetDetailClicked"] = true;
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReceiveFinishedJobID"]), false, true);
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        string varReceiveFInishedJobTransactionNumber;
                        int varReceiveFInishedJobID;
                        int varError_Number = 0;
                        int varReceiveFInishedJobReferenceID;

                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


                        try
                        {
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                                varError_Number = objWS_ProductionPlanning.PP_TReceiveFinishedJob_Update(
                                Convert.ToInt32((Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ReceivedFinishJobID"].ToString()),
                                Convert.ToInt32((Session["PP_TReceiveFinishedJob_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString()),
                                txtTransactionNo.Text.Trim(),
                                Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate),
                                txtReferenceEntryNo.Text.Trim(),
                                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery),
                                Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                                Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                                txtRemarks.Text,
                                objLogin_Information.LoginUserID,
                                (bool)ViewState["AutomaticNumberingSystem"],
                                (Session["PP_TReceiveFinishedJob_Detail"] as DataSet));


                                if (varError_Number == 0)
                                {
                                    if (Update_Into_DataSet() == true)
                                    {
                                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReceiveFinishedJobID"]), false, false);
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        Clear_Page_Control(true);
                                        Set_Operation_Button();
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                            }
                            else
                            {
                                varError_Number = objWS_ProductionPlanning.PP_TReceiveFinishedJob_Insert(
                                    BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob,
                                    Convert.ToByte(objLogin_Information.LoginRoleTypeID),
                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                    //objLogin_Information.OrganizationLanguageID,
                                    Convert.ToInt32(objLogin_Information.LoginReferenceID),
                                    Convert.ToByte(objLogin_Information.LoginLanguageID),
                                    Convert.ToInt32(cmbNumberingType.SelectedValue),
                                    txtTransactionNo.Text.Trim(),
                                    Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate),
                                    txtReferenceEntryNo.Text.Trim(),
                                    Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery),
                                    Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                                    Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                                    txtRemarks.Text,
                                    Convert.ToInt16(objLogin_Information.LoginUserID),
                                    Convert.ToInt16(objLogin_Information.LoginUserID),
                                    (bool)ViewState["AutomaticNumberingSystem"],
                                    out varReceiveFInishedJobTransactionNumber,
                                    out varReceiveFInishedJobID,
                                    out varReceiveFInishedJobReferenceID,
                                    (Session["PP_TReceiveFinishedJob_Detail"] as DataSet));


                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control(true);
                                    Set_Operation_Button();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + varReceiveFInishedJobTransactionNumber;
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                }
                                else
                                {
                                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                            }
                        }
                        catch (Exception ex)

                        {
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
                    SearchResult = objWS_ProductionPlanning.PP_TReceiveFinishedJob_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtTransactionNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_TReceiveFinishedJob_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtTransactionNo.Text, Convert.ToDateTime(dtpTransactionDate.SelectedDate == null ? objLogin_Information.NullDate : dtpTransactionDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), txtRemarks.Text, out Sql_MyDataSet, out SQL_MyDataAdapter, Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate), Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate));
                }
                //$$$ If in search system found records

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_TReceiveFinishedJob_DataSet"] = Sql_MyDataSet;
                    Session["PP_TReceiveFinishedJob_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                ajxmngr.Alert(ex.Message);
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
            Clear_Page_Control(false);
            Set_Operation_Button();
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
                    Sql_MyDataSet = (DataSet)Session["PP_TReceiveFinishedJob_DataSet"];
                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows.Count;
                    int varDeletedReceiveFinishedJobID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ReceivedFinishJobID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful

                    if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob,
                     varDeletedReceiveFinishedJobID, varReferenceID, 0) == false)
                    {

                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter                    
                            varError_Number = objWS_ProductionPlanning.PP_TReceiveFinishedJob_Delete(varDeletedReceiveFinishedJobID, varReferenceID);
                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["PP_TReceiveFinishedJob_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString());
                                    Clear_Page_Control(false);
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
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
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
                }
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TReceiveFinishedJob_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_TReceiveFinishedJob_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control(true);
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

        #endregion

        //protected void cmbNumberingType_SelectedIndexChanged(object o, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        //{
        //    if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //    {
        //        DataRow My_DataRow;
        //        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, "", false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), cmbNumberingType.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue), 0);
        //        txtNumberingType.Text = My_DataRow["Description"].ToString();

        //        Set_Numbering_System_ViewState();
        //        txtNumberingType.Focus();
        //    }
        //    else
        //    {
        //        txtNumberingType.Text = "";
        //        cmbNumberingType.Focus();
        //    }
        //}

        #region cmbNumberingType_SelectedIndexChanged

        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {

            hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
            txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
            if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
        }

        #endregion

        protected void ClearReferenceDocumetnEntry()
        {
            txtRefDocNo.Text = "";
            hdfRefDocID.Value = "";
            hdfRefDocReferenceID.Value = "";
            hdfRefDocSoftwaresubComponentID.Value = "";
            hdfRefDocTransactionDate.Value = "";
            txtTrackingNo.Text = "";
            dtpDeliveryDate.SelectedDate = null;
            Session["PP_TReceiveFinishedJob_Detail"] = null;
            Session["PP_TReceiveFinishedJob_Detail_Original"] = "";
            BL_Common.Grid_Common_Function.Clear_Grid(grdReceiveFinishedJobDetail);
            grdReceiveFinishedJobDetail.DataSource = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet);
            grdReceiveFinishedJobDetail.DataBind();

        }

        #region  imgbtn Click Events....
        protected void imgbtnOrganizationUnitCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChange(sender, e);
        }
        protected void imgbtnRefDocNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNo_TextChange(sender, e);
        }
        protected void imgbtnTransactionNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTransactionNo_TextChange(sender, e);
        }
        protected void imgbtncourier_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIncomingCourierCode_TextChanged(sender, e);
        }
        protected void imgbtnTrackingNo_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTrackingNo_Click(sender, e);
        }
        protected void imgbtnCustomerOfficeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerOfficeCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }


        #endregion

        #region TextChange.........

        protected void txtCustomerOfficeCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfRefDocID.Value != "")
            {
                if (grdReceiveFinishedJobDetail.Items.Count > 0 && hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                    ViewState["ConfirmationPostBack_CustomerOffice"] = true;
                    return;
                }

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerOfficeCode.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info,
                objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID,
                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                0,
                "",
                txtCustomerOfficeCode.Text.Trim(),
                0,
                false,
                0,
                true);

                ViewState["ImageButtonClicked"] = false;
                hdfCustomerOfficeID.Value = My_DataRow["ID"].ToString();
                txtCustomerOfficeCode.Text = My_DataRow["Code"].ToString();
                txtCustomerOffice.Text = My_DataRow["Description"].ToString();
                if (My_DataRow["Description"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
            }
            ViewState["CustomerOfficeCode"] = txtCustomerOfficeCode.Text;
        }

        protected void txtOrganizationUnitCode_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (grdReceiveFinishedJobDetail.Items.Count > 0 && hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }

            if (hdfRefDocID.Value != "")
            {
                ClearReferenceDocumetnEntry();
            }
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text);

            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (short)objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(objLogin_Information.LoginCompanyID), "", txtOrganizationUnitCode.Text.Trim(), objLogin_Information.LoginFinancialYearID, 0, objLogin_Information.LoginOrganizationUnitID, 0, true);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            //hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingType.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else
            {
                cmbNumberingType.Items.Clear();
                txtNumberingType.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
        }
        protected void txtTransactionNo_TextChange(object sender, EventArgs e)
        {
            if ((txtTransactionNo.Text == "") && (hdfTransactionNo.Value != ""))
            {
                Clear_Page_Control(false);
                Set_Operation_Button();
            }
            else
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                DataRow My_DataRow;
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, txtTransactionNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionNo.ID, out My_DataRow);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtTransactionNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTransactionNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtTransactionNo.Text.Trim(), txtTrackingNo.Text.Trim(), 0, 0, 0, 0);

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    hdfTransactionNo.Value = My_DataRow["ID"].ToString();
                    txtTransactionNo.Text = My_DataRow["TransactionNumber"].ToString();
                    dtpTransactionDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    if (txtTransactionNo.Text != "")
                    {
                        if (dtpTransactionDate.SelectedDate != null)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemarks);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpTransactionDate);
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                    }
                }
            }
        }
        protected void txtRefDocNo_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (grdReceiveFinishedJobDetail.Items.Count > 0 && hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Error_Message.ShowConfirm((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_RefDocNo"] = true;
                return;
            }

            if ((txtRefDocNo.Text == "") && (hdfRefDocID.Value != ""))
            {
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNo.Text = "";
                txtTrackingNo.Text = "";
                dtpDeliveryDate.SelectedDate = null;
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                hdfGroupCustomerID.Value = "";
                hdfCustomerOfficeID.Value = "";
                txtCustomerOfficeCode.Text = "";
                txtCustomerOffice.Text = "";
                ViewState["RefDocID"] = "";
                ViewState["RefDocReferenceID"] = "";
            }
            else if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtRefDocNo.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(txtRefDocNo.ID.ToString()), out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNo.Text.ToString(), txtTrackingNo.Text, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, 0, 0, 1);
                ViewState["ImageButtonClicked"] = false;
                hdfRefDocID.Value = My_DataRow["ID"].ToString();
                hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                hdfRefDocSoftwaresubComponentID.Value = BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery.ToString();
                txtRefDocNo.Text = My_DataRow["TransactionNumber"].ToString();

                hdfIncomingCourierID.Value = My_DataRow["CourierID"].ToString();
                txtIncomingCourierCode.Text = My_DataRow["CourierCode"].ToString();
                txtIncomingCourier.Text = My_DataRow["Courier"].ToString();
                hdfGroupCustomerID.Value = My_DataRow["CustomerID"].ToString();
                //  txtCustomerCode.Text = My_DataRow["CustomerCode"].ToString();
                // txtCustomer.Text = My_DataRow["Customer"].ToString();

                if (My_DataRow["TransactionDate"].ToString() == "")
                {
                    dtpDeliveryDate.SelectedDate = null;
                }
                else
                {
                    dtpDeliveryDate.SelectedDate = Convert.ToDateTime(My_DataRow["TransactionDate"].ToString());
                }
                txtTrackingNo.Text = My_DataRow["TrackingNo"].ToString();

                ViewState["RefDocID"] = My_DataRow["ID"].ToString();
                ViewState["RefDocReferenceID"] = My_DataRow["ReferenceID"].ToString();
                ViewState["RefDocSoftwaresubComponentID"] = BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery;

                if (My_DataRow["ID"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
                else
                {
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomer.Text = "";
                    hdfGroupCustomerID.Value = "";
                    hdfCustomerOfficeID.Value = "";
                    txtCustomerOfficeCode.Text = "";
                    txtCustomerOffice.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

            ViewState["RefDocNo"] = txtRefDocNo.Text;
        }
        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdReceiveFinishedJobDetail_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, (sender as TextBox).Text.ToString(), "", BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), 1);
            (varGridEditableItem[pconst_grdReceiveFinishedJobDetail_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdReceiveFinishedJobDetail_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ReferenceID"].ToString();
            (varGridEditableItem[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["TransactionNumber"].ToString();


            ViewState["JobEntryID"] = My_DataRow["ID"].ToString();
            ViewState["JobEntryReferenceID"] = My_DataRow["ReferenceID"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;
        }
        protected void txtIncomingCourierCode_TextChanged(object sender, EventArgs e)
        {
            ((DataSet)Session["PP_TReceiveFinishedJob_Detail"]).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob].Rows.Clear();

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtIncomingCourierCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(txtIncomingCourierCode.ID.ToString()), out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfIncomingCourierID.Value = My_DataRow["ID"].ToString();
            txtIncomingCourierCode.Text = My_DataRow["Code"].ToString();
            txtIncomingCourier.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncomingCourierCode);
            }

        }
        protected void txtTrackingNo_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtTrackingNo.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(txtTrackingNo.ID.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtRefDocNo.Text.ToString(), txtTrackingNo.Text, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, 0, 0, 1);
            ViewState["ImageButtonClicked"] = false;
            txtTrackingNo.Text = My_DataRow["TrackingNo"].ToString();
            if (My_DataRow["TrackingNo"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
            }

        }

        #endregion

        //#region Grid Related Code....
        //protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        //{
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    try
        //    {
        //        if (e.Item is GridEditableItem && e.Item.IsInEditMode)
        //        {
        //            SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TReceiveFinishedJob_Detail"];
        //            DataRow DataSet_Row = null;
        //            string varCompulsary_Column_UniqueName;

        //            if (e.Item.OwnerTableView.IsItemInserted)
        //            {
        //                if (e.Item.OwnerGridID == grdReceiveFinishedJobDetail.ID)
        //                {
        //                    DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceiveFinishJobDetail].NewRow();
        //                }
        //            }
        //            else
        //            {
        //                if (e.Item.OwnerGridID == grdReceiveFinishedJobDetail.ID)
        //                {
        //                    DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceiveFinishJobDetail].Rows[e.Item.ItemIndex];
        //                }
        //            }

        //            BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

        //            if (varCompulsary_Column_UniqueName != "")
        //            {
        //                Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
        //                e.Canceled = true;
        //            }
        //            else
        //            {
        //                if (e.Canceled == false) ///New added @@@@@@@@
        //                {
        //                    if (e.Item.OwnerTableView.IsItemInserted)
        //                    {
        //                        if (e.Item.OwnerGridID == grdReceiveFinishedJobDetail.ID)
        //                        {
        //                            DataSet_Row[pconst_grdReceiveFinishedJobDetail_ColIndex_Delete] = false;
        //                            DataSet_Row[pconst_grdReceiveFinishedJobDetail_ReceivedFinishJobDetailID] = 0;
        //                            DataSet_Row[pconst_grdReceiveFinishedJobDetail_ReceivedFinishJobID] = Convert.ToInt32(ViewState["ReceiveFinishedJobID"]);
        //                            SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceiveFinishJobDetail].Rows.Add(DataSet_Row);
        //                        }
        //                        Session["PP_TReceiveFinishedJob_Detail"] = SQL_MyDataSet_Detail_Information;
        //                        grdReceiveFinishedJobDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceiveFinishJobDetail].Rows.Count;
        //                    }
        //                    else
        //                    {
        //                        if (e.Item.OwnerGridID == grdReceiveFinishedJobDetail.ID)
        //                        {
        //                            DataSet_Row[pconst_grdReceiveFinishedJobDetail_Edit] = true;
        //                        }
        //                        Session["PP_TReceiveFinishedJob_Detail"] = SQL_MyDataSet_Detail_Information;
        //                    }
        //                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdReceiveFinishedJobDetail.Items.Count + " );", true);
        //                }
        //            }
        //        }
        //        else if (e.CommandName == RadGrid.DeleteCommandName)
        //        {
        //            SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TReceiveFinishedJob_Detail"];
        //            if (e.Item.OwnerGridID == grdReceiveFinishedJobDetail.ID)
        //            {
        //                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceiveFinishJobDetail].Rows[(grdReceiveFinishedJobDetail.CurrentPageIndex * grdReceiveFinishedJobDetail.PageSize) + e.Item.ItemIndex][pconst_grdReceiveFinishedJobDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceiveFinishJobDetail].Rows[(grdReceiveFinishedJobDetail.CurrentPageIndex * grdReceiveFinishedJobDetail.PageSize) + e.Item.ItemIndex][pconst_grdReceiveFinishedJobDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TReceiveFinishJobDetail].Rows[(grdReceiveFinishedJobDetail.CurrentPageIndex * grdReceiveFinishedJobDetail.PageSize) + e.Item.ItemIndex][pconst_grdReceiveFinishedJobDetail_Delete].ToString()));
        //            }
        //            Session["PP_TReceiveFinishedJob_Detail"] = SQL_MyDataSet_Detail_Information;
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
        //private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        //{
        //    try
        //    {

        //        if (varColumnUniqueName == pconst_grdReceiveFinishedJobDetail_JobEntryNo)
        //        {
        //            ajxmngr.Alert((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());

        //            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdReceiveFinishedJobDetail, varItemIndex, pconst_grdReceiveFinishedJobDetail_JobEntryNo);
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

        //    }
        //}
        //#endregion


        #region Grid Processes..............

        protected void grdReceiveFinishedJobDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdReceiveFinishedJobDetail.DataSource = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TReceiveFinishedJob]; // as DataSet).Tables[pconstDataSet_Table_PP_TIssueJobForProcessingDetail];

            }
        }
        protected void grdReceiveFinishedJobDetail_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_ReceiveFinishedJob"] == true)
            {
                for (int i = 0; i < grdReceiveFinishedJobDetail.Items.Count; i++)
                {
                    grdReceiveFinishedJobDetail.Items[i].Edit = true;
                }
                grdReceiveFinishedJobDetail.Rebind();
                ViewState["SetReadOnlyColumn_ReceiveFinishedJob"] = false;
            }
            SetSelectColumn();
        }

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_TReceiveFinishedJob_Detail"] as DataSet;
            if (SQL_MyDataSet_Detail_Information != null)
            {
                for (int i = 0; i < grdReceiveFinishedJobDetail.MasterTableView.Items.Count; i++)
                {
                    (grdReceiveFinishedJobDetail.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdReceiveFinishedJobDetail.PageSize * grdReceiveFinishedJobDetail.CurrentPageIndex) + i][pconst_grdReceiveFinishedJobDetail_Select]);
                }
            }
        }

        protected void grdReceiveFinishedJobDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdReceiveFinishedJobDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdReceiveFinishedJobDetail, e);
            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //    GridEditableItem item = (GridEditableItem)e.Item;

            //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdReceiveFinishedJobDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox));
            //}

            //if (e.Item is GridCommandItem)
            //{
            //    hdfItemCommandLabelName.Value = pconst_grdReceiveFinishedJobDetail_JobEntryNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }
        protected void grdReceiveFinishedJobDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdReceiveFinishedJob_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdReceiveFinishedJobDetail.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, ((e.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceiveFinishedJobDetail_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceiveFinishedJobDetail.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdReceiveFinishedJobDetail.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, ((e.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdReceiveFinishedJobDetail_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdReceiveFinishedJobDetail.ID);
                }
            }
        }

        //protected void grdReceiveFinishedJobDetail_ItemCommand(object source, GridCommandEventArgs e)
        //{
        //    hdfSearchComponent.Value = "";

        //    if (
        //        (e.CommandName == RadGrid.PerformInsertCommandName)
        //        || (e.CommandName == RadGrid.DeleteCommandName)
        //       )
        //    {
        //        Update_Single_Row_In_Dataset(e);
        //    }
        //    else if (e.CommandName == RadGrid.RebindGridCommandName)
        //    {
        //        Session["PP_TReceiveFinishedJob_Detail"] = null;
        //        Session["PP_TReceiveFinishedJob_Detail"] = (Session["PP_TReceiveFinishedJob_Detail_Original"] as DataSet).Copy();
        //    }

        //    if (
        //            (e.CommandName == RadGrid.EditCommandName)
        //            || (e.CommandName == RadGrid.CancelCommandName)
        //            || (e.CommandName == RadGrid.UpdateCommandName)
        //            || (e.CommandName == RadGrid.InitInsertCommandName)
        //            || (e.CommandName == RadGrid.PerformInsertCommandName)
        //            || (e.CommandName == RadGrid.DeleteCommandName)
        //        )
        //    {
        //        ViewState["SetReadOnlyColumn_ReceiveFinishedJob"] = true;
        //        ViewState["Set_Edit_Delete_Column"] = true;

        //        if (e.CommandName == RadGrid.EditCommandName)
        //        {
        //            if (Convert.ToBoolean(ViewState["IsGetDetailClicked"]) == true)
        //            {
        //                ajxmngr.Alert((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
        //                //ajxmngr.Alert("You can not add record in readonly mode");
        //                e.Canceled = true;
        //            }

        //            if (e.Item.OwnerTableView.IsItemInserted == true)
        //            {
        //                e.Canceled = true;
        //            }
        //        }
        //        if (e.CommandName == RadGrid.InitInsertCommandName)
        //        {
        //            if (Convert.ToBoolean(ViewState["IsGetDetailClicked"]) == true)
        //            {
        //                ajxmngr.Alert((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
        //                //ajxmngr.Alert("You can not add record in readonly mode");
        //                e.Canceled = true;
        //            }
        //            else
        //            {
        //                if (hdfRefDocID.Value == "")
        //                {
        //                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
        //                    ajxmngr.Alert((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
        //                    e.Canceled = true;
        //                }
        //                else
        //                {
        //                    if (grdReceiveFinishedJobDetail.EditItems.Count != 0 || grdReceiveFinishedJobDetail.MasterTableView.IsItemInserted == true)
        //                    {
        //                        e.Canceled = true;
        //                    }
        //                }
        //            }
        //        }

        //        //if (e.CommandName == RadGrid.EditCommandName)
        //        //{
        //        //    ViewState["RefDocReferenceID"] = grdReceiveFinishedJobDetail.Items[e.Item.ItemIndex][pconst_grdReceiveFinishedJobDetail_JobEntryReferenceID].Text;
        //        //    ViewState["RefDocID"] = grdReceiveFinishedJobDetail.Items[e.Item.ItemIndex][pconst_grdReceiveFinishedJobDetail_JobEntryID].Text;


        //        //    if (e.Item.OwnerTableView.IsItemInserted == true)
        //        //    {
        //        //        e.Canceled = true;
        //        //    }
        //        //}

        //        //if (e.CommandName == RadGrid.InitInsertCommandName)
        //        //{
        //        //    if ((grdReceiveFinishedJobDetail.EditItems.Count != 0) || (grdReceiveFinishedJobDetail.MasterTableView.IsItemInserted == true))
        //        //    {
        //        //        e.Canceled = true;
        //        //    }
        //        //    else
        //        //    {
        //        //        grdReceiveFinishedJobDetail.Rebind();
        //        //    }

        //        //}
        //    }

        //}


        protected void grdReceiveFinishedJobDetail_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            Update_Into_Detail_DataSet();
        }

        protected void grdReceiveFinishedJobDetail_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                if (Session["PP_TReceiveFinishedJob_Detail"] != null)
                {
                    foreach (DataRow row in (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdReceiveFinishedJobDetail_Select] = true;
                    }

                }
                foreach (GridDataItem dataItem in grdReceiveFinishedJobDetail.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                if (Session["PP_TReceiveFinishedJob_Detail"] != null)
                {
                    foreach (DataRow row in (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Rows)
                    {
                        row[pconst_grdReceiveFinishedJobDetail_Select] = false;
                    }
                }

                foreach (GridDataItem dataItem in grdReceiveFinishedJobDetail.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
            Update_Into_Detail_DataSet();
        }

        //protected void grdReceiveFinishedJobDetail_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        //{
        //    if ((grdReceiveFinishedJobDetail.EditItems.Count != 0) || (grdReceiveFinishedJobDetail.MasterTableView.IsItemInserted == true))
        //    {
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
        //        e.Canceled = true;
        //        return;
        //    }
        //    ViewState["SetReadOnlyColumn_ReceiveFinishedJob"] = true;
        //    grdReceiveFinishedJobDetail.Rebind();
        //}

        protected void grdReceiveFinishedJobDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdReceiveFinishedJobDetail.Rebind();
            ViewState["SetReadOnlyColumn_ReceiveFinishedJob"] = true;
        }

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceiveFinishedJob_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox), e);
                    }
                }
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

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });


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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfRefDocID.Value = "";
                                txtRefDocNo.Text = "";

                                hdfCustomerID.Value = "";
                                txtCustomerCode.Text = "";
                                txtCustomer.Text = "";
                                hdfGroupCustomerID.Value = "";
                                hdfCustomerOfficeID.Value = "";
                                txtCustomerOfficeCode.Text = "";
                                txtCustomerOffice.Text = "";

                                Set_Grid_Value_From_DataSet(0, false, false);
                                txtOrganizationUnitCode_TextChange(sender, e);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID.ToString(), false);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtOrganizationUnitCode.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_OU"] = false;
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                hdfCustomerID.Value = "";
                                txtCustomerCode.Text = "";
                                txtCustomer.Text = "";
                                hdfGroupCustomerID.Value = "";
                                hdfCustomerOfficeID.Value = "";
                                txtCustomerOfficeCode.Text = "";
                                txtCustomerOffice.Text = "";
                                Set_Grid_Value_From_DataSet(0, false, false);
                                txtRefDocNo_TextChange(sender, e);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID.ToString(), false);
                            }
                            else
                            {
                                txtRefDocNo.Text = ViewState["RefDocNo"].ToString();
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtRefDocNo.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                        }
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_CustomerOffice"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, false, false);
                                txtCustomerOfficeCode_TextChanged(sender, e);
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID.ToString(), false);
                            }
                            else
                            {
                                txtCustomerOfficeCode.Text = ViewState["CustomerOfficeCode"].ToString();
                            }
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, txtCustomerOfficeCode.ID.ToString(), false);
                            ViewState["ConfirmationPostBack_CustomerOffice"] = false;
                        }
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                    Set_Numbering_System_ViewState();
                                                }
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType_);
                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                txtNumberingType.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNumberingType);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerOfficeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerOfficeID);
                                            varControlArrayList.Add(txtCustomerOfficeCode);
                                            varControlArrayList.Add(txtCustomerOffice);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerOfficeID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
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
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    if (cmbNumberingType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                                    {
                                                        hdfNumberingTypeID.Value = cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue;
                                                        txtNumberingType.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
                                                        Set_Numbering_System_ViewState();
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
                                                    }
                                                    else
                                                    {
                                                        cmbNumberingType.Items.Clear();
                                                        txtNumberingType.Text = "";
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                    }
                                                }
                                                else
                                                {
                                                    cmbNumberingType.Items.Clear();
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }

                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceiveFinishedJob:
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTransactionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfTransactionNo);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtTransactionNo);
                                            varControlArrayList.Add(dtpTransactionDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                            if (txtTransactionNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtIncomingCourierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfIncomingCourierID);
                                            varControlArrayList.Add(txtIncomingCourierCode);
                                            varControlArrayList.Add(txtIncomingCourier);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtIncomingCourierCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncomingCourierCode);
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
                                            varControlArrayList.Add(hdfCustomerOfficeID);
                                            varControlArrayList.Add(txtCustomerOfficeCode);
                                            varControlArrayList.Add(txtCustomerOffice);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                            if (txtCustomerCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOffice);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTransactionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfTransactionNo);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtTransactionNo);
                                            varControlArrayList.Add(dtpTransactionDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                            if (txtTransactionNo.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTransactionNo);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtRefDocNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNo);
                                            varControlArrayList.Add(dtpDeliveryDate);
                                            varControlArrayList.Add(txtTrackingNo);
                                            varControlArrayList.Add(hdfGroupCustomerID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(null);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                            if (txtRefDocNo.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                            }
                                            else
                                            {
                                                hdfCustomerID.Value = "";
                                                txtCustomerCode.Text = "";
                                                txtCustomer.Text = "";
                                                hdfGroupCustomerID.Value = "";
                                                hdfGroupCustomerID.Value = "";
                                                hdfCustomerOfficeID.Value = "";
                                                txtCustomerOfficeCode.Text = "";
                                                txtCustomerOffice.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtTrackingNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtTrackingNo);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            if (txtTrackingNo.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetdetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
                                            }
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdReceiveFinishedJobDetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdReceiveFinishedJob_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdReceiveFinishedJobDetail_JobEntryNo)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_JobEntryNo].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdReceiveFinishedJobDetail_RefDocDetailID].Controls[0] as RadNumericTextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    Session["grdReceiveFinishedJob_Row"] = null;
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdReceiveFinishedJob_Row"] = null;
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

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>


        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, true, true, 0, Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value));
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();
                hdfCustomerOfficeID.Value = My_DataRow["BranchID"].ToString();
                txtCustomerOfficeCode.Text = My_DataRow["BranchCode"].ToString();
                txtCustomerOffice.Text = My_DataRow["Branch"].ToString();
                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["PP_TReceiveFinishedJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }

        protected void txtImpressionNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (txtRefDocNo.Text.Trim() == "")
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert("Please provide Ref.doc.no.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNo);
                return;
            }
            DataRow[] drExisting = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Select("JobEntryNo = '" + txtImpressionNo.Text.Trim() + "'");
            if (drExisting.Length > 0)
            {
                txtImpressionNo.Text = "";
                ajxmngr.Alert("Provided Impression no. already exists.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                return;
            }
            else
            {

                if (txtImpressionNo.Text != "")
                {
                    string CaseNotAvailable = "";

                    DataSet ds = new DataSet();
                    DataRow dr = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].NewRow();

                    ds = new BL_Common.Form_Common_Method().Get_Accept_FinishedJob(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        (txtRefDocNo.Text.Trim() == "" ? "" : txtRefDocNo.Text.Trim()),
                        (txtImpressionNo.Text.Trim() == "" ? "" : txtImpressionNo.Text.Trim()),
                        //Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 
                        out CaseNotAvailable);                     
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
                            dr["JobEntryNo"] = txtImpressionNo.Text.Trim();
                            dr["Select"] = true;                           
                            dr["ReceivedFinishJobDetailID"] = ds.Tables[0].Rows[0]["ReceivedFinishJobDetailID"].ToString();
                            dr["ReferenceID"] = ds.Tables[0].Rows[0]["ReferenceID"].ToString();
                            dr["ReceivedFinishJobID"] = ds.Tables[0].Rows[0]["ReceivedFinishJobID"].ToString();
                            dr["RefDocSoftwareSubComponentID"] = ds.Tables[0].Rows[0]["RefDocSoftwareSubComponentID"].ToString();
                            dr["RefDocDetailID"] = ds.Tables[0].Rows[0]["RefDocDetailID"].ToString();
                            dr["RefDocReferenceID"] = ds.Tables[0].Rows[0]["RefDocReferenceID"].ToString();
                            dr["JobEntryID"] = ds.Tables[0].Rows[0]["JobEntryID"].ToString();
                            dr["JobEntryReferenceID"] = ds.Tables[0].Rows[0]["JobEntryReferenceID"].ToString();                            
                            txtImpressionNo.Text = ds.Tables[0].Rows[0]["JobEntryNo"].ToString();
                            
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                            ViewState["SetReadOnlyColumn_ReceiveFinishedJob"] = true;
                            (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Rows.Add(dr);
                            lblRecordCount.Visible = true;
                            lblRecordCount.Text = "No of Record(s) : " + (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Rows.Count;  
                            grdReceiveFinishedJobDetail.DataSource = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet);
                            grdReceiveFinishedJobDetail.VirtualItemCount = (Session["PP_TReceiveFinishedJob_Detail"] as DataSet).Tables[0].Rows.Count;
                            grdReceiveFinishedJobDetail.Rebind();
                        }
                        txtImpressionNo.Text = "";
                    }
                }
            }
        }
    }
}
