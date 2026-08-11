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
    public class Admin_Reports
    {
        SqlDataAdapter SQL_MyDataAdapter;
        DataSet SQL_ReportDataSet;

        #region Admin
        
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_ExploreVoucherType
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varBusinessProcessID,
                string varBusinessProcess,
                int varCompanyID,
                string varCompanyCode,
                string varCompany,
                int varWarehouseID,
                string varWarehouseCode,
                string varWarehouse,
                int varSalesOrgID,
                string varSalesOrgCode,
                string varSalesOrg,
                int varOrgUnitID,
                string varOrgUnitCode,
                string varOrgUnit,
                int varPurchasingOrgID,
                string varPurchasingOrgCode,
                string varPurchasingOrg,
                int varDistChannelID,
                string varDistChannelCode,
                string varDistChannel,
                string varFromNo,
                string varToNo,
                DateTime varFromDate,
                DateTime varToDate,
                byte varStatusID,
                string varStatus,
                DataSet varDetailDataset

             )
        {
            //DataSet SQL_ReportDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                //SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_acc_cash_bank_book";
                //SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                //if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                //{
                //    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                //}
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.RoleTypeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBussinessID", varNatureOfBussinessID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartofaccountID", varChartofaccountID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountGroupID", varAccountGroupID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountID", varAccountID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChequeStatusID", varChequeStatusID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountDataSetName", varAccountDataSetName);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountTableName", varAccountTableName);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AccountxmlText", (varAccountxmlText == null ? "" : varAccountxmlText.GetXml()));

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(varDetailDataset.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_TExploreVoucherStatus, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompany"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany); 
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrWarehouse"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse );
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSalesOrg"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrgCode, varSalesOrg);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFromNo"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varFromNo;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrToNo"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varToNo;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgUnit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgUnitCode, varOrgUnit);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrBusinessProcess"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varBusinessProcess;
                    
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPurchasingOrg"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPurchasingOrgCode, varPurchasingOrg);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDistChannel"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistChannelCode, varDistChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFromDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varFromDate.ToShortDateString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varToDate.ToShortDateString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrStatus"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varStatus;
                    //(myReportDocument.ReportDefinition.ReportObjects["TxtHdrChequeStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varChequeStatus;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(varDetailDataset.Tables[0]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_TExploreVoucherStatus + ");", true);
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
                
            }
        }
        #endregion
    }
}
