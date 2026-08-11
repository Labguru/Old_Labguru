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
    public class Accounts_Reports
    {
        SqlDataAdapter SQL_MyDataAdapter;
        //DataSet SQL_ReportDataSet;

        #region AccountWise      

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful AccountWise_Cash_Bank_Book_Bank_Reconsilation
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponent,
                byte varNatureOfBussinessID,
                string varNatureOfBusiness,
                int varChartofaccountID,
                string varChartofaccountCode,
                string varChartofaccount,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varAccountGroupID,
                string varAccountGroupCode,
                string varAccountGroup,
                int varAccountID,
                string varAccountCode,
                string varAccount,
                byte varChequeStatusID,
                string varChequeStatus,
            DateTime varFromDate,
            DateTime varToDate,
                string varAccountDataSetName,
                string varAccountTableName,
                DataSet varAccountxmlText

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_cash_bank_book";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBussinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartofaccountID", varChartofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountID", varAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChequeStatusID", varChequeStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDataSetName", varAccountDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountTableName", varAccountTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountxmlText", (varAccountxmlText == null ? "" : varAccountxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_cash_bank_book");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_cash_bank_book"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Cash_Bank_Book, 0);

                    //if (varSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.Cash_Bank_Book)
                    //{
                    //    (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "CASH BANK BOOK";
                    //}
                    //else if (varSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.Bank_Reconciliation)
                    //{
                    //    (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "BANK RECONCILIATION";
                    //}

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDomainText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrComapnyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrAccountGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountGroupCode, varAccountGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountCode, varAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrChequeStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varChequeStatus;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_cash_bank_book"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Cash_Bank_Book + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful AccountWise_Bank_Reconsilation
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
                byte varNatureOfBussinessID,
                string varNatureOfBusiness,
                int varChartofaccountID,
                string varChartofaccountCode,
                string varChartofaccount,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varAccountGroupID,
                string varAccountGroupCode,
                string varAccountGroup,
                int varAccountID,
                string varAccountCode,
                string varAccount,
                byte varChequeStatusID,
                string varChequeStatus,
                 DateTime varFromDate,
                 DateTime varToDate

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_bank_Reconciliation";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBussinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartofaccountID", varChartofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountID", varAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChequeStatusID", varChequeStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_bank_Reconciliation");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_bank_Reconciliation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Bank_Reconciliation, 0);


                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrNatureofbusinessText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrComapnyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrAccountGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountGroupCode, varAccountGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountCode, varAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrChequeStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varChequeStatus;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection_New(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_bank_Reconciliation"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Cash_Bank_Book + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Cash_Flow
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varChartOfAccountID,
                string varChartofaccountCode,
                string varChartofaccount,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                byte varNatureOfBussinessID,
                string varNatureOfBusiness,
                bool varIncludeZeroInformation,
                byte varSelectionTypeID,
                string varSelectionAccountType,
                DateTime varFromDate,
                DateTime varToDate,
                string varAccountDataSetName,
                string varAccountTableName,
                DataSet varAccountxmlText

            )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();

                //For Main Header
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_cashflow";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBussinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDataSetName", varAccountDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountTableName", varAccountTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountxmlText", (varAccountxmlText == null ? "" : varAccountxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", BL_Common.Common.Enum_SituationID.None);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_cashflow");
                //End of Main Header


                //For Inflow
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_cashflow";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBussinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDataSetName", varAccountDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountTableName", varAccountTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountxmlText", (varAccountxmlText == null ? "" : varAccountxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", BL_Common.Common.Enum_SituationID.One);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt1, "usp_rpt_select_acc_cashflow");
                //End of InFlow

                //For OutFlow
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_cashflow";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBussinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDataSetName", varAccountDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountTableName", varAccountTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountxmlText", (varAccountxmlText == null ? "" : varAccountxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", BL_Common.Common.Enum_SituationID.Two);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_acc_cashflow");
                //End of OutFlow





                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_cashflow"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Account_Cash_Flow, 0);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_CashFlow.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_CashFlow.rpt - 01"], BL_Common.Common.Enum_SoftwareComponent.Administrator);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrNatureOfBusinessText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrComapnyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrAccountTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionAccountType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.Subreports["rpt_subrpt_CashFlow.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_acc_cashflow"]);
                    myReportDocument.Subreports["rpt_subrpt_CashFlow.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_acc_cashflow"]);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_cashflow"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Cash_Flow + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Yearly_Summary_activity
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varNatureOfBussinessID,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               int varAccountID,
               string varAccountCode,
               string varAccount,
               byte varCurrencyID,
               string varCurrency,
               bool varIsAccountGroup,
               bool varIsLedgerGroup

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Yearly_Summary_activity";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountID", varAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsAccountGroup", varIsAccountGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLedgerGroup", varIsLedgerGroup);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Yearly_Summary_activity");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Yearly_Summary_activity"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDomainText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountCode, varAccount);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrAccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varIsAccountGroup ? "Account Group" : "Account";

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Yearly_Summary_activity"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_KPI
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               int varCompanyCalendarID,
               int varLevel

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_KPI_sale";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyCalendarID", varCompanyCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Level", varLevel);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_KPI_sale");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_KPI_sale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Sales_KPI, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_KPI_sale"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Sales_KPI + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful HR_KPI
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               int varCompanyCalendarID,
               int varCompanyPayrollCalendarID,
               int varLevel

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_KPI_HR";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyCalendarID", varCompanyCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyPayrollCalendarID", varCompanyPayrollCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Level", varLevel);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_KPI_HR");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_KPI_HR"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Sales_KPI, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_KPI_HR"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Sales_KPI + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Finance_KPI
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               int varCompanyCalendarID,
               int varCompanyChartOfAccountID,
               int varLevel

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_KPI_finance";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyCalendarID", varCompanyCalendarID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyChartOfAccountID", varCompanyChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Level", varLevel);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_KPI_finance");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_KPI_finance"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Sales_KPI, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_KPI_finance"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Sales_KPI + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Interim_Profitability
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varNatureOfBussinessID,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               bool varSummary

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Yearly_Summary_activity_Interim_Profitability";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Summary", varSummary);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Yearly_Summary_activity_Interim_Profitability");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Yearly_Summary_activity_Interim_Profitability"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Yearly_Summary_Activity, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDomainText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountCode, varAccount);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrAccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varIsAccountGroup ? "Account Group" : "Account";

                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Yearly_Summary_activity_Interim_Profitability"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Interim_Profitability + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Asset_Initial_Balance
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            int varAssetClassDefinationID,
            string varAssetClassCode,
            string varAssetClass,
            int varAssetLocationID,
            string varAssetLocationCode,
            string varAssetLocation,
            int varDepreciationCategoryID,
            string varDepreciationCategoryCode,
            string varDepreciationCategory,
            byte varCurrencyID,
            string varCurrency,
            byte varGroupByID,
            string varGroupBy,
            bool varHideHeader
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_FI_aa_tassetinitialbalance";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetClassDefinationID", varAssetClassDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepreciationCategoryID", varDepreciationCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_FI_aa_tassetinitialbalance");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_FI_aa_tassetinitialbalance"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Asset_Initial_Balance, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAssetClassText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAssetClassCode, varAssetClass);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAssetLocationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAssetLocationCode, varAssetLocation);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepreciationCategoryCode, varDepreciationCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;

                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrGroupByText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGroupBy;
                    myReportDocument.DataDefinition.FormulaFields["GroupBy"].Text = varGroupByID.ToString();
                    myReportDocument.DataDefinition.FormulaFields["HideHeaderField"].Text = varHideHeader.ToString();
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_FI_aa_tassetinitialbalance"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Asset_Information
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            int varAssetClassDefinationID,
            string varAssetClassCode,
            string varAssetClass,
            int varAssetLocationID,
            string varAssetLocationCode,
            string varAssetLocation,
            int varDepreciationCategoryID,
            string varDepreciationCategoryCode,
            string varDepreciationCategory,
            byte varCurrencyID,
            string varCurrency,
            byte varGroupByID,
            string varGroupBy,
            byte varAssetStatusID,
            string varAssetStatus,
            DateTime varFromDate,
            DateTime varToDate,
            bool varHideHeader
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_FI_aa_massetinformation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetClassDefinationID", varAssetClassDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepreciationCategoryID", varDepreciationCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetStatusID", varAssetStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_FI_aa_massetinformation");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_FI_aa_massetinformation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAssetClassText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAssetClassCode, varAssetClass);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAssetLocationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAssetLocationCode, varAssetLocation);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepreciationCategoryCode, varDepreciationCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAssetStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAssetStatus;


                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrGroupByText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGroupBy;
                    myReportDocument.DataDefinition.FormulaFields["GroupBy"].Text = varGroupByID.ToString();
                    myReportDocument.DataDefinition.FormulaFields["HideHeaderField"].Text = varHideHeader.ToString();
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_FI_aa_massetinformation"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Asset_Assignment
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            int varAssetClassDefinationID,
            string varAssetClassDefinationCode,
            string varAssetClassDefination,
            int varAssetLocationID,
            string varAssetLocationCode,
            string varAssetLocation,
            int varDepreciationCategoryID,
            string varDepreciationCategoryCode,
            string varDepreciationCategory,
            byte varCurrencyID,
            string varCurrency,
            DateTime varAsOnDate,
            bool varHideHeader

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_FI_aa_tassetassignment ";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetClassDefinationID", varAssetClassDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepreciationCategoryID", varDepreciationCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_FI_aa_tassetassignment ");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_FI_aa_tassetassignment "], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Asset_Assignment, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAssetClassText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAssetClassDefinationCode, varAssetClassDefination);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAssetLocationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAssetLocationCode, varAssetLocation);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepreciationCategoryCode, varDepreciationCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAsOnDate.ToShortDateString();
                    myReportDocument.DataDefinition.FormulaFields["HideHeaderField"].Text = varHideHeader.ToString();
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.DataDefinition.FormulaFields["GroupBy"].Text = varGroupByID.ToString();
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_FI_aa_tassetassignment "]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Asset_Disposal
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            int varAssetClassDefinationID,
            string varAssetClassDefinationCode,
            string varAssetClassDefination,
            int varAssetLocationID,
            string varAssetLocationCode,
            string varAssetLocation,
            int varDepreciationCategoryID,
            string varDepreciationCategoryCode,
            string varDepreciationCategory,
            byte varCurrencyID,
            string varCurrency,
            byte varRetirementTypeID,
            string varRetirementType,
            DateTime varFromDate,
            DateTime varToDate,
            bool varHideHeader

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_FI_aa_tassetdisposal ";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetClassDefinationID", varAssetClassDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DepreciationCategoryID", varDepreciationCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RetirementTypeID", varRetirementTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_FI_aa_tassetdisposal  ");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_FI_aa_tassetdisposal  "], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Asset_Disposal, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAssetClassText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAssetClassDefinationCode, varAssetClassDefination);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAssetLocationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAssetLocationCode, varAssetLocation);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDepCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDepreciationCategoryCode, varDepreciationCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRetirementType"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRetirementType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.DataDefinition.FormulaFields["HideHeaderField"].Text = varHideHeader.ToString();

                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.DataDefinition.FormulaFields["GroupBy"].Text = varGroupByID.ToString();
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_FI_aa_tassetdisposal  "]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Account + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Account_balance_general
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
            byte varNatureOfBusinessID,
            string varNatureOfBusiness,
            int varChartOfAccountID,
            string varChartofaccountCode,
            string varChartofaccount,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            bool varIsLedgerGroup,
            bool varIsConsolidated,
            int varParentAccountGroupID,
            int varGeneralLedgerAccountGroupID,
            int varAccountGroupID,
            string varAccountCode,
            string varAccount,
            DateTime varFromDate,
            DateTime varToDate,
            bool varIncludeZeroBalance,
            byte varSelectionTypeID,
            string varSelection,
            string varAccountDataSetName,
            string varAccountTableName,
            DataSet varAccountxmlText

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Account_balance_general";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLedgerGroup", varIsLedgerGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsConsolidated", varIsConsolidated);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentAccountGroupID", varParentAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GeneralLedgerAccountGroupID", varGeneralLedgerAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroBalance", varIncludeZeroBalance);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDataSetName", varAccountDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountTableName", varAccountTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountxmlText", (varAccountxmlText == null ? "" : varAccountxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Account_balance_general");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Account_balance_general"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance, (short)BL_Common.Common.Enum_Auto_MM_ReportType.General);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDomainText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountCode, varAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelection;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Account_balance_general"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Account_breakdown
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             byte varNatureOfBusinessID,
             string varNatureOfBusiness,
             int varChartOfAccountID,
             string varChartofaccountCode,
             string varChartofaccount,
             int varCompanyID,
             string varCompanyCode,
             string varCompany,
             int varAccountGroupID,
             string varAccountGroupCode,
             string varAccountGroup,
             int varAccountID,
             string varAccountCode,
             string varAccount,
             bool varIsAccountGroup,
             bool varIsLedgerGroup,
             bool varIsConsoliDated,
             bool varIncludeZeroBalance,
             DateTime varFromDate,
             DateTime varToDate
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Account_breakdown";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsAccountGroup", varIsAccountGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLedgerGroup", varIsLedgerGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsConsoliDated", varIsConsoliDated);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroBalance", varIncludeZeroBalance);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Account_breakdown");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Account_breakdown"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDomainText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    //if (varIsAccountGroup)
                    //{
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrAccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Account group";
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountGroupCode, varAccountGroup);
                    //}
                    //else
                    //{
                    //    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Account";
                    //    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountCode, varAccount);
                    //}
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Account_breakdown"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Breakdown + ");", true);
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
               int varParentCostCenterID,
               string varParentCostCenterCode,
               string varParentCostCenter,
               int varCostCenterID,
               byte varCurrencyID,
               byte varSelectionType,
               string varSelection,
               DateTime varFromDate,
               DateTime varToDate,
               bool varIsAccountGroup,
               bool varIsLedgerGroup,
               int varAccountID,
               string varAccountCode,
               string varAccount,
               bool varIndivisual,
               bool varShowPhaseWise,
               bool varIncludezerobalance,
               bool varDisplayInformationInLocalCurrency,
               bool varIndividualPages,
               string varLedger_Stmt_Acct_ActyDataSetName,
               string varLedger_Stmt_Acct_ActyTableName,
               DataSet varLedger_Stmt_Acct_ActyxmlText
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

                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_costcenter_Statement_Account_Activity";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentCostCenterID", varParentCostCenterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsAccountGroup", varIsAccountGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLedgerGroup", varIsLedgerGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountID", varAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Indivisual", varIndivisual);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowPhaseWise", varShowPhaseWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Includezerobalance", varIncludezerobalance);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayInformationInLocalCurrency", varDisplayInformationInLocalCurrency);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyDataSetName", varLedger_Stmt_Acct_ActyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyTableName", varLedger_Stmt_Acct_ActyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyxmlText", (varLedger_Stmt_Acct_ActyxmlText == null ? "" : varLedger_Stmt_Acct_ActyxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_costcenter_Statement_Account_Activity");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_costcenter_Statement_Account_Activity"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdNatureofbusiness"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdChartofaccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCompany"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdParentCostCenter"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varParentCostCenterCode, varParentCostCenter);
                    (myReportDocument.ReportDefinition.ReportObjects["txtAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountCode, varAccount);

                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrIncludeBranchUnderCostCenter"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = (!varIndivisual).ToString() ;
                    myReportDocument.DataDefinition.FormulaFields["IncludeBalanceUnderBranchCostCenter"].Text = (!varIndivisual).ToString();
                    if (varIsAccountGroup)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtAccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Account group";
                    }
                    else
                    {
                        if (varIsLedgerGroup)
                        {
                            (myReportDocument.ReportDefinition.ReportObjects["txtAccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Ledger group";
                        }
                        else
                        {
                            (myReportDocument.ReportDefinition.ReportObjects["txtAccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "General ledger";
                        }
                    }

                    if (varIndivisual)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtEffectingCostCenterHeader"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtEffectingCostCenterValue"].ObjectFormat.EnableSuppress = true;
                    }
                    else
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtEffectingCostCenterHeader"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtEffectingCostCenterValue"].ObjectFormat.EnableSuppress = false;
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelection;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_costcenter_Statement_Account_Activity"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Cost_Center_Statement_New
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
                int varCompanyID,
             int varCostCenterID,
             string varCostCenter,
             DateTime varFromDate,
             DateTime varToDate,
             int varSituationID
            )
        {
            DataSet SQL_ReportDataSet = new DataSet();


            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;

                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_CTRL_tcostcenter_Statement";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CostCenter", varCostCenter);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_CTRL_tcostcenter_Statement");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_select_CTRL_tcostcenter_Statement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_select_CTRL_tcostcenter_Statement"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Cost_Center_Statement + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Ledger_Statement_Detail_Account_Activity
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponent,
               short varReportTypeID,
               bool varShowPhaseWise,
               bool varIsConsolidated,
               bool varIsLedgerStatement,
               byte varNatureOfBusinessID,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               byte varCurrencyID,
               int varGLAccountGroupID,
               string varGLAccountGroupCode,
               string varGLAccountGroup,
               int varGLAccountID,
               string varGLAccountCode,
               string varGLAccount,
               byte varSelectionType,
               string varSelection,
               DateTime varFromDate,
               DateTime varToDate,
               bool varIsAccountGroup,
               bool varIsLedgerGroup,
               bool varIncludeZeroBalance,
               bool varIndividualPages,
               bool varDisplayInformationInLocalCurrency,
               string varLedger_Stmt_Acct_ActyDataSetName,
               string varLedger_Stmt_Acct_ActyTableName,
               DataSet varLedger_Stmt_Acct_ActyxmlText,
                 int OrganizationUnitID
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
                //SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Ledger_Statement_Account_Activity";
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Ledger_Statement_Account_Activity";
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

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varGLAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountID", varGLAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsAccountGroup", varIsAccountGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLedgerGroup", varIsLedgerGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsConsolidated", varIsConsolidated);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LedgerStatement", varIsLedgerStatement);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowPhaseWise", varShowPhaseWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Includezerobalance", varIncludeZeroBalance);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayInformationInLocalCurrency", varDisplayInformationInLocalCurrency);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyDataSetName", varLedger_Stmt_Acct_ActyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyTableName", varLedger_Stmt_Acct_ActyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyxmlText", (varLedger_Stmt_Acct_ActyxmlText == null ? "" : varLedger_Stmt_Acct_ActyxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", OrganizationUnitID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Ledger_Statement_Account_Activity");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Ledger_Statement_Account_Activity"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Account_Activity, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDomainText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrAccountGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGLAccountGroupCode, varGLAccountGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGLAccountCode, varGLAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelection;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    if (varSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement)
                    {

                        myReportDocument.ReportDefinition.Sections["secOpeningClosingFooterSummary"].SectionFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.Sections["secReportFooter1"].SectionFormat.EnableSuppress = false;
                        if (varReportTypeID == Convert.ToInt16(BL_Common.Common.Enum_Auto_MM_ReportType.Detail))
                        {
                            //(myReportDocument.ReportDefinition.ReportObjects["txtReportTitle1"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "LEDGER STATEMENT [DETAIL]";
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"].ObjectFormat.EnableSuppress = false;
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle1"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle2"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.Sections["secOpeningClosingFooterSummary"].SectionFormat.EnableSuppress = true;
                        }
                        else
                        {
                            //(myReportDocument.ReportDefinition.ReportObjects["txtReportTitle1"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "LEDGER STATEMENT [SUMMARY]";
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle1"].ObjectFormat.EnableSuppress = false;
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle2"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.Sections["secOpeningClosingFooterSummary"].SectionFormat.EnableSuppress = false;
                        }
                    }
                    else if (varSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Activity)
                    {
                        //(myReportDocument.ReportDefinition.ReportObjects["txtReportTitle1"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "ACCOUNT ACTIVITY";
                        myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtReportTitle1"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtReportTitle2"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.Sections["secOpeningClosingFooterSummary"].SectionFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.Sections["secReportFooter1"].SectionFormat.EnableSuppress = true;
                    }

                    myReportDocument.DataDefinition.FormulaFields["IsAccountGrp"].Text = varIsAccountGroup.ToString();
                    myReportDocument.DataDefinition.FormulaFields["IsLedgerGrp"].Text = varIsLedgerGroup.ToString();

                    myReportDocument.ReportDefinition.Sections["secGrpHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Ledger_Statement_Account_Activity"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    if (varSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement)
                    {
                        ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement + ");", true);
                    }
                    else if (varSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Activity)
                    {
                        ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Activity + ");", true);
                    }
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Ledger_Statement_Detail_Account_Activity_New
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              short varSoftwareSubComponent,
              short varReportTypeID,
              bool varShowPhaseWise,
              bool varIsConsolidated,
              bool varIsLedgerStatement,
              byte varNatureOfBusinessID,
              string varNatureOfBusiness,
              int varChartofaccountID,
              string varChartofaccountCode,
              string varChartofaccount,
              int varCompanyID,
              string varCompanyCode,
              string varCompany,
              byte varCurrencyID,
              int varGLAccountGroupID,
              string varGLAccountGroupCode,
              string varGLAccountGroup,
              int varGLAccountID,
              string varGLAccountCode,
              string varGLAccount,
              byte varSelectionType,
              string varSelection,
              DateTime varFromDate,
              DateTime varToDate,
              bool varIsAccountGroup,
              bool varIsLedgerGroup,
              bool varIncludeZeroBalance,
              bool varIndividualPages,
              bool varDisplayInformationInLocalCurrency,
              string varLedger_Stmt_Acct_ActyDataSetName,
              string varLedger_Stmt_Acct_ActyTableName,
              DataSet varLedger_Stmt_Acct_ActyxmlText,
              int varOrderby,
              bool varShowRemarkParticular,
                 int varOrganizationunitID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Ledger_Statement_Account_Activity";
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

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varGLAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountID", varGLAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsAccountGroup", varIsAccountGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLedgerGroup", varIsLedgerGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsConsolidated", varIsConsolidated);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LedgerStatement", varIsLedgerStatement);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowPhaseWise", varShowPhaseWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Includezerobalance", varIncludeZeroBalance);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayInformationInLocalCurrency", varDisplayInformationInLocalCurrency);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyDataSetName", varLedger_Stmt_Acct_ActyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyTableName", varLedger_Stmt_Acct_ActyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyxmlText", (varLedger_Stmt_Acct_ActyxmlText == null ? "" : varLedger_Stmt_Acct_ActyxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrderBy", varOrderby);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRemarkParticular", varShowRemarkParticular);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationunitID);



                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Ledger_Statement_Account_Activity");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Ledger_Statement_Account_Activity"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection_New(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Ledger_Statement_Account_Activity"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;

                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement + ");", true);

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




        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_purchase_Invoice
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
                    short varSoftwareSubComponentID,
                    int varOrganizationUnitID,
                    int varSupplierDirectInvoiceID,
                    int varReferenceID,
                    DataSet SQL_ReportDataSet_SubRpt1,
                    //-----------------------------------------------------------------
                    short varModuleSoftwaresubcomponentID,
                    int varModuleID,
                    int varModuleReferenceID,
                    int varGroupTCDID,
                    DateTime varTransactionDate,
                    byte varReportTypeID,
                    byte varSituationID
            )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_acc_tsupplierdirectinvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDirectInvoiceID", varSupplierDirectInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseCategoryID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExpenseTypeAccountDefinationID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.NullDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.NullDate);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_PM_acc_tsupplierdirectinvoice");

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_FI_acc_common_tcddetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varModuleSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDLevelID", BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDTypeID", BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.OTHER);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_FI_acc_common_tcddetail");

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_Admin_mclassdetailInformation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", BL_Common.Common.Enum_Auto_admin_infotype.Address);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Contact);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt3, "usp_rpt_select_Admin_mclassdetailInformation");



                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsupplierdirectinvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice, 0);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt - 01"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_FI_acc_common_tcddetail"]);
                    myReportDocument.Subreports["rpt_mm_Subrpt_Address_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsupplierdirectinvoice"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + varSoftwareSubComponentID + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Debit_Credit_Note
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             int varChartOfAccountID,
             string varChartOfAccountcode,
             string varChartOfAccount,
             int varCompanyID,
             string varCompanyCode,
             string varCompany,
             byte varNatureOfBussinessID,
             int varGeneralLedgerAccountID,
             string varGeneralLedgerAccountcode,
             string varGeneralLedgerAccount,
             string varNatureOfBusiness,
             byte varCurrencyID,
             string varCurrency,
             DateTime varFromDate,
             DateTime varToDate,
             byte varSituationID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_Acc_Creditdebitnote";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBussinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_Acc_Creditdebitnote");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_Acc_Creditdebitnote"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Debit_Credit_Note, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdNatureofbusiness"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdChartofaccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartOfAccountcode, varChartOfAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCompany"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdAccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varGeneralLedgerAccountcode, varGeneralLedgerAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_Acc_Creditdebitnote"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Balance_Sheet
      (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varChartOfAccountID,
            int varCompanyID,
            byte varNatureOfBussinessID,
            byte varReportTypeID,
            DateTime varFromDate,
            DateTime varToDate,
            bool varIncludeZeroInformation,
            bool varIndividualPages,
            byte varSelectionlevel,
            byte varSituationID,
            string varReprotType,
            string varNatureOfBusiness,
            string varChartOfAccountcode,
            string varChartOfAccount,
            string varCompanyCode,
            string varCompany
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Balancesheet";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Selectionlevel", varSelectionlevel);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Balancesheet");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Balancesheet"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Balance_Sheet, varReportTypeID);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdReporttypr"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varReprotType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdNatureofbusiness"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdChartofaccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartOfAccountcode, varChartOfAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCompany"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrduptodate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varSelectionlevel);
                    if (varSelectionlevel != 1)
                    {
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    }
                    //if (varReportTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Standard_Detail))
                    //{
                    //    #region Intrim
                    //    if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //    {
                    //        //Group 1
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //        //Group1 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup1"].ObjectFormat.EnableSuppress = false;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup1"].ObjectFormat.EnableSuppress = false;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup1"].ObjectFormat.EnableSuppress = false;
                    //        //Group 1 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = true;

                    //        //Group 2
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                    //        //Group 2 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup2"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup2"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup2"].ObjectFormat.EnableSuppress = true;
                    //        //Group 2 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;

                    //        //Group 3
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //        // Group 3 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup3"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup3"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup3"].ObjectFormat.EnableSuppress = true;
                    //        //Group 3 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;

                    //        //sec field
                    //        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;


                    //    }
                    //    else if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    //    {


                    //        //Group 1
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //        //Group1 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup1"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup1"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup1"].ObjectFormat.EnableSuppress = true;
                    //        //Group 1 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;

                    //        //Group 2
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //        //Group 2 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup2"].ObjectFormat.EnableSuppress = false;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup2"].ObjectFormat.EnableSuppress = false;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup2"].ObjectFormat.EnableSuppress = false;
                    //        //Group 2 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;

                    //        //Group 3
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //        // Group 3 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup3"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup3"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup3"].ObjectFormat.EnableSuppress = true;
                    //        //Group 3 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;

                    //        //sec field
                    //        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;

                    //    }
                    //    else if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    //    {

                    //        //Group 1
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //        //Group1 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup1"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup1"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup1"].ObjectFormat.EnableSuppress = true;
                    //        //Group 1 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;

                    //        //Group 2
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //        //Group 2 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup2"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup2"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup2"].ObjectFormat.EnableSuppress = true;
                    //        //Group 2 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;

                    //        //Group 3
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //        // Group 3 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup3"].ObjectFormat.EnableSuppress = false;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup3"].ObjectFormat.EnableSuppress = false;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup3"].ObjectFormat.EnableSuppress = false;
                    //        //Group 3 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;

                    //        //sec field
                    //        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;


                    //    }
                    //    else if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    //    {

                    //        //Group 1
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //        //Group1 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup1"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup1"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup1"].ObjectFormat.EnableSuppress = true;
                    //        //Group 1 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;

                    //        //Group 2
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //        //Group 2 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup2"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup2"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup2"].ObjectFormat.EnableSuppress = true;
                    //        //Group 2 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;

                    //        //Group 3
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //        // Group 3 Field
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup3"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionGroup3"].ObjectFormat.EnableSuppress = true;
                    //        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup3"].ObjectFormat.EnableSuppress = true;
                    //        //Group 3 Footer
                    //        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;

                    //        //sec field
                    //        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = false;


                    //    }
                    //    #endregion
                    //}
                    //else
                    //{
                    //    #region Standard_Detail
                    //    if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //    {
                    //        //Group 1
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //        //Group1 Field
                    //        // myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup1"].ObjectFormat.EnableSuppress = false;

                    //        //Group 2
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                    //        //Group 2 Field
                    //        //myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup2"].ObjectFormat.EnableSuppress = true;


                    //        //Group 3
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //        // Group 3 Field
                    //        // myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup3"].ObjectFormat.EnableSuppress = true;

                    //        //sec field
                    //        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;


                    //    }
                    //    else if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    //    {


                    //        //Group 1
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //        //Group1 Field
                    //        //myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup1"].ObjectFormat.EnableSuppress = true;

                    //        //Group 2
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //        //Group 2 Field
                    //        //myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup2"].ObjectFormat.EnableSuppress = false;

                    //        //Group 3
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //        // Group 3 Field
                    //        //myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup3"].ObjectFormat.EnableSuppress = true;

                    //        //sec field
                    //        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;

                    //    }
                    //    else if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    //    {

                    //        //Group 1
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //        //Group1 Field
                    //        //myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup1"].ObjectFormat.EnableSuppress = true;

                    //        //Group 2
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //        //Group 2 Field
                    //        //myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup2"].ObjectFormat.EnableSuppress = true;

                    //        //Group 3
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //        // Group 3 Field
                    //        //myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup3"].ObjectFormat.EnableSuppress = false;

                    //        //sec field
                    //        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;


                    //    }
                    //    else if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    //    {

                    //        //Group 1
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //        //Group1 Field
                    //        //myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup1"].ObjectFormat.EnableSuppress = true;

                    //        //Group 2
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //        //Group 2 Field
                    //        //myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup2"].ObjectFormat.EnableSuppress = true;

                    //        //Group 3
                    //        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //        // Group 3 Field
                    //        //myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceGroup3"].ObjectFormat.EnableSuppress = true;

                    //        //sec field
                    //        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = false;


                    //    }
                    //    #endregion
                    //}


                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Balancesheet"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Balance_Sheet_Camparitive
      (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varChartOfAccountID,
            int varCompanyID,
            byte varNatureOfBusinessID,
            byte varReportTypeID,
            DateTime varFromDate,
            DateTime varToDate,
            bool varIncludeZeroInformation,
            bool varIndividualPages,
            byte varSelectionlevel,
            byte varSituationID,
            string varReprotType,
            string varNatureOfBusiness,
            string varChartOfAccountcode,
            string varChartOfAccount,
            string varCompanyCode,
            string varCompany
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Balancesheet_Comparative";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Selectionlevel", varSelectionlevel);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Balancesheet_Comparative");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Balancesheet_Comparative"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Balance_Sheet, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Comparative);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdReporttypr"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varReprotType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdNatureofbusiness"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdChartofaccount"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartOfAccountcode, varChartOfAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCompany"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrduptodate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varSelectionlevel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtColorText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = (myReportDocument.ReportDefinition.ReportObjects["Text14"] as CrystalDecisions.CrystalReports.Engine.TextObject).Color.ToString();
                    if (varSelectionlevel != 1)
                    {
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    }
                    //if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    //Group 1
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group1 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup1"].ObjectFormat.EnableSuppress = false;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = true;

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                    //    //Group 2 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    // Group 3 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;


                    //}
                    //else if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    //{

                    //    //Group 1
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group1 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup2"].ObjectFormat.EnableSuppress = false;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    // Group 3 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;

                    //}
                    //else if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    //{

                    //    //Group 1
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group1 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    // Group 3 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup3"].ObjectFormat.EnableSuppress = false;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;


                    //}
                    //else if (varSelectionlevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    //{
                    //    //Group 1
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group1 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    // Group 3 Field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = false;


                    //}
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Balancesheet_Comparative"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement + ");", true);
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





        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Account_Balance_Age
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
                byte varReportTypeID,
                string varReportType,
               byte varNatureOfBussinessID,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               int varAccountGroupID,
               string varAccountGroupCode,
            string varAccountGroup,
               int varAccountID,
               string varAccountCode,
               string varAccount,
               byte varSelectionType,
               string varSelection,
               string varGroupingType,
               bool varIsLegdgerGroup,
               bool varIsConsolidated,
               int varParentAccountGroupID,
               int varGeneralLedgerAccountGroupID,
               DateTime varFromDate,
               DateTime varToDate,
               bool varIncludeZeroInformation,
               string varAccount_Balance_AgeDataSetName,
               string varAccount_Balance_AgeTableName,
               DataSet varAccount_Balance_AgexmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Account_Balance_Age";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportType", varReportTypeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLedgerGroup", varIsLegdgerGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsConsolidated", varIsConsolidated);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentAccountGroupID", varParentAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GeneralLedgerAccountGroupID", varGeneralLedgerAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroBalance", varIncludeZeroInformation);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDataSetName", varAccount_Balance_AgeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountTableName", varAccount_Balance_AgeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountxmlText", (varAccount_Balance_AgexmlText == null ? "" : varAccount_Balance_AgexmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Account_Balance_Age");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Account_Balance_Age"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Age);

                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrNatureOfBusinessText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountGroupCode, varAccountGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountCode, varAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelection;
                    //(myReportDocument.ReportDefinition.ReportObjects["TxtHdrGroupingTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGroupingType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Account_Balance_Age"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_Account_Group
           (
              System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varChartOfAccountID,
                string varChartOfAccountCode,
                string varChartOfAccount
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_Acc_maccountgroup";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.RoleTypeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartofaccountID", varChartOfAccountID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_Acc_maccountgroup");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_Acc_maccountgroup"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCOAText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartOfAccountCode, varChartOfAccount);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_Acc_maccountgroup"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_General_Ledger_Account
           (
              System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varChartOfAccountID,
                string varChartOfAccountCode,
                string varChartOfAccount,
                bool varConsiderLoginInfo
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_Acc_mgeneralledgeraccount";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", objLogin_Information.LoginFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartofaccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderLoginInfo", varConsiderLoginInfo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_Acc_mgeneralledgeraccount");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_Acc_mgeneralledgeraccount"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCOAText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartOfAccountCode, varChartOfAccount);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_Acc_mgeneralledgeraccount"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Acc_Ledger_Initial_Balance
           (
              System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varChartOfAccountID,
                string varChartOfAccountCode,
                string varChartOfAccount,
                string varAccountGroup
            //int varAccountGroupID,
            //byte varSituationID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_FI_acc_tinitialbalance";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_FI_acc_tinitialbalance");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_FI_acc_tinitialbalance"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TInitialbalance, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAccountGroup;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_FI_acc_tinitialbalance"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MAccountGroup + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Account_Balance_Comparative
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varReportTypeID,
                string varReportType,
                byte varNatureOfBusinessID,
                string varNatureOfBusiness,
                int varChartofaccountID,
                string varChartofaccountCode,
                string varChartofaccount,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varAccountGroupID,
                string varAccountGroupCode,
                string varAccountGroup,
                int varAccountSubGroupID,
                int varAccountID,
                string varAccountCode,
                string varAccount,
                byte varSelectionType,
                string varSelection,
                string varGroupingType,
                bool varIncludeZeroInformation,
                bool varIsAccountGroup,
                bool varIsLedgerGroup,
                bool varIsConsoliDated,
                int varParentAccountGroupID,
                int varGeneralLedgerAccountGroupID,
                string varAccount_Balance_ComparativeDataSetName,
                string varAccount_Balance_ComparativeTableName,
                DataSet varAccount_Balance_ComparativexmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Account_balance_comparison";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportType", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsAccountGroup", varIsAccountGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLedgerGroup", varIsLedgerGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsConsoliDated", varIsConsoliDated);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentAccountGroupID", varParentAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GeneralLedgerAccountGroupID", varGeneralLedgerAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountSubGroupID", varAccountSubGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroBalance", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDataSetName", varAccount_Balance_ComparativeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountTableName", varAccount_Balance_ComparativeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountxmlText", (varAccount_Balance_ComparativexmlText == null ? "" : varAccount_Balance_ComparativexmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Account_balance_comparison");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Account_balance_comparison"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Comparative);

                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrNatureOfBusinessText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountGroupCode, varAccountGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varAccountCode, varAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelection;
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrGroupingTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGroupingType;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Account_balance_comparison"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Income_Expenditure_Standard_InTerim_Statement
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varNatureOfBusinessID,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               byte varReportTypeID,
               string varReportType,
               byte varSelectionLevel,
               byte varSituationID,
               DateTime varFromDate,
               DateTime varToDate,
               bool varIncludeZeroInformation,
               bool varIndividualPages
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Income_Expenditure";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionLevel", varSelectionLevel);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Income_Expenditure");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Income_Expenditure"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Income_Expenditure, varReportTypeID);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrReportTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varReportType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrNatureOfBusinessText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varSelectionLevel);

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    if (varSelectionLevel != 1)
                    {
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    }
                    #region Suppress Code
                    //if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup1"].ObjectFormat.EnableSuppress = false;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup2"].ObjectFormat.EnableSuppress = false;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false; ;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup3"].ObjectFormat.EnableSuppress = false;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofTransactionGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofClosingGroup3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = false;
                    //}
                    #endregion

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Income_Expenditure"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Income_Expenditure + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Income_Expenditure_Comparative
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               byte varNatureOfBusinessID,
               string varNatureOfBusiness,
               int varChartofaccountID,
               string varChartofaccountCode,
               string varChartofaccount,
               int varCompanyID,
               string varCompanyCode,
               string varCompany,
               byte varReportTypeID,
               string varReportType,
               byte varSelectionLevel,
               byte varSituationID,
               DateTime varFromDate,
               DateTime varToDate,
               bool varIncludeZeroInformation,
               bool varIndividualPages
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Income_Expenditure_Comparative";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionLevel", varSelectionLevel);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Income_Expenditure_Comparative");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Income_Expenditure_Comparative"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Income_Expenditure, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Comparative);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrReportTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varReportType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrNatureOfBusinessText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartofaccountCode, varChartofaccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varSelectionLevel);

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    if (varSelectionLevel != 1)
                    {
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    }
                    #region SuppressCode
                    //if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup1"].ObjectFormat.EnableSuppress = false;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup2"].ObjectFormat.EnableSuppress = false;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false; ;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup3"].ObjectFormat.EnableSuppress = false;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodPreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentperiodVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateCurrentyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodatePreviousyearGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofUptodateVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = false;
                    //}
                    #endregion

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Income_Expenditure_Comparative"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Income_Expenditure + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Trial_blance_standerd
   (
         System.Web.SessionState.HttpSessionState Session,
         Page page, ReportDocument myReportDocument,
         int varChartOfAccountID,
         int varCompanyID,
         byte varNatureOfBussinessID,
         byte varReportTypeID,
         byte varCurrencyID,
         string varCurrency,
         DateTime varFromDate,
         DateTime varToDate,
         bool varIncludeZeroInformation,
         bool varIndividualPages,
         bool varDisplayInformationInLocalCurrency,
         byte varSelectionlevel,
         byte varSituationID,
         byte varSelectionLevel,
         string varReprotType,
         string varNatureOfBusiness,
         string varChartOfAccountcode,
         string varChartOfAccount,
         string varCompanyCode,
         string varCompany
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Trial_balance_standard";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayInformationInLocalCurrency", varDisplayInformationInLocalCurrency);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Selectionlevel", varSelectionlevel);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Trial_balance_standard");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Trial_balance_standard"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Trial_Balance, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Standard);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrReportTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varReprotType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrNatureOfBusinessText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartOfAccountcode, varChartOfAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varSelectionLevel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varCurrency);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    if (varSelectionlevel != 1)
                    {
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    }
                    //if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;


                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    //{
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;

                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    //{
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;

                    //}
                    #region SuppressScript
                    if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    {
                        //Group 1 
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                        //Group 1  field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit5"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit5"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit5"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit5"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit5"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit5"].ObjectFormat.EnableSuppress = false;
                        //Group 1 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = true;
                        //

                        //Group 2
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                        //Group 2 field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit6"].ObjectFormat.EnableSuppress = true;
                        //Group 2 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;
                        //

                        //Group 3
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                        //Group 3 field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit7"].ObjectFormat.EnableSuppress = true;
                        //Group 3 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                        //

                        //sec field
                        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    }
                    else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    {
                        //Group 1 
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                        //Group 1  field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit5"].ObjectFormat.EnableSuppress = true;
                        //Group 1 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                        //

                        //Group 2
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                        //Group 2 field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit6"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit6"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit6"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit6"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit6"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit6"].ObjectFormat.EnableSuppress = false;

                        //Group 2 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;
                        //

                        //Group 3
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                        //Group 3 field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit7"].ObjectFormat.EnableSuppress = true;

                        //Group 3 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                        //

                        //sec field
                        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    }
                    else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    {
                        //Group 1 
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                        //Group 1  field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit5"].ObjectFormat.EnableSuppress = true;

                        //Group 1 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false; ;
                        //

                        //Group 2
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                        //Group 2 field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit6"].ObjectFormat.EnableSuppress = true;

                        //Group 2 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                        //

                        //Group 3
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                        //Group 3 field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit7"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit7"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit7"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit7"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit7"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit7"].ObjectFormat.EnableSuppress = false;

                        //Group 3 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                        //

                        //sec field
                        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    }
                    else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    {
                        //Group 1 
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                        //Group 1  field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit5"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit5"].ObjectFormat.EnableSuppress = true;

                        //Group 1 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                        //

                        //Group 2
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                        //Group 2 field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit6"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit6"].ObjectFormat.EnableSuppress = true;

                        //Group 2 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                        //

                        //Group 3
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                        //Group 3 field
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceDebit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofOpeningBalanceCredit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionDebit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofPeriodTransactionCredit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceDebit7"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["SumofClosingBalanceCredit7"].ObjectFormat.EnableSuppress = true;

                        //Group 3 Footer
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;
                        //

                        //sec field
                        myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = false;
                    }
                    #endregion


                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Trial_balance_standard"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Trial_blance_Comparative
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varChartOfAccountID,
            int varCompanyID,
            byte varNatureOfBussinessID,
            byte varReportTypeID,
            byte varCurrencyID,
            string varCurrency,
            DateTime varFromDate,
            DateTime varToDate,
            bool varIncludeZeroInformation,
            bool varIndividualPages,
            bool varDisplayInformationInLocalCurrency,
            byte varSelectionlevel,
            byte varSituationID,
            byte varSelectionLevel,
            string varReprotType,
            string varNatureOfBusiness,
            string varChartOfAccountcode,
            string varChartOfAccount,
            string varCompanyCode,
            string varCompany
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Trial_balance_comparative";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserId", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartOfAccountID", varChartOfAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBussinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayInformationInLocalCurrency", varDisplayInformationInLocalCurrency);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Selectionlevel", varSelectionlevel);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Trial_balance_comparative");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Trial_balance_comparative"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Trial_Balance, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Comparative);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrReportTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varReprotType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrNatureOfBusinessText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varNatureOfBusiness;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrChartOfAccountText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varChartOfAccountcode, varChartOfAccount);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varSelectionLevel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varCurrency);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    if (varSelectionlevel != 1)
                    {
                        myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    }
                    //if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;

                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    //{
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;

                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    //{
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;


                    //} 

                    //#region SuppressScript
                    //if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup1"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit1"].ObjectFormat.EnableSuppress = false;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = true;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 4
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel4"].SectionFormat.EnableSuppress = true;
                    //    //Group 4 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit4"].ObjectFormat.EnableSuppress = true;
                    //    //Group 4 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 5
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel5"].SectionFormat.EnableSuppress = true;
                    //    //Group 5 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit5"].ObjectFormat.EnableSuppress = true;
                    //    //Group 5 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary4"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 6
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel6"].SectionFormat.EnableSuppress = true;
                    //    //Group 6 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit6"].ObjectFormat.EnableSuppress = true;
                    //    //Group 6 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary5"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 7
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel7"].SectionFormat.EnableSuppress = true;
                    //    //Group 7 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit7"].ObjectFormat.EnableSuppress = true;
                    //    //Group 7 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary6"].SectionFormat.EnableSuppress = true;
                    //    //


                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup2"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit2"].ObjectFormat.EnableSuppress = false;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = true;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 4
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel4"].SectionFormat.EnableSuppress = true;
                    //    //Group 4 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit4"].ObjectFormat.EnableSuppress = true;
                    //    //Group 4 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 5
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel5"].SectionFormat.EnableSuppress = true;
                    //    //Group 5 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit5"].ObjectFormat.EnableSuppress = true;
                    //    //Group 5 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary4"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 6
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel6"].SectionFormat.EnableSuppress = true;
                    //    //Group 6 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit6"].ObjectFormat.EnableSuppress = true;
                    //    //Group 6 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary5"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 7
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel7"].SectionFormat.EnableSuppress = true;
                    //    //Group 7 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit7"].ObjectFormat.EnableSuppress = true;
                    //    //Group 7 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary6"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Three))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false; ;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup3"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit3"].ObjectFormat.EnableSuppress = false;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 4
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel4"].SectionFormat.EnableSuppress = true;
                    //    //Group 4 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit4"].ObjectFormat.EnableSuppress = true;
                    //    //Group 4 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 5
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel5"].SectionFormat.EnableSuppress = true;
                    //    //Group 5 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit5"].ObjectFormat.EnableSuppress = true;
                    //    //Group 5 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary4"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 6
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel6"].SectionFormat.EnableSuppress = true;
                    //    //Group 6 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit6"].ObjectFormat.EnableSuppress = true;
                    //    //Group 6 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary5"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 7
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel7"].SectionFormat.EnableSuppress = true;
                    //    //Group 7 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit7"].ObjectFormat.EnableSuppress = true;
                    //    //Group 7 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary6"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Four))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 4
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel4"].SectionFormat.EnableSuppress = false;
                    //    //Group 4 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit4"].ObjectFormat.EnableSuppress = false ;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit4"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit4"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit4"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup4"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit4"].ObjectFormat.EnableSuppress = false;
                    //    //Group 4 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 5
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel5"].SectionFormat.EnableSuppress = true;
                    //    //Group 5 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit5"].ObjectFormat.EnableSuppress = true;
                    //    //Group 5 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary4"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 6
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel6"].SectionFormat.EnableSuppress = true;
                    //    //Group 6 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit6"].ObjectFormat.EnableSuppress = true;
                    //    //Group 6 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary5"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 7
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel7"].SectionFormat.EnableSuppress = true;
                    //    //Group 7 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit7"].ObjectFormat.EnableSuppress = true;
                    //    //Group 7 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary6"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Five))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 4
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel4"].SectionFormat.EnableSuppress = false;
                    //    //Group 4 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit4"].ObjectFormat.EnableSuppress = true;
                    //    //Group 4 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 5
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel5"].SectionFormat.EnableSuppress = false;
                    //    //Group 5 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit5"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit5"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit5"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit5"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup5"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit5"].ObjectFormat.EnableSuppress = false;
                    //    //Group 5 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary4"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 6
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel6"].SectionFormat.EnableSuppress = true;
                    //    //Group 6 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit6"].ObjectFormat.EnableSuppress = true;
                    //    //Group 6 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary5"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 7
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel7"].SectionFormat.EnableSuppress = true;
                    //    //Group 7 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit7"].ObjectFormat.EnableSuppress = true;
                    //    //Group 7 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary6"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Six))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 4
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel4"].SectionFormat.EnableSuppress = false;
                    //    //Group 4 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit4"].ObjectFormat.EnableSuppress = true;
                    //    //Group 4 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 5
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel5"].SectionFormat.EnableSuppress = false ;
                    //    //Group 5 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit5"].ObjectFormat.EnableSuppress = true;
                    //    //Group 5 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary4"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 6
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel6"].SectionFormat.EnableSuppress = false;
                    //    //Group 6 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit6"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit6"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit6"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit6"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup6"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit6"].ObjectFormat.EnableSuppress = false;
                    //    //Group 6 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary5"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //Group 7
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel7"].SectionFormat.EnableSuppress = true;
                    //    //Group 7 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit7"].ObjectFormat.EnableSuppress = true;
                    //    //Group 7 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary6"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Seven))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 4
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel4"].SectionFormat.EnableSuppress = false;
                    //    //Group 4 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit4"].ObjectFormat.EnableSuppress = true;
                    //    //Group 4 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 5
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel5"].SectionFormat.EnableSuppress = false;
                    //    //Group 5 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit5"].ObjectFormat.EnableSuppress = true;
                    //    //Group 5 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary4"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 6
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel6"].SectionFormat.EnableSuppress = false ;
                    //    //Group 6 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit6"].ObjectFormat.EnableSuppress = true;
                    //    //Group 6 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary5"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 7
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel7"].SectionFormat.EnableSuppress = false;
                    //    //Group 7 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit7"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit7"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit7"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit7"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup7"].ObjectFormat.EnableSuppress = false;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit7"].ObjectFormat.EnableSuppress = false;
                    //    //Group 7 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary6"].SectionFormat.EnableSuppress = true;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = true;
                    //}
                    //else if (varSelectionLevel == Convert.ToByte(BL_Common.Common.Enum_SituationID.Eight))
                    //{
                    //    //Group 1 
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel1"].SectionFormat.EnableSuppress = false;
                    //    //Group 1  field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup1"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit1"].ObjectFormat.EnableSuppress = true;
                    //    //Group 1 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 2
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel2"].SectionFormat.EnableSuppress = false;
                    //    //Group 2 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup2"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit2"].ObjectFormat.EnableSuppress = true;
                    //    //Group 2 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 3
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel3"].SectionFormat.EnableSuppress = false;
                    //    //Group 3 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup3"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit3"].ObjectFormat.EnableSuppress = true;
                    //    //Group 3 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary2"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 4
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel4"].SectionFormat.EnableSuppress = false;
                    //    //Group 4 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup4"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit4"].ObjectFormat.EnableSuppress = true;
                    //    //Group 4 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary3"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 5
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel5"].SectionFormat.EnableSuppress = false;
                    //    //Group 5 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup5"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit5"].ObjectFormat.EnableSuppress = true;
                    //    //Group 5 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary4"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 6
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel6"].SectionFormat.EnableSuppress = false;
                    //    //Group 6 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup6"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit6"].ObjectFormat.EnableSuppress = true;
                    //    //Group 6 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary5"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //Group 7
                    //    myReportDocument.ReportDefinition.Sections["secAccountGroupLevel7"].SectionFormat.EnableSuppress = false;
                    //    //Group 7 field
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofPreviousYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearDebit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofCurrentYearCredit7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroup7"].ObjectFormat.EnableSuppress = true;
                    //    myReportDocument.ReportDefinition.ReportObjects["SumofVarianceGroupCredit7"].ObjectFormat.EnableSuppress = true;
                    //    //Group 7 Footer
                    //    myReportDocument.ReportDefinition.Sections["secGroupFooterSummary6"].SectionFormat.EnableSuppress = false;
                    //    //

                    //    //sec field
                    //    myReportDocument.ReportDefinition.Sections["secFieldValue"].SectionFormat.EnableSuppress = false;
                    //}
                    //#endregion

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Trial_balance_comparative"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Ledger_Statement + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pending_Advance_Debit_Credit_Note
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varPartyTypeSoftwaresubcomponentID,
                short varDocumentTypeSoftwaresubcomponentID,
                int varPartyID,
                byte varPartySelectionTypeID,
                DateTime varFromDate,
                DateTime varToDate,
                int varPartyGroupID,
                int varPartyCategoryID,
                string varPartyDataSetName,
                string varPartyTableName,
                DataSet varPartyxmlText,
                string varCustomerSelectionType,
                string varSupplierSelectionType,
                short varSelectedPartytype,
                string varSupplierGroupCode,
                string varSupplierGroup,
                string varSupplierCategoryCode,
                string varSupplierCategory,
                string varCustomerGroupCode,
                string varCustomerGroup,
                string varCustomerCategoryCode,
                string varCustomerCategory,
                string varSelectedvalue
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Pending_Advance_Credit_Debit_note";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyTypeSoftwaresubcomponentID", varPartyTypeSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentTypeSoftwaresubcomponentID", varDocumentTypeSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyID", varPartyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartySelectionTypeID", varPartySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyGroupID", varPartyGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyCategoryID", varPartyCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyDataSetName", varPartyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyTableName", varPartyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyxmlText", (varPartyxmlText == null ? "" : varPartyxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Pending_Advance_Credit_Debit_note");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Pending_Advance_Credit_Debit_note"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Pending_Advance_Debit_Credit_Note, 0);

                    if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer) == Convert.ToInt16(varSelectedPartytype))
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHrdpartygroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerGroupCode, varCustomerGroup);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHrdPartycategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerCategoryCode, varCustomerCategory);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHrdselection"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCustomerSelectionType;

                    }
                    else if (Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier) == Convert.ToInt16(varSelectedPartytype))
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHrdpartygroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierGroupCode, varSupplierGroup);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHrdPartycategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierCategoryCode, varSupplierCategory);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHrdselection"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSupplierSelectionType;
                    }
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectedvalue;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Pending_Advance_Credit_Debit_note"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Pending_Advance_Debit_Credit_Note + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUStatement
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varOUSelectionType,
                int varOrgUnitID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varSummaryInformation,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varReportTypeID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_organizationunit_statement";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrgUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Summeryinformation", varSummaryInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_organizationunit_statement");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_organizationunit_statement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Statement, varReportTypeID);


                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOUSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_organizationunit_statement"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Statement + ");", true);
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

        #endregion

        #region Advance_Payment_Register
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Advance_Payment_Register
        (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             int varCompanyID,
             string varCompanyCode,
             string varCompany,
             int varPaymentTypeID,
             string varPaymentTypeCode,
             string varPaymentType,
             DateTime varFromDate,
             DateTime varToDate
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_pm_acc_tsundrypayment_advancepaymentregistor";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTypeUserDefineTypeID", varPaymentTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_pm_acc_tsundrypayment_advancepaymentregistor");
                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_pm_acc_tsundrypayment_advancepaymentregistor"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Advance_Payment_Register, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPaymentTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPaymentTypeCode, varPaymentType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_pm_acc_tsundrypayment_advancepaymentregistor"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Advance_Payment_Register + ");", true);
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
        #endregion

        #region Non_Item_Based_Invoice_Register
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Non_Item_Based_Invoice_Register
        (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             int varPurchaseCategoryID,
             string varPurchaseCategoryCode,
             string varPurchaseCategory,
             int varPurchaseTypeID,
             string varPurchaseTypeCode,
             string varPurchaseType,
             DateTime varFromDate,
             DateTime varToDate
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_pm_acc_tsupplierdirectinvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDirectInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDirectInvoiceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", 5);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseCategoryID", varPurchaseCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExpenseTypeAccountDefinationID", varPurchaseTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_pm_acc_tsupplierdirectinvoice");
                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_pm_acc_tsupplierdirectinvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Non_Item_Based_Invoice, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPurchaseTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPurchaseTypeCode, varPurchaseType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPurchaseCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPurchaseCategoryCode, varPurchaseCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_pm_acc_tsupplierdirectinvoice"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ACC_Non_Item_Based_Invoice + ");", true);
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
        #endregion

        #region Account_Transaction_Report
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TSupplierAdvance
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varLoginRoleTypeID,
                int varLoginUserID,
                int varOrganizationUnitID,
                int varSupplierAdvanceID,
                int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_ACC_TSupplierAdvance";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierAdvanceID", varSupplierAdvanceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_PM_ACC_TSupplierAdvance");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_PM_ACC_TSupplierAdvance"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierAdvance, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_PM_ACC_TSupplierAdvance"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Account_Balance + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Debit_Credit_Note
          (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varOrganizationUnitID,
               int varCustomerDebitCreditNoteID,
               int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tcustomerdebitcreditnote";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDebitCreditNoteID", varCustomerDebitCreditNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tcustomerdebitcreditnote");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerdebitcreditnote"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerdebitcreditnote"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNote + ");", true);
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




        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Debit_Credit_Note_HSN
          (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varOrganizationUnitID,
               int varCustomerDebitCreditNoteID,
               int varReferenceID,
               int varCustomerCreditSoftwareSubComponentID,
               int varCustomerID,
               int varCurrencyID,
               int varCustomerBranchID,
                string varOUName
           )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt4 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt5 = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_rpt_Select_RM_acc_tcustomercreditnote_HSN";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCreditNoteID", varCustomerDebitCreditNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCreditSoftwareSubComponentID", varCustomerCreditSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "Usp_rpt_Select_RM_acc_tcustomercreditnote_HSN");


                if (varCustomerCreditSoftwareSubComponentID == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)
                {
                    SQL_MyDataAdapter = new SqlDataAdapter();
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_TItemDirectSale_KD";
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", 0);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt4, "usp_rpt_select_MM_TItemDirectSale_KD");
                }

                //Sub report 1 for company address
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_admin_mclassdetailinformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt1, "usp_rpt_select_admin_mclassdetailinformation");
                //Sub report 1

                //Sub report 2 for customer address
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_admin_mclassdetailinformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_admin_mclassdetailinformation");
                //Sub report 2


                //Sub report 7 for contact for customer 
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_admin_mclassdetailinformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", 1);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", 1);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infotype.Contact);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Contact);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt5, "usp_rpt_select_admin_mclassdetailinformation");
                //Sub report 7

                //Sub report 3 for tcd information
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_tcddetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", (int)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varCustomerDebitCreditNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt3, "usp_rpt_select_tcddetail");
                //Sub report 3

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["Usp_rpt_Select_RM_acc_tcustomercreditnote_HSN"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN, 0);

                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Tax_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRpt5.Tables[0]);

                    (myReportDocument.ReportDefinition.ReportObjects["txtCompanyName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOUName;
                    //(myReportDocument.ReportDefinition.ReportObjects["OUName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;                    

                    if (varCustomerCreditSoftwareSubComponentID == (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale)
                    {
                        myReportDocument.Subreports["rpt_mm_TDireectSale_KD.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt4.Tables[0]);
                    }

                    if (varCustomerCreditSoftwareSubComponentID == (int)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice)
                    {
                        if (objLogin_Information.LoginOrganizationUnitID == 0)
                        {
                            if (SQL_ReportDataSet.Tables[0].Rows.Count > 0)
                            {
                                (myReportDocument.ReportDefinition.ReportObjects["txtCompanyName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOUName;
                            }
                            else
                            {
                                if (objLogin_Information.LoginOrganizationUnit == "")
                                    (myReportDocument.ReportDefinition.ReportObjects["txtCompanyName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOUName;// objLogin_Information.LoginOrganizationUnit;
                                else
                                    (myReportDocument.ReportDefinition.ReportObjects["txtCompanyName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;

                            }
                        }
                        else
                        {
                            if (SQL_ReportDataSet.Tables[0].Rows.Count > 0)
                            {
                                (myReportDocument.ReportDefinition.ReportObjects["txtCompanyName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginCompany;
                            }
                            else
                            {
                                if (objLogin_Information.LoginOrganizationUnit == "")
                                    (myReportDocument.ReportDefinition.ReportObjects["txtOU"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOUName;// objLogin_Information.LoginOrganizationUnit;
                                else
                                    (myReportDocument.ReportDefinition.ReportObjects["txtOU"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;
                            }
                        }
                    }

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["Usp_rpt_Select_RM_acc_tcustomercreditnote_HSN"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Rm_acc_TCustomerCreditNote_HSN + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Debit_Credit_Note_Without_Invoice
          (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varOrganizationUnitID,
               int varCustomerDebitCreditNoteWOInvID,
               int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tcustomerdebitcreditnotewoinv";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDebitCreditNoteWOInvID", varCustomerDebitCreditNoteWOInvID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tcustomerdebitcreditnotewoinv");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerdebitcreditnotewoinv"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerdebitcreditnotewoinv"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDebitCreditNoteWOInv + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Advance_Receipt
       (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varCustomerDebitCreditNoteID,
            int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tCustomerAdvanceReceipt";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerAdvanceReceiptID", varCustomerDebitCreditNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tCustomerAdvanceReceipt");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tCustomerAdvanceReceipt"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tCustomerAdvanceReceipt"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerAdvanceReceipt + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Debit_Credit_Note
       (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varSupplierDebitCreditNoteID,
            int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_acc_tsupplierdebitcreditnote";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteID", varSupplierDebitCreditNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_PM_acc_tsupplierdebitcreditnote");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsupplierdebitcreditnote"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsupplierdebitcreditnote"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNote + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Debit_Credit_Note_Without_Invoice
       (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varSupplierDebitCreditNoteWOInvID,
            int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_acc_tsupplierdebitcreditnotewoinv";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDebitCreditNoteWOInvID", varSupplierDebitCreditNoteWOInvID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_PM_acc_tsupplierdebitcreditnotewoinv");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsupplierdebitcreditnotewoinv"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsupplierdebitcreditnotewoinv"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierDebitCreditNoteWOInv + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Order_Invoice
     (
          System.Web.SessionState.HttpSessionState Session,
          Page page, ReportDocument myReportDocument,
          int varOrganizationUnitID,
          int varSupplierOrderInvoiceID,
          int varReferenceID,
          DataSet SQL_ReportDataSet_SubRpt1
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_acc_tsupplierorderinvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierOrderInvoiceID", varSupplierOrderInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_PM_acc_tsupplierorderinvoice");
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, 0, varSupplierOrderInvoiceID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice);


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsupplierorderinvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice, 0);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    myReportDocument.Subreports["rpt_mm_Subrpt_Address_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsupplierorderinvoice"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSupplierOrderInvoice + ");", true);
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




        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Direct_Invoice
         (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              int varOrganizationUnitID,
              int varCustomerDirectInvoiceID,
              int varReferenceID,
              byte varReportTypeID,
              int varOfficeID,
              bool varForExport
          )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt5 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tcustomerdirectinvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDirectInvoiceID", varCustomerDirectInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tcustomerdirectinvoice");

                //BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet, BL_Common.Common.Enum_Auto_admin_infotype.Address, 0, varCustomerDirectInvoiceID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice);

                //BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRptSupplier, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier);
                //BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRptCompany, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Order_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany);
                //BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRptCustomer, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Shipping_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer);

                //if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerdirectinvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                //{

                //    if (varReportTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Proforma_Invoice) || varReportTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Commercial_Invoice))
                //    {
                //        //rpt_subrpt_ClassInformation.rpt - 03  -Comp
                //        //rpt_subrpt_ClassInformation.rpt - 01   -Supplier(Manuf)
                //        //rpt_subrpt_classinformation.rpt - 02  -Customer
                //        //rpt_subrpt_ClassInformation.rpt       -Manuf
                //        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 03"].SetDataSource(SQL_ReportDataSet_SubRptCompany.Tables[0]);
                //        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRptSupplier.Tables[0]);
                //        myReportDocument.Subreports["rpt_subrpt_classinformation.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRptCustomer.Tables[0]);
                //        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRptSupplier.Tables[0]);

                //    }
                //    else 
                //    {
                //        myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, varReportTypeID);
                //        BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                //        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                //        myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                //    }
                //    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerdirectinvoice"]);
                //    Session["Report"] = myReportDocument;
                //    page = HttpContext.Current.CurrentHandler as Page;
                //    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice + ");", true);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                //Sub report 1 for company address
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_admin_mclassdetailinformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", objLogin_Information.LoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt1, "usp_rpt_select_admin_mclassdetailinformation");
                //Sub report 1

                //Sub report 2 for customer address
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_admin_mclassdetailinformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infotype.Address);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varOfficeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_admin_mclassdetailinformation");
                //Sub report 2


                //Sub report 7 for contact for customer 
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_admin_mclassdetailinformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", 1);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", 1);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infotype.Contact);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Contact);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varOfficeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt5, "usp_rpt_select_admin_mclassdetailinformation");
                //Sub report 7

                //Sub report 3 for tcd information
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_tcddetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varCustomerDirectInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt3, "usp_rpt_select_tcddetail");
                //Sub report 3

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerdirectinvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, 0);

                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Tax_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRpt5.Tables[0]);

                    (myReportDocument.ReportDefinition.ReportObjects["txtCompanyName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;
                    (myReportDocument.ReportDefinition.ReportObjects["OUName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerdirectinvoice"]);
                    if (varForExport == false)
                    {
                        Session["Report"] = myReportDocument;
                        page = HttpContext.Current.CurrentHandler as Page;
                        ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale + ");", true);
                    }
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_Invoice
      (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varCustomerDirectInvoiceID,
           int varReferenceID,
           DataSet SQL_ReportDataSet_SubRpt1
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tcustomerdirectinvoice_saleinvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDirectInvoiceID", varCustomerDirectInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tcustomerdirectinvoice_saleinvoice");
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varCustomerDirectInvoiceID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice);


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerdirectinvoice_saleinvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Sale_Invoice);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerdirectinvoice_saleinvoice"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice + ");", true);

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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful DirectSales_Sales_Invoice
      (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
            short varSoftwareSubcomponentID,
           int varOrganizationUnitID,
           int varDirectSalesID,
           int varReferenceID,
           DataSet SQL_ReportDataSet_SubRpt1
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tdirectsale_saleinvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSalesID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tdirectsale_saleinvoice");
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, 0, varDirectSalesID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale);


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tdirectsale_saleinvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Sale_Invoice);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tdirectsale_saleinvoice"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + varSoftwareSubcomponentID + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CustomerOrderInvoice_Sales_Invoice
      (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varCustomerOrderInvoiceID,
           int varReferenceID,
           DataSet SQL_ReportDataSet_SubRpt1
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tcustomerorderinvoice_saleinvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerOrderInvoiceID", varCustomerOrderInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tcustomerorderinvoice_saleinvoice");
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, 0, varCustomerOrderInvoiceID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerorderinvoice_saleinvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Sale_Invoice);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerorderinvoice_saleinvoice"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SaleReturn_Sale_Return_Invoice
      (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varSaleReturnID,
           int varReferenceID,
           DataSet SQL_ReportDataSet_SubRpt1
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_tsalereturn_salereturninvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleReturnID", varSaleReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_tsalereturn_salereturninvoice");
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varSaleReturnID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn);


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tsalereturn_salereturninvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Sales_Return_Invoice);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tsalereturn_salereturninvoice"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Order_Invoice
         (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              int varOrganizationUnitID,
              int varCustomerOrderInvoiceID,
              int varReferenceID,
              byte varReportTypeID,
              DataSet SQL_ReportDataSet_SubRpt1
          )
        {
            DataSet SQL_ReportDataSet = new DataSet();

            DataSet SQL_ReportDataSet_SubRptSupplier = new DataSet();
            DataSet SQL_ReportDataSet_SubRptCompany = new DataSet();
            DataSet SQL_ReportDataSet_SubRptCustomer = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tcustomerorderinvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerOrderInvoiceID", varCustomerOrderInvoiceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tcustomerorderinvoice");

                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRptSupplier, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier);
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRptCompany, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Order_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany);
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRptCustomer, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Shipping_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer);
                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerorderinvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    if (varReportTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Proforma_Invoice) || varReportTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Commercial_Invoice))
                    {
                        //rpt_subrpt_ClassInformation.rpt - 03  -Comp
                        //rpt_subrpt_ClassInformation.rpt - 01   -Supplier(Manuf)
                        //rpt_subrpt_classinformation.rpt - 02  -Customer
                        //rpt_subrpt_ClassInformation.rpt       -Manuf
                        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 03"].SetDataSource(SQL_ReportDataSet_SubRptCompany.Tables[0]);
                        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRptSupplier.Tables[0]);
                        myReportDocument.Subreports["rpt_subrpt_classinformation.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRptCustomer.Tables[0]);
                        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRptSupplier.Tables[0]);

                    }
                    else
                    {
                        myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Standard);
                        BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                        myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    }
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomerorderinvoice"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerOrderInvoice + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sundry_Payment
     (
          System.Web.SessionState.HttpSessionState Session,
          Page page, ReportDocument myReportDocument,
          int varOrganizationUnitID,
          int varSundryPaymentID,
          int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_acc_tsundrypayment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SundryPaymentID", varSundryPaymentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_PM_acc_tsundrypayment");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsundrypayment"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsundrypayment"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TSundryPayment + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Voucher
   (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        int varVoucherID,
        int varReferenceID, int varVoucherTypeSoftwareSubComponentID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_FI_ACC_TJournalVoucher";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherID", varVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_FI_ACC_TJournalVoucher");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_FI_ACC_TJournalVoucher"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_FI_ACC_TJournalVoucher"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TVoucher + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Invoice_Payment
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varInvoicePaymentID,
            int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_acc_tinvoicepayment";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InvoicePaymentID", varInvoicePaymentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_PM_acc_tinvoicepayment");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tinvoicepayment"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tinvoicepayment"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TInvoicePayment + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Adjustment_Voucher
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              int varOrganizationUnitID,
              int varSupplierAdjustmentVoucherID,
              int varReferenceID,
              byte varSituationID
          )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet1 = new DataSet();
            DataSet SQL_ReportDataSet2 = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_acc_tsupplieradjustmentvoucher";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierAdjustmentVoucherID", varSupplierAdjustmentVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_PM_acc_tsupplieradjustmentvoucher");

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_RM_tsupplieradjustmentvoucher_tcustomeradjustmentvoucher_CreditDocInfo";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCustomerAdjustmentVoucherID", varSupplierAdjustmentVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreditDebitID", (byte)BL_Common.Common.Enum_DebitCredit.Credit);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", (byte)BL_Common.Common.Enum_SituationID.One);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet1, "usp_rpt_select_PM_RM_tsupplieradjustmentvoucher_tcustomeradjustmentvoucher_CreditDocInfo");

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_RM_tsupplieradjustmentvoucher_tcustomeradjustmentvoucher_CreditDocInfo";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCustomerAdjustmentVoucherID", varSupplierAdjustmentVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreditDebitID", (byte)BL_Common.Common.Enum_DebitCredit.Debit);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", (byte)BL_Common.Common.Enum_SituationID.One);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet2, "usp_rpt_select_PM_RM_tsupplieradjustmentvoucher_tcustomeradjustmentvoucher_CreditDocInfo");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsupplieradjustmentvoucher"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher, 0);
                    myReportDocument.Subreports["rpt_subrpt_Credit_Document_Information.rpt - 01"].SetDataSource(SQL_ReportDataSet2.Tables[0]);
                    myReportDocument.Subreports["rpt_subrpt_Credit_Document_Information.rpt"].SetDataSource(SQL_ReportDataSet1.Tables[0]);

                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_Credit_Document_Information.rpt - 01"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_Credit_Document_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tsupplieradjustmentvoucher"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Adjustment_Voucher
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              int varOrganizationUnitID,
              int varcustomerAdjustmentVoucherID,
              int varReferenceID
          )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet1 = new DataSet();
            DataSet SQL_ReportDataSet2 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tcustomeradjustmentvoucher";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@customerAdjustmentVoucherID", varcustomerAdjustmentVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tcustomeradjustmentvoucher");
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_RM_tsupplieradjustmentvoucher_tcustomeradjustmentvoucher_CreditDocInfo";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCustomerAdjustmentVoucherID", varcustomerAdjustmentVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreditDebitID", (byte)BL_Common.Common.Enum_DebitCredit.Credit);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", (byte)BL_Common.Common.Enum_SituationID.Two);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet1, "usp_rpt_select_PM_RM_tsupplieradjustmentvoucher_tcustomeradjustmentvoucher_CreditDocInfo");

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_RM_tsupplieradjustmentvoucher_tcustomeradjustmentvoucher_CreditDocInfo";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TSupplierAdjustmentVoucher);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCustomerAdjustmentVoucherID", varcustomerAdjustmentVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CreditDebitID", (byte)BL_Common.Common.Enum_DebitCredit.Debit);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", (byte)BL_Common.Common.Enum_SituationID.Two);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet2, "usp_rpt_select_PM_RM_tsupplieradjustmentvoucher_tcustomeradjustmentvoucher_CreditDocInfo");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomeradjustmentvoucher"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher, 0);
                    myReportDocument.Subreports["rpt_subrpt_Credit_Document_Information.rpt - 01"].SetDataSource(SQL_ReportDataSet2.Tables[0]);
                    myReportDocument.Subreports["rpt_subrpt_Credit_Document_Information.rpt"].SetDataSource(SQL_ReportDataSet1.Tables[0]);

                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_Credit_Document_Information.rpt - 01"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_Credit_Document_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tcustomeradjustmentvoucher"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_Acc_TCutomerAdjustmentVoucher + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sundry_Receipt
     (
         System.Web.SessionState.HttpSessionState Session,
         Page page, ReportDocument myReportDocument,
         int varOrganizationUnitID,
         int varSundryReceiptID,
         int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tsundryreceipt";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TSundryReceipt);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SundryReceiptID", varSundryReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tsundryreceipt");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tsundryreceipt"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TSundryReceipt, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tsundryreceipt"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TSundryReceipt + ");", true);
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




        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Invoice_Receipt
     (
         System.Web.SessionState.HttpSessionState Session,
         Page page, ReportDocument myReportDocument,
         int varOrganizationUnitID,
         int varInvoiceReceiptID,
         int varReferenceID
     )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet1 = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tinvoicereceipt";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InvoiceReceiptID", varInvoiceReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tinvoicereceipt");

                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet1, BL_Common.Common.Enum_Auto_admin_infotype.Address, 0, varInvoiceReceiptID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt);


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tinvoicereceipt"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt, 0);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tinvoicereceipt"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Invoice_Receipt_Bulk
   (
       System.Web.SessionState.HttpSessionState Session,
       Page page, ReportDocument myReportDocument,
       int varOrganizationUnitID,
       int varInvoiceReceiptID,
       int varReferenceID
   )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet1 = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tinvoicereceipt_Bulk";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt_Bulk);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InvoiceReceiptID", varInvoiceReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tinvoicereceipt_Bulk");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tinvoicereceipt_Bulk"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tinvoicereceipt_Bulk"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Salesman_Collection
     (
         System.Web.SessionState.HttpSessionState Session,
         Page page, ReportDocument myReportDocument,
         DateTime varTransactionDate,
         int varSalesPersonEmployeeID,
         string varSalesPersonEmployeeCode,
         string varSalesPersonEmployee,
         string varOrganizationUnit
     )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet1 = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_rm_acc_tsalesmancollectioninformation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_rm_acc_tsalesmancollectioninformation");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_rm_acc_tsalesmancollectioninformation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_rm_acc_tsalesmancollectioninformation"]);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOrganizationUnit;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesman"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesPersonEmployeeCode, varSalesPersonEmployee);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCollectionDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varTransactionDate.ToShortDateString();

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TInvoiceReceipt + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Journal_Voucher
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              int varOrganizationUnitID,
              int varJournalVoucherID,
              int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_FI_acc_tjournalvoucher";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherID", varJournalVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_FI_acc_tjournalvoucher");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_FI_acc_tjournalvoucher"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_FI_acc_tjournalvoucher"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Contra
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              int varOrganizationUnitID,
              int varContraID,
              int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_FI_acc_tcontra";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TContra);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContraID", varContraID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_FI_acc_tcontra");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_FI_acc_tcontra"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TContra, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_FI_acc_tcontra"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TContra + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Earning
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             int varOrganizationUnitID,
             int varEmployeeEarningID,
             int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_ACC_TEmployeeEarning";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeEarningID", varEmployeeEarningID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_PM_ACC_TEmployeeEarning");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_PM_ACC_TEmployeeEarning"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_PM_ACC_TEmployeeEarning"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_ACC_TEmployeeEarning + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Employee_Deduction
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             int varOrganizationUnitID,
             int varEmployeeDeductionID,
             int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_ACC_TEmployeeDeduction";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeDeductionID", varEmployeeDeductionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_ACC_TEmployeeDeduction");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_ACC_TEmployeeDeduction"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_ACC_TEmployeeDeduction"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TEmployeeDeduction + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sale_Return
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varSaleReturnID,
           int varReferenceID,
           DataSet SQL_ReportDataSet_SubRpt1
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_tsalereturn";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleReturnID", varSaleReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_tsalereturn");



                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tsalereturn"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Standard);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tsalereturn"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleReturn + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sale_Return
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varDirectSaleReturnID,
           int varReferenceID,
           DataSet SQL_ReportDataSet1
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tdirectsalereturn";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleReturnID", varDirectSaleReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tdirectsalereturn");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tdirectsalereturn"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Standard);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet1.Tables[0]);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tdirectsalereturn"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful DirectSaleReturn_Sale_Return_Invoice
      (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varOrganizationUnitID,
           int varDirectSaleReturnID,
           int varReferenceID,
           DataSet SQL_ReportDataSet_SubRpt1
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tdirectsalereturn_salereturninvoice";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleReturnID", varDirectSaleReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tdirectsalereturn_salereturninvoice");
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varDirectSaleReturnID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn);


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tdirectsalereturn_salereturninvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Sales_Return_Invoice);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tdirectsalereturn_salereturninvoice"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PM_ACC_TProcessEmployeePaymentReceipt
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                int varProcessEmployeePaymentReceiptID,
                int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_PM_acc_tprocessemployeepaymentreceipt";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessEmployeePaymentReceiptID", varProcessEmployeePaymentReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_PM_acc_tprocessemployeepaymentreceipt");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tprocessemployeepaymentreceipt"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt, 0);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_PM_acc_tprocessemployeepaymentreceipt"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PM_Acc_TEmployeePaymentReceipt + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful RM_ACC_TDirectSale
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varDirectSaleID,
                int varReferenceID,
                DataSet SQL_ReportDataSet_SubRpt_TCD
            )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_ReceiptDetail = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_Address = new DataSet();
            //DataSet SQL_ReportDataSet_SubRpt_TCD = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tdirectsale";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tdirectsale");

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tdirectsale_ReceiptDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt_ReceiptDetail, "usp_rpt_select_RM_acc_tdirectsale_ReceiptDetail");

                //SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_Admin_mclassdetailInformation";
                //SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                //if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                //{
                //    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                //}

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", BL_Common.Common.Enum_Auto_admin_infotype.Address);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", 0);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varDirectSaleID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);

                //SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_Admin_mclassdetailInformation");


                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_Address, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varDirectSaleID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale);





                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tdirectsale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale, 0);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_Receipt_Detail_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Administrator);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt_Address.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt_TCD.Tables[0]);
                    myReportDocument.Subreports["rpt_subrpt_Receipt_Detail_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt_ReceiptDetail.Tables["usp_rpt_select_RM_acc_tdirectsale_ReceiptDetail"]);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tdirectsale"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSale + ");", true);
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

        #endregion


        public ReportDocument Ledger_Statement_Detail_Account_Activity_New_Export
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              short varSoftwareSubComponent,
              short varReportTypeID,
              bool varShowPhaseWise,
              bool varIsConsolidated,
              bool varIsLedgerStatement,
              byte varNatureOfBusinessID,
              string varNatureOfBusiness,
              int varChartofaccountID,
              string varChartofaccountCode,
              string varChartofaccount,
              int varCompanyID,
              string varCompanyCode,
              string varCompany,
              byte varCurrencyID,
              int varGLAccountGroupID,
              string varGLAccountGroupCode,
              string varGLAccountGroup,
              int varGLAccountID,
              string varGLAccountCode,
              string varGLAccount,
              byte varSelectionType,
              string varSelection,
              DateTime varFromDate,
              DateTime varToDate,
              bool varIsAccountGroup,
              bool varIsLedgerGroup,
              bool varIncludeZeroBalance,
              bool varIndividualPages,
              bool varDisplayInformationInLocalCurrency,
              string varLedger_Stmt_Acct_ActyDataSetName,
              string varLedger_Stmt_Acct_ActyTableName,
              DataSet varLedger_Stmt_Acct_ActyxmlText,
              int varOrderby,
              bool varShowRemarkParticular,
                 int varOrganizationunitID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_Ledger_Statement_Account_Activity";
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

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varGLAccountGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountID", varGLAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionType);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsAccountGroup", varIsAccountGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsLedgerGroup", varIsLedgerGroup);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsConsolidated", varIsConsolidated);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LedgerStatement", varIsLedgerStatement);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowPhaseWise", varShowPhaseWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Includezerobalance", varIncludeZeroBalance);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayInformationInLocalCurrency", varDisplayInformationInLocalCurrency);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyDataSetName", varLedger_Stmt_Acct_ActyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyTableName", varLedger_Stmt_Acct_ActyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Ledger_Stmt_Acct_ActyxmlText", (varLedger_Stmt_Acct_ActyxmlText == null ? "" : varLedger_Stmt_Acct_ActyxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrderBy", varOrderby);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRemarkParticular", varShowRemarkParticular);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationunitID);



                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_acc_Ledger_Statement_Account_Activity");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Ledger_Statement_Account_Activity"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection_New(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_acc_Ledger_Statement_Account_Activity"]);
                                     
                }              
                
                return myReportDocument;

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public DataSet GetLedgerDetails()
        {
            DataSet SQL_ReportDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_Get_LedgerCodeandID";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);


                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet);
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
