using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Data.SqlClient;
using System.Data;
using System.Web.UI;
using System.Collections;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace BL_Reports 
{
    public class SD_Reports
    {
        SqlDataAdapter SQL_MyDataAdapter;
        //DataSet SQL_ReportDataSet;
        //SqlTransaction SQL_MyTran; //Grid New Code       
        //SqlCommand SQL_MyCommand;
           
        #region Sales

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Directsalesgeneral
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                int varSalePersonEmployeeID,
            int varSalesTypeID,
            byte varCurrencyID,
            string varCurrencyName,
                 string varSalesTypeCode,
                  string varSalesType,
                 string varSelectionType,
                DateTime varFromDate,
                DateTime varToDate,
                bool varShowOneTimeCustomer,
                bool varShowRegularCustomer,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_General";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOneTimeCustomer", varShowOneTimeCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRegularCustomer", varShowRegularCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_General");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_General"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_General"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrencyName;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Direct_Sale + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_Penalty_information_Summary
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                string varSelectionType,
                int varSalePersonEmployeeID,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varPenaltyTypeID,
                string varPenaltyType,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                byte varCurrencyID,
                string varCurrencyName,
                decimal varPenaltyAmountFrom,
                decimal varPenaltyAmountTo,
                DateTime varFromDate,
                DateTime varToDate,
                string varSSCDatasetName,
                string varSSCTableName,
                DataSet varSSCxmlDataSet,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                bool varAll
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_penalty_summary";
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

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PenaltyTypeID", varPenaltyTypeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PenaltyAmountFrom", varPenaltyAmountFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PenaltyAmountTo", varPenaltyAmountTo);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@All", varAll);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BussinessProcessDataSetName", varSSCDatasetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BussinessProcessTableName", varSSCTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BussinessProcessxmlText", (varSSCxmlDataSet == null ? "" : varSSCxmlDataSet.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalePersonEmployeeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeexmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_penalty_summary");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_penalty_summary"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_penalty_summary"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPenaltyTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPenaltyType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPenaltyAmountFromText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPenaltyAmountFrom.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPenaltyAmountToText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPenaltyAmountTo.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrencyName;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Sales_Penalty_Information + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_Penalty_information_Detail
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                string varSelectionType,
                int varSalePersonEmployeeID,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varPenaltyTypeID,
                string varPenaltyType,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                byte varCurrencyID,
                string varCurrencyName,
                decimal varPenaltyAmountFrom,
                decimal varPenaltyAmountTo,
                DateTime varFromDate,
                DateTime varToDate,
                string varSSCDatasetName,
                string varSSCTableName,
                DataSet varSSCxmlDataSet,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                bool varAll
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_penalty_detail";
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

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PenaltyTypeID", varPenaltyTypeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PenaltyAmountFrom", varPenaltyAmountFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PenaltyAmountTo", varPenaltyAmountTo);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@All", varAll);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BussinessProcessDataSetName", varSSCDatasetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BussinessProcessTableName", varSSCTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BussinessProcessxmlText", (varSSCxmlDataSet == null ? "" : varSSCxmlDataSet.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalePersonEmployeeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeexmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_penalty_detail");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_penalty_detail"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_penalty_detail"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPenaltyTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPenaltyType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPenaltyAmountFromText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPenaltyAmountFrom.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPenaltyAmountToText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varPenaltyAmountTo.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrencyName;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Sales_Penalty_Information + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalesanalysis
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varSalesPersonSelectionTypeID,
            int varSalePersonEmployeeID,
            int varSaleTypeID,
            string varSalesTypeCode,
            string varSalesType,
            string varSelectionType,
            DateTime varFormerFromDate,
            DateTime varFormerToDate,
            DateTime varRecentFromDate,
            DateTime varRecentToDate,
            bool varIncludeZeroInformation,
            string varSalesPersonDataSetName,
            string varSalesPersonTableName,
            DataSet XML_PP_MSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Sales_Analysis";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSaleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSale", varIncludeZeroInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Sales_Analysis");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Sales_Analysis"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Sales_Analysis"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Credit_Sale + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Credit_sales_general
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varSalesPersonSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                int varSalePersonEmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varShowOneTimeCustomer,
                bool varShowRegularCustomer,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText,
                bool varIndividualPages,
            bool varSaleValueIsInclusiveOfOverHead,
            bool varForCredit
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_General";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOneTimeCustomer", varShowOneTimeCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRegularCustomer", varShowRegularCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varSalesPersonxmlText == null ? "" : varSalesPersonxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_General");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_General"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_General"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    if (varForCredit == false)
                    {
                        if (varSaleValueIsInclusiveOfOverHead == true)
                        {
                            (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                        }
                        else
                        {
                            (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                        }
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Credit_Sale + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                SQL_ReportDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Salesmanwise_Sale_Graph
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                int varSalePersonEmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varShowOneTimeCustomer,
                bool varShowRegularCustomer,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_salesmanwise_sale";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOneTimeEmployee", varShowOneTimeCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRegularEmployee", varShowRegularCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varSalesPersonxmlText == null ? "" : varSalesPersonxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_salesmanwise_sale");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_salesmanwise_sale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_salesmanwise_sale"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Credit_Sale + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                SQL_ReportDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Salesmanwise_Sale_Performance_Graph
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                int varSalePersonEmployeeID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText,
                bool varIncludeZeroSaleInformation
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_salesmanperformance";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varSalesPersonxmlText == null ? "" : varSalesPersonxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSaleInformation", varIncludeZeroSaleInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_salesmanperformance");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_salesmanperformance"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_salesmanperformance"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Credit_Sale + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                SQL_ReportDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Salesmanwise_Direct_Credit_Sale_Performance_Graph
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                int varSalePersonEmployeeID,
                DateTime varFormerFromDate,
                DateTime varFormerToDate,
                DateTime varRecentFromDate,
                DateTime varRecentToDate,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText,
                bool varIncludeZeroSaleInformation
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_salesmanperformancecomparison";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varSalesPersonxmlText == null ? "" : varSalesPersonxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSaleInformation", varIncludeZeroSaleInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_salesmanperformancecomparison");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_salesmanperformancecomparison"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_salesmanperformancecomparison"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    if (varIncludeCreditSale)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "SALESMAN WISE CREDIT SALE PERFORMANCE - COMPARISION [GRAPH]";
                    }
                    else if (varIncludeDirectSale)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "SALESMAN WISE CASH SALE PERFORMANCE - COMPARISION [GRAPH]";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Credit_Sale + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                SQL_ReportDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_Target
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varSalesTargetID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_tsalestarget";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTargetID", varSalesTargetID);



                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_tsalestarget");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tsalestarget"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget, 0);
                    //myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables[0]);
                    //myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables[0]);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tsalestarget"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesTarget + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                SQL_ReportDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Salesmanwise_Sale_Comparision_Graph
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                byte varCurrencyID,
                string varCurrency,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                string varSelectionType,
                int varSalePersonEmployeeID,
                DateTime varFormerFromDate,
                DateTime varFormerToDate,
                DateTime varRecentFromDate,
                DateTime varRecentToDate,
                bool varShowOneTimeCustomer,
                bool varShowRegularCustomer,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varSalesPersonDataSetName,
                string varSalesPersonTableName,
                DataSet varSalesPersonxmlText,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_salesmanwise_sale_comparision";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOneTimeEmployee", varShowOneTimeCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRegularEmployee", varShowRegularCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varSalesPersonxmlText == null ? "" : varSalesPersonxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_salesmanwise_sale_comparision");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_salesmanwise_sale_comparision"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_salesmanwise_sale_comparision"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFromDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrToDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Credit_Sale + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                SQL_ReportDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SalesmanWise_Customer_Statement
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              byte varCustomerSelectionTypeID,
              int varCustomerID,
              DateTime varFromDate,
              DateTime varToDate,
              int varSalesTypeID,
              int varSalesPersonEmployeeID,
              string varSalesmanCode,
              string varSalesman,
              int varCustomerGroupID,
              int varCustomerCategoryID,
              bool varIncludeZeroBalanceInformation,
              string varCustomerDataSetName,
              string varCustomerTableName,
              DataSet XML_PP_MSearchScanDocumentDetail,
              short varSoftwareSubComponentID,
              int varModuleID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_Salesmanwise_customer_Statement";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroBalanceInformation", varIncludeZeroBalanceInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_Salesmanwise_customer_Statement");

                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info);



                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Salesmanwise_customer_Statement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);

                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesman"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesmanCode, varSalesman);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtOpeningbalancedate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Opening balance on : " + varFromDate.ToShortDateString();
                    (myReportDocument.ReportDefinition.ReportObjects["TxtBalanceat"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Balance on : " + varToDate.ToShortDateString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Salesmanwise_customer_Statement"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Statement + ");", true);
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


        // public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalesdetail
        //    (
        //        System.Web.SessionState.HttpSessionState Session,
        //        Page page, ReportDocument myReportDocument,
        //        short varSoftwareSubComponentID,
        //        int varSupplierGroupID,
        //        int varSupplierCategoryID,
        //        byte varSelectionTypeID,
        //        int varSalePersonEmployeeID,
        //        DateTime varFromDate,
        //        DateTime varToDateTime,
        //        bool varIncludeZeroInformation,
        //        string varDataSetName,
        //        string varTableName,
        //        DataSet XML_PP_MSearchScanDocumentDetail
        //     )
        // {
        //     DataSet SQL_ReportDataSet = new DataSet();

        //     BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //     objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //     try
        //     {
        //         SQL_MyDataAdapter = new SqlDataAdapter();
        //         SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //         SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
        //         SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_Sales_salesmanwise_creditsalesdetail";
        //         SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //         SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //         if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //         {
        //             SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //         }
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
        //         
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSetName);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

        //         SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_Sales_salesmanwise_creditsalesdetail");
        //         

        //         if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_Sales_salesmanwise_creditsalesdetail"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
        //         {
        //             myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_Sales_salesmanwise_creditsalesdetail"]);
        //             myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument);
        //             //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Common_Report.Set_Report_Date_Selection(varStartDate, varEndDate, BL_Common.Common_Report.Enum_Report_Date_Selection_Type.StartEndDate);
        //             Session["Report"] = myReportDocument;
        //             page = HttpContext.Current.CurrentHandler as Page;
        //             ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Sale + ");", true);
        //             return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //         }
        //         else
        //         {
        //             return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //         }

        //     }
        //     catch
        //     {
        //         SQL_ReportDataSet = null;
        //         return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //     }
        //     finally
        //     {
        //         if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //         {
        //             SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
        //         }
        //     }
        // }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Directsalesdetail
       (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
            byte varSelectionTypeID,
            int varSalePersonEmployeeID,
            byte varCurrencyID,
            string varCurrency,
            byte varReportTypeID,
            int varSalesTypeID,
            string varSalesTypeCode,
            string varSalesType,
            string varSelectionType,
            DateTime varFromDate,
            DateTime varToDateTime,
            bool varIncludeDirectSale,
            bool varIncludeCreditSale,
            bool varSaleValueIsInclusiveOfOverHead,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_Detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_Detail");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_Detail"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_Detail"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Direct_Sale + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalesdetail
      (
          System.Web.SessionState.HttpSessionState Session,
          Page page, ReportDocument myReportDocument,
          int varSalesOrganizationID,
          string varSalesOrganizationCode,
          string varSalesOrganization,
          int varDistributionChannelID,
          string varDistributionChannelCode,
          string varDistributionChannel,
          byte varSelectionTypeID,
          int varSalePersonEmployeeID,
          byte varReportTypeID,
            int varSalesTypeID,
          string varSalesTypeCode,
          string varSalesType,
          string varSelectionType,
          DateTime varFromDate,
          DateTime varToDateTime,
            byte varCurrencyID,
            string varCurrencyName,
            bool varIncludeDirectSale,
            bool varIncludeCreditSale,
          string varDataSetName,
          string varTableName,
          DataSet XML_PP_MSearchScanDocumentDetail,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_Detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_Detail");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_Detail"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_Sales_Detail"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrencyName;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Credit_Sale + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalessummary
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varSelectionTypeID,
            string varCurrency,
            int varSalePersonEmployeeID,
            byte varReportTypeID,
            int varSalesTypeID,
            string varSalesTypeCode,
            string varSalesType,
            string varSelectionType,
            DateTime varFromDate,
            DateTime varToDateTime,
            bool varIncludeDirectSale,
            bool varIncludeCreditSale,
            bool varIncludeZeroInformation,
            bool varSaleValueIsInclusiveOfOverHead,
            string varDataSetName,
            string varTableName,
            DataSet XML_PP_MSearchScanDocumentDetail,
            bool varForCredit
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Directsales_Summary";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                // SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSale", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Directsales_Summary");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Directsales_Summary"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Directsales_Summary"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    if (varForCredit == false)
                    {
                        if (varSaleValueIsInclusiveOfOverHead == true)
                        {
                            (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                        }
                        else
                        {
                            (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                        }
                    }
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Credit_Sale + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Directsalessummary
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           byte varSalesPersonSelectionTypeID,
           int varSalePersonEmployeeID,
           DateTime varFromDate,
           DateTime varToDate,
           bool varShowOneTimeCustomer,
           bool varShowRegularCustomer,
           bool varIncludeDirectSaleReturn,
           bool varIncludeCreditSaleReturn,
           string varSelectionType,
           string varSalesTypeCode,
           string varSalesType,
           string varSalesPersonDataSetName,
           string varSalesPersonTableName,
           DataSet XML_PP_MSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Direct_salesreturn_General";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOneTimeCustomer", varShowOneTimeCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRegularCustomer", varShowRegularCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSaleReturn", varIncludeDirectSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSaleReturn", varIncludeCreditSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Direct_salesreturn_General");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_salesreturn_General"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_salesreturn_General"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaletypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Direct_Sale + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Directsalesreturngeneral
          (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
             byte varSalesPersonSelectionTypeID,
             string varCurrency,
             byte varCurrencyID,
             int varSalePersonEmployeeID,
             int varSalesTypeID,
             string varSelectionType,
             string varSalesTypeCode,
             string varSalesType,
             DateTime varFromDate,
             DateTime varToDateTime,
             bool varShowOneTimeCustomer,
             bool varShowRegularCustomer,
             bool varIncludeDirectSaleReturn,
             bool varIncludeCreditSaleReturn,
             bool varIncludeZeroInformation,
             string varSalesPersonDataSetName,
             string varSalesPersonTableName,
             DataSet XML_PP_MSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Direct_salesreturn_General";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOneTimeCustomer", varShowOneTimeCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRegularCustomer", varShowRegularCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSaleReturn", varIncludeDirectSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSaleReturn", varIncludeCreditSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Direct_salesreturn_General");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_salesreturn_General"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_salesreturn_General"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Direct_Sale_Return + ");", true);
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




        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalesreturngeneral
             (
                 System.Web.SessionState.HttpSessionState Session,
                 Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
                 byte varSalesPersonSelectionTypeID,
                 int varSalePersonEmployeeID,
                    int varSalesTypeID,
                 string varSalestypeCode,
                 string varSalestype,
                 string varSelectionType,
                 DateTime varFromDate,
                 DateTime varToDateTime,
                byte varCurrencyID,
                string varCurrencyName,
                 bool varShowOneTimeCustomer,
                 bool varShowRegularCustomer,
                 bool varIncludeDirectSaleReturn,
                 bool varIncludeCreditSaleReturn,
                 bool varIncludeZeroInformation,
                 bool varIndividualPages,
                 string varSalesPersonDataSetName,
                 string varSalesPersonTableName,
                 DataSet varSalesPersonxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_General";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOneTimeCustomer", varShowOneTimeCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRegularCustomer", varShowRegularCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSaleReturn", varIncludeDirectSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSaleReturn", varIncludeCreditSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varSalesPersonxmlText == null ? "" : varSalesPersonxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_General");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_General"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalestypeCode, varSalestype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrencyName;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_General"]);
                    Session["Report"] = myReportDocument;

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Credit_Sale_Return + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Creditsalesreturndetail
        (
            System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
             byte varSalesPersonSelectionTypeID,
             int varSalePersonEmployeeID,
            int varSalesTypeID,
             byte varCurrencyID,
             string varCurrencyName,
             string varsalestypecode,
             string varsalestype,
             string varSalesPersonSelectionType,
             DateTime varFromDate,
             DateTime varToDateTime,
             bool varIncludeDirectSale,
             bool varIncludeCreditSale,
             bool varIncludeZeroInformation,
             string varSalesPersonDataSetName,
             string varSalesPersonTableName,
             DataSet varSalesPersonxmlText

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_Detail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varSalesPersonxmlText == null ? "" : varSalesPersonxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_Detail");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_Detail"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalestypecode, varsalestype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrencyName;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSalesPersonSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_Detail"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Credit_Sale_Return + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Directsalesreturndetail
        (
            System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
               byte varSalesPersonSelectionTypeID,
               int varSalePersonEmployeeID,
               int varSalesTypeID,
               byte varCurrencyID,
               string varCurrencyName,
               string varsalestypecode,
               string varsalestype,
               string varSalesPersonSelectionType,
               DateTime varFromDate,
               DateTime varToDateTime,
               bool varIncludeDirectSale,
               bool varIncludeCreditSale,
               bool varIncludeZeroInformation,
               string varSalesPersonDataSetName,
               string varSalesPersonTableName,
               DataSet varSalesPersonxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_Detail";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varSalesPersonxmlText == null ? "" : varSalesPersonxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_Detail");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_Detail"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Credit_Direct_SalesReturn_Detail"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalestypecode, varsalestype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSalesPersonSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrencyName;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Direct_Sale_Return + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sales_Return_Analysis
     (
         System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
          byte varSelectionTypeID,
          int varSalePersonEmployeeID,
          byte varReportTypeID,
          string varsalescode,
          string varsales,
          string varsalestype,
          DateTime varFormerFromDate,
          DateTime varFormerToDateTime,
          DateTime varRecentFromDate,
          DateTime varRecentToDateTime,
          bool varIncludeZeroInformation,
          string varDataSetName,
          string varTableName,
          DataSet varxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Directsales_Analysis";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDateTime", varRecentToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDateTime", varFormerToDateTime);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varxmlText == null ? "" : varxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Directsales_Analysis");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Directsales_Analysis"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Directsales_Analysis"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);


                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varsalestype;
                    (myReportDocument.ReportDefinition.ReportObjects["TxtRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Direct_Sale + ");", true);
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
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sales_Analysis
     (
         System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
          byte varSelectionTypeID,
          int varSalePersonEmployeeID,
          byte varReportTypeID,
            int varSalesTypeID,
          string varsalescode,
          string varsales,
          string varsalestype,
          DateTime varFormerFromDate,
          DateTime varFormerToDateTime,
          DateTime varRecentFromDate,
          DateTime varRecentToDateTime,
          bool varIncludeZeroInformation,
          bool varSaleValueIsInclusiveOfOverHead,
          string varDataSetName,
          string varTableName,
          DataSet varxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmanwise_Direct_Sales_Analysis";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varxmlText == null ? "" : varxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmanwise_Direct_Sales_Analysis");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Direct_Sales_Analysis"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmanwise_Direct_Sales_Analysis"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);


                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varsalestype;

                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["TxtRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Direct_Sale + ");", true);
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

        // public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Directsalesreturndetail
        //(
        //    System.Web.SessionState.HttpSessionState Session,
        //    Page page, ReportDocument myReportDocument,
        //    short varSoftwareSubComponentID,
        //    int varSupplierGroupID,
        //    int varSupplierCategoryID,
        //    byte varSelectionTypeID,
        //    byte varReportTypeID,
        //    int varSalePersonEmployeeID,
        //    DateTime varFromDate,
        //    DateTime varToDateTime,
        //    bool varIncludeZeroInformation,
        //    string varDataSetName,
        //    string varTableName,
        //    DataSet XML_PP_MSearchScanDocumentDetail
        // )
        // {
        //     DataSet SQL_ReportDataSet = new DataSet();

        //     BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //     objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //     try
        //     {
        //         SQL_MyDataAdapter = new SqlDataAdapter();
        //         SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //         SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
        //         SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_Salesreturn_salesmanwise_directsalesdetail";
        //         SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //         SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //         if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //         {
        //             SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //         }
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
        //         
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSetName);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
        //         SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

        //         SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_Salesreturn_salesmanwise_directsalesdetail");
        //         

        //         if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_Salesreturn_salesmanwise_directsalesdetail"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
        //         {
        //             myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_Salesreturn_salesmanwise_directsalesdetail"]);
        //             myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument);
        //             //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Common_Report.Set_Report_Date_Selection(varStartDate, varEndDate, BL_Common.Common_Report.Enum_Report_Date_Selection_Type.StartEndDate);
        //             Session["Report"] = myReportDocument;
        //             page = HttpContext.Current.CurrentHandler as Page;
        //             ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Sale + ");", true);
        //             return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //         }
        //         else
        //         {
        //             return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //         }

        //     }
        //     catch
        //     {
        //         SQL_ReportDataSet = null;
        //         return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //     }
        //     finally
        //     {
        //         if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //         {
        //             SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
        //         }
        //     }
        // }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Salesmanwise_Sale_Performance
          (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varSalesPersonSelectionTypeID,
            string varSalesPersonSelectionType,
            int varSalePersonEmployeeID,
            int varSalesTypeID,
            string varSaleTypeCode,
            string varSaleType,
            byte varCurrencyID,
            string varCurrency,
            bool varIndividualPages,
            int varFromCalendarDetailID,
            string varFromCalenderDetailCode,
            string varFromCalenderDetail,
            int varToCalendarDetailID,
            string varToCalendetDetailCode,
            string varToCalenderDetail,
            DateTime varFromDate,
            DateTime varToDate,
            string varSalesPersonDataSetName,
            string varSalesPersonTableName,
            DataSet varSalesPersonxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_salesmenperformance";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", objLogin_Information.LoginFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromCalendarDetailID", varFromCalendarDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToCalendarDetailID", varToCalendarDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varSalesPersonxmlText == null ? "" : varSalesPersonxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_salesmenperformance");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmenperformance"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_salesmenperformance"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSalesPersonSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSaleTypeCode, varSaleType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFromCalendarPeriodText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varFromCalenderDetailCode, varFromCalenderDetail);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrToCalendarPeriodText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varToCalendetDetailCode, varToCalenderDetail);


                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Salesmanwise_Reciept
          (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
            //byte varCustomerselectionID,
             byte varSalesPersonSelectionTypeID,
             int varSalePersonEmployeeID,
             string varSelectionType,
             DateTime varFromDate,
             DateTime varToDate,
             int varSalesTypeID,
             string varSaleTypeCode,
             string varSaleType,
             bool varIndividualPages,
             string varSalesPersonDataSetName,
             string varSalesPersonTableName,
             DataSet varxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_Salesmanwise_reciept";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonSelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalePersonEmployeeID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonDataSetName", varSalesPersonDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonTableName", varSalesPersonTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonxmlText", (varxmlText == null ? "" : varxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_Salesmanwise_reciept");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Salesmanwise_reciept"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Salesmanwise_reciept"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSaleTypeCode, varSaleType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Receipt + ");", true);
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




        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_CustomerStatement
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              byte varCustomerSelectionTypeID,
              int varCustomerID,
              DateTime varFromDate,
              DateTime varToDate,
              int varSalesTypeID,
              int varCustomerGroupID,
              int varCustomerCategoryID,
              bool varIncludeZeroBalanceInformation,
              string varCustomerDataSetName,
              string varCustomerTableName,
              DataSet XML_PP_MSearchScanDocumentDetail,
              short varSoftwareSubComponentID,
              int varModuleID,
            bool varCombineReferenceDocumentWithSalesInvoice
           )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            //DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_customer_Statement";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroBalanceInformation", varIncludeZeroBalanceInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CombineReferenceDocumentWithSalesInvoice", varCombineReferenceDocumentWithSalesInvoice);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_customer_Statement");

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
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", objLogin_Information.LoginReferenceID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);

                //SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt3, "usp_rpt_select_Admin_mclassdetailInformation");



                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info);



                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_customer_Statement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Statement, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["TxtOpeningbalancedate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtOpeningbalancedate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Opening balance on : " + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varFromDate.ToShortDateString());
                    (myReportDocument.ReportDefinition.ReportObjects["TxtBalanceat"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Balance on : " + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varToDate.ToShortDateString());
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_customer_Statement"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Statement + ");", true);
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

        #region Unbilled Delivery //For Salesman and Customer
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_Unbilled_Delivery
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
            int varCurrencyID,
            string varCurrency,
            byte varModuleSelectionTypeId,
            string varModuleSelectionType,
            int varModuleId,
            string varModuleCode,
            string varModule,
            int varModuleGroupID,
            string varModuleGroupCode,
            string varModuleGroup,
            int varModuleCategoryID,
            string varModuleCategoryCode,
            string varModuleCategory,
            short varGroupByID,
            bool varIndividualPages,
            DateTime varFromDate,
            DateTime varToDate,
            DateTime varAsOnDate,
            string varModuleDataSetName,
            string varModuleTableName,
            DataSet varModulexmlText
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_unbilled_delivery";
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

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyTypeSoftwaresubcomponentID", varGroupByID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyID", varModuleId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartySelectionTypeID", varModuleSelectionTypeId);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyGroupID", varModuleGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyCategoryID", varModuleCategoryID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyDataSetName", varModuleDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyTableName", varModuleTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyxmlText", (varModulexmlText == null ? "" : varModulexmlText.GetXml()));


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_unbilled_delivery");


                //BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt1, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varCustomerComplaintID, 0, varSoftwareSubComponentID);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_unbilled_delivery"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Unbilled_Delivery, 0);
                    myReportDocument.DataDefinition.FormulaFields["SSCValue"].Text = varGroupByID.ToString();
                    if (varGroupByID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["TxtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "CUSTOMER WISE UNBILLED DELIVERY";
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroup"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryText"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategory"].ObjectFormat.EnableSuppress = false;
                    }
                    else if (varGroupByID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee))
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["TxtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "SALESMAN WISE UNBILLED DELIVERY";
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroup"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategory"].ObjectFormat.EnableSuppress = true;
                    }
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varModuleSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varModuleGroupCode, varModuleGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varModuleCategoryCode, varModuleCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varAsOnDate.ToShortDateString());
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    //myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_unbilled_delivery"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Salesman_Wise_Unbilled_Delivery + ");", true);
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

        #region OrganizationUnit

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Sales_Analysis
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSalesPersonSelectionTypeID,
                int varSalePersonEmployeeID,
                string varSelectionType,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varShowOneTimeCustomer,
                bool varShowRegularCustomer,
                bool varIncludeDirectSaleReturn,
                bool varIncludeCreditSaleReturn,
                bool varIncludeZeroInformation,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_sd_OU_wise_analysis";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSalesPersonSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varSalePersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOneTimeCustomer", varShowOneTimeCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRegularCustomer", varShowRegularCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSaleReturn", varIncludeDirectSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSaleReturn", varIncludeCreditSaleReturn);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_sd_OU_wise_analysis");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_sd_OU_wise_analysis"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_sd_OU_wise_analysis"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    Session["Report"] = myReportDocument;

                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSalestype;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    page = HttpContext.Current.CurrentHandler as Page;
                    //ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_Wise_Sales_Analysis+ ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUwise_Direct_Credit_Sale_Performance_Comparision_Graph
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varSelectionType,
                int varOrganizationunitID,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varSalesTypeCode,
                string varSalesType,
                DateTime varFormerFromDate,
                DateTime varFormerToDateTime,
                DateTime varRecentFromDate,
                DateTime varRecentToDateTime,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText,
                bool varIncludeZeroInformation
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_organizationunitperformancecomparison";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationunitID", varOrganizationunitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varxmlText == null ? "" : varxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSaleInformation", varIncludeZeroInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_organizationunitperformancecomparison");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_organizationunitperformancecomparison"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_organizationunitperformancecomparison"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.OUWise_Sale_Performance, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Graph_Credit_Sale_Comparative);
                    if (varIncludeCreditSale)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "ORGANIZATION UNIT WISE CREDIT SALE PERFORMANCE - COMPARISION [GRAPH]";
                    }
                    else if (varIncludeDirectSale)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "ORGANIZATION UNIT WISE CASH SALE PERFORMANCE - COMPARISION [GRAPH]";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.OUWise_Sale_Performance + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                SQL_ReportDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUwise_Sale_Performance_Graph
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varSelectionType,
                int varOrganizationunitID,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varSalesTypeCode,
                string varSalesType,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varIncludeDirectSale,
                bool varIncludeCreditSale,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText,
                bool varIncludeZeroInformation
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_organizationunitperformance";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationunitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitDataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitTableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitxmlText", (varxmlText == null ? "" : varxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSaleInformation", varIncludeZeroInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_organizationunitperformance");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_organizationunitperformance"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_organizationunitperformance"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.OUWise_Sale_Performance, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Graph);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.OUWise_Sale_Performance + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch
            {
                SQL_ReportDataSet = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Direct_Sales_Analysis
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varSelectionType,
                string varsalescode,
                 string varsales,
                int varOrganizationUnitID,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                bool varSaleValueIsInclusiveOfOverHead,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_sd_OUWise_Direct_Sale_analysis";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_sd_OUWise_Direct_Sale_analysis");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_sd_OUWise_Direct_Sale_analysis"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_sd_OUWise_Direct_Sale_analysis"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Direct_Sale, 0);
                    Session["Report"] = myReportDocument;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Direct_Sale + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Credit_Sales_Analysis
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                int varOUID,
                string varSelectionType,
                DateTime varFromDate,
                DateTime varToDateTime,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                bool varSaleValueIsInclusiveOfOverHead,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_sd_OUWise_Credit_Sale_analysis";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_sd_OUWise_Credit_Sale_analysis");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_sd_OUWise_Credit_Sale_analysis"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_sd_OUWise_Credit_Sale_analysis"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Credit_Sale, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Analysis);
                    Session["Report"] = myReportDocument;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Credit_Sale + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_CreditSale_General
          (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varOUSelectionTypeID,
                string varSelectionType,
                int varOrganizationunitID,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varSalesTypeCode,
                string varSalesType,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varSaleValueIsInclusiveOfOverHead,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_OUwise_Credit_Sale";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationunitID", varOrganizationunitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varxmlText == null ? "" : varxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_OUwise_Credit_Sale");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_OUwise_Credit_Sale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_OUwise_Credit_Sale"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Credit_Sale, (short)BL_Common.Common.Enum_Auto_MM_ReportType.General);
                    Session["Report"] = myReportDocument;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    
                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Credit_Sale + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Sale_Graph
          (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varSelectionType,
                int varOrganizationunitID,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varSalesTypeCode,
                string varSalesType,
                DateTime varFromDate,
                DateTime varToDateTime,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText,
                bool varIncludeZeroInformation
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_ouwise_sale";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationunitID", varOrganizationunitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varxmlText == null ? "" : varxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSaleInformation", varIncludeZeroInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_ouwise_sale");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_ouwise_sale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_ouwise_sale"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Organizationunit_Wise_Sales, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Graph);
                    Session["Report"] = myReportDocument;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Organizationunit_Wise_Sales + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Sale_Comparision_Graph
          (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOUSelectionTypeID,
                string varSelectionType,
                int varOrganizationunitID,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varSalesTypeCode,
                string varSalesType,
                DateTime varFormerFromDate,
                DateTime varFormerToDateTime,
                DateTime varRecentFromDate,
                DateTime varRecentToDate,
                string varDataSetName,
                string varTableName,
                DataSet varxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_ouwise_sale_Comparision";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationunitID", varOrganizationunitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varxmlText == null ? "" : varxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_ouwise_sale");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_ouwise_sale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_ouwise_sale"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Organizationunit_Wise_Sales, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Graph_Comparative);
                    Session["Report"] = myReportDocument;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFromDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrToDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFromDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrToDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Direct_Sale + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Credit_Direct_SaleReturn
         (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varOUSelectionTypeID,
                string varOUSelectionType,
                int varOrganizationunitID,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                string varSalesTypeCode,
                string varSalesType,
                bool varIncludeDirectSaleReturn,
                bool varIncludeCreditSaleReturn,
                byte varCurrencyID,
                string varCurrency,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_OUwise_Credit_Direct_Sales_Return";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationunitID", varOrganizationunitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSaleReturn", varIncludeDirectSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSaleReturn", varIncludeCreditSaleReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_OUwise_Credit_Direct_Sales_Return");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_OUwise_Credit_Direct_Sales_Return"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_OUwise_Credit_Direct_Sales_Return"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Direct_Sale_Return, 0);
                    Session["Report"] = myReportDocument;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesTypeCode, varSalesType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOUSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Direct_Sale_Return + ");", true);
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




        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful OUWise_Direct_Sales_general
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                DateTime varFromDate,
                DateTime varToDate,
                int varSalesTypeID,
                byte varCurrencyID,
                string varCurrency,
                string varsalescode,
                string varsales,
                string varSelectionType,
                bool varSaleValueIsInclusiveOfOverHead,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_OUwise_Direct_Sale";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_OUwise_Direct_Sale");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_OUwise_Direct_Sale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_OUwise_Direct_Sale"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Direct_Sale, 0);
                    Session["Report"] = myReportDocument;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalestypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;

                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.OrganizationUnit_Wise_Direct_Sale + ");", true);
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


        #region Customer
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Sales
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              int varSalesOrganizationID,
              string varSalesOrganizationCode,
              string varSalesOrganization,
              int varDistributionChannelID,
              string varDistributionChannelCode,
              string varDistributionChannel,
              byte varCustomerSelectionTypeID,
              byte varCurrencyID,
              int varCustomerID,
              DateTime varFromDate,
              DateTime varToDate,
              int varSalesTypeID,
              int varCustomerGroupID,
              int varCustomerCategoryID,
              string varCurrency,
              string varcustomergroupcode,
              string varcustomergroup,
              string varcustomercategorycode,
              string varcustomercategory,
              string varSelectiontype,
              string varsalescode,
              string varsales,
              bool varIndividualPages,
              string varCustomerDataSetName,
              string varCustomerTableName,
              DataSet XML_PP_MSearchScanDocumentDetail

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_customerwise_Sales";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_customerwise_Sales");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_customerwise_Sales"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_customerwise_Sales"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Sale, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrsalestype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectiontype;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdcustomergroup"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varcustomergroupcode, varcustomergroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCustomercategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varcustomercategorycode, varcustomercategory);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Sale + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Salesreturn
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
             byte varCustomerSelectionTypeID,
             int varCustomerID,
             byte varCurrencyID,
             string varCurrency,
             DateTime varFromDate,
             DateTime varToDate,
             int varSalesTypeID,
             string varSelectiontype,
             string varsalescode,
             string varsales,
             string varcustomergroupcode,
             string varcustomergroup,
             string varcustomercategorycode,
             string varcustomercategory,
             int varCustomerGroupID,
             int varCustomerCategoryID,
             bool varIncludeZeroInformation,
             bool varIndividualPages,
             string varCustomerDataSetName,
             string varCustomerTableName,
             DataSet XML_PP_MSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_sd_customerwise_salesreturn";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_sd_customerwise_salesreturn");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_sd_customerwise_salesreturn"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_sd_customerwise_salesreturn"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Sale_Return, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrsalestype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdcustomergroup"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varcustomergroupcode, varcustomergroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdcustomercategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varcustomercategorycode, varcustomercategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectiontype;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Sale_Return + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CustomerWise_Sale_Graph
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             byte varCustomerSelectionTypeID,
             int varCustomerID,
             byte varCurrencyID,
             string varCurrency,
             DateTime varFromDate,
             DateTime varToDate,
             int varSalesTypeID,
             string varSelectiontype,
             string varsalescode,
             string varsales,
             string varcustomergroupcode,
             string varcustomergroup,
             string varcustomercategorycode,
             string varcustomercategory,
             int varCustomerGroupID,
             int varCustomerCategoryID,
             bool varIncludeZeroInformation,
             bool varIndividualPages,
             string varCustomerDataSetName,
             string varCustomerTableName,
             DataSet XML_PP_MSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_Customerwise_sale";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSaleInformation", varIncludeZeroInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_Customerwise_sale");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_Customerwise_sale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_Customerwise_sale"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Sale, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrsalestype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdcustomergroup"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varcustomergroupcode, varcustomergroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdcustomercategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varcustomercategorycode, varcustomercategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectiontype;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Sale + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CustomerWise_Sale_Comparision_Graph
                 (
                     System.Web.SessionState.HttpSessionState Session,
                     Page page, ReportDocument myReportDocument,
                     byte varCustomerSelectionTypeID,
                     int varCustomerID,
                     byte varCurrencyID,
                     string varCurrency,
                     DateTime varFormerFromDate,
                     DateTime varFormerToDate,
                     DateTime varRecentFromDate,
                     DateTime varRecentToDate,
                     int varSalesTypeID,
                     string varSelectiontype,
                     string varsalescode,
                     string varsales,
                     string varcustomergroupcode,
                     string varcustomergroup,
                     string varcustomercategorycode,
                     string varcustomercategory,
                     int varCustomerGroupID,
                     int varCustomerCategoryID,
                     bool varIncludeZeroInformation,
                     bool varIndividualPages,
                     string varCustomerDataSetName,
                     string varCustomerTableName,
                     DataSet XML_PP_MSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_Customerwise_sale_comparision";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_Customerwise_sale_comparision");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_Customerwise_sale_comparision"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_Customerwise_sale_comparision"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Sale, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrsalestype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdcustomergroup"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varcustomergroupcode, varcustomergroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdcustomercategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varcustomercategorycode, varcustomercategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectiontype;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFromDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrToDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Sale + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Reciept
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varCustomerSelectionTypeID,
            byte varCurrencyID,
            string varCurrency,
            bool varHideCustomerAdvanceInfo,
            bool varIndividualPages,
            string varsalesmanselectiontype,
            string varcustomerselectiontype,
            int varCustomerID,
            DateTime varFromDate,
            DateTime varToDate,
            int varSalesTypeID,
            int varCustomerGroupID,
            string varcustomergroupcode,
            string varcustomergroup,
            int varCustomerCategoryID,
            string varcustomercategorycode,
            string varcustomercategory,
            string varCustomerDataSetName,
            string varCustomerTableName,
            DataSet varCustomerxmlText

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_customerwise_reciept";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@HideCustomerAdvanceInfo", varHideCustomerAdvanceInfo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", varCustomerxmlText == null ? "" : varCustomerxmlText.GetXml());

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_customerwise_reciept");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_customerwise_reciept"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_customerwise_reciept"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Receipt_Information, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdcustomergroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varcustomergroupcode, varcustomergroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCustomercategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varcustomercategorycode, varcustomercategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdSalselectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varsalesmanselectiontype;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCustSelectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varcustomerselectiontype;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Receipt_Information + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Commission_Statement
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varReportType,
            byte varSalesPersonEmployeeSelectionTypeID,
            bool varIndividualPages,
            int varSalesPersonEmployeeID,
            DateTime varFromDate,
            DateTime varToDate,
            //int varSalesTypeID,
            bool varSummeryinformation,
            //bool varIncludeDirectCommission,
            //bool varIncludeCommissionAsSeniorEmployee,
            bool varIncludeZeroBalanceInformation,
            //string varSaleTypeCode,
            //string varSaleType,
            string varSalesmanCode,
            string varSalesman,
            string varSelectionTypeSalesman,
            string varSalesPersonEmployeeDataSetName,
            string varSalesPersonEmployeeTableName,
            DataSet varSalesPersonEmployeexmlText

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_commissionstatement";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeSelectionTypeID", varSalesPersonEmployeeSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Summeryinformation", varSummeryinformation);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectCommission", varIncludeDirectCommission);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCommissionAsSeniorEmployee", varIncludeCommissionAsSeniorEmployee);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroBalanceInformation", varIncludeZeroBalanceInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeDataSetName", varSalesPersonEmployeeDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeTableName", varSalesPersonEmployeeTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeexmlText", varSalesPersonEmployeexmlText == null ? "" : varSalesPersonEmployeexmlText.GetXml());

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_commissionstatement");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_commissionstatement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_commissionstatement"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSaleTypeCode, varSaleType);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesmanText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesmanCode, varSalesman);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionTypeSalesman;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Commission_Statement + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_WiseSale_Summary
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            byte varCustomerSelectionTypeID,
            int varCustomerID,
            string varCurrency,
            byte varCurrencyID,
            DateTime varFromDate,
            DateTime varToDate,
            int varSalesTypeID,
            int varCustomerGroupID,
            int varCustomerCategoryID,
            string varsalescode,
            string varsales,
            string varCustomerGroupCode,
            string varCustomerGroup,
            string varCustomerCategoryCode,
            string varCustomerCategory,
            string varSelectionType,
            string varCustomerDataSetName,
            string varCustomerTableName,
            DataSet varCustomerxmlText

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_Customerwise_Sale_Summary";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (varCustomerxmlText == null ? "" : varCustomerxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_Customerwise_Sale_Summary");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Customerwise_Sale_Summary"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Customerwise_Sale_Summary"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Sale, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varCurrency);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrsalestype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerGroupCode, varCustomerGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerCategoryCode, varCustomerCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Sale + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Credit_Status
       (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varModuleSoftwaresubcomponentID,
            int varCustomerGroupID,
            int varCustomerCategoryID,
            int varParentSalesTerritoryID,
            string varParentSalesTerritoryCode,
            string varParentSalesTerritory,
            string varsalescode,
            string varsales,
            string varCustomerCategoryCode,
            string varCustomerGroup,
            string varCustomerGroupCode,
            string varCustomerCategory,
            string varSelectionType,
            byte varModuleSelectionTypeID,
            int varModuleID,
            byte varCurrencyID,
            string varCurrency,
            DateTime varFromDate,
            DateTime varToDateTime,
            bool varIndividualPages,
            string varModuleDataSetName,
            string varModuleTableName,
            DataSet varModulexmlText,
            bool varIncludeZeroInformation,
            bool varCombineReferenceDocumentWithSalesInvoice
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_Customer_Credit_Status";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varModuleSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentSalesTerritoryID", varParentSalesTerritoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSelectionTypeID", varModuleSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleDataSetName", varModuleDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleTableName", varModuleTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModulexmlText", (varModulexmlText == null ? "" : varModulexmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CombineReferenceDocumentWithSalesInvoice", varCombineReferenceDocumentWithSalesInvoice);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_Customer_Credit_Status");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Customer_Credit_Status"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Customer_Credit_Status"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Credit_Status, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrsalestype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerGroupCode, varCustomerGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerCategoryCode, varCustomerCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSalesTerritoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varParentSalesTerritoryCode, varParentSalesTerritory);

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    if (varModuleSoftwaresubcomponentID == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer)
                    {
                        //Title
                        myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"].ObjectFormat.EnableSuppress = false; //Customer credit status
                        myReportDocument.ReportDefinition.ReportObjects["txtReportTitle1"].ObjectFormat.EnableSuppress = true; //Salesterritory
                        myReportDocument.ReportDefinition.ReportObjects["txtReportTitle2"].ObjectFormat.EnableSuppress = true; //Salesman

                        //GrpBy
                        myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.Sections["secGroupFooterSummary"].SectionFormat.EnableSuppress = true;

                        //Customer
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroup"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomercategory"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomercategoryColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomercategoryText"].ObjectFormat.EnableSuppress = false;


                        //SalesTerritory
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrency"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSalesTerritory"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSalesTerritoryColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSalesTerritoryText"].ObjectFormat.EnableSuppress = true;

                        //objGroupHeaderLine
                        (myReportDocument.ReportDefinition.ReportObjects["objGroupHeaderLine"] as CrystalDecisions.CrystalReports.Engine.LineObject).ObjectFormat.EnableSuppress = true;
                        (myReportDocument.ReportDefinition.ReportObjects["objFieldHeaderLine1"] as CrystalDecisions.CrystalReports.Engine.LineObject).ObjectFormat.EnableSuppress = true;
                        (myReportDocument.ReportDefinition.ReportObjects["objFieldHeaderLine"] as CrystalDecisions.CrystalReports.Engine.LineObject).ObjectFormat.EnableSuppress = true;

                    }
                    else
                    {
                        if (varModuleSoftwaresubcomponentID == (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesTerritory)
                        {
                            //(myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "SALES TERRITORY WISE CREDIT STATUS";
                            //(myReportDocument.ReportDefinition.ReportObjects["TxtGroupText1"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Sales territory wise total :";
                            //(myReportDocument.ReportDefinition.ReportObjects["TxtGrpModule"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Sales territory";

                            //Title
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"].ObjectFormat.EnableSuppress = true; //Customer credit status
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle1"].ObjectFormat.EnableSuppress = false; //Salesterritory
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle2"].ObjectFormat.EnableSuppress = true; //Salesman

                            //GrpByText
                            myReportDocument.ReportDefinition.ReportObjects["txtGrpBySalesTerritory"].ObjectFormat.EnableSuppress = false;
                            myReportDocument.ReportDefinition.ReportObjects["txtGrpBySalesman"].ObjectFormat.EnableSuppress = true;

                            //GrpByFooter
                            myReportDocument.ReportDefinition.ReportObjects["txtSalesTerritoryWiseTotal"].ObjectFormat.EnableSuppress = false;
                            myReportDocument.ReportDefinition.ReportObjects["txtSalesmanWiseTotal"].ObjectFormat.EnableSuppress = true;

                            //Customer
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroup"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupColon"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomercategory"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomercategoryColon"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomercategoryText"].ObjectFormat.EnableSuppress = true;

                            //SalesTerritory
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrency"].ObjectFormat.EnableSuppress = false;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyColon"].ObjectFormat.EnableSuppress = false;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"].ObjectFormat.EnableSuppress = false;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSalesTerritory"].ObjectFormat.EnableSuppress = false;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSalesTerritoryColon"].ObjectFormat.EnableSuppress = false;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSalesTerritoryText"].ObjectFormat.EnableSuppress = false;

                            myReportDocument.ReportDefinition.ReportObjects["txtCreditLimit"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["CreditLimit1"].ObjectFormat.EnableSuppress = true;

                        }
                        else
                        {
                            //Title
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"].ObjectFormat.EnableSuppress = true; //Customer credit status
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle1"].ObjectFormat.EnableSuppress = true; //Salesterritory
                            myReportDocument.ReportDefinition.ReportObjects["txtReportTitle2"].ObjectFormat.EnableSuppress = false; //Salesman

                            //GrpByText
                            myReportDocument.ReportDefinition.ReportObjects["txtGrpBySalesTerritory"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtGrpBySalesman"].ObjectFormat.EnableSuppress = false;

                            //GrpByFooter
                            myReportDocument.ReportDefinition.ReportObjects["txtSalesTerritoryWiseTotal"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtSalesmanWiseTotal"].ObjectFormat.EnableSuppress = false;


                            //Customer
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroup"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupColon"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomercategory"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomercategoryColon"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomercategoryText"].ObjectFormat.EnableSuppress = true;

                            //SalesTerritory
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrency"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyColon"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSalesTerritory"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSalesTerritoryColon"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSalesTerritoryText"].ObjectFormat.EnableSuppress = true;
                            myReportDocument.ReportDefinition.ReportObjects["txtCreditLimit"].ObjectFormat.EnableSuppress = false;
                            myReportDocument.ReportDefinition.ReportObjects["CreditLimit1"].ObjectFormat.EnableSuppress = false;
                        }
                        //myReportDocument.ReportDefinition.ReportObjects["secGroupHeader"].ObjectFormat.= true;
                        myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                        //myReportDocument.ReportDefinition.Sections["secGroupHeader1"].SectionFormat.EnableSuppress = false;
                        //myReportDocument.ReportDefinition.Sections["secGroupFooterSummary1"].SectionFormat.EnableSuppress = false;
                        //(myReportDocument.ReportDefinition.ReportObjects["objGroupHeaderLine1"] as CrystalDecisions.CrystalReports.Engine.LineObject).ObjectFormat.EnableSuppress = false;
                    }
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Credit_Status + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CustomerWise_ItemSale_Summary
         (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
            byte varCustomerSelectionTypeID,
            byte varItemSelectionTypeID,
            byte varCurrencyID,
            string varCurrency,
            int varCustomerGroupID,
            string varCustomerGroupCode,
            string varCustomerGroup,
            int varCustomerCategoryID,
            string varCustomerCategoryCode,
            string varCustomerCategory,
            int varItemTypeID,
            int varItemGroupID,
            string varItemtypeCode,
            string varItemtype,
            string varCustomerSelectionType,
            string varsalescode,
            string varsales,
            string varItemGroupCode,
            string varItemGroup,
            int varItemCategoryID,
            string varItemCategoryCode,
            string varItemCategory,
            string varSelectionType,
            int varCustomerID,
            int varItemID,
            DateTime varFromDate,
            DateTime varToDate,
            int varSalesTypeID,
            bool varIncludeAdhocItem,
            bool varIncludeRegularItem,
            bool varIndividualPages,
            bool varSaleValueIsInclusiveOfOverHead,
            string varItemDataSetName,
            string varItemTableName,
            DataSet varItemxmlText,
            string varCustomerDataSetName,
            string varCustomerTableName,
            DataSet varCustomerxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_Customerwise_Itemwise_Sale_Summary";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeAdhocItem", varIncludeAdhocItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeRegularItem", varIncludeRegularItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (varCustomerxmlText == null ? "" : varCustomerxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_Customerwise_Itemwise_Sale_Summary");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Customerwise_Itemwise_Sale_Summary"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Customerwise_Itemwise_Sale_Summary"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Item_Sale_Summary, 0);

                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varCurrency);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdritemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypeCode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrcustomerselectiontype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCustomerSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrsalestype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerGroupCode, varCustomerGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerCategoryCode, varCustomerCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Customer_Wise_Item_Sale_Summary + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Inquiry
         (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varOrganizationUnitID,
            int varCustomerInquiryID,
            int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_tcustomerinquiry";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerInquiryID", varCustomerInquiryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_tcustomerinquiry");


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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Contact);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varCustomerInquiryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_Admin_mclassdetailInformation");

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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Contact);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varCustomerInquiryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt3, "usp_rpt_select_Admin_mclassdetailInformation");



                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tcustomerinquiry"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry, 0);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tcustomerinquiry"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerInquiry + ");", true);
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


        #region ItemWise

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Sale_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, 
                 ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                int varSaleTypeID,
                string varSaleTypeCode,
                string varSaleType,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varItemSelectionTypeID,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varItemTypeCode,
                string varItemType,
                int varItemID,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varShowAdhocItem,
                bool varShowRegularItem,
                bool varIncludeZeroInformation,
                bool varSaleValueIsInclusiveOfOverHead,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_itemwise_Sales_Information";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte( objLogin_Information.OrganizationLanguageID));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", Convert.ToByte(objLogin_Information.LoginLanguageID));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", Convert.ToByte( objLogin_Information.LoginRoleTypeID));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID",varSaleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_itemwise_Sales_Information");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_itemwise_Sales_Information"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {



                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Sale_Information, (short)BL_Common.Common.Enum_Auto_MM_ReportType.General);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaletypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSaleTypeCode, varSaleType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);

                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_itemwise_Sales_Information"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Sale_Information + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Price_List
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varItemID,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                int varItemTypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemGroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemCategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                int varWholeSalePriceListID,
                string varWholeSalePriceListCode,
                string varWholeSalePriceList,
                int varRetailPriceListID,
                string varRetailPriceListCode,
                string varRetailPriceList,
                bool varIncludeCost,
                bool varIncludeCurrentStock,
                bool varIncludeActualStock,
                bool varIncludeCommission,
                bool varIncludeWholeSalePriceList,
                bool varIncludeRetailPriceList,
                DateTime varAsOnDate,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_ItemDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_itempricelist";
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

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FinancialyearID", objLogin_Information.LoginFinancialYearID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WholeSalePriceListID", varWholeSalePriceListID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RetailPriceListID", varRetailPriceListID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Byaveragecost", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ByWholeSalePrice", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ByRetailPrice", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ByCommissionpercent", 0);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_ItemDetail == null ? "" : XML_ItemDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_itempricelist");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_itempricelist"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {



                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Item_Price_List, 0);
                    //myReportDocument.DataDefinition.FormulaFields["SSCValue"].Text = varModuleSoftwareSubComponentID.ToString();


                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrWholeSaleText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWholeSalePriceListCode, varWholeSalePriceList);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRetailText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varRetailPriceListCode, varRetailPriceList);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);


                    (myReportDocument.ReportDefinition.ReportObjects["txtAsondate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varAsOnDate.ToShortDateString());
                    if (!varIncludeCurrentStock)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtCurrentStockHeadetText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtCurrentStockHeadetValue"].ObjectFormat.EnableSuppress = true;
                    }
                    if (!varIncludeActualStock)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtActualStockText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtActualStockValue"].ObjectFormat.EnableSuppress = true;
                    }
                    if (!varIncludeCost)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtCostText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtCostValue"].ObjectFormat.EnableSuppress = true;
                    }
                    if (!varIncludeWholeSalePriceList)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtWholeSaleText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtWholeSaleValue"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtWholeSaleUOMText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtWholeSaleUOMValue"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtWholeSaleMinUnitText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtWholeSaleMinUnitValue"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtWholeSaleMaxUnitText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtWholeSaleMaxUnitValue"].ObjectFormat.EnableSuppress = true;

                    }
                    if (!varIncludeRetailPriceList)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtRetailPriceText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtRetailPriceValue"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtRetailUOMText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtRetailUOMValue"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtRetailMinUnitText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtRetailMinUnitValue"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtRetailMaxUnitText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtRetailMaxUnitValue"].ObjectFormat.EnableSuppress = true;
                    }
                    if (!varIncludeCommission)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtCommissionText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtCommissionValue"].ObjectFormat.EnableSuppress = true;
                    }
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSaletypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSaleTypeCode, varSaleType);

                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_itempricelist"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Item_Price_List + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Repricing
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varItemID,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                int varItemTypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemGroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemCategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                int varWholeSalePriceListID,
                string varWholeSalePriceListCode,
                string varWholeSalePriceList,
                int varRetailPriceListID,
                string varRetailPriceListCode,
                string varRetailPriceList,
                bool varIncludeCost,
                bool varIncludeCurrentStock,
                DateTime varFromDate,
                DateTime varToDateTime,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_ItemDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_item_repricing_summary";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Cost_Changes", varIncludeCost);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Cost_Changes_ThroughStockChange", varIncludeCurrentStock);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WholeSalePriceListID", varWholeSalePriceListID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RetailPriceListID", varRetailPriceListID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_ItemDetail == null ? "" : XML_ItemDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_item_repricing_summary");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_item_repricing_summary"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Item_Repricing, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrWholeSaleText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWholeSalePriceListCode, varWholeSalePriceList);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRetailText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varRetailPriceListCode, varRetailPriceList);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);

                    (myReportDocument.ReportDefinition.ReportObjects["txtAsondate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_item_repricing_summary"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Item_Repricing + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Commission_Register
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varItemID,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                int varItemTypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemGroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemCategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_ItemDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_item_commission_summary";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_ItemDetail == null ? "" : XML_ItemDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_item_commission_summary");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_item_commission_summary"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Item_Commission_Register, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);


                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_item_commission_summary"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Item_Commission_Register + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Sale_Summary
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSalesOrganizationID,
                string varSalesOrganizationCode,
                string varSalesOrganization,
                int varDistributionChannelID,
                string varDistributionChannelCode,
                string varDistributionChannel,
                int varModuleTypeID,
                int varModuleGroupID,
                int varModuleCategoryID,
                short varModuleSoftwareSubComponentID,
                byte varModuleSelectionTypeID,
                string varModuleSelectionType,
                string varModuleCategoryCode,
                string varModuleCategory,
                string varModuleGroupCode,
                string varModuleGroup,
                string varModuleTypeCode,
                string varModuleType,
                int varModuleID,
                int varItemID,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                int varItemTypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemGroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemCategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varShowAdhocItem,
                bool varShowRegularItem,
                bool varIncludeZeroInformation,
                bool varIndividualPages,
                bool varSaleValueIsInclusiveOfOverHead,
                string varModuleDataSetName,
                string varModuleTableName,
                DataSet XML_ModuleDetail,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_ItemDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_Itemwise_Sale_Summary";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varModuleSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSelectionTypeID", varModuleSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleGroupID", varModuleGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleCategoryID", varModuleCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Includezerosale", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeAdhocItem", varShowAdhocItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeRegularItem", varShowRegularItem);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleDataSetName", varModuleDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleTableName", varModuleTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModulexmlText", (XML_ModuleDetail == null ? "" : XML_ModuleDetail.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_ItemDetail == null ? "" : XML_ItemDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_Itemwise_Sale_Summary");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Itemwise_Sale_Summary"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {



                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    myReportDocument.DataDefinition.FormulaFields["SSCValue"].Text = varModuleSoftwareSubComponentID.ToString();

                    if (varModuleSoftwareSubComponentID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer))
                    {
                        //(myReportDocument.ReportDefinition.ReportObjects["TxtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "CUSTOMER WISE UNBILLED DELIVERY";
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroup"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryText"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategory"].ObjectFormat.EnableSuppress = false;

                    }
                    else
                    {
                        //(myReportDocument.ReportDefinition.ReportObjects["TxtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "SALESMAN WISE UNBILLED DELIVERY";
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroup"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryText"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategory"].ObjectFormat.EnableSuppress = true;
                    }

                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varModuleGroupCode, varModuleGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varModuleCategoryCode, varModuleCategory);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSaletypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSaleTypeCode, varSaleType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varModuleSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Itemwise_Sale_Summary"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Sale_Summary + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Sale_Graph
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSaleTypeID,
                string varSaleTypeCode,
                string varSaleType,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varItemSelectionTypeID,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varItemTypeCode,
                string varItemType,
                int varItemID,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varShowAdhocItem,
                bool varShowRegularItem,
                bool varIncludeZeroInformation,
                bool varSaleValueIsInclusiveOfOverHead,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_Itemwise_sale";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSaleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSaleInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_Itemwise_sale");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_Itemwise_sale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Sale_Information, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Graph);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaletypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSaleTypeCode, varSaleType);

                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_Itemwise_sale"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Sale_Information + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Sale_Comparision_Graph
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSaleTypeID,
                string varSaleTypeCode,
                string varSaleType,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varItemSelectionTypeID,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varItemTypeCode,
                string varItemType,
                int varItemID,
                DateTime varFormerFromDate,
                DateTime varFormerToDateTime,
                DateTime varRecentFromDate,
                DateTime varRecentToDateTime,
                bool varShowAdhocItem,
                bool varShowRegularItem,
                bool varIncludeZeroInformation,
                bool varSaleValueIsInclusiveOfOverHead,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_Itemwise_sale_comparision";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSaleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleValueIsInclusiveOfOverHead", varSaleValueIsInclusiveOfOverHead);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_Itemwise_sale_comparision");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_Itemwise_sale_comparision"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {



                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Sale_Information, (short)BL_Common.Common.Enum_Auto_MM_ReportType.Graph_Comparative);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaletypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSaleTypeCode, varSaleType);

                    if (varSaleValueIsInclusiveOfOverHead == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSaleValueIsInclusiveOfOverHead"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFromDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrToDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_Itemwise_sale_comparision"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Sale_Information + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Movement
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varItemTypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemGroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemCategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varSelectionType,
                int varItemID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varShowAdhocItem,
                bool varShowRegularItem,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                bool varIncludeInbuiltUnits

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_sd_Item_movement_Speed";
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


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeInbuiltUnits", varIncludeInbuiltUnits);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_sd_Item_movement_Speed");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_sd_Item_movement_Speed"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Movement, Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Speed));

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_sd_Item_movement_Speed"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Movement + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Movement_Comparison
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varItemTypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemGroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemCategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varSelectionType,
                int varItemID,
                DateTime varFormerFromDate,
            DateTime varFormerToDate,
                DateTime varRecentFromDate,
            DateTime varRecentToDate,
                bool varShowAdhocItem,
                bool varShowRegularItem,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                bool varIncludeInbuiltUnits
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_Item_Movement_Comparison";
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


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeInbuiltUnits", varIncludeInbuiltUnits);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_Item_Movement_Comparison");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Item_Movement_Comparison"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Movement, Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Comparative));

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_Item_Movement_Comparison"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Movement + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Request
         (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varOrganizationUnitID,
            int varItemRequestID,
            int varReferenceID,
            DataTable Sql_MyDataTable_ScreenLabelInformation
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_titemrequest";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemRequestID", varItemRequestID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_titemrequest");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_titemrequest"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Request_Register, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_titemrequest"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest + ");", true);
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


        #region Sales And Distribution

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Dropship_Saleorder
       (
          System.Web.SessionState.HttpSessionState Session,
          Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           int varOrganizationUnitID,
           int varDropShipSaleOrderID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_tdropshipsaleorder";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DropShipSaleOrderID", varDropShipSaleOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_tdropshipsaleorder");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tdropshipsaleorder"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, 0);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tdropshipsaleorder"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pack_Slip
     (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        int varOrganizationUnitID,
        int varPackSlipID,
        byte varReportTypeID,
        int varReferenceID
      )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_tpackslip";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PackSlipID", varPackSlipID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_tpackslip");
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Shipping_Address, varPackSlipID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip);
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt3, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varPackSlipID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip);

                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRptSupplier, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRptCompany, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Order_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany);
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRptCustomer, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Shipping_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tpackslip"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    if (varReportTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Format1))
                    {
                        myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, 0);
                        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables[0]);
                        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables[0]);
                    }
                    else if (varReportTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Format1))
                    {
                        //rpt_subrpt_ClassInformation.rpt - 03  -Comp
                        //rpt_subrpt_ClassInformation.rpt - 01   -Supplier(Manuf)
                        //rpt_subrpt_classinformation.rpt - 02  -Customer
                        //rpt_subrpt_ClassInformation.rpt       -Manuf
                        myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Format1));
                        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 03"].SetDataSource(SQL_ReportDataSet_SubRptCompany.Tables[0]);
                        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRptSupplier.Tables[0]);
                        myReportDocument.Subreports["rpt_subrpt_classinformation.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRptCustomer.Tables[0]);
                        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRptSupplier.Tables[0]);
                    }
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tpackslip"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Balance_Bill_Transfer
     (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        short varSoftwareSubComponentID,
        int varBalanceBillTransferID,
        int varReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_RM_acc_tbalancebilltransfer";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BalanceBillTransferID", varBalanceBillTransferID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_RM_acc_tbalancebilltransfer");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tbalancebilltransfer"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.RealEstate, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_RM_acc_tbalancebilltransfer"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TBalanceBillTransfer + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Normal_Sale_Order
        (
         System.Web.SessionState.HttpSessionState Session,
         Page page, ReportDocument myReportDocument,
         short varSoftwareSubComponentID,
         int varOrganizationUnitID,
         int varSaleOrderID,
         int varReferenceID,
         byte varAmendmentNo,
         DataSet SQL_ReportDataSet_SubRpt1,
         int varInvoiceType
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_tsaleorder";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleOrderID", varSaleOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_tsaleorder");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tsaleorder"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {


                    if (varInvoiceType == 2)  //for Export rpt
                    {
                       

                        if (myReportDocument.Subreports["rpt_Sd_TCDDetails"] != null)
                        {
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
                            //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSetName1);
                            //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName1);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.OrganizationLanguageID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varSoftwareSubComponentID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varSaleOrderID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);

                            SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_tcddetail");
                            // report 2 TCD info..
                        }
                        //SQL_ReportDataSet_SubRpt2 = null;// need to remove line after vedia testing done
                        if (SQL_ReportDataSet_SubRpt2 != null)
                        {
                            myReportDocument.Subreports["rpt_Sd_TCDDetails"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_tcddetail"]);
                        }

                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tsaleorder"]);
                    }
                    else if (varInvoiceType == 3) // SO Print
                    {
                        if (myReportDocument.Subreports["rpt_Sd_TCDDetails"] != null)
                        {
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
                            //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSetName1);
                            //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName1);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.OrganizationLanguageID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varSoftwareSubComponentID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varSaleOrderID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);

                            SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_tcddetail");
                            // report 2 TCD info..
                        }
                        //SQL_ReportDataSet_SubRpt2 = null;// need to remove line after vedia testing done
                        

                       
                        //    if (SQL_ReportDataSet_SubRpt2 != null)
                        //    {
                        //        myReportDocument.Subreports["rpt_Sd_TCDDetails"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_tcddetail"]);
                        //    }
                       

                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tsaleorder"]);
                    }
                    else
                    {
                        myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder, 0);
                        BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
                        myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tsaleorder"]);
                    }
                 
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSaleOrder + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Contract_Sale_Order
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varOrganizationUnitID,
            int varContractSaleOrderID,
            int varReferenceID,
            byte varAmendmentNo,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_tcontractsaleorder";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContractSaleOrderID", varContractSaleOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_tcontractsaleorder");

                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varContractSaleOrderID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tcontractsaleorder"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder, 0);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables[0]);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tcontractsaleorder"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TContractSaleOrder + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Complaints
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varOrganizationUnitID,
            int varCustomerComplaintID,
            int varReferenceID
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_tcustomercomplaint";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerComplaintID", varCustomerComplaintID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_tcustomercomplaint");


                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt1, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varCustomerComplaintID, varReferenceID, varSoftwareSubComponentID);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tcustomercomplaint"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints, 0);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tcustomercomplaint"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TCustomerComplaints + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Complaint_Register
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            string varOrganizationUnitCode,
            string varOrganizationUnit,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            short varRefDocSoftwareSubComponentID,
            string varRefDocType,
            int varRefDocID,
            int varRefDocReferenceID,
            string varRefDocNo,
            int varItemTypeID,
            string varItemTypeCode,
            string varItemType,
            int varItemID,
            string varItemCode,
            string varItem,
            int varItemGroupID,
            string varItemGroupCode,
            string varItemGroup,
            int varItemCategoryID,
            string varItemCategoryCode,
            string varItemCategory,
            byte varItemSelectionTypeID,
            string varItemSelectionType,
            int varCustomerID,
            string varCustomerCode,
            string varCustomer,
            int varCustomerGroupID,
            string varCustomerGroupCode,
            string varCustomerGroup,
            int varCustomerCategoryID,
            string varCustomerCategoryCode,
            string varCustomerCategory,
            byte varCustomerSelectionTypeID,
            string varCustomerSelectionType,
            byte varStatusID,
            string varStatus,
            int varSalesmanEmployeeID,
            string varSalesmanEmployeeCode,
            string varSalesmanEmployee,
            byte varCriticalityID,
            string varCriticality,
            byte varGroupByID,
            string varGroupBy,
            bool varIndividualPages,
            DateTime varFromDate,
            DateTime varToDate,
            string varCustomerDataSetName,
            string varCustomerTableName,
            DataSet varCustomerxmlText,
            string varItemDataSetName,
            string varItemTableName,
            DataSet varItemxmlText
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_customercomplaint_register";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesmanEmployeeID", varSalesmanEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CriticalityID", varCriticalityID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (varCustomerxmlText == null ? "" : varCustomerxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_customercomplaint_register");


                //BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt1, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varCustomerComplaintID, 0, varSoftwareSubComponentID);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_customercomplaint_register"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.Customer_Complaint, 0);
                    myReportDocument.DataDefinition.FormulaFields["GroupByValue"].Text = varGroupByID.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOUText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrganizationUnitCode, varOrganizationUnit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOtext"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocNoText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocNo;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesmanText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesmanEmployeeCode, varSalesmanEmployee);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdcustomergroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerGroupCode, varCustomerGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCustomercategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerCategoryCode, varCustomerCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemselectiontypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCustSelectiontypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCustomerSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCriticalityText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCriticality;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDocumentStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varStatus;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    //myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_customercomplaint_register"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Customer_Opening_Balance_Document
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varRefDocSoftwareSubComponentID,
            string varRefDocSoftwareSubComponent,
            int varCustomerID,
            string varCustomerCode,
            string varCustomer,
            int varCustomerGroupID,
            string varCustomerGroupCode,
            string varCustomerGroup,
            int varCustomerCategoryID,
            string varCustomerCategoryCode,
            string varCustomerCategory,
            byte varCustomerSelectionTypeID,
            string varCustomerSelectionType,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            int varSalesPersonEmployeeID,
            string varSalesPersonEmployeeCode,
            string varSalesPersonEmployee,
            byte varCurrencyID,
            string varCurrency,
            bool varIndividualPages,
            string varCustomerDataSetName,
            string varCustomerTableName,
            DataSet varCustomerxmlText
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_topeningbalancedocument";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesPersonEmployeeID", varSalesPersonEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (varCustomerxmlText == null ? "" : varCustomerxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_topeningbalancedocument");


                //BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt1, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varCustomerComplaintID, 0, varSoftwareSubComponentID);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_topeningbalancedocument"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Customer_Opening_Balance, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdSalesManText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesPersonEmployeeCode, varSalesPersonEmployee);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrcustomerGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerGroupCode, varCustomerGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCustomerCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerCategoryCode, varCustomerCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCustomerSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocSoftwareSubComponent;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    //myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_topeningbalancedocument"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Customer_Opening_Balance + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pending_Quotation
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            string varOrganizationUnitCode,
            string varOrganizationUnit,
            int varSalesOrganizationID,
            string varSalesOrganizationCode,
            string varSalesOrganization,
            int varDistributionChannelID,
            string varDistributionChannelCode,
            string varDistributionChannel,
            short varRefDocSoftwareSubComponentID,
            string varRefDocType,
            int varRefDocID,
            int varRefDocReferenceID,
            string varRefDocNo,
            int varCustomerID,
            string varCustomerCode,
            string varCustomer,
            int varCustomerGroupID,
            string varCustomerGroupCode,
            string varCustomerGroup,
            int varCustomerCategoryID,
            string varCustomerCategoryCode,
            string varCustomerCategory,
            byte varCustomerSelectionTypeID,
            string varCustomerSelectionType,
            int varPayTermID,
            string varPayTermCode,
            string varPayTerm,
            byte varCurrencyID,
            string varCurrency,
            byte varGroupByID,
            string varGroupBy,
            DateTime varFromDate,
            DateTime varToDate,
            string varCustomerDataSetName,
            string varCustomerTableName,
            DataSet varCustomerxmlText
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_sd_Pending_Sale_Quotation";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSelectionTypeID", varCustomerSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCategoryID", varCustomerCategoryID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerDataSetName", varCustomerDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerTableName", varCustomerTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerxmlText", (varCustomerxmlText == null ? "" : varCustomerxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_sd_Pending_Sale_Quotation");


                //BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt1, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varCustomerComplaintID, 0, varSoftwareSubComponentID);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_sd_Pending_Sale_Quotation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);

                    myReportDocument.DataDefinition.FormulaFields["GroupByValue"].Text = varGroupByID.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdcustomergroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerGroupCode, varCustomerGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCustomercategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerCategoryCode, varCustomerCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdSelectiontypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCustomerSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrPayTermText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPayTermCode, varPayTerm);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOUText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrganizationUnitCode, varOrganizationUnit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOtext"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDistributionChannelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocNoText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocNo;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    //myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_sd_Pending_Sale_Quotation"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Dropship_Receipt
       (
          System.Web.SessionState.HttpSessionState Session,
          Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           int varOrganizationUnitID,
           int varDropshipReceiptID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_tdropshipreceipt";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DropshipReceiptID", varDropshipReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_tdropshipreceipt");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tdropshipreceipt"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_tdropshipreceipt"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipReceipt + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sales_Quotation
       (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varOrganizationUnitID,
            int varSaleQuotationID,
            int varReferenceID,
            byte varReportTypeID,
            byte varAmendmentNo,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_sd_tsalequotation";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SaleQuotationID", varSaleQuotationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_sd_tsalequotation");


                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varSaleQuotationID, varReferenceID, varSoftwareSubComponentID);


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_sd_tsalequotation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    if (varReportTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Format1))
                    {
                        //As for Format1 separate report is made with simple format
                        myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, 0);
                        BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
                        myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                        myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);

                    }
                    else
                    {
                        myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation, Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Format1));
                    }
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_sd_tsalequotation"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TSalesQuotation + ");", true);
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

        #region Sales_Territory

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sale_Territory_Wise_Sale_Graph
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              byte varSaleTerritorySelectionTypeID,
              byte varCurrencyID,
              int varParentSaleTerritoryID,
              int varSaleTerritoryID,
              DateTime varFromDate,
              DateTime varToDate,
              int varSalesTypeID,
              string varCurrency,
              string varSelectiontype,
              string varParentSalescode,
              string varParentSales,
              string varsalescode,
              string varsales,
              bool varIncludeZeroSaleInformation,
              string varSaleTerritoryDataSetName,
              string varSaleTerritoryTableName,
              DataSet var_XML_SaleTerritory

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_salesterritorywise_sale";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritorySelectionTypeID", varSaleTerritorySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentSalesTerritoryID", varParentSaleTerritoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritoryID", varSaleTerritoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritoryDataSetName", varSaleTerritoryDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritoryTableName", varSaleTerritoryTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritoryxmlText", (var_XML_SaleTerritory == null ? "" : var_XML_SaleTerritory.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSaleInformation", varIncludeZeroSaleInformation);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_SaleTerritorywise_Sales");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_SaleTerritorywise_Sales"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_SaleTerritorywise_Sales"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectiontype;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSaleTerritoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varParentSalescode, varParentSales);

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Sale_Territory_Wise_Sale_Comparative_Graph
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              byte varSaleTerritorySelectionTypeID,
              byte varCurrencyID,
              int varParentSaleTerritoryID,
              int varSaleTerritoryID,
              DateTime varFormerFromDate,
              DateTime varFormerToDate,
              DateTime varRecentFromDate,
              DateTime varRecentToDate,
              int varSalesTypeID,
              string varCurrency,
              string varSelectiontype,
              string varParentSalescode,
              string varParentSales,
              string varsalescode,
              string varsales,
              bool varIncludeCreditSale,
              bool varIncludeDirectSale,
              bool varIncludeZeroSaleInformation,
              string varSaleTerritoryDataSetName,
              string varSaleTerritoryTableName,
              DataSet var_XML_SaleTerritory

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_SD_salesterritorywise_sale_comparision";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritorySelectionTypeID", varSaleTerritorySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentSalesTerritoryID", varParentSaleTerritoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritoryID", varSaleTerritoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeDirectSale", varIncludeDirectSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeCreditSale", varIncludeCreditSale);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritoryDataSetName", varSaleTerritoryDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritoryTableName", varSaleTerritoryTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesTerritoryxmlText", (var_XML_SaleTerritory == null ? "" : var_XML_SaleTerritory.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroSaleInformation", varIncludeZeroSaleInformation);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_SD_salesterritorywise_sale_comparision");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_salesterritorywise_sale_comparision"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_SD_salesterritorywise_sale_comparision"]);
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varsalescode, varsales);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectiontype;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrParentSaleTerritoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varParentSalescode, varParentSales);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFromDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrToDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SD_MCustomer_Details
        (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           bool varConsiderLoginInfo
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_mcustomer";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderLoginInfo", varConsiderLoginInfo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_mcustomer");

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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Address));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Contact);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_Admin_mclassdetailInformation");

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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Contact));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoSubTypeID", (byte)BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Contact);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt3, "usp_rpt_select_Admin_mclassdetailInformation");



                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_mcustomer"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, 0);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_mcustomer"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)varSoftwareSubComponentID + ");", true);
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
    }
}

