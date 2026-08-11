using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Collections;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace BL_Reports
{
    public class HR_Reports
    {
        SqlDataAdapter SQL_MyDataAdapter;
        //DataSet SQL_ReportDataSet;
        DataSet SQL_ReportDataSet;

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Cost_Center_Statement
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               short varReportTypeID,
               byte varNatureOfBusinessID,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               int varCostCenterID,
               string varCostCenterCode,
               string varCostCenter,
               byte varCurrencyID,
               DateTime varFromDate,
               DateTime varToDate,
               bool varIndivisual,
               bool varShowPhaseWise,
               bool varIncludezerobalance,
               bool varIndividualPages,
               string varSelectedMonth,
               string varSelectedYear
            )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;

                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_hr_costcenter_Statement_Account_Activity";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportType", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Indivisual", varIndivisual);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowPhaseWise", varShowPhaseWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Includezerobalance", varIncludezerobalance);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_hr_costcenter_Statement_Account_Activity");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_hr_costcenter_Statement_Account_Activity"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Cost_Center_Statement, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdNatureofbusiness"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdChartofaccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCompany"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCostCenter"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCostCenterCode, varCostCenter);

                    //if (varIndivisual)
                    //{
                    //    myReportDocument.ReportDefinition.ReportObjects["txtEffectingCostCenterHeader"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["txtEffectingCostCenterValue"].ObjectFormat.EnableSuppress = true;
                    //}
                    //else
                    //{
                    //    myReportDocument.ReportDefinition.ReportObjects["txtEffectingCostCenterHeader"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["txtEffectingCostCenterValue"].ObjectFormat.EnableSuppress = false;
                    //}

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_hr_costcenter_Statement_Account_Activity"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Cost_Center_Statement + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Document_Expiry
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                bool varConsiderSystemConfig,
                DateTime varFromDate,
                DateTime varToDate,
                byte varLanguageID,
                string varLanguage,
                int varDocumentTypeUserDefineTypeID,
                byte varDocumentTypeSelectionTypeID,
                string varDocumentTypeSelectionType,
                string varDocumentTypeDataSetName,
                string varDocumentTypeTableName,
                DataSet varDocumentTypexmlText
             )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_documentexpiry";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderSystemConfig", varConsiderSystemConfig);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LanguageID", varLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeUserDefineTypeID", varDocumentTypeUserDefineTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeSelectionTypeID", varDocumentTypeSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeDataSetName", varDocumentTypeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeTableName", varDocumentTypeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypexmlText", (varDocumentTypexmlText == null ? "" : varDocumentTypexmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_documentexpiry");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_documentexpiry"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry, 0);

                    myReportDocument.DataDefinition.FormulaFields["ConsiderSysConfigInformation"].Text = varConsiderSystemConfig.ToString();

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionType"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentTypeSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrLanguage"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varLanguage;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);


                    myReportDocument.DataDefinition.FormulaFields["IsArabic"].Text = (varLanguageID == Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Language.Arabic) ? true : false).ToString();

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_documentexpiry"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }






        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Vacation_Setup
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varVacationID,
                int varReferenceID,
                int varOrganizationUnitID
             )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_hr_tvacation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VacationID", varVacationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_hr_tvacation");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_hr_tvacation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_hr_tvacation"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TVacation + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Separation
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varEmployeeSeparationID,
                int varReferenceID,
                int varOrganizationUnitID
             )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_temployeeseparation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeSeparationID", varEmployeeSeparationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_temployeeseparation");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_temployeeseparation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_temployeeseparation"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSepration + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_HR_Grade_Register
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varDocumentStatusID,
               string varDocumentStatus,
               byte varPayScaleSelectionTypeID,
               string varPayScaleSelectionType,
               int varPayScaleID,
               DateTime varAsOnDate,
               string varDatasetName,
               string varTableName,
               DataSet varXmlDataset,
               bool varSuppress
            )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_mgrade";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varPayScaleSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentStatusID", varDocumentStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPayscaleID", varPayScaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDatasetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", (varXmlDataset == null ? "" : varXmlDataset.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_mgrade");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mgrade"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Grade, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDocStatus"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionType"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPayScaleSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsOnDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varAsOnDate.ToShortDateString());
                    if (varSuppress)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrDocStatus"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionType"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrAsOnDate"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtDocumentStatus"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtDSColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtPayScaleSelectionType"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtPSColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtAsOnDate"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtADColon"].ObjectFormat.EnableSuppress = true;
                    }
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mgrade"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Grade + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_HR_Position_Register
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varDocumentStatusID,
                int varDepartmentID,
                int varParentJobID,
                short varBondUnit,
                byte varBondDurationID,
                short varNoticePeriodUnit,
                byte varNoticePeriodDurationID,
                decimal varSecurityDepositFrom,
                decimal varSecurityDepositTo
            )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_mposition";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentStatusID", varDocumentStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BondUnit", varBondUnit);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BondDurationID", varBondDurationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NoticePeriodUnit", varNoticePeriodUnit);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NoticePeriodDurationID", varNoticePeriodDurationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SecurityDepositFrom", varSecurityDepositFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SecurityDepositTo", varSecurityDepositTo);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_mposition");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mposition"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Position, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrDocStatus"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionType"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPayScaleSelectionType;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrAsOnDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAsOnDate.ToShortDateString();                    
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mposition"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Position + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_HR_Job_Register
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varDocumentStatusID,
               string varDocumentStatus,
               int varJobLevelID,
               string varJobLevelCode,
               string varJobLevel,
               int varJobClassificationID,
               string varJobClassificationCode,
               string varJobClassification,
               DateTime varAsOnDate,
               bool varSuppressHeader
            )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_mjob";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentStatusID", varDocumentStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobLevelUserDefineTypeID", varJobLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JobClassificationUserDefineTypeID", varJobClassificationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_mjob");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mjob"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Job, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrDocStatus"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionType"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPayScaleSelectionType;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrAsOnDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAsOnDate.ToShortDateString();

                    myReportDocument.DataDefinition.FormulaFields["varSuppress"].Text = varSuppressHeader.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsonDateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varAsOnDate.ToShortDateString());
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mjob"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Job + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_HR_PayScale_Register
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varDocumentStatusID,
               string varDocumentStatus,
               byte varCurrencyID,
               string varCurrency,
               DateTime varAsOnDate,
               bool varSuppressHeader
            )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_mpayscale";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentStatusID", varDocumentStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_mpayscale");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mpayscale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_PayScale, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrDocStatus"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionType"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPayScaleSelectionType;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrAsOnDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAsOnDate.ToShortDateString();

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDocStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varAsOnDate.ToShortDateString());
                    myReportDocument.DataDefinition.FormulaFields["varSuppress"].Text = varSuppressHeader.ToString();
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrAsOnDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAsOnDate.ToShortDateString();

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mpayscale"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_PayScale + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_HR_Department_Register
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varDepartmentID
            )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_mdepartment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_mdepartment");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mdepartment"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrDocStatus"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionType"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPayScaleSelectionType;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrAsOnDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAsOnDate.ToShortDateString();

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mdepartment"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Leave_Statement
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                string varOrganizationUnitCode,
                string varOrganizationUnit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentCode,
                string varDepartment,
                int varGradeID,
                string varGradeCode,
                string varGrade,
                int varJobID,
                string varJobCode,
                string varJob,
                int varPositionID,
                string varPositionCode,
                string varPosition,
                int varEmployeeID,
                string varEmployeeCode,
                string varEmployee,
                bool varEmployeeWalkOut,
                DateTime varLeaveDate,
           string varSelectedMonth, string varSelectedYear
             )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_leavestatement";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentDepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LeaveDate", varLeaveDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeExit", varEmployeeWalkOut);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_leavestatement");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_leavestatement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeLeaveStatement, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrWalkOutText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varEmployeeWalkOut.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrLeavingDateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varLeaveDate.ToShortDateString());
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_leavestatement"]);

                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeLeaveStatement + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                byte varSelectionTypeID,
                string varSelectionType,
                int varEmployeeID,
                int varCompanyID,
                int varOrganizationUnitID,
                string varOrgunitcode,
                string varOrgunit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentCode,
                string varDepartment,
                int varParentGradeID,
                string varGradeCode,
                string varGrade,
                int varParentJobID,
                string varJobCode,
                string varJob,
                int varParentPositionID,
                string varPositionCode,
                string varPosition,
                int varParentPayScaleID,
                string varPayScaleCode,
                string varPayScale,
                int varSalaryHeadID,
                string varSalaryHeadCode,
                string varSalaryHead,
                int varParentTimeTableID,
                string varTimeTableCode,
                string varTimeTable,
                DateTime varAsOnDate,
                bool varDisplayExEmployeeInfo,
                byte varExEmployeeDuration,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText,
                bool varSuppress,
                int varNationalityID,
                int varQualificationID,
                string varNationality,
                string varQualification,
                string varQualificationCode
             )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_memployee";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varParentPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPayScaleID", varParentPayScaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentTimeTableID", varParentTimeTableID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayExEmployeeInfo", varDisplayExEmployeeInfo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExEmployeeDuration", varExEmployeeDuration);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", varxmlText == null ? "" : varxmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NationalityID", varNationalityID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@QualificationID", varQualificationID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_memployee");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_memployee"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Employee, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    if (varSuppress)
                    {
                        myReportDocument.DataDefinition.FormulaFields["varSuppress"].Text = varSuppress.ToString();
                        myReportDocument.DataDefinition.FormulaFields["varDisplayExEmployeeInfo"].Text = varDisplayExEmployeeInfo.ToString();

                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitcode, varOrgunit);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepartment"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepartmentCode, varDepartment);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrJob"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varJobCode, varJob);
                        (myReportDocument.ReportDefinition.ReportObjects["TxtHdrWarehouse"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse);
                        (myReportDocument.ReportDefinition.ReportObjects["TxtHdrGrade"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGradeCode, varGrade);
                        (myReportDocument.ReportDefinition.ReportObjects["TxtHdrPosition"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPositionCode, varPosition);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrPayScaleText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPayScaleCode, varPayScale);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalaryHeadText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalaryHeadCode, varSalaryHead);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrTimeTabelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varTimeTableCode, varTimeTable);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHrdEmployeeSelectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varSelectionType);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varAsOnDate.ToShortDateString());
                        (myReportDocument.ReportDefinition.ReportObjects["txtHrdNationality"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNationality;
                        (myReportDocument.ReportDefinition.ReportObjects["TxtHdrQualification"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varQualificationCode, varQualification);
                    }


                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_memployee"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Employee + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Profile
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                byte varSelectionTypeID,
                string varSelectionType,
                int varEmployeeID,
                int varCompanyID,
                int varOrganizationUnitID,
                string varOrgunitcode,
                string varOrgunit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentCode,
                string varDepartment,
                int varParentGradeID,
                string varGradeCode,
                string varGrade,
                int varParentJobID,
                string varJobCode,
                string varJob,
                int varParentPositionID,
                string varPositionCode,
                string varPosition,
                int varParentPayScaleID,
                string varPayScaleCode,
                string varPayScale,
                int varSalaryHeadID,
                string varSalaryHeadCode,
                string varSalaryHead,
                int varParentTimeTableID,
                string varTimeTableCode,
                string varTimeTable,
                DateTime varAsOnDate,
                bool varDisplayExEmployeeInfo,
                byte varExEmployeeDuration,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText,
                bool varSuppress,
                int varNationalityID,
                int varQualificationID,
                string varNationality,
                string varQualification,
                string varQualificationCode,
                bool varIncludeQualificationAndTraining,
                bool varIncludeSalaryStructureAndIncrement,
                bool varIncludeExperianceAndDocument,
                bool varIncludeEmployeeAssignmentAndFamilyInformation,
             string varSelectedMonth,
            string varSelectedYear
             )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_memployee";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varParentPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPayScaleID", varParentPayScaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentTimeTableID", varParentTimeTableID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayExEmployeeInfo", varDisplayExEmployeeInfo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExEmployeeDuration", varExEmployeeDuration);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", varxmlText == null ? "" : varxmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NationalityID", varNationalityID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@QualificationID", varQualificationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_memployee");

                //Employee_Qualification*********************************

                DataSet SQL_ReportDataSet_Employee_Qualification = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_memployee_qualification";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@QualificationID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_Employee_Qualification, "usp_rpt_select_HR_memployee_qualification");

                //Employee_Training*********************************
                DataSet SQL_ReportDataSet_Employee_Training = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_memployee_trainingdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_Employee_Training, "usp_rpt_select_HR_memployee_trainingdetail");

                //SalaryStructure*********************************
                DataSet SQL_ReportDataSet_SalaryStructure = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_salarystructure";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", (byte)BL_Common.Common.Enum_Auto_mm_selectiontype.All);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PositionID", varParentPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayAsPerSalaryStructure", true);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromSalary", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToSalary", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SalaryStructure, "usp_rpt_select_HR_salarystructure");

                //SalaryIncrement*********************************
                DataSet SQL_ReportDataSet_SalaryIncrement = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_salary_Increment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PositionID", varParentPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.LoginFinYearStartingDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.LoginFinYearEndingDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", "");
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SalaryIncrement, "usp_rpt_select_HR_salary_Increment");

                //WorkExperience*********************************
                DataSet SQL_ReportDataSet_WorkExperience = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_memployee_workexp";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_WorkExperience, "usp_rpt_select_HR_memployee_workexp");


                //DocumentRegister*********************************
                DataSet SQL_ReportDataSet_DocumentRegister = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_employeedocumentregister";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeSelectionTypeID", (byte)BL_Common.Common.Enum_Auto_mm_selectiontype.All);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDataSetName", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTableName", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeexmlText", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeSelectionTypeID", (byte)BL_Common.Common.Enum_Auto_mm_selectiontype.All);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeUserDefineTypeID", (byte)BL_Common.Common.Enum_Auto_mm_selectiontype.All);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeDataSetName", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeTableName", "");
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypexmlText", "");
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_DocumentRegister, "usp_rpt_select_HR_employeedocumentregister");

                //Assignment*********************************
                DataSet SQL_ReportDataSet_Assignment = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_memployeeassignment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_Assignment, "usp_rpt_select_HR_memployeeassignment");

                //Familydetail*********************************
                DataSet SQL_ReportDataSet_Familydetail = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_memployee_familydetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_Familydetail, "usp_rpt_select_HR_memployee_familydetail");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_memployee"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeProfile, 0);

                    if (varIncludeQualificationAndTraining)
                    {
                        myReportDocument.Subreports["rpt_hr_Employee_Qualification.rpt"].SetDataSource(SQL_ReportDataSet_Employee_Qualification.Tables["usp_rpt_select_HR_memployee_qualification"]);
                        myReportDocument.Subreports["rpt_hr_Employee_Training.rpt"].SetDataSource(SQL_ReportDataSet_Employee_Training.Tables["usp_rpt_select_HR_memployee_trainingdetail"]);
                    }
                    if (varIncludeSalaryStructureAndIncrement)
                    {
                        myReportDocument.Subreports["rpt_hr_Employee_SalaryStructure.rpt"].SetDataSource(SQL_ReportDataSet_SalaryStructure.Tables["usp_rpt_select_HR_salarystructure"]);
                        myReportDocument.Subreports["rpt_hr_Employee_SalaryIncrement.rpt"].SetDataSource(SQL_ReportDataSet_SalaryIncrement.Tables["usp_rpt_select_HR_salary_Increment"]);
                    }
                    if (varIncludeExperianceAndDocument)
                    {
                        myReportDocument.Subreports["rpt_hr_Employee_WorkExperience.rpt"].SetDataSource(SQL_ReportDataSet_WorkExperience.Tables["usp_rpt_select_HR_memployee_workexp"]);
                        myReportDocument.Subreports["rpt_hr_Employee_DocumentRegister.rpt"].SetDataSource(SQL_ReportDataSet_DocumentRegister.Tables["usp_rpt_select_HR_employeedocumentregister"]);
                    }
                    if (varIncludeEmployeeAssignmentAndFamilyInformation)
                    {
                        myReportDocument.Subreports["rpt_hr_Employee_Assignment.rpt"].SetDataSource(SQL_ReportDataSet_Assignment.Tables["usp_rpt_select_HR_memployeeassignment"]);
                        myReportDocument.Subreports["rpt_hr_Employee_Familydetail.rpt"].SetDataSource(SQL_ReportDataSet_Familydetail.Tables["usp_rpt_select_HR_memployee_familydetail"]);
                    }

                    myReportDocument.ReportDefinition.Sections["grpQualificationTraning"].SectionFormat.EnableSuppress = !varIncludeQualificationAndTraining;
                    myReportDocument.ReportDefinition.Sections["grpSalaryStructureIncrement"].SectionFormat.EnableSuppress = !varIncludeSalaryStructureAndIncrement;
                    myReportDocument.ReportDefinition.Sections["grpExpenrianceDocument"].SectionFormat.EnableSuppress = !varIncludeExperianceAndDocument;
                    myReportDocument.ReportDefinition.Sections["grpEmployeeAssignmentFamily"].SectionFormat.EnableSuppress = !varIncludeEmployeeAssignmentAndFamilyInformation;

                    //if (varSuppress)
                    //{
                    //    myReportDocument.DataDefinition.FormulaFields["varSuppress"].Text = varSuppress.ToString();
                    //    myReportDocument.DataDefinition.FormulaFields["varDisplayExEmployeeInfo"].Text = varDisplayExEmployeeInfo.ToString();

                    //}
                    //else
                    //{
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitcode, varOrgunit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepartment"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepartmentCode, varDepartment);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrJob"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varJobCode, varJob);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrWarehouse"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrGrade"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGradeCode, varGrade);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrPosition"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPositionCode, varPosition);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPayScaleText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPayScaleCode, varPayScale);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalaryHeadText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalaryHeadCode, varSalaryHead);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrTimeTabelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varTimeTableCode, varTimeTable);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdEmployeeSelectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varSelectionType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varAsOnDate.ToShortDateString());
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdNationality"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNationality;
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrQualification"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varQualificationCode, varQualification);
                    //}


                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_memployee"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeProfile + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Assignment
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varEmployeeID
             )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_memployeeassignment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_memployeeassignment");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_memployeeassignment"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_memployeeassignment"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Document_Informantion
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                string varOrganizationUnitCode,
                string varOrganizationUnit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentCode,
                string varDepartment,
                int varGradeID,
                string varGradeCode,
                string varGrade,
                int varJobID,
                string varJobCode,
                string varJob,
                int varPositionID,
                string varPositionCode,
                string varPosition,
                byte varEmployeeSelectionTypeID,
                string varEmployeeSelectionType,
                int varEmployeeID,
                string varEmployeeCode,
                string varEmployee,
                byte varIdentificationSelectionTypeID,
                string varIdentificationSelectionType,
                int varIdentificationID,
                string varEmployeeDataSetName,
                string varEmployeeTableName,
                DataSet varEmployeexmlText,
                string varIdentificationDataSetName,
                string varIdentificationTableName,
                DataSet varIdentificationxmlText,
            string varSelectedMonth, string varSelectedYear
             )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_employeedocumentregister";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.RoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentDepartmentID", varDepartmentID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varGradeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varJobID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varPositionID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeSelectionTypeID", varEmployeeSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDataSetName", varEmployeeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTableName", varEmployeeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeexmlText", varEmployeexmlText == null ? "" : varEmployeexmlText.GetXml());

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeSelectionTypeID", varIdentificationSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeUserDefineTypeID", varIdentificationID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeDataSetName", varIdentificationDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeTableName", varIdentificationTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypexmlText", varIdentificationxmlText == null ? "" : varIdentificationxmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_employeedocumentregister");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_employeedocumentregister"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Employee_Document_Information, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrganizationUnitText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrganizationUnitCode, varOrganizationUnit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepartmentText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepartmentCode, varDepartment);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrJobText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varJobCode, varJob);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrWarehouseText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrGradeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGradeCode, varGrade);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPositionText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPositionCode, varPosition);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrEmployeeSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varEmployeeSelectionType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrIdentificationSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varIdentificationSelectionType);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_employeedocumentregister"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_Employee_Document_Information + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful EmployeeEarning
    (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        int varWarehouseID,
        byte varEmployeeSelectionTypeID,
        byte varEmployeeAccountSelectionTypeID,
        int varEmployeeID,
        int varEmployeeAccountID,
        int varDepartmentID,
        int varGradeID,
        int varJObID,
        int varPositionID,
        DateTime varFromDate,
        DateTime varToDate,
        string varEmployeeDataSetName,
        string varEmployeeTableName,
        DataSet varEmployeexmlText,
        string varEmployeeAccountDataSetName,
        string varEmployeeAccountTableName,
        DataSet varEmployeeAccountxmlText,
        string varOrgunitcode,
        string varOrgunit,
        string varDepartmentcode,
        string varDepartment,
        string varJobCode,
        string varJob,
        string varWarehouseCode,
        string varWarehouse,
        string varGradeCode,
        string varGrade,
        string varPositionCode,
        string varPosition,
        string varEmployeeSelectiontype,
        string varEmployeeearningselectionType,
        bool varIndividualPages,
            string varSelectedMonth,
        string varSelectedYear

     )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_employeewise_EemployeeAccountwise_EmployeeEarning";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeSelectionTypeID", varEmployeeSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeAccountSelectionTypeID", varEmployeeAccountSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeAccountID", varEmployeeAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GradeID", varGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JObID", varJObID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PositionID", varPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDataSetName", varEmployeeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTableName", varEmployeeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeexmlText", varEmployeexmlText == null ? "" : varEmployeexmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeAccountDataSetName", varEmployeeAccountDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeAccountTableName", varEmployeeAccountTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeAccountxmlText", varEmployeeAccountxmlText == null ? "" : varEmployeeAccountxmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_employeewise_EemployeeAccountwise_EmployeeEarning");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_employeewise_EemployeeAccountwise_EmployeeEarning"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeEarning, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitcode, varOrgunit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepartment"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepartmentcode, varDepartment);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrJob"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varJobCode, varJob);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrWarehouse"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrGrade"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGradeCode, varGrade);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrPosition"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPositionCode, varPosition);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdEmployeeSelectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varEmployeeSelectiontype);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrEmployeeearningselectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varEmployeeearningselectionType);


                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_employeewise_EemployeeAccountwise_EmployeeEarning"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeEarning + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful EmployeeDeduction
    (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        int varWarehouseID,
        byte varEmployeeSelectionTypeID,
        byte varEmployeeAccountSelectionTypeID,
        int varEmployeeID,
        int varEmployeeAccountID,
        int varDepartmentID,
        int varGradeID,
        int varJObID,
        int varPositionID,
        DateTime varFromDate,
        DateTime varToDate,
        string varEmployeeDataSetName,
        string varEmployeeTableName,
        DataSet varEmployeexmlText,
        string varEmployeeAccountDataSetName,
        string varEmployeeAccountTableName,
        DataSet varEmployeeAccountxmlText,
        string varOrgunitcode,
        string varOrgunit,
        string varDepartmentcode,
        string varDepartment,
        string varJobCode,
        string varJob,
        string varWarehouseCode,
        string varWarehouse,
        string varGradeCode,
        string varGrade,
        string varPositionCode,
        string varPosition,
        string varEmployeeSelectiontype,
        string varEmployeeearningselectionType,
        bool varIndividualPages,
        bool varIncludeZeroBalance,
        string varSelectedMonth,
        string varSelectedYear
     )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_employeewise_EemployeeAccountwise_EmployeeDeduction";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeSelectionTypeID", varEmployeeSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeAccountSelectionTypeID", varEmployeeAccountSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeAccountID", varEmployeeAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varJObID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDataSetName", varEmployeeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTableName", varEmployeeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeexmlText", varEmployeexmlText == null ? "" : varEmployeexmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeAccountDataSetName", varEmployeeAccountDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeAccountTableName", varEmployeeAccountTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeAccountxmlText", (varEmployeeAccountxmlText == null ? "" : varEmployeeAccountxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_employeewise_EemployeeAccountwise_EmployeeDeduction");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_employeewise_EemployeeAccountwise_EmployeeDeduction"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeDeduction, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitcode, varOrgunit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepartment"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepartmentcode, varDepartment);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrJob"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varJobCode, varJob);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrWarehouse"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrGrade"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGradeCode, varGrade);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrPosition"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPositionCode, varPosition);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdEmployeeSelectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varEmployeeSelectiontype);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrEmployeeearningselectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varEmployeeearningselectionType);


                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_employeewise_EemployeeAccountwise_EmployeeDeduction"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeDeduction + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Attendance
    (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        string varOrgunitcode,
        string varOrgunit,
        int varWarehouseID,
        string varWarehouseCode,
        string varWarehouse,
        int varDepartmentID,
        string varDepartmentcode,
        string varDepartment,
        int varGradeID,
        string varGradeCode,
        string varGrade,
        int varJObID,
        string varJobCode,
        string varJob,
        int varPositionID,
        string varPositionCode,
        string varPosition,
        byte varEmployeeSelectionTypeID,
        string varEmployeeSelectiontype,
        int varEmployeeID,
        DateTime varFromDate,
        DateTime varToDate,
        //DateTime varAsOnDate,
        string varEmployeeDataSetName,
        string varEmployeeTableName,
        DataSet varEmployeexmlText,
        bool varDisplayOnlyAsymmetrical,
        bool varHideHeaderField,
        byte varAttendanceTypeID,
        byte varTimeInTimeOutTypeID,
        string varAttendanceType,
        string varTimeInTimeOut
     )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_hr_employeeattendance";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varEmployeeSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varJObID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varPositionID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayOnlyAsymmetrical", varDisplayOnlyAsymmetrical);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varEmployeeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varEmployeeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", varEmployeexmlText == null ? "" : varEmployeexmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AttendanceTypeID", varAttendanceTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TimeInTimeOutTypeID", varTimeInTimeOutTypeID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_hr_employeeattendance");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_hr_employeeattendance"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeAttendance, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitcode, varOrgunit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepartment"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepartmentcode, varDepartment);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrJob"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varJobCode, varJob);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrWarehouse"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrGrade"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGradeCode, varGrade);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrPosition"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPositionCode, varPosition);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdEmployeeSelectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varEmployeeSelectiontype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrLeaveTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varAttendanceType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrTimeInTimeOutText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varTimeInTimeOut);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    myReportDocument.DataDefinition.FormulaFields["varHideHeader"].Text = varHideHeaderField.ToString();

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_hr_employeeattendance"]);

                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;

                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeAttendance + ");", true);

                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Increment
    (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        byte varSelectionTypeID,
        string varSelectionType,
        int varEmployeeID,
        int varOrganizationUnitID,
        string varOrganizationCode,
        string varOrganization,
        int varWarehouseID,
        string varWarehouseCode,
        string varWarehouse,
        int varDepartmentID,
        string varDepartmentCode,
        string varDepartment,
        int varParentGradeID,
        string varParentGradeCode,
        string varParentGrade,
        int varParentJobID,
        string varParentJobCode,
        string varParentJob,
        int varPositionID,
        string varPositionCode,
        string varPosition,
        DateTime varFromDate,
        DateTime varToDate,
        DateTime varAsOnDate,
        string varDataSetName,
        string varTableName,
        DataSet varxmlText,
        bool varHideHeaderFields
     )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_salary_Increment_New";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varParentGradeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varParentJobID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PositionID", varPositionID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSetName);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", varxmlText == null ? "" : varxmlText.GetXml());
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_salary_Increment_New");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_salary_Increment_New"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeIncrement, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrganizationCode, varOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepartment"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepartmentCode, varDepartment);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrJob"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varParentJobCode, varParentJob);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrWarehouse"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrGrade"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varParentGradeCode, varParentGrade);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrPosition"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPositionCode, varPosition);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdEmployeeSelectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varSelectionType);

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varAsOnDate.ToShortDateString());
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    myReportDocument.DataDefinition.FormulaFields["varHideField"].Text = varHideHeaderFields.ToString();


                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_salary_Increment_New"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeIncrement + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Salary_Structure
    (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        string varOrgunitcode,
        string varOrgunit,
        int varWarehouseID,
        string varWarehouseCode,
        string varWarehouse,
        int varDepartmentID,
        string varDepartmentcode,
        string varDepartment,
        int varGradeID,
        string varGradeCode,
        string varGrade,
        int varJObID,
        string varJobCode,
        string varJob,
        int varPositionID,
        string varPositionCode,
        string varPosition,
        bool varDisplayAsPerSalaryStructure,
        byte varEmployeeSelectionTypeID,
        string varEmployeeSelectiontype,
        int varEmployeeID,
        //DateTime varFromDate,
        //DateTime varToDate,
        string varEmployeeDataSetName,
        string varEmployeeTableName,
        DataSet varEmployeexmlText,
        DateTime varAsOnDate,
        bool varHideHeaderInformation,
            decimal varFromSalary,
            decimal varToSalary,
            int varSalaryHeadID
     //bool varDisplayOnlyAsymmetrical
     )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_salarystructure";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varEmployeeSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varJObID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PositionID", varPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayAsPerSalaryStructure", varDisplayAsPerSalaryStructure);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varEmployeeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varEmployeeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", varEmployeexmlText == null ? "" : varEmployeexmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromSalary", varFromSalary);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToSalary", varToSalary);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalaryHeadID", varSalaryHeadID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_salarystructure");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_salarystructure"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeSalaryInformation, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitcode, varOrgunit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepartment"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepartmentcode, varDepartment);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrJob"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varJobCode, varJob);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrWarehouse"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrGrade"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGradeCode, varGrade);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrPosition"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPositionCode, varPosition);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdEmployeeSelectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varEmployeeSelectiontype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, varAsOnDate.ToShortDateString());

                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    //(myReportDocument.ReportDefinition.ReportObjects["txtHeaderText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "";
                    //myReportDocument.ReportDefinition.ReportObjects["txtHeaderText"].ObjectFormat.EnableSuppress = !varHideHeaderInformation;

                    myReportDocument.DataDefinition.FormulaFields["varHideHeader"].Text = varHideHeaderInformation.ToString();

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_salarystructure"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeSalaryInformation + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Statement
        (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                string varOrgunitcode,
                string varOrgunit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentcode,
                string varDepartment,
                int varGradeID,
                string varGradeCode,
                string varGrade,
                int varJObID,
                string varJobCode,
                string varJob,
                int varPositionID,
                string varPositionCode,
                string varPosition,
                byte varEmployeeSelectionTypeID,
                string varEmployeeSelectiontype,
                int varEmployeeID,
                int varGroupAccountID,
                string varGroupAccountCode,
                string varGroupAccount,
                DateTime varFromDate,
                DateTime varToDate,
                string varEmployeeDataSetName,
                string varEmployeeTableName,
                DataSet varEmployeexmlText,
                bool varIncludeZeroBalanceInformation,
                bool varIncludeSaleInformation,
                bool varViewConsolidated,
                bool varIncludeGroupCompany,
                bool varSummary,
                byte varReportType,
            string varSelectedMonth,
            string varSelectedYear
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_employeestatement";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeSaleInformation", varIncludeSaleInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroBalanceInformation);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ViewConsolidated", varViewConsolidated);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Summary", varSummary);

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupAccountID", varGroupAccountID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Includegroupcompany", varIncludeGroupCompany);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varEmployeeSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varJObID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varPositionID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varEmployeeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varEmployeeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", varEmployeexmlText == null ? "" : varEmployeexmlText.GetXml());

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_employeestatement");

                if (varSummary == false)
                {
                    BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee);
                }

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_employeestatement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    if (varReportType == (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Age)
                    {
                        myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeStatement, (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Age);
                    }
                    else if (varReportType == (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Summary)
                    {
                        myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeStatement, (byte)BL_Common.Common.Enum_Auto_MM_ReportType.Summary);
                    }
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    if (varSummary == false)
                    {
                        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varEmployeeSelectiontype;
                        //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleRelatedInfo"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varIncludeSaleInformation.ToString();
                        myReportDocument.DataDefinition.FormulaFields["IncludeSaleRelatedInfo"].Text = varIncludeSaleInformation.ToString();
                    }
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_employeestatement"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeStatement + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Statement_EarningDeduction
        (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                string varOrgunitcode,
                string varOrgunit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentcode,
                string varDepartment,
                int varGradeID,
                string varGradeCode,
                string varGrade,
                int varJObID,
                string varJobCode,
                string varJob,
                int varPositionID,
                string varPositionCode,
                string varPosition,
                byte varEmployeeSelectionTypeID,
                string varEmployeeSelectiontype,
                int varEmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
            string varSelectedMonth,
            string varSelectedYear,
                string varEmployeeDataSetName,
                string varEmployeeTableName,
                DataSet varEmployeexmlText

        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_employeewise_Employee_Earning_Deduction";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeSelectionTypeID", varEmployeeSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJobID", varJObID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPositionID", varPositionID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDataSetName", varEmployeeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeTableName", varEmployeeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeexmlText", varEmployeexmlText == null ? "" : varEmployeexmlText.GetXml());

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_employeewise_Employee_Earning_Deduction");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_employeewise_Employee_Earning_Deduction"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeStatement, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Earning_Deduction);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitcode, varOrgunit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepartment"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepartmentcode, varDepartment);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrJob"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varJobCode, varJob);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrWarehouse"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrGrade"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGradeCode, varGrade);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrPosition"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPositionCode, varPosition);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdEmployeeSelectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varEmployeeSelectiontype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdEmployeeSelectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varEmployeeSelectiontype;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_employeewise_Employee_Earning_Deduction"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeStatement + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Payslip
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                string varOrgunitcode,
                string varOrgunit,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varDepartmentID,
                string varDepartmentcode,
                string varDepartment,
                int varGradeID,
                string varGradeCode,
                string varGrade,
                int varJObID,
                string varJobCode,
                string varJob,
                int varPositionID,
                string varPositionCode,
                string varPosition,
                byte varEmployeeSelectionTypeID,
                string varEmployeeSelectiontype,
                int varEmployeeID,
                int varCalendarDetailID,
                string varEmployeeDataSetName,
                string varEmployeeTableName,
                DataSet varEmployeexmlText,
                bool varIncludeZeroBalanceInformation,
                bool varIncludePayslipdetail,
       string varSelectedMonth,
       string varSelectedYear
             )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_payslip";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarDetailID", varCalendarDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varEmployeeSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentGradeID", varGradeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentJObID", varJObID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PositionID", varPositionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroBalanceInformation", varIncludeZeroBalanceInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varEmployeeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varEmployeeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", varEmployeexmlText == null ? "" : varEmployeexmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_payslip");

                if (varIncludePayslipdetail == true)
                {
                    myReportDocument.ReportDefinition.Sections["grpEmployee_Payslip_Earning"].SectionFormat.EnableSuppress = false;
                    myReportDocument.ReportDefinition.Sections["grpEmployee_Payslip_Deduction"].SectionFormat.EnableSuppress = false;
                    myReportDocument.ReportDefinition.Sections["grpEmployee_Payslip_ShiftOT"].SectionFormat.EnableSuppress = false;
                    myReportDocument.ReportDefinition.Sections["grphr_Employee_Payslip_ShiftDeduction"].SectionFormat.EnableSuppress = false;
                    myReportDocument.ReportDefinition.Sections["grpEmployee_Payslip_Commission"].SectionFormat.EnableSuppress = false;
                    myReportDocument.ReportDefinition.Sections["grpEmployee_Payslip_Panelty"].SectionFormat.EnableSuppress = false;

                    //Earning*********************************

                    DataSet SQL_ReportDataSet_Employee_Payslip_Earning = new DataSet();
                    SQL_MyDataAdapter = new SqlDataAdapter();
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail";
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }

                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherPaymentDeductionID", (byte)BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Earning);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderID", objLogin_Information.LoginPayrollCalendarID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderPeriodID", varCalendarDetailID);
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet_Employee_Payslip_Earning, "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail");

                    //Deduction*********************************

                    DataSet SQL_ReportDataSet_Employee_Payslip_Deduction = new DataSet();
                    SQL_MyDataAdapter = new SqlDataAdapter();
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail";
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }

                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherPaymentDeductionID", (byte)BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Employee_Deduction);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderID", objLogin_Information.LoginPayrollCalendarID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderPeriodID", varCalendarDetailID);
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet_Employee_Payslip_Deduction, "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail");

                    //Shift over time*********************************
                    DataSet SQL_ReportDataSet_Payslip_ShiftOT = new DataSet();
                    SQL_MyDataAdapter = new SqlDataAdapter();
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail";
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }

                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherPaymentDeductionID", (byte)BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_OT_Bio_Metrics);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderID", objLogin_Information.LoginPayrollCalendarID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderPeriodID", varCalendarDetailID);
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet_Payslip_ShiftOT, "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail");

                    //Shift deduction*********************************
                    DataSet SQL_ReportDataSet_Payslip_ShiftDeduction = new DataSet();
                    SQL_MyDataAdapter = new SqlDataAdapter();
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail";
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }

                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherPaymentDeductionID", (byte)BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Shift_Deduction_Bio_Metrics);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderID", objLogin_Information.LoginPayrollCalendarID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderPeriodID", varCalendarDetailID);
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet_Payslip_ShiftDeduction, "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail");

                    //Commission*********************************
                    DataSet SQL_ReportDataSet_Payslip_Commission = new DataSet();
                    SQL_MyDataAdapter = new SqlDataAdapter();
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail";
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }

                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherPaymentDeductionID", (byte)BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Commission);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderID", objLogin_Information.LoginPayrollCalendarID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderPeriodID", varCalendarDetailID);
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet_Payslip_Commission, "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail");

                    //Panelty*********************************
                    DataSet SQL_ReportDataSet_Payslip_Panelty = new DataSet();
                    SQL_MyDataAdapter = new SqlDataAdapter();
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail";
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }

                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptDetailID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OtherPaymentDeductionID", (byte)BL_Common.Common.Enum_Auto_HR_OtherPaymentDeduction.Sales_Penalty);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderID", objLogin_Information.LoginPayrollCalendarID);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderPeriodID", varCalendarDetailID);
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet_Payslip_Panelty, "usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail");
                    //**********

                    myReportDocument.Subreports["rpt_subrpt_hr_Employee_Payslip_Earning.rpt"].SetDataSource(SQL_ReportDataSet_Employee_Payslip_Earning.Tables["usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail"]);
                    myReportDocument.Subreports["rpt_subrpt_hr_Employee_Payslip_Deduction.rpt"].SetDataSource(SQL_ReportDataSet_Employee_Payslip_Deduction.Tables["usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail"]);
                    myReportDocument.Subreports["rpt_subrpt_hr_Employee_Payslip_ShiftOT.rpt"].SetDataSource(SQL_ReportDataSet_Payslip_ShiftOT.Tables["usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail"]);
                    myReportDocument.Subreports["rpt_subrpt_hr_Employee_Payslip_ShiftDeduction.rpt"].SetDataSource(SQL_ReportDataSet_Payslip_ShiftDeduction.Tables["usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail"]);
                    myReportDocument.Subreports["rpt_subrpt_hr_Employee_Payslip_Commission.rpt"].SetDataSource(SQL_ReportDataSet_Payslip_Commission.Tables["usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail"]);
                    myReportDocument.Subreports["rpt_subrpt_hr_Employee_Payslip_Panelty.rpt"].SetDataSource(SQL_ReportDataSet_Payslip_Panelty.Tables["usp_select_rpt_PM_acc_tprocessemployeepaymentreceiptdetail_detail"]);
                    myReportDocument.ReportDefinition.Sections["grpEmployee"].SectionFormat.EnableNewPageBefore = true;
                }

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_payslip"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeePaySlip, 0);

                    myReportDocument.Subreports["rpt_subrpt_Employee_Addition.rpt"].SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_payslip"]);
                    myReportDocument.Subreports["rpt_subrpt_Employee_Deduction.rpt"].SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_payslip"]);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_payslip"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_payslip"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeePaySlip + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }
        //Sudhir
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Payslip_New
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varDepartmentID,
                int varEmployeeID,
                bool varIncludePayslipdetail,
                string varSelectedMonth,
                string varSelectedYear,
                int varEmployeeCategoryID,
                string ApplicationPath
             )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand(); 
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rpt_PP_MEmployee_salary_slip";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                // SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsProfessional", varIsProfessional);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeCategoryID", varEmployeeCategoryID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_rpt_PP_MEmployee_salary_slip");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_select_rpt_PP_MEmployee_salary_slip"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    //myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeePaySlip, 0);
                    string paySlipFileName =  Convert.ToString(SQL_ReportDataSet.Tables["usp_select_rpt_PP_MEmployee_salary_slip"].Rows[0]["PaySlipFileName"]);
                    if(paySlipFileName != "")
                    {
                        string paySlipFilePath = "\"" + ApplicationPath +"\\PaySlipOULogo\\" + paySlipFileName + "\"";                       
                        myReportDocument.DataDefinition.FormulaFields["LogoPath"].Text = paySlipFilePath;
                    }
                    else
                    {
                        myReportDocument.DataDefinition.FormulaFields["LogoPath"].Text = "";
                    }

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_select_rpt_PP_MEmployee_salary_slip"]);
                    myReportDocument = BL_Common.Common_Report.Set_Common_Report_Activity(Session, myReportDocument);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeePaySlip + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        //End sudhir

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RPT_SalaryStatements_Report_Details
    (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        int varLoginCompanyID,
        int varLoginOrganizationUnitID,
        int varLoginReferenceID,
        byte varLoginRoleTypeID,
        int varDepartmentID,
        int varEmplyeeID,
        string varFromMonth,
        string varFromYear,
        string varToMonth,
        string varToYear,
        int varOrganizationUnitID,
        int varReportTypeID,
        int varCalenderID

     )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_rpt_Select_HR_TEmployee_Salary_Statements";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmplyeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromMonth", varFromMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromYear", varFromYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToMonth", varToMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToYear", varToYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderID", varCalenderID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "Usp_rpt_Select_HR_TEmployee_Salary_Statements");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["Usp_rpt_Select_HR_TEmployee_Salary_Statements"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    //myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeePaySlip, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["Usp_rpt_Select_HR_TEmployee_Salary_Statements"]);
                    myReportDocument = BL_Common.Common_Report.Set_Common_Report_Activity(Session, myReportDocument);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_SalaryStatement_Report + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }


        public DataSet Get_SalaryStatements_Report_Details
        (
            System.Web.SessionState.HttpSessionState Session,
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginRoleTypeID,
            int varDepartmentID,
            int varEmplyeeID,
            string varFromMonth,
            string varFromYear,
            string varToMonth,
            string varToYear,
            int varOrganizationUnitID,
            int varReportTypeID,
            int varProcessAttendanceID,
            int varReferenceID,
            int varCategoryID,
           int varLoginUserID
        )
        {
            DataSet returnDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Select_HR_TEmployee_Salary_Statements";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmplyeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromMonth", varFromMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromYear", varFromYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToMonth", varToMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToYear", varToYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessAttendanceID", varProcessAttendanceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CategoryID", varCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);

                



                SQL_MyDataAdapter.Fill(returnDataSet);



            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }



        public DataSet Get_AttendanceValidation_Report_Details
  (

      int varMonth,
      int varYear,
      int varOUID,
      int varLocationID,
      int varEmployeeID,
     int varLoginCompanyID,
     int varLoginUserID
  )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_Process_Attendance_Validations";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUId", varOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LocationID", varLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return returnDataSet;
        }

        //Sudhir

        public ReportDocument Employee_Payslip_New_new
        (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        int varDepartmentID,
        int varEmployeeID,
        bool varIncludePayslipdetail,
        string varSelectedMonth,
        string varSelectedYear,
        int varEmployeeCategoryID,
        out bool varHasRecords

        )
        {
            try
            {
                varHasRecords = false;
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();


                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rpt_PP_MEmployee_salary_slip";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                // SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsProfessional", varIsProfessional);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeCategoryID", varEmployeeCategoryID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_rpt_PP_MEmployee_salary_slip");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_select_rpt_PP_MEmployee_salary_slip"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    varHasRecords = true;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_select_rpt_PP_MEmployee_salary_slip"]);
                    myReportDocument = BL_Common.Common_Report.Set_Common_Report_Activity(Session, myReportDocument);

                    return myReportDocument;
                }
                else
                {
                    varHasRecords = false;
                    return myReportDocument;
                }
            }
            catch (Exception ex)
            {
                varHasRecords = false;
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                    SqlConnection.ClearAllPools();
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                SQL_ReportDataSet = null;
            }
        }
        //End sudhir

        public ReportDocument EmployeeIncrementSlipDetail
        (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,

        int varEmployeeID,
        int varSituationID,
         out bool varHasRecords

        )
        {
            try
            {
                varHasRecords = false;
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();


                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rpt_PP_MEmployee_Increment_slip";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_rpt_PP_MEmployee_salary_slip");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_select_rpt_PP_MEmployee_salary_slip"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    varHasRecords = true;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_select_rpt_PP_MEmployee_salary_slip"]);
                    myReportDocument = BL_Common.Common_Report.Set_Common_Report_Activity(Session, myReportDocument);

                    return myReportDocument;
                }
                else
                {
                    varHasRecords = false;
                    return myReportDocument;
                }
            }
            catch (Exception ex)
            {
                varHasRecords = false;
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                    SqlConnection.ClearAllPools();
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                SQL_ReportDataSet = null;
            }
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_MJobResponsibility
    (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID
     )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_HR_mjobresponsibility";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_HR_mjobresponsibility");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mjobresponsibility"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJobResponsibility, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_HR_mjobresponsibility"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJobResponsibility + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_PaySlip
                   (
                       System.Web.SessionState.HttpSessionState Session,
                       Page page, ReportDocument myReportDocument,
                       int varDepartmentID,
                       int varEmployeeID,
                       string varSelectedMonth,
                       string varSelectedYear
                    )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_rpt_PP_MEmployee_salary_slip";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_rpt_PP_MEmployee_salary_slip");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_select_rpt_PP_MEmployee_salary_slip"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeePaySlip, 0);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeePaySlip + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }


        public DataSet RPT_PayRale_Report_Details(
                    int varLoginCompanyID,
                    int varLoginOrganizationUnitID,
                    int varLoginReferenceID,
                    byte varLoginRoleTypeID,
                    DateTime varFromDate,
                    DateTime varToDate,
                    int varReportTypeID,
                    int varDepartmentID,
                    int varEmplyeeID,
                   string varSelectedMonth,
                    int varSelectedYear,
                    Boolean varAbsentShow, int varOrganizationUnitID, int varMonth1, int varCategoryID, int varLoginUserID
                    )
        {

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_Payroll_Report";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmplyeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varSelectedMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varSelectedYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ApsentShow", varAbsentShow);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month1", varMonth1);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CategoryID", varCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_Payroll_Report");
            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return SQL_ReportDataSet;
        }


        public DataSet RPT_SalaryStatements_Report_Details(
            int varLoginCompanyID,
            int varLoginOrganizationUnitID,
            int varLoginReferenceID,
            byte varLoginRoleTypeID,
            int varDepartmentID,
            int varEmplyeeID,
            string varFromMonth,
            string varFromYear,
            string varToMonth,
            string varToYear,
            int varOrganizationUnitID,
            int varReportType
            )
        {

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_rpt_Select_HR_TEmployee_Salary_Statements";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmplyeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromMonth", varFromMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromYear", varFromYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToMonth", varToMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToYear", varToYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportType);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "Usp_rpt_Select_HR_TEmployee_Salary_Statements");
            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return SQL_ReportDataSet;
        }


        public DataSet RPT_PerformanceBonus_Report_Details(
            int varReportTypeID,
           DateTime varFromDate,
           DateTime varToDate,
           int varSituationID,
           int varDepartmentID,
           int varEmplyeeID,
          int varOrganizationUnitID
                 )
        {

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PerformanceBonus_Report";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmplyeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);


                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_Select_PerformanceBonus_Report");
            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return SQL_ReportDataSet;
        }


        public DataSet pg_HR_PayRoll_Masters
                    (
                        int varTypeID, int varEmployeeID, int varCategoryID,
                        int varSubCategoryID, int varGenderID, int varMaritalStatusID,
                        int varShiftID, int varDepartmentID, int varProcessID,
                        int varOrganizationUnitID, int varDesignationID, byte varShowWorkingEmp, int varSubCategory1ID,
                        DateTime FromDate, DateTime ToDate, string varMonthYear, int LoginCompanyID, int LoignUserID
                   )
        {

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_PayRoll_Masters";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CategoryID", varCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SubCategoryID", varSubCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GenderID", varGenderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaritalStatusID", varMaritalStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShiftID", varShiftID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepartmentID", varDepartmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessID", varProcessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DesignationID", varDesignationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowWorkingEmp", varShowWorkingEmp);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SubCategory1ID", varSubCategory1ID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", FromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", ToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MonthYear", varMonthYear);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", LoignUserID);


                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_HR_PayRoll_Masters");
            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return SQL_ReportDataSet;
        }

        public DataSet HR_Bonus_and_LeaveSalary(int varTypeID, int varEmployeeID, int varCalendarID)
        {

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_Bonus_and_LeaveSalary";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);


                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_HR_PayRoll_Masters");
            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            return SQL_ReportDataSet;
        }
    }
}
