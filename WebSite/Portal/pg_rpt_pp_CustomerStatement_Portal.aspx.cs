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
    public partial class pg_rpt_pp_CustomerStatement_Portal : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomerRequestType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
       
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                cvFromToDate.ErrorMessage = (Session["RPT_PP_CutomerStatement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RPT_PP_CutomerStatement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RPT_PP_CutomerStatement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                hdfCustomerGroupID.Value = "";
                txtCustomerGroupCode.Text = "";
                txtCustomerGroupDiscription.Text = "";
                hdfCustomerOfficeID.Value = "";
                txtCustomerOfficeCode.Text = "";
                txtCustomerOffice.Text = "";
                if (objLogin_Information.LoginApplicationID != (byte)BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal)
                {
                    hdfFromCustomerID.Value = "";
                    txtFromCustomerCode.Text = "";
                    txtFromCustomerDiscription.Text = "";

                    hdfToCustomerID.Value = "";
                    txtToCustomercode.Text = "";
                    txtToCustomerDiscription.Text = "";

                }
                chkIncludeAllSys.Checked = false;
                chkIncludZeroBalancecustomer.Checked = false;
                Set_Duration_Information(true);
                
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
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

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup, txtCustomerGroupCode, txtCustomerGroupCode.ID, imgbtnCustomerGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtFromCustomerCode, txtFromCustomerCode.ID, imgbtnFromCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtToCustomercode, txtToCustomercode.ID, imgbtnToCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode, txtCustomerOfficeCode.ID, imgbtnCustomerOfficeCode.ID, "", 0, "");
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RPT_PP_CutomerStatement_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Fill_Combo();
                    Set_Duration_Information(true);

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    if (objLogin_Information.LoginApplicationID == (byte)BL_Common.Common.Enum_Auto_MenuItem_Application.Client_Portal)
                    {
                        btnPrint.Text = "View";
                        txtFromCustomerCode.Text = objLogin_Information.LoginCustomerCode;
                        txtFromCustomerDiscription.Text = objLogin_Information.LoginCustomer;
                        hdfFromCustomerID.Value = objLogin_Information.LoginCustomerID.ToString();
                        txtToCustomercode.Text = objLogin_Information.LoginCustomerCode;
                        txtToCustomerDiscription.Text = objLogin_Information.LoginCustomer;
                        hdfToCustomerID.Value = objLogin_Information.LoginCustomerID.ToString();
                        pnlCustomerStatement.Visible = false;
                        pnlDurationInformation.Visible = false;
                        optCustomRange.Checked = true;
                        Set_Duration_Information(false);
                        if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Customer_Login)
                        {
                            pnlCustomerStatement_Office.Visible = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                            lblScreenInformation.Text = "FINANCIAL STATEMENT FOR " + objLogin_Information.LoginCustomer.ToUpper();
                        }
                        if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Branch_Login)
                        {
                            lblScreenInformation.Text = "FINANCIAL STATEMENT FOR " + objLogin_Information.LoginCustomer.ToUpper() + " , " + objLogin_Information.LoginBranchCode + " LOCATION ";
                            pnlCustomerStatement_Office.Visible = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                        }
                        if (objLogin_Information.LoginTypeID == (byte)BL_Common.Common.Enum_Auto_Admin_Client_LoginType.Doctor_Login)
                        {
                            lblScreenInformation.Text = "FINANCIAL STATEMENT FOR " + objLogin_Information.LoginCustomer.ToUpper() + " , " + objLogin_Information.LoginBranchCode + " LOCATION  (" + objLogin_Information.LoginDoctor + ")";
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromCustomerCode);
                        pnlCustomerStatement_Office.Visible = false;
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }

            }


        }

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void optCustomRange_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }
        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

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

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                }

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

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerStatement, objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        protected void txtCustomerGroupCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup, txtCustomerGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerGroupCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtCustomerGroupCode.Text, 0, true);
            hdfCustomerGroupID.Value = My_DataRow["ID"].ToString();
            txtCustomerGroupCode.Text = My_DataRow["Code"].ToString();
            txtCustomerGroupDiscription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromCustomerCode);
            }
            else
            {
                hdfCustomerGroupID.Value = "";
                txtCustomerGroupCode.Text = "";
                txtCustomerGroupDiscription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }
        protected void txtFromCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtFromCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtFromCustomerCode.ID, out My_DataRow);
            //, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtFromCustomerCode.Text.Trim(), false, false, true, 0, 0);

            hdfFromCustomerID.Value = My_DataRow["ID"].ToString();
            txtFromCustomerCode.Text = My_DataRow["Code"].ToString();
            txtFromCustomerDiscription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Description"].ToString() != "")
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToCustomercode);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromCustomerCode);
            }

        }
        protected void txtToCustomer_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtToCustomercode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtToCustomercode.ID, out My_DataRow);
            //,(short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtToCustomercode.Text.Trim(), false, false, true, 0, 0);

            hdfToCustomerID.Value = My_DataRow["ID"].ToString();
            txtToCustomercode.Text = My_DataRow["Code"].ToString();
            txtToCustomerDiscription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToCustomercode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIncludeAllSys);
            }
        }
        protected void imgbtnToCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtToCustomer_TextChanged(sender, e);
        }
        protected void imgbtnCustomerGroup_Click(object sender, EventArgs e)
        {

            ViewState["ImageButtonClicked"] = true;
            txtCustomerGroupCode_TextChanged(sender, e);

        }
        protected void imbbtnFromCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtFromCustomerCode_TextChanged(sender, e);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                    //break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerGroupID);
                                            varControlArrayList.Add(txtCustomerGroupCode);
                                            varControlArrayList.Add(txtCustomerGroupDiscription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerGroupID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromCustomerCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {//
                                        if (varSearchComponent[2].ToString() == txtFromCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfFromCustomerID);
                                            varControlArrayList.Add(txtFromCustomerCode);
                                            varControlArrayList.Add(txtFromCustomerDiscription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfFromCustomerID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFromCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToCustomercode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtToCustomercode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfToCustomerID);
                                            varControlArrayList.Add(txtToCustomercode);
                                            varControlArrayList.Add(txtToCustomerDiscription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfToCustomerID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtToCustomercode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIncludeAllSys);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDuration);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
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
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                ReportDocument myReportDocument = new ReportDocument();

                if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                {
                    if (chkNEw.Checked == false)
                    {
                        myReportDocument.Load(Server.MapPath("rpt_pp_CustomerStatement.rpt"));
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath("rpt_pp_CustomerStatement_New.rpt"));

                    }
                    if (objWS_ProductionPlanning.Show_RPT_PP_CustomerStatement(Session, this, myReportDocument, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value), txtFromCustomerCode.Text.Trim(), txtToCustomercode.Text.Trim(), Convert.ToBoolean(chkIncludeAllSys.Checked), Convert.ToBoolean(chkIncludZeroBalancecustomer.Checked),
                        Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                        Convert.ToInt32(objLogin_Information.LoginDoctorID),
                        Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                        Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate), chkNEw.Checked) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
                        return;
                    }
                }
                else
                {
                    myReportDocument.Load(Server.MapPath("rpt_pp_CustomerStatement_Portal.rpt"));
                    if (objWS_ProductionPlanning.Show_RPT_PP_CustomerStatement_Portal(Session, this, myReportDocument, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 5, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfCustomerGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerGroupID.Value), txtFromCustomerCode.Text.Trim(), txtToCustomercode.Text.Trim(), Convert.ToBoolean(chkIncludeAllSys.Checked), Convert.ToBoolean(chkIncludZeroBalancecustomer.Checked),
                        Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value),
                        Convert.ToInt32(objLogin_Information.LoginDoctorID),
                        Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                        Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
                        return;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerGroupCode);
            }
        }
        protected void txtCustomerOfficeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerOfficeCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCustomerID, 0, "", txtCustomerOfficeCode.Text.Trim(), 0, false, 0, true);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDuration);
            }
        }
        protected void imgbtnCustomerOfficeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerOfficeCode_TextChanged(sender, e);
        }


    }
}
