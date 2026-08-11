using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.OleDb;
namespace DentaSoft.Reports
{
    public partial class pg_rpt_pp_CustomerAnalysis : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_OrganizationPerformence = 0;
        WS_DentaSoft.WS_Admin objWS_Admin;
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grd_Select = "Select";
        const string pconst_grd_OrganizationUnit = "OrganizationUnit";
        const string pconst_grd_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grd_OrganizationUnit1 = "OrganizationUnit1";
        const string pconst_grd_OrganizationUnitCode = "OrganizationUnitCode";


        const string pconst_grd_ModuleID = "ModuleID";

        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnit1 = 3;
        const int pconst_grd_grdOrganizationMapping_ColIndex_Company1 = 7;

        const int pconst_grd_grdOrganizationMapping_ColIndex_Select = 0;
        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnitCode = 1;
        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnit = 2;
        const int pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnitID = 4;
        const int pconst_grd_grdOrganizationMapping_ColIndex_ModuleId = 9;



        //New Added Code

        //*** Changes required if module is different       

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RPT_PP_CustomerAnalysis_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RPT_PP_CustomerAnalysis_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAnalysisCriteria);
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            DateTime varStartdate, varEnddate;
            BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartdate, out varEnddate);
            dtpFromDate.SelectedDate = varStartdate;
            dtpToDate.SelectedDate = varEnddate;

            dtpCWToDate.SelectedDate = varStartdate.AddDays(-1);
            dtpCWFromDate.SelectedDate = varStartdate.AddDays(-16);
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if (cmbAnalysisCriteria.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbOrderBy.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{

                //    ajxmngr.Alert((Session["RPT_PP_SalesAnalysisRegister_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderBy);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                //}

                if (BL_Common.Common_Report.Report_Selection_Date_Validation(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0],
                   Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
                   Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (Convert.ToDecimal(txtpercentfrom.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtpercentfrom.Text.Trim()) < Convert.ToDecimal(txtpercent.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtpercent.Text.Trim()))
                {
                    ajxmngr.Alert((Session["RPT_PP_CustomerAnalysis_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if(chkCompareWith.Checked==false)
                //{
                //    ajxmngr.Alert((Session["RPT_PP_CustomerAnalysis_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (chkshchs.Checked == true)
                //{
                //    if ((optgrowth.Checked == false && optfall.Checked == false) || (optgrowth.Checked == true && optfall.Checked == true))
                //    {
                //        ajxmngr.Alert((Session["RPT_PP_CustomerAnalysis_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //if (chkshchs.Checked == true)
                //{
                //    if (txtpercentfrom.Text == "")
                //    {
                //        ajxmngr.Alert((Session["RPT_PP_CustomerAnalysis_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}


                //if (chkCompareWith.Checked)
                //{
                //    if (BL_Common.Common_Report.Report_Selection_Date_Validation(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0],
                //       Convert.ToDateTime(dtpCWFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCWFromDate.SelectedDate),
                //       Convert.ToDateTime(dtpCWToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCWToDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //    {
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAnalysisCriteria, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_CustomerAnalysis, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Analysis_Criteria, false, false);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrderBy, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Orderby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_SalesAnalysisRegister, objLogin_Information.LoginLanguageID, true);
            cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));

            cmbLevel.Items.Add(new RadComboBoxItem("Both", "3")); //both
            cmbLevel.Items.Add(new RadComboBoxItem("Growth", "1"));
            cmbLevel.Items.Add(new RadComboBoxItem("Fall", "2"));
        }

        #endregion

        //#region Saving_Validation

        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        //{
        //    try
        //    {
        //        //if (cmbAnalysisCriteria.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbOrderBy.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //        //{

        //        //    ajxmngr.Alert((Session["RPT_PP_CustomerAnalysis_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
        //        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbOrderBy);
        //        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

        //        //}

        //        if (BL_Common.Common_Report.Report_Selection_Date_Validation(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0],
        //           Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate),
        //           Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
        //        {
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }


        //        if (chkCompareWith.Checked)
        //        {
        //            if (BL_Common.Common_Report.Report_Selection_Date_Validation(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0],
        //               Convert.ToDateTime(dtpCWFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCWFromDate.SelectedDate),
        //               Convert.ToDateTime(dtpCWToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCWToDate.SelectedDate)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
        //            {
        //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //}

        //#endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                Set_Grid_Value_From_DataSet(false);
                //*** Screen wise changes
                cmbAnalysisCriteria.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                radiooperation();
                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;
                txtpercentfrom.Text = "";
                txtpercent.Text = "";
                Set_Value_To_DateTime_Controls();
                cmbLevel.SelectedValue = "3";
                chkShow.Checked = true;
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAnalysisCriteria);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAnalysisCriteria);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                if (varFromPageLoad == true)
                {
                    if (Search_Detail_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        (Session["Organization_SalesAnalysis"] as DataSet).Tables[pconstDataSet_Table_OrganizationPerformence].Columns.Add(pconst_grd_Select);

                        grdOrganizationMapping.VirtualItemCount = (Session["Organization_SalesAnalysis"] as DataSet).Tables[0].Rows.Count;
                        grdOrganizationMapping.DataSource = (DataSet)Session["Organization_SalesAnalysis"];
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["Organization_SalesAnalysis"];

                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = true;
                        }

                        grdOrganizationMapping.DataBind();

                        ViewState["OrganizationMapping_Edit_Row"] = true;
                    }
                }
                else
                {
                    grdOrganizationMapping.VirtualItemCount = (Session["Organization_SalesAnalysis"] as DataSet).Tables[0].Rows.Count;
                    grdOrganizationMapping.DataSource = (DataSet)Session["Organization_SalesAnalysis"];
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Organization_SalesAnalysis"];

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = false;
                    }

                    grdOrganizationMapping.DataBind();

                    ViewState["OrganizationMapping_Edit_Row"] = true;

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataSet_Detail_Adapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                objWS_Admin = new WS_DentaSoft.WS_Admin();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_MOrganizationUnit_WithUser_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_OrganizationUnitPerformanceAnalysis, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, "", out SQL_MyDataSet_Detail_Adapter);
                Session["Organization_SalesAnalysis"] = SQL_MyDataSet_Detail_Information;

                Session["Organization_SalesAnalysis"] = SQL_MyDataSet_Detail_Information;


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

        #region Update_Into_Detail_DataSet
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();


            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["Organization_SalesAnalysis"];

                for (int i = 0; i < grdOrganizationMapping.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select] = (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }

                Session["Organization_SalesAnalysis"] = SQL_MyDataSet_Detail_Information;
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerAnalysis, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RPT_PP_CustomerAnalysis_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    Set_Grid_Value_From_DataSet(true);


                    Fill_Combo();
                    radiooperation();
                    Set_Operation_Button();
                    Set_Value_To_DateTime_Controls();
                    if (objLogin_Information.MultiLanguageSupported == false || objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnit1].Visible = false;
                    }
                    else
                    {
                        grdOrganizationMapping.Columns[pconst_grd_grdOrganizationMapping_ColIndex_OrganizationUnit1].Visible = true;
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAnalysisCriteria);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    //optDuration.Visible = false;
                    //cmbDuration.Visible = false;
                    //optCWDuration.Visible = false;

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAnalysisCriteria);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }

        }

        public void radiooperation()
        {
            dtpFromDate.SelectedDate = null;
            dtpToDate.SelectedDate = null;
            optDuration.Checked = true;
            cmbDuration.Enabled = true;
            optCustomRange.Checked = false;
            dtpFromDate.Enabled = false;
            dtpToDate.Enabled = false;

            dtpCWFromDate.SelectedDate = null;
            dtpCWToDate.SelectedDate = null;
            optgrowth.Checked = true;
        }

        protected void optOption_CheckedChanged(object sender, EventArgs e)
        {
            if (optDuration.Checked)
            {

                cmbDuration.Enabled = true;
                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;
                dtpFromDate.Enabled = false;
                dtpToDate.Enabled = false;
                optCustomRange.Checked = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDuration);
            }
            if (optCustomRange.Checked)
            {
                dtpFromDate.Enabled = true;
                dtpToDate.Enabled = true;
                cmbDuration.Enabled = false;
                optDuration.Checked = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                        ReportDocument myReportDocument = new ReportDocument();
                        myReportDocument.Load(Server.MapPath("rpt_pp_CustomerAnalysis.rpt"));
                        if (objWS_ProductionPlanning.PP_Customer_Analysis_Search(Session, this, myReportDocument,
                             objLogin_Information.LoginReferenceID,
                             objLogin_Information.LoginRoleTypeID,
                                objLogin_Information.LoginUserID,
                            objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate),
                            Convert.ToDateTime(dtpCWFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCWFromDate.SelectedDate),
                            Convert.ToDateTime(dtpCWToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpCWToDate.SelectedDate),
                            Convert.ToDecimal(txtpercentfrom.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtpercentfrom.Text.Trim()),
                            Convert.ToDecimal(txtpercent.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtpercent.Text.Trim()),
                            Convert.ToBoolean(optfall.Checked),
                            Convert.ToByte(cmbLevel.SelectedValue),
                            (Session["Organization_SalesAnalysis"]) as DataSet) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAnalysisCriteria);
                            return;
                        }
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAnalysisCriteria);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAnalysisCriteria);
            }
        }

        protected void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (chkShow.Checked == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, RadComboBox2, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_GroupBy, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_SalesAnalysisRegister, objLogin_Information.LoginLanguageID, true);
            }
            else
            {
                RadComboBox2.Enabled = false;
            }

        }

        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Value_To_DateTime_Controls();
        }

        protected void grdOrganizationMapping_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["OrganizationMapping_Edit_Row"] == true)
            {
                for (int i = 0; i < grdOrganizationMapping.Items.Count; i++)
                {
                    grdOrganizationMapping.Items[i].Edit = true;
                }
                grdOrganizationMapping.Rebind();
                SetSelectColumn();
                //(grdOrganizationMapping.Items[0]["CheckBoxTemplateColumn"].FindControl("headerChkbox") as CheckBox).Checked = true;
                // (grdOrganizationMapping.FindControl("headerChkbox") as CheckBox).Checked = true;
                ViewState["OrganizationMapping_Edit_Row"] = false;
            }
        }

        protected void grdOrganizationMapping_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["Organization_SalesAnalysis"] as DataSet;
            for (int i = 0; i < grdOrganizationMapping.MasterTableView.Items.Count; i++)
            {
                (grdOrganizationMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select]);
            }

        }

        protected void grdOrganizationMapping_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdOrganizationMapping.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdOrganizationMapping.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_CustomerAnalysis);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                //Exit
            }
        }
    }
}
