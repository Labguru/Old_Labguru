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

namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_CustomerInvoiceRegister : System.Web.UI.Page
    {
        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvGroup.ErrorMessage = (Session["RPT_PP_CutomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //$$$ If code generation setting is automatic.

                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RPT_PP_CutomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RPT_PP_CutomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGroupBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_GroupBy, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerInvoiceRegister, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrderBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Orderby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerInvoiceRegister, objLogin_Information.LoginLanguageID, true);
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
                txtCustomerOfficeCode.Text = "";
                txtCustomerOffice.Text = "";
                hdfCustomerOfficeID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfCustomerID.Value = "";
                chkConsolidated.Checked = false;
                hdfDoctor.Value = "";
                txtDoctor.Text = "";
                txtFromImpressionNoCode.Text = "";
                hdfFromImpressionNoID.Value = "";
                txtToImpressionNoCode.Text = "";
                hdfToImpressionNoID.Value = "";

                Set_Duration_Information(true);

                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    hdfOrganizationUnit.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                {
                    SetLoginProprties();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromImpressionNoCode);
                }
                (Session["grdInvoiceDetail"] as DataSet).Tables[0].Rows.Clear();
                grdInvoiceDetail.DataSource = (Session["grdInvoiceDetail"] as DataSet);
                grdInvoiceDetail.VirtualItemCount = (Session["grdInvoiceDetail"] as DataSet).Tables[0].Rows.Count;
                grdInvoiceDetail.DataBind();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(int a)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (a != 1)
                {
                    if ((cmbOrderBy.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (cmbGroupBy.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        ajxmngr.Alert((Session["RPT_PP_CutomerInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderBy);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                //if (BL_Common.Common_Report.Report_Selection_Date_Validation(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0],
                //     Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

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
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode, txtProductCode.ID, imgbtnProduct.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, txtDesignCode, txtDesignCode.ID, imgbtnDesign.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode, txtCustomerOfficeCode.ID, imgbtnCustomerOfficeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtFromImpressionNoCode, txtFromImpressionNoCode.ID, imgbtnFromImpressionNoCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtToImpressionNoCode, txtToImpressionNoCode.ID, imgbtnToImpressionNoCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganitzationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtDoctor, txtDoctor.ID, imgbtndoctor.ID, "", 0, "");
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerInvoiceRegister, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RPT_PP_CutomerInvoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Duration_Information(true);
                    optInvoiceReg.Checked = true;

                    cmbGroupBy.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerInvoiceRegister, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_GroupBy);
                    cmbOrderBy.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerInvoiceRegister, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Orderby);
                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                        txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                        hdfOrganizationUnit.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                        txtOrganizationUnitCode.ReadOnly = true;
                        imgbtnOrganitzationUnitCode.Enabled = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
                    {
                        SetLoginProprties();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromImpressionNoCode);
                        btnGetDetails.Visible = true;
                        btnPrintConsolidatedReport.Visible = true;
                        pnlInvoiceDetail.Visible = true;
                        btnPrint.Visible = false;

                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                        SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInvoiceDetail);
                        grdInvoiceDetail.DataSource = SQL_MyDataSet_Detail_Information;
                        grdInvoiceDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                        grdInvoiceDetail.DataBind();
                        Session["grdInvoiceDetail"] = SQL_MyDataSet_Detail_Information;
                        groupBy.Visible = false;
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

        private void SetLoginProprties()
        {
            btnPrint.Text = "View";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            pnlCustomerInvoiceRegister_Option.Visible = false;
            pnlCustomerInvoiceRegister_OU.Visible = false;
            pnlCustomerInvoiceRegister_Impression.Visible = false;
            pnlDuration.Visible = false;
            optCustomRange.Checked = true;
            chkViewallsisternconcern.Visible = false;
            Set_Duration_Information(false);

            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Customer_Login)
            {
                txtCustomerCode.Text = objLogin_Information.LoginCustomerCode;
                txtCustomerDescription.Text = objLogin_Information.LoginCustomer;
                hdfCustomerID.Value = objLogin_Information.LoginCustomerID.ToString();
                lblScreenInformation.Text = "STATEMENT FOR " + objLogin_Information.LoginCustomer.ToUpper();
            }
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Branch_Login)
            {
                txtCustomerCode.Text = objLogin_Information.LoginCustomerCode;
                txtCustomerDescription.Text = objLogin_Information.LoginCustomer;
                hdfCustomerID.Value = objLogin_Information.LoginCustomerID.ToString();
                hdfCustomerOfficeID.Value = objLogin_Information.LoginBranchID.ToString();
                txtCustomerOfficeCode.Text = objLogin_Information.LoginBranchCode;
                txtCustomerOffice.Text = objLogin_Information.LoginBranch;
                pnlCustomerInvoiceRegister_Office.Visible = false;
                lblScreenInformation.Text = "STATEMENT FOR " + objLogin_Information.LoginCustomer.ToUpper() + " , " + objLogin_Information.LoginBranchCode + " LOCATION ";
                foreach (RadComboBoxItem itm in cmbGroupBy.Items)
                {
                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_GroupBy.Office).ToString())
                    {
                        itm.Visible = false;
                    }
                }
            }
            if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Doctor_Login)
            {
                txtCustomerCode.Text = objLogin_Information.LoginCustomerCode;
                txtCustomerDescription.Text = objLogin_Information.LoginCustomer;
                hdfCustomerID.Value = objLogin_Information.LoginCustomerID.ToString();


                hdfCustomerOfficeID.Value = objLogin_Information.LoginBranchID.ToString();
                txtCustomerOfficeCode.Text = objLogin_Information.LoginBranchCode;
                txtCustomerOffice.Text = objLogin_Information.LoginBranch;

                hdfDoctor.Value = objLogin_Information.LoginDoctorID.ToString();
                txtDoctor.Text = objLogin_Information.LoginDoctor;
                pnlCustomerInvoiceRegister_Office.Visible = false;
                pnlCustomerInvoiceRegister_Doctor.Visible = false;
                lblScreenInformation.Text = "STATEMENT FOR " + objLogin_Information.LoginCustomer.ToUpper() + " , " + objLogin_Information.LoginBranchCode + " LOCATION  (" + objLogin_Information.LoginDoctor + ")";
                foreach (RadComboBoxItem itm in cmbGroupBy.Items)
                {
                    if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_GroupBy.Office).ToString())
                    {
                        itm.Visible = false;
                    }
                    else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_GroupBy.Doctor).ToString())
                    {
                        itm.Visible = false;
                    }
                }
            }
        }


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (chkConsolidated.Checked == false)
            {
                if (optInvoiceReg.Checked == true)
                {

                    if (Saving_Validation(0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        try
                        {
                            if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                            {
                                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                ReportDocument myReportDocument = new ReportDocument();
                                myReportDocument.Load(Server.MapPath("rpt_pp_CustomerInvoice_Register.rpt"));
                                if (objWS_ProductionPlanning.Show_RPT_PP_Customer_Invoice_Register(Session, this, myReportDocument,
                                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobProcessRegister,
                                    objLogin_Information.OrganizationLanguageID,
                                    objLogin_Information.LoginLanguageID,
                                    objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                                    objLogin_Information.LoginUserID,
                                    objLogin_Information.LoginReferenceID,
                                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                    Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                                    txtFromImpressionNoCode.Text,
                                    txtToImpressionNoCode.Text,
                                    Convert.ToDateTime(dtpStartingDate.SelectedDate),
                                    Convert.ToDateTime(dtpEndingDate.SelectedDate),
                                    chkViewallsisternconcern.Checked,
                                    txtDoctor.Text,
                                    txtCustomerDescription.Text,
                                    txtCustomerOffice.Text,
                                    Convert.ToByte(cmbGroupBy.SelectedValue),
                                    Convert.ToByte(cmbOrderBy.SelectedValue),
                                    Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return;
                                }
                            }
                            else
                            {



                                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                ReportDocument myReportDocument = new ReportDocument();
                                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceStatement_Portal.rpt"));
                                if (objWS_ProductionPlanning.Show_RPT_PP_TInvoiceStatement_Portal(Session, this, myReportDocument,
                                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobProcessRegister,
                                    objLogin_Information.OrganizationLanguageID,
                                    objLogin_Information.LoginLanguageID,
                                    objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                                    objLogin_Information.LoginUserID,
                                    objLogin_Information.LoginReferenceID,
                                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                    Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                                    txtFromImpressionNoCode.Text,
                                    txtToImpressionNoCode.Text,
                                    Convert.ToDateTime(dtpStartingDate.SelectedDate),
                                    Convert.ToDateTime(dtpEndingDate.SelectedDate),
                                    chkViewallsisternconcern.Checked,
                                    txtDoctor.Text,
                                    txtCustomerDescription.Text,
                                    txtCustomerOffice.Text,
                                    Convert.ToByte(cmbGroupBy.SelectedValue),
                                    Convert.ToByte(cmbOrderBy.SelectedValue),
                                    Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString() + "/n" + ex.Message);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                    }
                }
                if (optInvoiceSummary.Checked == true)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {

                        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


                        ReportDocument myReportDocument = new ReportDocument();
                        myReportDocument.Load(Server.MapPath("rpt_pp_Customer_Invoice_Summary.rpt"));
                        if (objWS_ProductionPlanning.Show_RPT_PP_Customer_Invoice_Summary(Session, this, myReportDocument,
                            objLogin_Information.OrganizationLanguageID,
                            objLogin_Information.LoginLanguageID,
                            objLogin_Information.LoginRoleTypeID,
                            Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                            objLogin_Information.LoginUserID,
                            objLogin_Information.LoginReferenceID,
                            Convert.ToDateTime(dtpStartingDate.SelectedDate),
                            Convert.ToDateTime(dtpEndingDate.SelectedDate),
                              Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                                Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                                txtFromImpressionNoCode.Text,
                                txtToImpressionNoCode.Text,
                                Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value)
                            ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return;
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }

                }
            }
            else
            {
                if (Saving_Validation(1) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


                        ReportDocument myReportDocument = new ReportDocument();
                        myReportDocument.Load(Server.MapPath("rpt_pp_CustomerInvoiceStatement_Consolidated.rpt"));
                        if (objWS_ProductionPlanning.RPT_PP_Customer_ConsolidatedStatement(Session, this, myReportDocument,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginReferenceID,
                        Convert.ToDateTime(dtpStartingDate.SelectedDate),
                        Convert.ToDateTime(dtpEndingDate.SelectedDate),
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                        txtFromImpressionNoCode.Text,
                        txtToImpressionNoCode.Text,
                        Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value)
                        ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            return;
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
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
        protected void optInvoiceSummary_CheckedChanged(object sender, EventArgs e)
        {
            if (optInvoiceSummary.Checked == true)
            {
                optInvoiceSummary.Enabled = true;

                //hdfCustomerID.Value = "";
                //txtCustomerCode.Enabled = false;
                //txtCustomerCode.Text = "";
                //txtCustomerDescription.Text = "";

                //hdfDoctor.Value = "";
                //txtDoctor.Enabled = false;
                //txtDoctor.Text = "";

                //hdfCustomerOfficeID.Value = "";
                //txtCustomerOfficeCode.Enabled = false;
                //txtCustomerOfficeCode.Text = "";
                //txtCustomerOffice.Text = "";

                //hdfFromImpressionNoID.Value = "";
                //txtFromImpressionNoCode.Text = "";
                //txtFromImpressionNoCode.Enabled = false;

                //hdfOrganizationUnit.Value = "";
                //txtOrganizationUnitCode.Text = "";
                //txtOrganizationUnitCode.Enabled = false;
                //txtOrganizationUnit.Text = "";

                //hdfToImpressionNoID.Value = "";
                //txtToImpressionNoCode.Enabled = false;
                //txtToImpressionNoCode.Text = "";

                //cmbGroupBy.SelectedValue = Convert.ToString(BL_Common.Common.Const_Zero_Value_In_String_DataType);
                //cmbGroupBy.Enabled = false;
                //cmbOrderBy.SelectedValue = Convert.ToString(BL_Common.Common.Const_Zero_Value_In_String_DataType);
                //cmbOrderBy.Enabled = false;

                optInvoiceReg.Checked = false;
                //chkViewallsisternconcern.Checked = false;
                //chkViewallsisternconcern.Enabled = false;
                //imgbtnCustomerCode.Enabled = false;
                //imgbtnCustomerOfficeCode.Enabled = false;
                //imgbtnFromImpressionNoCode.Enabled = false;
                //imgbtnOrganitzationUnitCode.Enabled = false;
                //imgbtnToImpressionNoCode.Enabled = false;
                //imgbtndoctor.Enabled = false;
                //rqfvGroup.Enabled = false;
            }
        }

        protected void optInvoiceReg_CheckedChanged(object sender, EventArgs e)
        {
            if (optInvoiceSummary.Checked == true)
            {
                optInvoiceReg.Enabled = true;

                //txtCustomerCode.Enabled = true;

                //txtCustomerOfficeCode.Enabled = true;

                //txtFromImpressionNoCode.Enabled = true;

                //txtOrganizationUnitCode.Enabled = true;

                //txtToImpressionNoCode.Enabled = true;
                //txtDoctor.Enabled = true;
                //chkViewallsisternconcern.Enabled = true;
                //cmbGroupBy.Enabled = true;
                //cmbOrderBy.Enabled = true;
                optInvoiceSummary.Checked = false;
                //imgbtnCustomerCode.Enabled = true;
                //imgbtnCustomerOfficeCode.Enabled = true;
                //imgbtnFromImpressionNoCode.Enabled = true;
                //imgbtnOrganitzationUnitCode.Enabled = true;
                //imgbtnToImpressionNoCode.Enabled = true;
                //imgbtndoctor.Enabled = true;
                //rqfvGroup.Enabled = true;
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

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            // Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0);

            ViewState["ImageButtonClicked"] = false;
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomerDescription.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
        }
        protected void txtCustomerOfficeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerOfficeCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerOfficeCode.Text.Trim(), 0, false, 0, true);
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch, txtCustomerOfficeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerOfficeCode.ID, out My_DataRow,
             objLogin_Information.LoginCustomerID, objLogin_Information.LoginUserID, 0, txtCustomerOfficeCode.Text.Trim());
            }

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
            }
        }


        protected void txtDoctor_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctor.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctor.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), "", txtDoctor.Text.Trim(), true);
            }
            else
            {

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch_Doctor, txtDoctor.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctor.ID, out My_DataRow,
                objLogin_Information.LoginCustomerID,
                objLogin_Information.LoginUserID,
                Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                txtDoctor.Text.Trim());
            }
            ViewState["ImageButtonClicked"] = false;

            hdfDoctor.Value = My_DataRow["ID"].ToString();
            txtDoctor.Text = My_DataRow["Description"].ToString();
            if (hdfDoctor.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGroupBy);
            }

        }


        protected void txtFromImpressionNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
            {
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtFromImpressionNoCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtFromImpressionNoCode.ID, out My_DataRow,
                //BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                //objLogin_Information.OrganizationLanguageID,
                //objLogin_Information.LoginLanguageID,
                //objLogin_Information.LoginUserID,
                //objLogin_Information.LoginRoleTypeID,
                //0,
                //objLogin_Information.LoginReferenceID,
                //Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                //0, 0,
                //txtFromImpressionNoCode.Text,
                //objLogin_Information.NullDate,
                //"",
                //objLogin_Information.NullDate,
                //"",
                //objLogin_Information.NullDate,
                //Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                //0,
                //Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                //Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value), 
                //0,
                //"", 0,
                //"", 0, 0, 0
                //);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient,
               txtFromImpressionNoCode.Text.Trim(),
               false,
               Convert.ToBoolean(ViewState["ImageButtonClicked"]),
               txtFromImpressionNoCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
               objLogin_Information.OrganizationLanguageID,
               objLogin_Information.LoginLanguageID, 0,
               Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
               objLogin_Information.LoginUserID,
               objLogin_Information.LoginReferenceID, 0, "",
               txtFromImpressionNoCode.Text.Trim(),
               Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
               Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
               Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value), true);

                txtFromImpressionNoCode.Text = My_DataRow["Code"].ToString();
                hdfFromImpressionNoID.Value = My_DataRow["ID"].ToString();

                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromImpressionNoCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToImpressionNoCode);
                }
            }
            else
            {

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtFromImpressionNoCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtFromImpressionNoCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtFromImpressionNoCode.Text.Trim(), "", 0, 0, 0, 0);

                ViewState["ImageButtonClicked"] = false;
                hdfFromImpressionNoID.Value = My_DataRow["ID"].ToString();
                txtFromImpressionNoCode.Text = My_DataRow["Code"].ToString();
                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromImpressionNoCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToImpressionNoCode);
                }
            }
        }

        protected void txtToImpressionNo_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal))
            {
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, txtToImpressionNoCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtToImpressionNoCode.ID, out My_DataRow,
                //BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                //objLogin_Information.OrganizationLanguageID,
                //objLogin_Information.LoginLanguageID,
                //objLogin_Information.LoginUserID,
                //objLogin_Information.LoginRoleTypeID,
                //0,
                //objLogin_Information.LoginReferenceID,
                //Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                //0, 0,
                //txtToImpressionNoCode.Text,
                //objLogin_Information.NullDate,
                //"",
                //objLogin_Information.NullDate,
                //"",
                //objLogin_Information.NullDate,
                //Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                //0,
                //Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                //Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value), 
                //0,
                //"", 0,
                //"", 0, 0, 0
                //);

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient,
               txtToImpressionNoCode.Text.Trim(),
               false,
               Convert.ToBoolean(ViewState["ImageButtonClicked"]),
               txtToImpressionNoCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
               objLogin_Information.OrganizationLanguageID,
               objLogin_Information.LoginLanguageID, 0,
               Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
               objLogin_Information.LoginUserID,
               objLogin_Information.LoginReferenceID, 0, "",
               txtToImpressionNoCode.Text.Trim(),
               Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
               Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
               Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value), true);

                txtToImpressionNoCode.Text = My_DataRow["Code"].ToString();
                hdfToImpressionNoID.Value = My_DataRow["ID"].ToString();

                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToImpressionNoCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGroupBy);
                }
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtToImpressionNoCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtToImpressionNoCode.ID, out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID,
                objLogin_Information.LoginRoleTypeID,
                Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID,
                txtToImpressionNoCode.Text.Trim(), "", 0, 0, 0, 0);

                ViewState["ImageButtonClicked"] = false;
                hdfToImpressionNoID.Value = My_DataRow["ID"].ToString();
                txtToImpressionNoCode.Text = My_DataRow["Code"].ToString();
                if (My_DataRow["ID"].ToString() == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToImpressionNoCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                }
            }
        }

        //protected void txtProductCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    if (hdfImpressionNoID.Value != "")
        //    {
        //        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductDesign, txtProductCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfImpressionNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNoID.Value), Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value), 0, txtProductCode.Text.Trim());
        //    }
        //    else
        //    {
        //        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow);
        //    }

        //    hdfProductCode.Value = My_DataRow["ID"].ToString();
        //    txtProductCode.Text = My_DataRow["Code"].ToString();
        //    txtProductDescription.Text = My_DataRow["Description"].ToString();
        //    ViewState["ImageButtonClicked"] = false;
        //    txtDesignCode.Text = "";
        //    txtDesignDescription.Text = "";
        //    if (My_DataRow["Description"].ToString() == "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignCode);
        //    }

        //}
        //protected void txtDesignCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    if (hdfProductCode.Value != "")
        //    {
        //        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductDesign, txtDesignCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDesignCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfImpressionNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNoID.Value), Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value), Convert.ToInt32(hdfProductCode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductCode.Value), txtDesignCode.Text.ToString());
        //    }
        //    else
        //    {
        //        Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, txtDesignCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDesignCode.ID, out My_DataRow);
        //    }
        //    hdfDesignCode.Value = My_DataRow["ID"].ToString();
        //    txtDesignCode.Text = My_DataRow["Code"].ToString();
        //    txtDesignDescription.Text = My_DataRow["Description"].ToString();
        //    ViewState["ImageButtonClicked"] = false;
        //    if (My_DataRow["Description"].ToString() == "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignCode);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,cmbGroupBy);
        //    }
        //}
        protected void imbbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnCustomerOfficeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerOfficeCode_TextChanged(sender, e);
        }
        protected void imgbtnFromImpressionNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtFromImpressionNo_TextChanged(sender, e);
        }

        protected void imgbtndoctor_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctor_TextChanged(sender, e);
        }

        protected void imgbtnToImpressionNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtToImpressionNo_TextChanged(sender, e);
        }
        //protected void imgbtnProduct_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtProductCode_TextChanged(sender, e);
        //}
        //protected void imgbtnDesign_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtDesignCode_TextChanged(sender, e);
        //}
        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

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

                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDoctor.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDoctor);
                                            varControlArrayList.Add(txtDoctor);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            if (hdfDoctor.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGroupBy);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerPortal_Branch_Doctor:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDoctor.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDoctor);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtDoctor);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfDoctor.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkViewallsisternconcern);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctor);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry_Quicksearch_Patient:
                                    {

                                        if (varSearchComponent[2].ToString() == txtFromImpressionNoCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfFromImpressionNoID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtFromImpressionNoCode);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtFromImpressionNoCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromImpressionNoCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToImpressionNoCode);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtToImpressionNoCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfToImpressionNoID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtToImpressionNoCode);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtToImpressionNoCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToImpressionNoCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGroupBy);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtFromImpressionNoCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfFromImpressionNoID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtFromImpressionNoCode);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            if (txtFromImpressionNoCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromImpressionNoCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToImpressionNoCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtToImpressionNoCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfToImpressionNoID);
                                            varControlArrayList.Add(null);
                                            varControlArrayList.Add(txtToImpressionNoCode);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            if (txtToImpressionNoCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToImpressionNoCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbGroupBy);
                                            }
                                        }
                                    }
                                    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                //    {

                                //        if (varSearchComponent[2].ToString() == txtProductCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfProductCode);
                                //            varControlArrayList.Add(txtProductCode);
                                //            varControlArrayList.Add(txtProductDescription);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                //        }
                                //    }
                                //    break;
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign:
                                //    {

                                //        if (varSearchComponent[2].ToString() == txtDesignCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfDesignCode);
                                //            varControlArrayList.Add(txtDesignCode);
                                //            varControlArrayList.Add(txtDesignDescription);
                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignCode);

                                //        }


                                //    }
                                //    break;


                            }
                        }
                    }
                    break;
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (objWS_ProductionPlanning.Get_InvoiceStatement_Portal(Session,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobProcessRegister,
                objLogin_Information.OrganizationLanguageID,
                objLogin_Information.LoginLanguageID,
                objLogin_Information.LoginRoleTypeID,
                Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                objLogin_Information.LoginUserID,
                objLogin_Information.LoginReferenceID,
                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                txtFromImpressionNoCode.Text,
                txtToImpressionNoCode.Text,
                Convert.ToDateTime(dtpStartingDate.SelectedDate),
                Convert.ToDateTime(dtpEndingDate.SelectedDate),
                chkViewallsisternconcern.Checked,
                txtDoctor.Text,
                txtCustomerDescription.Text,
                txtCustomerOffice.Text,
                Convert.ToByte(cmbGroupBy.SelectedValue),
                Convert.ToByte(cmbOrderBy.SelectedValue),
                Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value),
                1,
               out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

            }
            else
            {
                grdInvoiceDetail.DataSource = SQL_MyDataSet_Detail_Information;
                grdInvoiceDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                grdInvoiceDetail.DataBind();
                Session["grdInvoiceDetail"] = SQL_MyDataSet_Detail_Information;

            }
        }

        protected void grdInvoiceDetail_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdInvoiceDetail_ToggleSelectedState(object sender, EventArgs e)
        {
            try
            {
                if ((sender as CheckBox).Checked)
                {
                    if (Session["grdInvoiceDetail"] != null)
                    {
                        foreach (DataRow row in (Session["grdInvoiceDetail"] as DataSet).Tables[0].Rows)
                        {
                            row["Select"] = true;
                        }

                    }
                    foreach (GridDataItem dataItem in grdInvoiceDetail.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
                else
                {
                    if (Session["grdInvoiceDetail"] != null)
                    {
                        foreach (DataRow row in (Session["grdInvoiceDetail"] as DataSet).Tables[0].Rows)
                        {
                            row["Select"] = false;
                        }
                    }

                    foreach (GridDataItem dataItem in grdInvoiceDetail.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }


        protected void imgInvoice_Click(object sender, EventArgs e)
        {
            ImageButton imgbtnview = sender as ImageButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varTransactionNumber;
            varTransactionNumber = (item["InvoiceNo"].FindControl("lnkbtnCode") as LinkButton).Text;
           
            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                if (objWS_ProductionPlanning.Get_InvoiceStatement_Portal(Session,
                         (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobProcessRegister,
                         objLogin_Information.OrganizationLanguageID,
                         objLogin_Information.LoginLanguageID,
                         objLogin_Information.LoginRoleTypeID,
                         Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                         objLogin_Information.LoginUserID,
                         objLogin_Information.LoginReferenceID,
                         Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                         Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                         varTransactionNumber.Trim(),
                         txtToImpressionNoCode.Text,
                         Convert.ToDateTime(dtpStartingDate.SelectedDate),
                         Convert.ToDateTime(dtpEndingDate.SelectedDate),
                         chkViewallsisternconcern.Checked,
                         txtDoctor.Text,
                         txtCustomerDescription.Text,
                         txtCustomerOffice.Text,
                         Convert.ToByte(cmbGroupBy.SelectedValue),
                         Convert.ToByte(cmbOrderBy.SelectedValue),
                         Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value),
                         2,
                        out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {

                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

                }
                else
                {
                    grdStatementDetails.DataSource = SQL_MyDataSet_Detail_Information;
                    grdStatementDetails.DataBind();
                    tltpStatementDetails.Show();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            for (int j = 0; j <  (Session["grdInvoiceDetail"] as DataSet).Tables[0].Rows.Count; j++)
            {
                if ((grdInvoiceDetail.Items[j]["Select"].FindControl("chkSelectAll") as CheckBox).Checked)
                {
                    if (objWS_ProductionPlanning.Get_InvoiceStatement_Portal(Session,
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobProcessRegister,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginRoleTypeID,
                        Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginReferenceID,
                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                        Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                        (Session["grdInvoiceDetail"] as DataSet).Tables[0].Rows[j]["InvoiceNo"].ToString().Trim(),
                        txtToImpressionNoCode.Text,
                        Convert.ToDateTime(dtpStartingDate.SelectedDate),
                        Convert.ToDateTime(dtpEndingDate.SelectedDate),
                        chkViewallsisternconcern.Checked,
                        txtDoctor.Text,
                        txtCustomerDescription.Text,
                        txtCustomerOffice.Text,
                        Convert.ToByte(cmbGroupBy.SelectedValue),
                        Convert.ToByte(cmbOrderBy.SelectedValue),
                        Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value),
                        2,
                       out SQL_MyDataSet_Detail_Information) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {

                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());

                    }
                    else
                    {
                        DataTable dt = new DataTable();
                        dt = SQL_MyDataSet_Detail_Information.Tables[0].Copy();
                        string FileName = "Report_" + (j+1).ToString();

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
            }
        }

        protected void grdInvoiceDetail_PreRender(object source, EventArgs e)
        {

        }
        protected void grdInvoiceDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInvoiceDetail.DataSource = (Session["grdInvoiceDetail"] as DataSet).Tables[0];
            }
        }

        protected void grdInvoiceDetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {

            grdInvoiceDetail.Rebind();
        }

        protected void lnkbtnCode_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnview = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnview.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            Label hdfOrganizationUnitID = new Label();
            Label hdfBillingBranchID = new Label();
            Label CustomerInvoiceID = new Label();
            Label ReferenceID = new Label();
            Label Date = new Label();
            Label CustomerID = new Label();
            CustomerInvoiceID = (Label)item["InvoiceNo"].FindControl("lblCustomerInvoiceID");
            ReferenceID = (Label)item["InvoiceNo"].FindControl("lblReferenceID");
            hdfBillingBranchID = (Label)item["InvoiceNo"].FindControl("lblCustomerBranchID");
            hdfOrganizationUnitID = (Label)item["InvoiceNo"].FindControl("lblOrganizationUnitID");
            Date = (Label)item["InvoiceNo"].FindControl("lblDate");
            CustomerID = (Label)item["InvoiceNo"].FindControl("lblCustomerID");


            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                ReportDocument myReportDocument = new ReportDocument();
                myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice.rpt"));

                //if (objWS_ProductionPlanning.Show_RPT_PP_CustomerInvoice_Portal(Session, this, myReportDocument,
                //    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                //    objLogin_Information.OrganizationLanguageID,
                //    objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                //    Convert.ToInt32(hdfOrganizationUnitID.Text), objLogin_Information.LoginUserID,
                //    Convert.ToInt32(ReferenceID.Text), Convert.ToInt32(CustomerInvoiceID.Text), Convert.ToInt32(hdfBillingBranchID.Text),
                //    objLogin_Information.LoginCompanyID,
                //    0,
                //   "", "", (null as DataSet), 2) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                //    return;
                //}
                if (objWS_ProductionPlanning.Show_RPT_PP_CustomerInvoice(Session, this, myReportDocument,
               (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
               objLogin_Information.OrganizationLanguageID,
               objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
               Convert.ToInt32(hdfOrganizationUnitID.Text), objLogin_Information.LoginUserID,
               Convert.ToInt32(ReferenceID.Text), Convert.ToInt32(CustomerInvoiceID.Text), Convert.ToInt32(hdfBillingBranchID.Text),
               objLogin_Information.LoginCompanyID,
               0,
              "", "", (null as DataSet), Convert.ToByte(6),
              Convert.ToDateTime(Convert.ToDateTime(Date.Text)), Convert.ToInt32(CustomerID.Text), "","", "",0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInvoiceDetail);
            }
        }

        protected void btnPrintConsolidatedReport_Click(object sender, EventArgs e)
        {
            if (Saving_Validation(1) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


                    ReportDocument myReportDocument = new ReportDocument();
                    myReportDocument.Load(Server.MapPath("rpt_pp_CustomerInvoiceStatement_Consolidated_Portal.rpt"));
                    if (objWS_ProductionPlanning.RPT_PP_Customer_ConsolidatedStatement_Portal(Session, this, myReportDocument,
                    objLogin_Information.OrganizationLanguageID,
                    objLogin_Information.LoginLanguageID,
                    objLogin_Information.LoginRoleTypeID,
                    Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                    objLogin_Information.LoginUserID,
                    objLogin_Information.LoginReferenceID,
                    Convert.ToDateTime(dtpStartingDate.SelectedDate),
                    Convert.ToDateTime(dtpEndingDate.SelectedDate),
                    Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                    Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                    txtFromImpressionNoCode.Text,
                    txtToImpressionNoCode.Text,
                    Convert.ToInt32(hdfDoctor.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctor.Value)
                    ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        return;
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

    }
}
