using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_JobDeliveryRegister : System.Web.UI.Page
    {
        #region Varible_Declaration

        const byte pconstDataSet_Table_Customer = 0;
        const byte pconstDataSet_Table_Customer_Detail = 0;

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
       
        const string pconst_grdCustomerInformation_Select = "Select";
        const int pconst_grdCustomerInformation_ColIndex_Select = 0;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RPT_PP_JobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RPT_PP_JobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobDelivery_Reg, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbGroupBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_GroupBy, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobDelivery_Reg, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDeliverytype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobDeliveryType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReporttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrderBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Orderby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
        }

        #endregion


        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            cmbReporttype.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], 0, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ReportType);
        }

        #endregion


        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MCustomer_Detail_DataSet"];

                for (int i = 0; i < grdCustomerInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Customer_Detail].Rows[i][pconst_grdCustomerInformation_ColIndex_Select] = (grdCustomerInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                Session["PP_MCustomer_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        #region Search_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
            int varCustomerAreaID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerInformation);
                    Session["PP_MCustomer_Detail_DataSet"] = SQL_MyDataSet_Detail_Information.Copy();
                    (Session["PP_MCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomer_Search_Detail_Information(objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varCustomerAreaID, 0, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), out SQL_My_DataAdapter);
                    Session["PP_MCustomer_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;

                    if (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Customer].Rows.Count > 0)
                    {
                        ViewState["SituationID"] = 2;
                    }
                    else
                    {
                        ViewState["SituationID"] = 1;
                    }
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

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varCustomerAreaID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varCustomerAreaID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCustomerInformation.DataSource = (Session["PP_MCustomer_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Customer_Detail];
                    grdCustomerInformation.VirtualItemCount = (Session["PP_MCustomer_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Customer_Detail].Rows.Count;
                    grdCustomerInformation.DataBind();
                    ViewState["CustomerInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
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
                hdfDeliveryOutGoing.Value = "";
                hdfdeliveryboyID.Value = "";
                txtDeliveryoutgoingtrack.Text = "";
                txtDeliveryOutgoingdiscription.Text = "";
                txtDeliveryboy.Text = "";
                txtDeliverBoyCode.Text = "";
                txtDeliveryOutgoingCode.Text = "";

                txtFromJobDeliveryNo.Text = "";
                txtToJobDeliveryNo.Text = "";

                cmbDeliverytype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbGroupBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbOrderBy.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                Set_Duration_Information(true);
                ViewState["SituationID"] = 1;
                ViewState["CustomerAreaID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                hdfIsGroupCustomer.Value = "";
                hdfRefCustomerID.Value = "";
                txtRefCustomerCode.Text = "";
                txtRefCustomer.Text = "";

                hdfCustomerOfficeID.Value = "";
                txtCustomerOfficeCode.Text = "";
                txtCustomerOffice.Text = "";

                hdfDoctorID.Value = "";
                txtDoctorCode.Text = "";
                btnGetDetails.Enabled = true;
                hdfCustomerAreaID.Value = "";
                txtCustomerAreaCode.Text = "";
                txtCustomerArea.Text = "";
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerAreaID"]), true);

                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    hdfOrganizationUnit.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliverBoyCode);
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
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_MCustomer_Detail_DataSet"] as DataSet).Tables[0], pconst_grdCustomerInformation_Select) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (hdfCustomerID.Value == "")
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_MCustomer_Detail_DataSet"] as DataSet).Tables[0], pconst_grdCustomerInformation_Select) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if ((cmbOrderBy.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType) && (cmbGroupBy.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    ajxmngr.Alert((Session["RPT_PP_JobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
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
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerAreaCode, txtCustomerAreaCode.ID, imgbtnCustomerAreaCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtRefCustomerCode, txtRefCustomerCode.ID, imgbtnRefCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtDoctorCode, txtDoctorCode.ID, imgbtnDoctorCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode, txtCustomerOfficeCode.ID, imgbtnCustomerOfficeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliverBoyCode, txtDeliverBoyCode.ID, imgbtnDeliveryboyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtDeliveryOutgoingCode, txtDeliveryOutgoingCode.ID, imgbtnDeliveryOutGoing.ID, "", 0, "");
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobDelivery_Reg, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RPT_PP_JobDelivery_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Duration_Information(true);

                    ViewState["CustomerAreaID"] = 0;
                    ViewState["SituationID"] = 1;
                    Set_Screen_Default_Information();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerAreaID"]), true);

                    if (objLogin_Information.LoginRoleTypeID == (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                    {
                        txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                        txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                        hdfOrganizationUnit.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                        txtOrganizationUnitCode.ReadOnly = true;

                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliverBoyCode);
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

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerAreaID"]), false);
                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerInformation, 0, pconst_grdCustomerInformation_Select);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["PP_MCustomer_Detail_DataSet"] != null))
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        switch (Convert.ToInt16(cmbReporttype.SelectedValue))
                        {
                            case (short)BL_Common.Common.Enum_Auto_Reporttype.Detail:
                                {
                                    ReportDocument myReportDocument = new ReportDocument();
                                    myReportDocument.Load(Server.MapPath("rpt_pp_JobDelivery_Register.rpt"));
                                    if (objWS_ProductionPlanning.Show_RPT_PP_JobDeliveryRegister(Session,
                                    this, myReportDocument,
                                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobDelivery_Reg,
                                    objLogin_Information.OrganizationLanguageID,
                                    objLogin_Information.LoginLanguageID,
                                    objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                                    objLogin_Information.LoginUserID,
                                    objLogin_Information.LoginReferenceID, Convert.ToByte(cmbDeliverytype.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfRefCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefCustomerID.Value), Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value), Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), Convert.ToInt32(hdfDeliveryOutGoing.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryOutGoing.Value),
                                    Convert.ToInt32(hdfdeliveryboyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfdeliveryboyID.Value), txtFromJobDeliveryNo.Text, txtToJobDeliveryNo.Text,
                                    Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate),
                                    txtOrganizationUnit.Text,
                                    cmbDeliverytype.Text,
                                    txtDeliveryboy.Text,
                                    txtDeliveryOutgoingdiscription.Text,
                                    txtDeliveryoutgoingtrack.Text,
                                    txtCustomerCode.Text.Trim(), txtRefCustomerCode.Text.Trim(), txtDoctorCode.Text.Trim(), txtCustomerOfficeCode.Text.Trim(),
                                    Convert.ToByte(cmbGroupBy.SelectedValue),
                                    Convert.ToByte(cmbOrderBy.SelectedValue), (Session["PP_MCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows.Count == 0 ? null : (Session["PP_MCustomer_Detail_DataSet"] as DataSet), Convert.ToByte(ViewState["SituationID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                        return;
                                    }
                                    break;

                                }
                            case (short)BL_Common.Common.Enum_Auto_Reporttype.General:
                                {
                                    ReportDocument myReportDocument = new ReportDocument();
                                    myReportDocument.Load(Server.MapPath("rpt_pp_JobDelivery_Register_laxmidental.rpt"));
                                    if (objWS_ProductionPlanning.Show_RPT_PP_JobDeliveryRegister__laxmidental(Session,
                                    this, myReportDocument,
                                    (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobDelivery_Reg,
                                    objLogin_Information.OrganizationLanguageID,
                                    objLogin_Information.LoginLanguageID,
                                    objLogin_Information.LoginRoleTypeID,
                                    Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                                    objLogin_Information.LoginUserID,
                                    objLogin_Information.LoginReferenceID, Convert.ToByte(cmbDeliverytype.SelectedValue), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfRefCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefCustomerID.Value), Convert.ToInt32(hdfDoctorID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDoctorID.Value), Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), Convert.ToInt32(hdfDeliveryOutGoing.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDeliveryOutGoing.Value),
                                    txtDeliveryoutgoingtrack.Text.Trim(), Convert.ToInt32(hdfdeliveryboyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfdeliveryboyID.Value), txtFromJobDeliveryNo.Text, txtToJobDeliveryNo.Text,
                                    Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartingDate.SelectedDate),
                                    Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndingDate.SelectedDate), Convert.ToString((Session["PP_MCustomer_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["PP_MCustomer_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["PP_MCustomer_Detail_DataSet"] as DataSet), Convert.ToByte(ViewState["SituationID"]),
                                    txtCustomerArea.Text.Trim(),
                                    txtOrganizationUnit.Text.Trim(),
                                    cmbDeliverytype.SelectedItem.Text.Trim(),
                                    txtDeliveryboy.Text.Trim(),
                                    txtDeliveryOutgoingdiscription.Text.Trim(),
                                    txtDeliveryoutgoingtrack.Text.Trim(),
                                    txtFromJobDeliveryNo.Text.Trim(),
                                    txtToJobDeliveryNo.Text.Trim(),txtCustomerCode.Text.Trim(),txtRefCustomerCode.Text.Trim(), txtDoctorCode.Text.Trim(), txtCustomerOfficeCode.Text.Trim()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                        return;
                                    }


                                }
                                break;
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

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
            if (optDuration.Checked == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDuration);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
            }
        }

        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreaCode);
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

        protected void txtOrganizationcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnit.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliverBoyCode);
            }
        }

        protected void txtDeliveryOutgoingCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, txtDeliveryOutgoingCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliveryOutgoingCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfDeliveryOutGoing.Value = My_DataRow["ID"].ToString();
            txtDeliveryOutgoingCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryOutgoingdiscription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryOutgoingCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryoutgoingtrack);
            }
        }

        protected void txtDeliverBoyCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtDeliverBoyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDeliverBoyCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfdeliveryboyID.Value = My_DataRow["ID"].ToString();
            txtDeliverBoyCode.Text = My_DataRow["Code"].ToString();
            txtDeliveryboy.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliverBoyCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverytype);
            }
        }

        protected void imgbtnCustomerAreaCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerAreaCode_TextChanged(sender, e);
        }

        protected void txtCustomerAreaCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerAreaCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerAreaCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            ViewState["CustomerAreaID"] = My_DataRow["ID"].ToString();
            hdfCustomerAreaID.Value = My_DataRow["ID"].ToString();
            txtCustomerAreaCode.Text = My_DataRow["Code"].ToString();
            txtCustomerArea.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                ViewState["CustomerAreaID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerAreaID"]), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreaCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
            }
        }

        protected void imgbtnDeliveryOutGoing_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliveryOutgoingCode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationcode_TextChanged(sender, e);
        }

        protected void imgbtnDeliveryboy_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDeliverBoyCode_TextChanged(sender, e);
        }

        protected void imgbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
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
            txtCustomer.Text = My_DataRow["Description"].ToString();

            hdfRefCustomerID.Value = "";
            txtRefCustomerCode.Text = "";
            txtRefCustomer.Text = "";

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
            }
            Set_GetDetail_Based_On_Customer();
        }

        protected void imgbtnRefCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefCustomerCode_TextChanged(sender, e);
        }

        protected void txtRefCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtRefCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtRefCustomerCode.Text.Trim(), false, true, true, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                hdfRefCustomerID.Value = My_DataRow["ID"].ToString();
                txtRefCustomerCode.Text = My_DataRow["Code"].ToString();
                txtRefCustomer.Text = My_DataRow["Description"].ToString();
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                }
            }
            else
            {
                txtRefCustomerCode.Text = "";
                ajxmngr.Alert((Session["RPT_PP_JobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            hdfDoctorID.Value = "";
            txtDoctorCode.Text = "";

        }

        protected void txtCustomerOfficeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtCustomerOfficeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerOfficeCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", txtCustomerOfficeCode.Text.Trim(), 0, false, 0, true);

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
            }
        }
        protected void imgbtnCustomerOfficeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerOfficeCode_TextChanged(sender, e);
        }
        
        protected void txtDoctorCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfCustomerID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, txtDoctorCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDoctorCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Doctor, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfCustomerOfficeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerOfficeID.Value), "", txtDoctorCode.Text.Trim(), true);

                hdfDoctorID.Value = My_DataRow["ID"].ToString();
                //txtDoctorCode.Text = My_DataRow["Code"].ToString();
                txtDoctorCode.Text = My_DataRow["Description"].ToString();

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreaCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                }
            }
            else
            {
                txtDoctorCode.Text = "";
                ajxmngr.Alert((Session["RPT_PP_JobDelivery_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }

        protected void imgbtnDoctorCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDoctorCode_TextChanged(sender, e);
        }
        private void Set_GetDetail_Based_On_Customer()
        {
            if (hdfCustomerID.Value != "")
            {
                ViewState["CustomerAreaID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerAreaID"]), true);
                btnGetDetails.Enabled = false;
            }
            else
            {
                btnGetDetails.Enabled = true;
            }
        }



        #region Grid Events

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_MCustomer_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdCustomerInformation.MasterTableView.Items.Count; i++)
            {
                (grdCustomerInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdCustomerInformation_ColIndex_Select]);
            }
        }

        protected void grdCustomerInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdCustomerInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            try
            {
                if ((sender as CheckBox).Checked)
                {
                    if (Session["PP_MCustomer_Detail_DataSet"] != null)
                    {
                        foreach (DataRow row in (Session["PP_MCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows)
                        {
                            row[pconst_grdCustomerInformation_Select] = true;
                        }

                    }
                    foreach (GridDataItem dataItem in grdCustomerInformation.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
                else
                {
                    if (Session["PP_MCustomer_Detail_DataSet"] != null)
                    {
                        foreach (DataRow row in (Session["PP_MCustomer_Detail_DataSet"] as DataSet).Tables[0].Rows)
                        {
                            row[pconst_grdCustomerInformation_Select] = false;
                        }
                    }

                    foreach (GridDataItem dataItem in grdCustomerInformation.MasterTableView.Items)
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
        protected void grdCustomerInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerInformation.DataSource = (Session["PP_MCustomer_Detail_DataSet"] as DataSet).Tables[0];
            }
        }

        protected void grdCustomerInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            grdCustomerInformation.Rebind();
            ViewState["CustomerInformation_Edit_Row"] = true;
        }


        //New Added Code
        protected void grdCustomerInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["CustomerInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdCustomerInformation.Items.Count; i++)
                {
                    grdCustomerInformation.Items[i].Edit = true;
                }
                grdCustomerInformation.Rebind();
                SetSelectColumn();
                ViewState["CustomerInformation_Edit_Row"] = false;
            }
        }

        #endregion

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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliverBoyCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDeliverBoyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfdeliveryboyID);
                                            varControlArrayList.Add(txtDeliverBoyCode);
                                            varControlArrayList.Add(txtDeliveryboy);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfdeliveryboyID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliverBoyCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDeliverytype);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDeliveryOutgoingCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDeliveryOutGoing);
                                            varControlArrayList.Add(txtDeliveryOutgoingCode);
                                            varControlArrayList.Add(txtDeliveryOutgoingdiscription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfDeliveryOutGoing.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryOutgoingCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeliveryoutgoingtrack);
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }


                                        if (varSearchComponent[2].ToString() == txtRefCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefCustomerID);
                                            varControlArrayList.Add(txtRefCustomerCode);
                                            varControlArrayList.Add(txtRefCustomer);
                                            varControlArrayList.Add(hdfCustomerOfficeID);
                                            varControlArrayList.Add(txtCustomerOfficeCode);
                                            varControlArrayList.Add(txtCustomerOffice);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);
                                            if (txtRefCustomerCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerOfficeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            hdfRefCustomerID.Value = "";
                                            txtRefCustomerCode.Text = "";
                                            txtRefCustomer.Text = "";
                                            Set_GetDetail_Based_On_Customer();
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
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
                                        if (varSearchComponent[2].ToString() == txtDoctorCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDoctorID);
                                            varControlArrayList.Add(txtDoctorCode);
                                            //varControlArrayList.Add(txtDoctor);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_8, varSearchComponent.Length);
                                            if (hdfDoctorID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreaCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDoctorCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerAreaCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerAreaID);
                                            varControlArrayList.Add(txtCustomerAreaCode);
                                            varControlArrayList.Add(txtCustomerArea);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfCustomerAreaID.Value == "")
                                            {
                                                ViewState["CustomerAreaID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                                //Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerAreaID"]), false);
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreaCode);
                                            }
                                            else
                                            {
                                                ViewState["CustomerAreaID"] = hdfCustomerAreaID.Value;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                                            }
                                        }
                                    }
                                    break;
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
