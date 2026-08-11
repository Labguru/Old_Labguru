using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_CollectionJobRegister : System.Web.UI.Page
    {
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PG_RPT_PP_CollectionJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PG_RPT_PP_CollectionJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                //hdfCourierIDrqfvOrganizationUnit.ErrorMessage = (Session["PG_RPT_PP_CollectionJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceivingMode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReceivingMode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGroupBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_GroupBy, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CollectionJob_Reg, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrderBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Orderby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CollectionJob_Reg, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Set_Duration_Information

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));

                optCustomRange.Checked = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = varStartDate;
                dtpEndingDate.SelectedDate = varEndDate;

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;
                }
            }
            if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                hdfBranchID.Value = "";
                hdfCourierID.Value = "";
                hdfEmployeeID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDiscription.Text = "";
                txtBranchcode.Text = "";
                txtBranchDescription.Text = "";
                txtCustomerCode.Text = "";
                txtCustomerDiscription.Text = "";
                txtCourierCode.Text = "";
                txtCourierDescription.Text = "";
                txtEmployeeCode.Text = "";
                txtEmployeeDescription.Text = "";
                txtTrackingNo.Text = "";
                txtFromtransactionNo.Text = "";
                txtTotransactionNo.Text = "";
                cmbGroupBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbOrderBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbReceivingMode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                Set_Duration_Information(true);

                txtCourierCode.Enabled = false;
                imgbtnCourierCode.Enabled = false;
                txtEmployeeCode.Enabled = false;
                imgbtnEmployeeCode.Enabled = false;

                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    hdfOrganizationUnit.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if ((cmbOrderBy.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (cmbGroupBy.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    ajxmngr.Alert((Session["PG_RPT_PP_CollectionJob_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderBy);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Common_Report.Report_Selection_Date_Validation(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0],
                     Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployeeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCourierCode, txtCourierCode.ID, imgbtnCourierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBranchcode, txtBranchcode.ID, imgbtnBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, txtFromtransactionNo, txtFromtransactionNo.ID, imgbtnFromtransactionNo.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, txtTotransactionNo, txtTotransactionNo.ID, imgbtnTotransactionNo.ID, "", 0, "");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CollectionJob_Reg, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PG_RPT_PP_CollectionJob_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();


                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Duration_Information(true);

                    txtCourierCode.Enabled = false;
                    imgbtnCourierCode.Enabled = false;
                    txtEmployeeCode.Enabled = false;
                    imgbtnEmployeeCode.Enabled = false;

                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                        txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                        hdfOrganizationUnit.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                        txtOrganizationUnitCode.ReadOnly = true;
                        imgbtnOrganizationUnit.Enabled = false;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        // rpt y
                        //qry Y

                        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        ReportDocument myReportDocument = new ReportDocument();
                        myReportDocument.Load(Server.MapPath("rpt_pp_CollectingRowJob_Register.rpt"));
                        if (objWS_ProductionPlanning.Show_RPT_PP_CollectionJobRegister(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CollectionJob_Reg, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCourierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCourierID.Value), Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), Convert.ToByte(cmbReceivingMode.SelectedValue), txtTrackingNo.Text, Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value), txtFromtransactionNo.Text, txtTotransactionNo.Text, Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate), txtOrganizationUnit.Text, txtCourierDescription.Text, cmbReceivingMode.Text, txtEmployeeDescription.Text, txtCustomerDiscription.Text, txtTrackingNo.Text, txtBranchDescription.Text, Convert.ToByte(cmbGroupBy.SelectedValue), Convert.ToByte(cmbOrderBy.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return;
                        }
                    }
                    catch(Exception ex)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                        ajxmngr.Alert(ex.Message + "\n InnerException : " + ex.InnerException + "\n Source : " + ex.Source + "\n StackTrace : " + ex.StackTrace + "\n TargetSite : " + ex.TargetSite);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        protected void cmbReceivingMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbReceivingMode.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)
            {
                txtCourierCode.Enabled = true;
                imgbtnCourierCode.Enabled = true;
                txtTrackingNo.Enabled = true;
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployeeDescription.Text = "";
                txtEmployeeCode.Enabled = false;
                imgbtnEmployeeCode.Enabled = false;
            }
            else if (Convert.ToByte(cmbReceivingMode.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)
            {
                txtCourierCode.Enabled = false;
                imgbtnCourierCode.Enabled = false;
                hdfCourierID.Value = "";
                txtCourierCode.Text = "";
                txtCourierDescription.Text = "";
                txtTrackingNo.Text = "";
                txtEmployeeCode.Enabled = true;
                imgbtnEmployeeCode.Enabled = true;
            }
            else
            {
                txtCourierCode.Enabled = false;
                imgbtnCourierCode.Enabled = false;
                hdfCourierID.Value = "";
                txtCourierCode.Text = "";
                txtCourierDescription.Text = "";
                txtTrackingNo.Text = "";
                txtEmployeeCode.Enabled = false;
                imgbtnEmployeeCode.Enabled = false;
                hdfEmployeeID.Value = "";
                txtEmployeeCode.Text = "";
                txtEmployeeDescription.Text = "";
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchcode);
        }

        protected void cmbGroupBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbGroupBy.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                cmbOrderBy.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Auto_Common_OrderBy.Ascending)).ToString();
            }
            else
            {
                cmbOrderBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        protected void txtOrganizationunitcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnit.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDiscription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceivingMode);
            }
        }

        protected void txtBranchcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtBranchcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBranchcode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtBranchcode.Text.Trim(), 0, false, 0, true);
            ViewState["ImageButtonClicked"] = false;
            hdfBranchID.Value = My_DataRow["ID"].ToString();
            txtBranchcode.Text = My_DataRow["Code"].ToString();
            txtBranchDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchcode);
            }
            else
            {
                if (Convert.ToByte(cmbReceivingMode.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
                }
                else if (Convert.ToByte(cmbReceivingMode.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromtransactionNo);
                }
            }
        }
        protected void txtCourierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtCourierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCourierCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCourierID.Value = My_DataRow["ID"].ToString();
            txtCourierCode.Text = My_DataRow["Code"].ToString();
            txtCourierDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTrackingNo);
            }
        }
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployeeDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromtransactionNo);
            }
        }

        //protected void txtFromtransactionNo_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, txtFromtransactionNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtFromtransactionNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtFromtransactionNo.Text, objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, "");
        //    ViewState["ImageButtonClicked"] = false;
        //    if (My_DataRow["TransactionNumber"].ToString() != "")
        //    {
        //        txtFromtransactionNo.Text = My_DataRow["TransactionNumber"].ToString();
        //    }
        //    if (txtFromtransactionNo.Text != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotransactionNo);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromtransactionNo);
        //    }
        //}

        //protected void txtTotransactionNo_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, txtTotransactionNo.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTotransactionNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtTotransactionNo.Text, objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, "");
        //    ViewState["ImageButtonClicked"] = false;
        //    if (My_DataRow["TransactionNumber"].ToString() != "")
        //    {
        //        txtTotransactionNo.Text = My_DataRow["TransactionNumber"].ToString();
        //    }
        //    if (txtTotransactionNo.Text != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGroupBy);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotransactionNo);
        //    }
        //}

        protected void imbbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnCourierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCourierCode_TextChanged(sender, e);
        }
        //protected void imgbtnFromTransactionNo_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtFromtransactionNo_TextChanged(sender, e);
        //}
        //protected void imgbtnToTransactionNo_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtTotransactionNo_TextChanged(sender, e);
        //}
        protected void imgbtnBranchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBranchcode_TextChanged(sender, e);
        }
        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationunitcode_TextChanged(sender, e);
        }
        protected void imgbtnEmployeeCode_Click(object sender, EventArgs e)
        {

            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            if (varSearchComponent.Length > 1)
            {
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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobInquiry);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {

                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnit);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (hdfOrganizationUnit.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }

                                            }
                                        }
                                        break;
                                    //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TReceivingRowJob:
                                    //    {

                                    //        if (varSearchComponent[2].ToString() == txtFromtransactionNo.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(txtFromtransactionNo);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                    //            if (txtFromtransactionNo.Text != "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotransactionNo);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromtransactionNo);
                                    //            }

                                    //        }
                                    //        if (varSearchComponent[2].ToString() == txtTotransactionNo.ID.ToString())
                                    //        {
                                    //            varControlArrayList.Add(txtTotransactionNo);
                                    //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                    //            if (txtTotransactionNo.Text != "")
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGroupBy);
                                    //            }
                                    //            else
                                    //            {
                                    //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTotransactionNo);
                                    //            }

                                    //        }
                                    //    }
                                    //    break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                        {

                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDiscription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (hdfCustomerID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceivingMode);
                                                }
                                            }

                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                        {
                                            if (varSearchComponent[2].ToString() == txtBranchcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBranchID);
                                                varControlArrayList.Add(txtBranchcode);
                                                varControlArrayList.Add(txtBranchDescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfBranchID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchcode);
                                                }
                                                else
                                                {
                                                    if (Convert.ToByte(cmbReceivingMode.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.Courier)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCourierCode);
                                                    }
                                                    else if (Convert.ToByte(cmbReceivingMode.SelectedValue) == (byte)BL_Common.Common.Enum_Auto_PP_ReceivingMode.DeliveryBoy)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromtransactionNo);
                                                    }
                                                }

                                            }
                                            break;
                                        }
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                        {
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                        {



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
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromtransactionNo);
                                                }
                                            }


                                        }
                                        break;

                                }
                            }
                        }
                        break;
                }
            }

            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";

        }
    }
}
