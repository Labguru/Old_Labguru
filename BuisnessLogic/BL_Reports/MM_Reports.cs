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
using System.IO;
//using BarcodeLib.Barcode.CrystalReports;
//using BarcodeLib.Barcode;
using System.Drawing;

namespace BL_Reports
{
    public class MM_Reports
    {
        SqlDataAdapter SQL_MyDataAdapter;
        DataSet SQL_ReportDataSet;

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Wise_Purchase_Return
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varSupplierGroupID,
                int varSupplierCategoryID,
                byte varSupplierSelectionTypeID,
                int varSupplierID,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varIncludeZeroInformation,
                bool varIncludeOneTimeSupplier,
                bool varIncludeRegularSupplier,
                bool varIndividualPages,
                string varSupplierGroupCode,
                string varSupplierGroup,
                string varSupplierCategoryCode,
                string varSupplierCategory,
                string varSelectionType,
                string varSupplierDataSetName,
                string varSupplierTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                byte varCurrencyID,
                string varCurrency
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_supplierwisepurchasereturn";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierGroupID", varSupplierGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCategoryID", varSupplierCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierSelectionTypeID", varSupplierSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeOneTimeSupplier", varIncludeOneTimeSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeRegularSupplier", varIncludeRegularSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDataSetName", varSupplierDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierTableName", varSupplierTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_supplierwisepurchasereturn");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_supplierwisepurchasereturn"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierCategoryCode, varSupplierCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierGroupCode, varSupplierGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_supplierwisepurchasereturn"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_SupplierStatement
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varSelectionTypeID,
                int varSupplierID,
                int varSupplierGroupID,
                int varSupplierCategoryID,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varIncludeZeroInformation,
                string varDataSetName,
                string varTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                short varSoftwareSubComponentID,
                int varModuleID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_supplier_Statement";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierGroupID", varSupplierGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCategoryID", varSupplierCategoryID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectionTypeID", varSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroBalanceInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_supplier_Statement");

                //Subreport
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt1, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, 0, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_supplier_Statement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["TxtOpeningbalancedate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Opening balance on : " + varFromDate.ToShortDateString();
                    (myReportDocument.ReportDefinition.ReportObjects["TxtBalanceat"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Balance on : " + varToDateTime.ToShortDateString();
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_supplier_Statement"]);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_Purchase
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varItemSelectionTypeID,
                string varItemTypeCode,
                string varItemType,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                int varItemID,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varShowAdhocItem,
                bool varShowRegularItem,
                bool varIncludeZeroInformation,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_itemwisepurchase";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAdhocItem", varShowAdhocItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowRegularItem", varShowRegularItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_itemwisepurchase");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_itemwisepurchase"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {



                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_Purchase, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;


                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_itemwisepurchase"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_Purchase + ");", true);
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




        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Request_Register
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                byte varDocumentStatusID,
                string varRequestTrackingNo,
                int varRequisitionerEmployeeID,
                int varItemtypeID,
                int varItemgroupID,
                int varItemcategoryID,
                byte varItemSelectionTypeID,
                int varItemID,
                byte varItemNatureID,
                string varItemName,
                DateTime varFromDate,
                DateTime varToDate,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                string varDocumentStatus,
                string varItemTypeCode,
                string varItemType,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varOrgunitCode,
                string varOrgunit,
                string varRequisitionerEmployeeCode,
                string varRequisitionerEmployee,
                string varRequesttrackingno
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_itemrequest_registor";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentStatusID", varDocumentStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequestTrackingNo", varRequestTrackingNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequisitionerEmployeeID", varRequisitionerEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemNatureID", varItemNatureID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemName", varItemName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_itemrequest_registor");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_itemrequest_registor"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Request_Register, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDocumentStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdritemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunitText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitCode, varOrgunit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRequisitionerEmployee"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varRequisitionerEmployeeCode, varRequisitionerEmployee);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRequesttrackingno"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRequesttrackingno;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_itemrequest_registor"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_Purchase + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_order_Register
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchasingOrganizationID,
                short varOrderTypeID,
                int varItemtypeID,
                int varItemgroupID,
                int varItemcategoryID,
                int varItemID,
                byte varItemSelectionTypeID,
                byte varDocumentStatusID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSuppliername,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varReceivingWarehouseID,
                int varReceivingOUID,
                int varPaytermID,
                byte varCurrencyID,
                DateTime varFromDate,
                DateTime varToDate,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                string varDocumentStatus,
                string varItemTypeCode,
                string varItemType,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varPurchaseOrgCode,
                string varPurchaseOrg,
                string varPayTermCode,
                string varPayTerm,
                string varSupplierCode,
                string varSupplier,
                string varPurchasingOrgCode,
                string varPurchasingOrg,
                string varRefDocType,
                string varRefDocNo,
                string varRecOUCode,
                string varRecOU,
                string varRecWHCode,
                string varRecWH,
                string varCurrency,
                string varOrderType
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_purchaseorder_registor";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrderTypeID", varOrderTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentStatusID", varDocumentStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Suppliername", varSuppliername);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingWarehouseID", varReceivingWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingOUID", varReceivingOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaytermID", varPaytermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_purchaseorder_registor");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_purchaseorder_registor"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Order_Register, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPayTermText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPayTermCode, varPayTerm);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierCode, varSupplier);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPurchasingOrganizationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPurchaseOrgCode, varPurchasingOrg);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocNoText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocNo;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrderTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOrderType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrReceivingOUText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varRecOUCode, varRecOU);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrReceivingWHText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varRecWHCode, varRecWH);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDocumentStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdritemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_purchaseorder_registor"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Order_Register + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_ReleaseSlip
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchasingOrganizationID,
                int varItemtypeID,
                int varItemgroupID,
                int varItemcategoryID,
                int varItemID,
                int varContractID,
                int varContractReferenceID,
                byte varItemSelectionTypeID,
                byte varDocumentStatusID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSuppliername,
                int varReceivingWarehouseID,
                int varReceivingOUID,
                int varPaytermID,
                byte varCurrencyID,
                DateTime varFromDate,
                DateTime varToDate,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                string varDocumentStatus,
                string varItemTypeCode,
                string varItemType,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varPurchaseOrgCode,
                string varPurchaseOrg,
                string varPayTermCode,
                string varPayTerm,
                string varSupplierCode,
                string varSupplier,
                string varPurchasingOrgCode,
                string varPurchasingOrg,
                string varRefDocType,
                string varRefDocNo,
                string varRecOUCode,
                string varRecOU,
                string varRecWHCode,
                string varRecWH,
                string varCurrency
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_releaseslip_registor";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContractID", varContractID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContractReferenceID", varContractReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentStatusID", varDocumentStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Suppliername", varSuppliername);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingWarehouseID", varReceivingWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingOUID", varReceivingOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaytermID", varPaytermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_releaseslip_registor");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_releaseslip_registor"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Release_Slip, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPayTermText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPayTermCode, varPayTerm);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierCode, varSupplier);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPurchasingOrganizationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPurchaseOrgCode, varPurchasingOrg);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocNoText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocNo;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrReceivingOUText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varRecOUCode, varRecOU);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrReceivingWHText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varRecWHCode, varRecWH);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDocumentStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdritemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_releaseslip_registor"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Release_Slip + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_SchedulingAgreement
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varCompanyID,
                int varOrganizationUnitID,
                int varPurchasingOrganizationID,
                int varItemtypeID,
                int varItemgroupID,
                int varItemcategoryID,
                int varItemID,
                byte varItemSelectionTypeID,
                byte varDocumentStatusID,
                byte varOnetimeRegularID,
                int varSupplierID,
                string varSuppliername,
                int varReceivingWarehouseID,
                int varReceivingOUID,
                int varPaytermID,
                byte varCurrencyID,
                DateTime varFromDate,
                DateTime varToDate,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                string varDocumentStatus,
                string varItemTypeCode,
                string varItemType,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varOrgunitCode,
                string varOrgunit,
                string varWarehouseCode,
                string varWarehouse,
                string varSelectionType,
                string varPurchaseOrgCode,
                string varPurchaseOrg,
                string varPayTermCode,
                string varPayTerm,
                string varSupplierCode,
                string varSupplier,
                string varPurchasingOrgCode,
                string varPurchasingOrg,
                string varRecOUCode,
                string varRecOU,
                string varRecWHCode,
                string varRecWH,
                string varCurrency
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_schedulingagreement_registor";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentStatusID", varDocumentStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnetimeRegularID", varOnetimeRegularID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Suppliername", varSuppliername);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingWarehouseID", varReceivingWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReceivingOUID", varReceivingOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaytermID", varPaytermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_schedulingagreement_registor");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_schedulingagreement_registor"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Scheduling_Aggrement, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPayTermText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPayTermCode, varPayTerm);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierCode, varSupplier);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPurchasingOrganizationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPurchaseOrgCode, varPurchasingOrg);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrReceivingOUText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varRecOUCode, varRecOU);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrReceivingWHText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varRecWHCode, varRecWH);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDocumentStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdritemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_schedulingagreement_registor"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_Purchase + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Request_Register
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varOrganizationUnitID,
                byte varDocumentStatusID,
                short varRefDocSoftwareSubComponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                int varPrefferedSupplierID,
                int varItemtypeID,
                int varItemgroupID,
                int varItemcategoryID,
                byte varItemSelectionTypeID,
                int varItemID,
                byte varItemNatureID,
                string varItemName,
                DateTime varFromDate,
                DateTime varToDate,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                string varDocumentStatus,
                string varItemTypeCode,
                string varItemType,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varOrgunitCode,
                string varOrgunit,
                string varPreferredSupplierCode,
                string varPreferredSupplier,
                string varRefDocType,
                string varRefDocNo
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_request_registor";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentStatusID", varDocumentStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PrefferedSupplierID", varPrefferedSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemNatureID", varItemNatureID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemName", varItemName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_request_registor");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_request_registor"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Request_Register, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunitText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitCode, varOrgunit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDocumentStatusText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varDocumentStatus;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPreferredSupplierText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPreferredSupplierCode, varPreferredSupplier);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocNoText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocNo;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdritemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_request_registor"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Request_Register + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SupplierWise_OUWise_Purchase
            (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short enumSoftwareSubComponent,
                string varSupplierGroupCode,
                string varSupplierGroup,
                int varSupplierGroupID,
                byte varCurrencyID,
                string varCurrency,
                string varSupplierCategoryCode,
                string varSupplierCategory,
                int varSupplierCategoryID,
                byte varSupplierSelectionTypeID,
                byte varOUSelectionTypeID,
                int varSupplierID,
                int varOUID,
                DateTime varFromDate,
                DateTime varToDateTime,
                string varOrgunitcode,
                string varOrgunit,
                string varSelectiontype_OU,
                string varSelectiontype_Supplier,
                bool varIncludeZeroInformation,
                bool varIncludeOneTimeSupplier,
                bool varIncludeRegularSupplier,
                bool varIndividualPages,
                string varSupplierDataSetName,
                string varSupplierTableName,
                DataSet XML_PP_MSuppSearchScanDocumentDetail,
                string varOUDataSetName,
                string varOUTableName,
                DataSet XML_PP_MOUSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_supplierwiseouwisepurchase";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierGroupID", varSupplierGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCategoryID", varSupplierCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierSelectionTypeID", varSupplierSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeOneTimeSupplier", varIncludeOneTimeSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeRegularSupplier", varIncludeRegularSupplier);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDataSetName", varSupplierDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierTableName", varSupplierTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierxmlText", (XML_PP_MSuppSearchScanDocumentDetail == null ? "" : XML_PP_MSuppSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (XML_PP_MOUSearchScanDocumentDetail == null ? "" : XML_PP_MOUSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_supplierwiseouwisepurchase");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_supplierwiseouwisepurchase"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectiontype_OU;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varCurrency);
                    if (enumSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierCategoryCode, varSupplierCategory);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierGroupCode, varSupplierGroup);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectiontype_Supplier;
                    }
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_supplierwiseouwisepurchase"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + enumSoftwareSubComponent + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Wise_OUWise_Purchase
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short enumSoftwareSubComponent,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varItemSelectionTypeID,
                byte varOUSelectionTypeID,
                int varItemID,
                int varOUID,
                byte varCurrencyID,
                string varCurrency,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varIncludePurchaseReturn,
                bool varIncludeZeroInformation,
                string varOrgunitSelection,
                string varItemtypecode,
                string varItemtype,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MItemSearchScanDocumentDetail,
                string varOUDataSetName,
                string varOUTableName,
                DataSet XML_PP_MOuSearchScanDocumentDetail,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_ItemwiseOuwisePurchase";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludePurchaseReturn", varIncludePurchaseReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MItemSearchScanDocumentDetail == null ? "" : XML_PP_MItemSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (XML_PP_MOuSearchScanDocumentDetail == null ? "" : XML_PP_MOuSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_ItemwiseOuwisePurchase");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_ItemwiseOuwisePurchase"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    if (varIncludePurchaseReturn == true)
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtIncludePurchaseReturn"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    }
                    else
                    {
                        (myReportDocument.ReportDefinition.ReportObjects["txtIncludePurchaseReturn"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    }

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Wise_OUWise_Purchase, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varCurrency);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunitSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOrgunitSelection;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypecode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_ItemwiseOuwisePurchase"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + enumSoftwareSubComponent + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Reorder_Information
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short enumSoftwareSubComponent,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varItemSelectionTypeID,
                byte varOUSelectionTypeID,
                int varItemID,
                int varOUID,
                int varWarehouseID,
                DateTime varAsOnDate,
                string varOrgunitSelection,
                string varItemtypecode,
                string varItemtype,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MItemSearchScanDocumentDetail,
                string varOUDataSetName,
                string varOUTableName,
                DataSet XML_PP_MOuSearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_Itemreorderinformation";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", objLogin_Information.LoginFinancialYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MItemSearchScanDocumentDetail == null ? "" : XML_PP_MItemSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (XML_PP_MOuSearchScanDocumentDetail == null ? "" : XML_PP_MOuSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_Itemreorderinformation");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_Itemreorderinformation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    //if (enumSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Wise_OUWise_Purchase_NegativeStock)
                    //{
                    //    (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "ITEM WISE OU WISE PURCHASE";

                    //    if (varIncludePurchaseReturn == true)
                    //    {
                    //        (myReportDocument.ReportDefinition.ReportObjects["txtIncludePurchaseReturn"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    //    }
                    //    else
                    //    {
                    //        (myReportDocument.ReportDefinition.ReportObjects["txtIncludePurchaseReturn"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    //    }
                    //}
                    //else if (enumSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_OUWise_Purchase_Return)
                    //{
                    //    (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "ITEM WISE OU WISE PURCHASE RETURN";
                    //}

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)enumSoftwareSubComponent, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunitSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOrgunitSelection;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypecode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varAsOnDate, varAsOnDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.AsOnDate);//varAsOnDate.ToShortDateString()

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_Itemreorderinformation"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + enumSoftwareSubComponent + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Wise_OUWise_Purchase_NegativeStock
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short enumSoftwareSubComponent,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varItemSelectionTypeID,
                byte varOUSelectionTypeID,
                int varItemID,
                int varOUID,
                byte varCurrencyID,
                string varCurrency,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varIncludeZeroInformation,
                string varOrgunitSelection,
                string varItemtypecode,
                string varItemtype,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MItemSearchScanDocumentDetail,
                string varOUDataSetName,
                string varOUTableName,
                DataSet XML_PP_MOuSearchScanDocumentDetail,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_ItemwiseOuwisePurchaseWhenStockIsNegative";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MItemSearchScanDocumentDetail == null ? "" : XML_PP_MItemSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (XML_PP_MOuSearchScanDocumentDetail == null ? "" : XML_PP_MOuSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_ItemwiseOuwisePurchaseWhenStockIsNegative");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_ItemwiseOuwisePurchaseWhenStockIsNegative"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    //if (enumSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Wise_OUWise_Purchase_NegativeStock)
                    //{
                    //    (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "ITEM WISE OU WISE PURCHASE";

                    //    if (varIncludePurchaseReturn == true)
                    //    {
                    //        (myReportDocument.ReportDefinition.ReportObjects["txtIncludePurchaseReturn"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "YES";
                    //    }
                    //    else
                    //    {
                    //        (myReportDocument.ReportDefinition.ReportObjects["txtIncludePurchaseReturn"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "NO";
                    //    }
                    //}
                    //else if (enumSoftwareSubComponent == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_OUWise_Purchase_Return)
                    //{
                    //    (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "ITEM WISE OU WISE PURCHASE RETURN";
                    //}

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)enumSoftwareSubComponent, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varCurrency);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunitSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOrgunitSelection;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypecode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_ItemwiseOuwisePurchaseWhenStockIsNegative"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + enumSoftwareSubComponent + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Wise_OUWise_PurchaseReturn
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short enumSoftwareSubComponent,
                int varItemTypeID,
                int varItemGroupID,
                int varItemCategoryID,
                byte varItemSelectionTypeID,
                byte varOUSelectionTypeID,
                int varItemID,
                int varOUID,
                byte varCurrencyID,
                string varCurrency,
                DateTime varFromDate,
                DateTime varToDateTime,
                bool varIncludeZeroInformation,
                string varOrgunitSelection,
                string varItemtypecode,
                string varItemtype,
                string varItemCategoryCode,
                string varItemCategory,
                string varItemGroupCode,
                string varItemGroup,
                string varSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet XML_PP_MItemSearchScanDocumentDetail,
                string varOUDataSetName,
                string varOUTableName,
                DataSet XML_PP_MOuSearchScanDocumentDetail,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_ItemwiseOuwisePurchaseReturn";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_MItemSearchScanDocumentDetail == null ? "" : XML_PP_MItemSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (XML_PP_MOuSearchScanDocumentDetail == null ? "" : XML_PP_MOuSearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_ItemwiseOuwisePurchaseReturn");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_ItemwiseOuwisePurchaseReturn"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_OUWise_Purchase_Return, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCurrency"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = Convert.ToString(varCurrency);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunitSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOrgunitSelection;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypecode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_ItemwiseOuwisePurchaseReturn"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + enumSoftwareSubComponent + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemWise_LastThree_Purchase
          (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               int varItemTypeID,
               int varItemGroupID,
               int varItemCategoryID,
               byte varItemSelectionTypeID,
               int varItemID,
               string varItemtypecode,
               string varItemtype,
               string varItemCategoryCode,
               string varItemCategory,
               string varItemGroupCode,
               string varItemGroup,
               string varSelectionType,
               DateTime varFromDate,
               DateTime varToDateTime,
               bool varShowOneTimeSupplier,
               bool varShowRegularSupplier,
               bool varShowAdhocItem,
               bool varShowRegularItem,
               bool varIncludeZeroInformation,
               string varItemDataSetName,
               string varItemTableName,
               DataSet XML_PP_SearchScanDocumentDetail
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_last3purchase";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDateTime);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeAdhocItem", varShowAdhocItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeRegularItem", varShowRegularItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (XML_PP_SearchScanDocumentDetail == null ? "" : XML_PP_SearchScanDocumentDetail.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_last3purchase");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_last3purchase"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_LastThree_Purchase, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypecode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDateTime, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_last3purchase"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_LastThree_Purchase + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Inventory_Difference_Summary
          (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                int varItemID,
                int varItemtypeID,
                string varItemtypeCode,
                string varItemtype,
                int varItemgroupID,
                string varItemgroupCode,
                string varItemgroup,
                int varItemcategoryID,
                string varItemcategoryCode,
                string varItemcategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varAdjustmentTypeID,
                string varAdjustmentType,
                byte varAdjustmentCategoryID,
                string varAdjustmentCategory,
                int varRefDocID,
                int varRefDocReferenceID,
                string varInventoryPlanNo,
                DateTime varFromDate,
                DateTime varToDate,
                bool varIncludeItemInformation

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_Inventory_Difference_summary";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.LoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdjustmentTypeID", varAdjustmentTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdjustmentCategoryID", varAdjustmentCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeItemInformation", varIncludeItemInformation);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_Inventory_Difference_summary");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_Inventory_Difference_summary"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevel;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrditemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypeCode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrditemgroup"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemgroupCode, varItemgroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtitemcategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemcategoryCode, varItemcategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAdjustmentTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAdjustmentType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAdjustmentCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAdjustmentCategory;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPIPlanText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varInventoryPlanNo;


                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOUSelectionType;

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_Inventory_Difference_summary"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Inventory_Difference_Detail
          (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                int varItemID,
                int varItemtypeID,
                string varItemtypeCode,
                string varItemtype,
                int varItemgroupID,
                string varItemgroupCode,
                string varItemgroup,
                int varItemcategoryID,
                string varItemcategoryCode,
                string varItemcategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                int varCompanyID,
                int varOrganizationUnitID,
                int varWarehouseID,
                byte varAdjustmentTypeID,
                string varAdjustmentType,
                byte varAdjustmentCategoryID,
                string varAdjustmentCategory,
                int varRefDocID,
                int varRefDocReferenceID,
                string varInventoryPlanNo,
                DateTime varFromDate,
                DateTime varToDate,
                bool varIncludeItemInformation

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_Inventory_Difference_Detail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.LoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdjustmentTypeID", varAdjustmentTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AdjustmentCategoryID", varAdjustmentCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeItemInformation", varIncludeItemInformation);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_Inventory_Difference_Detail");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_Inventory_Difference_Detail"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevel;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrditemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypeCode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrditemgroup"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemgroupCode, varItemgroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtitemcategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemcategoryCode, varItemcategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAdjustmentTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAdjustmentType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAdjustmentCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAdjustmentCategory;

                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOUSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPIPlanText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varInventoryPlanNo;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_Inventory_Difference_Detail"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock + ");", true);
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
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pending_Issue_Receipt
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varScopeLevelID,
            string varScopeLevel,
            string varSelectionTypeScopeLevel,
            int varItemID,
            string varItemCode,
            string varItem,
            int varItemtypeID,
            string varItemtypeCode,
            string varItemtype,
            int varItemgroupID,
            string varItemgroupCode,
            string varItemgroup,
            int varItemcategoryID,
            string varItemcategoryCode,
            string varItemcategory,
            byte varItemSelectionTypeID,
            string varItemSelectionType,
            string varItemDataSetName,
            string varItemTableName,
            DataSet varItemxmlText,
            byte varCompanySelectionTypeID,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            string varCompanyDataSetName,
            string varCompanyTableName,
            DataSet varCompanyxmlText,
            byte varOUSelectionTypeID,
            int varOrganizationUnitID,
            string varOrganizationUnitCode,
            string varOrganizationUnit,
            string varOUDataSetName,
            string varOUTableName,
            DataSet varOUxmlText,
            byte varWHSelectionTypeID,
            int varWarehouseID,
            string varWarehouseCode,
            string varWarehouse,
            string varWHDataSetName,
            string varWHTableName,
            DataSet varWHxmlText,
            DateTime varFromDate,
            DateTime varToDate,
            DateTime varAsonDate,
            string varSSCDataSetName,
            string varSSCTableName,
            DataSet varSSCxmlText,
            bool varPendingIssue,
            bool varPendingReceipt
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
                if (varPendingIssue)
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_mm_pendingissue";
                else if (varPendingReceipt)
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_mm_pendingreceipt";

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanySelectionTypeID", varCompanySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyDataSetName", varCompanyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyTableName", varCompanyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyxmlText", (varCompanyxmlText == null ? "" : varCompanyxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHSelectionTypeID", varWHSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHDataSetName", varWHDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHTableName", varWHTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHxmlText", (varWHxmlText == null ? "" : varWHxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsonDate", varAsonDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCDataSetName", varSSCDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCTableName", varSSCTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCxmlText", (varSSCxmlText == null ? "" : varSSCxmlText.GetXml()));
                if (varPendingIssue)
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_mm_pendingissue");
                else if (varPendingReceipt)
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_mm_pendingreceipt");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables[varPendingIssue ? "usp_rpt_select_mm_pendingissue" : "usp_rpt_select_mm_pendingreceipt"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    //if (varPendingIssue == true)
                    //{
                    //    (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "PENDING ISSUE";
                    //}
                    //else if (varPendingReceipt == true)
                    //{
                    //    (myReportDocument.ReportDefinition.ReportObjects["txtReportTitle"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "PENDING RECEIPT";
                    //}
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHrdOrgText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrganizationUnitCode, varOrganizationUnit);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHrdWarehouseText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehouseCode, varWarehouse);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypeCode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrditemcategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemcategoryCode, varItemcategory);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHrdItemText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCode, varItem);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemgroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemgroupCode, varItemgroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemselection"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdScopeLevelSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionTypeScopeLevel;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevel;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAsonDate.ToShortDateString();

                    if (varScopeLevelID != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                    {
                        myReportDocument.ReportDefinition.ReportObjects["objGroupHeaderLine1"].ObjectFormat.EnableSuppress = true;
                    }
                    else
                    {
                        myReportDocument.ReportDefinition.ReportObjects["objGroupHeaderLine1"].ObjectFormat.EnableSuppress = false;
                    }

                    if (varPendingIssue)
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_mm_pendingissue"]);
                    else if (varPendingReceipt)
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_mm_pendingreceipt"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;

                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock + ");", true);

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





        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Itemwise_OUwise_Transaction
          (
               System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIndividualPages,
                bool varIncludeZeroInformation,
                bool varIncludeNonMovingItem,
                bool varConsiderActualStock,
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
                if (varConsiderActualStock == true)
                {
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Actual_Closing";
                }
                else
                {
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Closing";
                }
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanySelectionTypeID", varCompanySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyDataSetName", varCompanyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyTableName", varCompanyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyxmlText", (varCompanyxmlText == null ? "" : varCompanyxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHSelectionTypeID", varWHSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHDataSetName", varWHDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHTableName", varWHTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHxmlText", (varWHxmlText == null ? "" : varWHxmlText.GetXml()));


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeNonMovingItem", varIncludeNonMovingItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);

                if (varConsiderActualStock == true)
                {
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Actual_Closing");
                }
                else
                {
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Closing");
                }

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables[varConsiderActualStock ? "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Actual_Closing" : "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Closing"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrOrgunitSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOrgunitSelection;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypecode, varItemtype);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdritemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionType;

                    myReportDocument.DataDefinition.FormulaFields["ConsiderActualStock"].Text = varConsiderActualStock.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    //if (varGroupByID != 0)
                    //{
                    //    switch (varGroupByID)
                    //    {
                    //        case (byte)BL_Common.Common.Enum_Auto_Common_GroupBy.Process:
                    //            {
                    //                BL_Common.Common_Report.Set_GroupBy_OrderBy(myReportDocument, BL_Common.Common.Enum_Auto_Common_GroupBy.Process.ToString(), varOrderByID, "usp_rpt_select_PP_TJobProcess_Reg", "", "Process");
                    //            }
                    //            break;
                    //        case (byte)BL_Common.Common.Enum_Auto_Common_GroupBy.Employee:
                    //            {
                    //                BL_Common.Common_Report.Set_GroupBy_OrderBy(myReportDocument, BL_Common.Common.Enum_Auto_Common_GroupBy.Employee.ToString(), varOrderByID, "usp_rpt_select_PP_TJobProcess_Reg", "", "Employee");
                    //            }
                    //            break;
                    //        case (byte)BL_Common.Common.Enum_Auto_Common_GroupBy.Department:
                    //            {
                    //                BL_Common.Common_Report.Set_GroupBy_OrderBy(myReportDocument, BL_Common.Common.Enum_Auto_Common_GroupBy.Department.ToString(), varOrderByID, "usp_rpt_select_PP_TJobProcess_Reg", "Process", "Department");
                    //            }
                    //            break;
                    //        case (byte)BL_Common.Common.Enum_Auto_Common_GroupBy.Date:
                    //            {
                    //                BL_Common.Common_Report.Set_GroupBy_OrderBy(myReportDocument, BL_Common.Common.Enum_Auto_Common_GroupBy.Date.ToString(), varOrderByID, "usp_rpt_select_PP_TJobProcess_Reg", "", "Process date");
                    //            }
                    //            break;
                    //    }
                    //}

                    if (varConsiderActualStock == true)
                    {
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Actual_Closing"]);
                    }
                    else
                    {
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Closing"]);
                    }

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Transaction + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Transaction
          (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               short varScopeLevelID,
               string varScopeLevel,
               string varScopeLevelSelectionType,
               int varItemID,
               int varItemtypeID,
               string varItemTypeCode,
               string varItemType,
               int varItemgroupID,
               string varItemGroupCode,
               string varItemGroup,
               int varItemcategoryID,
               string varItemCategoryCode,
               string varItemCategory,
               byte varItemSelectionTypeID,
               string varItemSelectionType,
               string varItemDataSetName,
               string varItemTableName,
               DataSet varItemxmlText,
               byte varCompanySelectionTypeID,
               int varCompanyID,
               string varCompanyDataSetName,
               string varCompanyTableName,
               DataSet varCompanyxmlText,
               byte varOUSelectionTypeID,
               int varOrganizationUnitID,
               string varOUDataSetName,
               string varOUTableName,
               DataSet varOUxmlText,
               byte varWHSelectionTypeID,
               int varWarehouseID,
               string varWHDataSetName,
               string varWHTableName,
               DataSet varWHxmlText,
               bool varIndividualPages,
               bool varIncludeZeroInformation,
               bool varIncludeNonMovingItem,
               bool varConsiderActualStock,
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
                if (varConsiderActualStock == true)
                {
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Actual_Closing";
                }
                else
                {
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Closing";
                }
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanySelectionTypeID", varCompanySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyDataSetName", varCompanyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyTableName", varCompanyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyxmlText", (varCompanyxmlText == null ? "" : varCompanyxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHSelectionTypeID", varWHSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHDataSetName", varWHDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHTableName", varWHTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHxmlText", (varWHxmlText == null ? "" : varWHxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeNonMovingItem", varIncludeNonMovingItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);

                if (varConsiderActualStock == true)
                {
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Actual_Closing");
                }
                else
                {
                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Closing");
                }


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables[varConsiderActualStock ? "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Actual_Closing" : "usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Closing"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemgroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrditemcategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemselectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevel;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevelSelectionType;

                    myReportDocument.DataDefinition.FormulaFields["ConsiderActualStock"].Text = varConsiderActualStock.ToString();

                    if (varScopeLevelID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                    {
                        myReportDocument.ReportDefinition.ReportObjects["objGroupHeaderLine1"].ObjectFormat.EnableSuppress = true;
                    }
                    else
                    {
                        myReportDocument.ReportDefinition.ReportObjects["objGroupHeaderLine1"].ObjectFormat.EnableSuppress = false;
                    }

                    if (varScopeLevelID == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrItemSelectionType"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrItemSelectionTypeColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHrdItemselectionTypeText"].ObjectFormat.EnableSuppress = true;
                    }
                    else
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrItemSelectionType"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrItemSelectionTypeColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHrdItemselectionTypeText"].ObjectFormat.EnableSuppress = false;
                    }
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

                    if (varConsiderActualStock == true)
                    {
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Actual_Closing"]);
                    }
                    else
                    {
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_Itemwise_OUwise_Transaction_With_Closing"]);
                    }
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Transaction + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (SqlException ex)
            {
                throw ex;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Supplier_Opening_Balance_Document
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varRefDocSoftwareSubComponentID,
            string varRefDocSoftwareSubComponent,
            int varSupplierID,
            string varSupplierCode,
            string varSupplier,
            int varSupplierGroupID,
            string varSupplierGroupCode,
            string varSupplierGroup,
            int varSupplierCategoryID,
            string varSupplierCategoryCode,
            string varSupplierCategory,
            byte varSupplierSelectionTypeID,
            string varSupplierSelectionType,
            int varCompanyID,
            string varCompanyCode,
            string varCompany,
            byte varCurrencyID,
            string varCurrency,
            bool varIndividualPages,
            string varSupplierDataSetName,
            string varSupplierTableName,
            DataSet varSupplierxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_topeningbalancedocument";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierGroupID", varSupplierGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierCategoryID", varSupplierCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierSelectionTypeID", varSupplierSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierDataSetName", varSupplierDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierTableName", varSupplierTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierxmlText", (varSupplierxmlText == null ? "" : varSupplierxmlText.GetXml()));

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_topeningbalancedocument");


                //BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt1, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varSupplierComplaintID, 0, varSoftwareSubComponentID);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_topeningbalancedocument"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SD_Sales, 0);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrsupplierGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierGroupCode, varSupplierGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierCategoryCode, varSupplierCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCompanyCode, varCompany);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSupplierSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRefDocTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varRefDocSoftwareSubComponent;
                    //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    //myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);

                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_topeningbalancedocument"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Opening_Balance + ");", true);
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

        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CurrentStock
        //   (
        //        System.Web.SessionState.HttpSessionState Session,
        //        Page page, ReportDocument myReportDocument,
        //         byte varItemSelectionTypeID,
        //         int varItemID,
        //         int varItemTypeID,
        //         int varItemGroupID,
        //         int varItemCategoryID,
        //         int varOrganizationUnitID,
        //         string varOUcode,
        //         string varOU,
        //         string varItemGroupcode,
        //         string varItemGroup,
        //         string varItemTypecode,
        //         string varItemType,
        //         string varItemCategorycode,
        //         string varItemCategory,
        //         DateTime varFromDate,
        //         DateTime varToDate,
        //         bool varIndividualPages,
        //         bool varIncludeZeroInformation,
        //         string varItemDataSetName,
        //         string varItemTableName,
        //         DataSet varItemxmlText


        //    )
        //{
        //    DataSet SQL_ReportDataSet = new DataSet();

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_CurrentStock";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));

        //        SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_CurrentStock");
        //        

        //        if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_CurrentStock"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
        //        {
        //            myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);

        //            (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrganizationUnitText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOUcode, varOU);
        //            (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypecode, varItemType);
        //            (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupcode, varItemGroup);
        //            (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategorycode, varItemCategory);
        //            myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;

        //            //(myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

        //            myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_CurrentStock"]);
        //            Session["Report"] = myReportDocument;
        //            page = HttpContext.Current.CurrentHandler as Page;
        //            ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock + ");", true);
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //        }
        //        else
        //        {
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
        //        }
        //    }
        //}

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CurrentStock
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page,
                short varSoftwareSubComponentID,
                ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIndividualPages,
                bool varIncludeZeroInformation,
                bool varConsiderActualClosingUnits,
                DateTime varFromDate,
                DateTime varToDate,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_mm_currentstock";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanySelectionTypeID", varCompanySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyDataSetName", varCompanyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyTableName", varCompanyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyxmlText", (varCompanyxmlText == null ? "" : varCompanyxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHSelectionTypeID", varWHSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHDataSetName", varWHDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHTableName", varWHTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHxmlText", (varWHxmlText == null ? "" : varWHxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderActualClosingUnits", varConsiderActualClosingUnits);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_mm_currentstock");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_mm_currentstock"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock, varScopeLevelID);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeItemText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevel;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevelSelectionType;

                    myReportDocument.DataDefinition.FormulaFields["ConsiderActualStock"].Text = varConsiderActualClosingUnits.ToString();

                    myReportDocument.DataDefinition.FormulaFields["LanguageID"].Text = objLogin_Information.LoginLanguageID.ToString();
                    if (varScopeLevelID != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                    {
                        myReportDocument.ReportDefinition.ReportObjects["objGroupHeaderLine1"].ObjectFormat.EnableSuppress = true;
                    }
                    else
                    {
                        myReportDocument.ReportDefinition.ReportObjects["objGroupHeaderLine1"].ObjectFormat.EnableSuppress = false;
                    }
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_mm_currentstock"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (SqlException ex)
            {
                throw ex;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful CurrentStock_Weight
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varUOMID,
                string varUOMCode,
                string varUOM,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIndividualPages,
                bool varIncludeZeroInformation,
                bool varConsiderActualStock,
                DateTime varFromDate,
                DateTime varToDate,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_mm_currentstock_Weight";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanySelectionTypeID", varCompanySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyDataSetName", varCompanyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyTableName", varCompanyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyxmlText", (varCompanyxmlText == null ? "" : varCompanyxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHSelectionTypeID", varWHSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHDataSetName", varWHDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHTableName", varWHTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHxmlText", (varWHxmlText == null ? "" : varWHxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderActualClosingUnits", varConsiderActualStock);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UOMID", varUOMID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_mm_currentstock_Weight");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_mm_currentstock_Weight"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_CurrentStockWeight, varScopeLevelID);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrUOMText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varUOMCode, varUOM);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeItemText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevel;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevelSelectionType;

                    myReportDocument.DataDefinition.FormulaFields["ConsiderActualStock"].Text = varConsiderActualStock.ToString();

                    if (varScopeLevelID != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                    {
                        myReportDocument.ReportDefinition.ReportObjects["objGroupHeaderLine1"].ObjectFormat.EnableSuppress = true;
                    }
                    else
                    {
                        myReportDocument.ReportDefinition.ReportObjects["objGroupHeaderLine1"].ObjectFormat.EnableSuppress = false;
                    }

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_mm_currentstock_Weight"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_CurrentStockWeight + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (SqlException ex)
            {
                throw ex;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful StockCost
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIndividualPages,
                bool varIncludeZeroInformation,
                bool varConsiderActualClosingUnits,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_item_cost";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanySelectionTypeID", varCompanySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyDataSetName", varCompanyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyTableName", varCompanyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyxmlText", (varCompanyxmlText == null ? "" : varCompanyxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHSelectionTypeID", varWHSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHDataSetName", varWHDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHTableName", varWHTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHxmlText", (varWHxmlText == null ? "" : varWHxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderActualClosingUnits", varConsiderActualClosingUnits);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_item_cost");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_item_cost"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdritemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevel;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevelSelectionType;

                    myReportDocument.DataDefinition.FormulaFields["ConsiderActualStock"].Text = varConsiderActualClosingUnits.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_item_cost"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful StockCost_Graph
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIncludeZeroInformation,
                bool varConsiderActualStock,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_MM_item_cost";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanySelectionTypeID", varCompanySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyDataSetName", varCompanyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyTableName", varCompanyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyxmlText", (varCompanyxmlText == null ? "" : varCompanyxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHSelectionTypeID", varWHSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHDataSetName", varWHDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHTableName", varWHTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHxmlText", (varWHxmlText == null ? "" : varWHxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderActualClosingStock", varConsiderActualStock);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_MM_item_cost");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_MM_item_cost"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdritemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevel;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevelSelectionType;

                    myReportDocument.DataDefinition.FormulaFields["ConsiderActualStock"].Text = varConsiderActualStock.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_MM_item_cost"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful StockCost_Comparision_Graph
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varScopeLevelID,
                string varScopeLevel,
                string varScopeLevelSelectionType,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                byte varOUSelectionTypeID,
                int varOrganizationUnitID,
                string varOUDataSetName,
                string varOUTableName,
                DataSet varOUxmlText,
                byte varWHSelectionTypeID,
                int varWarehouseID,
                string varWHDataSetName,
                string varWHTableName,
                DataSet varWHxmlText,
                bool varIncludeZeroInformation,
                bool varConsiderActualStock,
                DateTime varFormerFromDate,
                DateTime varFormerToDate,
                DateTime varRecentFromDate,
                DateTime varRecentToDate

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_grp_select_MM_item_costcomparison";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanySelectionTypeID", varCompanySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyDataSetName", varCompanyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyTableName", varCompanyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyxmlText", (varCompanyxmlText == null ? "" : varCompanyxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHSelectionTypeID", varWHSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHDataSetName", varWHDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHTableName", varWHTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHxmlText", (varWHxmlText == null ? "" : varWHxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderActualClosingStock", varConsiderActualStock);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerFromDate", varFormerFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FormerToDate", varFormerToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentFromDate", varRecentFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RecentToDate", varRecentToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_grp_select_MM_item_costcomparison");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_grp_select_MM_item_costcomparison"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdritemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevel;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevelSelectionType;


                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFormerDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrRecentDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrFromDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFormerFromDate, varFormerToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrToDurationText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varRecentFromDate, varRecentToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.DataDefinition.FormulaFields["ConsiderActualStock"].Text = varConsiderActualStock.ToString();

                    //myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_grp_select_MM_item_costcomparison"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful StockItem
           (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                int varItemID,
                int varItemtypeID,
                string varItemTypeCode,
                string varItemType,
                int varItemgroupID,
                string varItemGroupCode,
                string varItemGroup,
                int varItemcategoryID,
                string varItemCategoryCode,
                string varItemCategory,
                byte varItemSelectionTypeID,
                string varItemSelectionType,
                string varItemDataSetName,
                string varItemTableName,
                DataSet varItemxmlText,
                byte varCompanySelectionTypeID,
                string varSelectionTypeCompany,
                int varCompanyID,
                string varCompanyDataSetName,
                string varCompanyTableName,
                DataSet varCompanyxmlText,
                DateTime varFromDate,
                DateTime varToDate,
                bool varConsiderActualStock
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_item_stock";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varToDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanySelectionTypeID", varCompanySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyDataSetName", varCompanyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyTableName", varCompanyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyxmlText", (varCompanyxmlText == null ? "" : varCompanyxmlText.GetXml()));

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderActualStock", varConsiderActualStock);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_item_stock");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_item_stock"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemType);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdritemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeCompanyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionTypeCompany;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;

                    myReportDocument.DataDefinition.FormulaFields["ConsiderActualStock"].Text = varConsiderActualStock.ToString();

                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_item_stock"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Item + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Quantity
          (
                System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                byte varOrganizationUnitSelectionTypeID,
                byte varModuleSelectionTypeID,
                short varModuleTypeID,
                int varItemID,
                string varItemCode,
                string varItemDesc,
                int varItemTypeID,
                string varItemTypeCode,
                string varItemTypeDesc,
                int varItemGroupID,
                string varItemGroupCode,
                string varItemGroupDesc,
                int varItemCategoryID,
                string varItemCategoryCode,
                string varItemCategoryDesc,
                int varOrganizationUnitID,
                string varSelectionTypeItem,
                string varSelectionTypeGroup,
                string varSelectionTypeCategory,
                DateTime varFromDate,
                DateTime varToDate,
                bool varIncludeZeroInformation,
                bool varIncludeNonMovingItem,
                bool varitem,
                bool varitemgroup,
                bool varitemcategory,
                string varModuleDataSetName,
                string varModuleTableName,
                DataSet varModulexmlText,
                string varOrganizationUnitDataSetName,
                string varOrganizationUnitTableName,
                DataSet varOrganizationUnitxmlText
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_StockUnits";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitSelectionTypeID", varOrganizationUnitSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSelectionTypeID", varModuleSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleTypeID", varModuleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeZeroInformation", varIncludeZeroInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncludeNonMovingItem", varIncludeNonMovingItem);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleDataSetName", varModuleDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleTableName", varModuleTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModulexmlText", (varModulexmlText == null ? "" : varModulexmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitDataSetName", varOrganizationUnitDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitTableName", varOrganizationUnitTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitxmlText", varOrganizationUnitxmlText == null ? "" : varOrganizationUnitxmlText.GetXml());

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_StockUnits");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_StockUnits"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);

                    //(myReportDocument.ReportDefinition.ReportObjects["txtHrditemcategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOUcode, varOU);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypecode, varItemType);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupcode, varItemGroup);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategorycode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    if (!varitemgroup)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtItemType"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtItemTypeColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHrditemtype"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtItemCategory"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtCategoryColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHrditemcategry"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtitemgroup"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtGroupColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdritemgroup"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtSelectionTypecategory"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtSelTypeCategoryColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeCategory"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtSelectionTypeGroup"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtSelTypeGroupColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeGroup"].ObjectFormat.EnableSuppress = false;

                        myReportDocument.ReportDefinition.ReportObjects["txtSelectionTypeItem"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtSelTypeItemColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeItem"].ObjectFormat.EnableSuppress = true;

                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeGroup"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionTypeGroup;
                        //(myReportDocument.ReportDefinition.ReportObjects["txtHrditemgroup"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroupDesc);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrcode"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Item Group Code";
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrdiscription"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Item Group";
                    }
                    if (!varitemcategory)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtItemType"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtItemTypeColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHrditemtype"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtItemCategory"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtCategoryColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHrditemcategry"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtitemgroup"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtGroupColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdritemgroup"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtSelectionTypecategory"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtSelTypeCategoryColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeCategory"].ObjectFormat.EnableSuppress = false;

                        myReportDocument.ReportDefinition.ReportObjects["txtSelectionTypeGroup"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtSelTypeGroupColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeGroup"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtSelectionTypeItem"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtSelTypeItemColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeItem"].ObjectFormat.EnableSuppress = true;

                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeCategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionTypeCategory;
                        //(myReportDocument.ReportDefinition.ReportObjects["txtHrditemcategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategoryDesc);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrcode"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Item Category Code";
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrdiscription"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Item Category";
                    }
                    if (!varitem)
                    {
                        myReportDocument.ReportDefinition.ReportObjects["txtItemType"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtItemTypeColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHrditemtype"].ObjectFormat.EnableSuppress = false;

                        myReportDocument.ReportDefinition.ReportObjects["txtItemCategory"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtCategoryColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHrditemcategry"].ObjectFormat.EnableSuppress = false;

                        myReportDocument.ReportDefinition.ReportObjects["txtitemgroup"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtGroupColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdritemgroup"].ObjectFormat.EnableSuppress = false;

                        myReportDocument.ReportDefinition.ReportObjects["txtSelectionTypecategory"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtSelTypeCategoryColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeCategory"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtSelectionTypeGroup"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtSelTypeGroupColon"].ObjectFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeGroup"].ObjectFormat.EnableSuppress = true;

                        myReportDocument.ReportDefinition.ReportObjects["txtSelectionTypeItem"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtSelTypeItemColon"].ObjectFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeItem"].ObjectFormat.EnableSuppress = false;

                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrSelectionTypeItem"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionTypeItem;
                        (myReportDocument.ReportDefinition.ReportObjects["txtHrditemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemTypeCode, varItemTypeDesc);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHrditemcategry"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategoryCode, varItemCategoryDesc);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdritemgroup"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemGroupCode, varItemGroupDesc);
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrcode"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Item Code";
                        (myReportDocument.ReportDefinition.ReportObjects["txtHdrdiscription"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "Item";
                    }

                    //myReportDocument.ReportDefinition.Sections["secitemgroup"].SectionFormat.EnableSuppress = varitemgroup;
                    //myReportDocument.ReportDefinition.Sections["secitemcategory"].SectionFormat.EnableSuppress = varitemcategory;
                    //myReportDocument.ReportDefinition.Sections["secitem"].SectionFormat.EnableSuppress = varitem;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_StockUnits"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Quantity + ");", true);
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
        public string GetEmailPurchaseOrderInvoice(string SupplierId)
        {
            var varRetValue = "";//fn_EmailId_PurchaseOrderInvoice
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select [dbo].[fn_EmailId_PurchaseOrderInvoice](" + SupplierId + ")";

                varRetValue = SQL_MyCommand.ExecuteScalar().ToString();
            }
            catch (Exception ex)
            {

                varRetValue = "";
            }
            return varRetValue;
        }



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_rpt_Contract
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
              int varOrganizationUnitID,
              int varContractID,
              int varReferenceID,
              byte varAmendmentNo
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tcontract";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ContractID", varContractID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tcontract");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tcontract"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tcontract"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract + ");", true);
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

        public ReportDocument Purchase_Order_For_SendMail
            (
                   System.Web.SessionState.HttpSessionState Session,
                   Page page, ReportDocument myReportDocument,
                   short varSoftwareSubComponentID,
                   int varOrganizationUnitID,
                    int varPurchasingOrganizationID,
                   int varPurchaseOrderID,
                   int varReferenceID,
                   int varCompanyID,
                   DataSet SQL_ReportDataSet_SubRpt1,
                   //-----------------------------------------------------------------
                   short varModuleSoftwaresubcomponentID,
                   int varModuleID,
                   int varModuleReferenceID,
                   int varGroupTCDID,
                   byte varReportTypeID,
                   byte varAmendmentNo,
                   DateTime varTransactionDate,
                    int varSupplierOfficeID,
                    int varBillToID,
                    int varShipTOID,
                    int varDurationID,
                    string varBillTo,
                    string varShipTO,
                    string varDuration,
                   DataTable Sql_MyDataTable_ScreenLabelInformation
            )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_PurchaseFrom = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_ShipTo = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_BillTo = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_Supplier = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tpurchaseorder";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tpurchaseorder");

                if (varReportTypeID == 22 || varReportTypeID == 12) // supplier specific
                {
                    BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_PurchaseFrom, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varOrganizationUnitID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
                    (myReportDocument.ReportDefinition.ReportObjects["LoginPO"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;
                    if (varReportTypeID == 22)
                    {
                        if (varBillToID != 0)
                        {
                            BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_BillTo, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varBillToID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
                            (myReportDocument.ReportDefinition.ReportObjects["BillToOU"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varBillTo;
                        }
                    }
                    if (varShipTOID != 0)
                    {
                        BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_ShipTo, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Shipping_Address, varShipTOID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
                        (myReportDocument.ReportDefinition.ReportObjects["ShipToOU"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varShipTO;
                    }
                    BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_Supplier, BL_Common.Common.Enum_Auto_admin_infotype.Address, 0, varSupplierOfficeID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);
                }

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchaseorder"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Order_Register, varReportTypeID);
                    if (varReportTypeID == 5 || varReportTypeID == 12)
                    {
                        BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Material_Management);

                        myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    }

                    if (varReportTypeID == 22 || varReportTypeID == 12)
                    {
                        myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt_PurchaseFrom.Tables[0]);
                        if (varReportTypeID == 22)
                        {
                            if (varBillToID != 0)
                            {
                                myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRpt_BillTo.Tables[0]);
                            }
                        }
                        if (varShipTOID != 0)
                        {
                            myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 03"].SetDataSource(SQL_ReportDataSet_SubRpt_ShipTo.Tables[0]);
                        }
                        myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt_Supplier.Tables[0]);
                    }

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchaseorder"]);
                    myReportDocument = BL_Common.Common_Report.Set_Common_Report_Activity(Session, myReportDocument);
                    Session["Report"] = myReportDocument;
                    //page = HttpContext.Current.CurrentHandler as Page;
                    //ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder + ");", true);

                }
                //else
                //{
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                return myReportDocument;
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Order
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
                   short varSoftwareSubComponentID,
                   int varOrganizationUnitID,
                    int varPurchasingOrganizationID,
                   int varPurchaseOrderID,
                   int varReferenceID,
                   int varCompanyID,
                   DataSet SQL_ReportDataSet_SubRpt1,
                   //-----------------------------------------------------------------
                   short varModuleSoftwaresubcomponentID,
                   int varModuleID,
                   int varModuleReferenceID,
                   int varGroupTCDID,
                   byte varReportTypeID,
                   byte varAmendmentNo,
                   DateTime varTransactionDate,
                    int varSupplierOfficeID,
                    int varBillToID,
                    int varShipTOID,
                    int varDurationID,
                    string varBillTo,
                    string varShipTO,
                    string varDuration,
                   DataTable Sql_MyDataTable_ScreenLabelInformation
           )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_PurchaseFrom = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_ShipTo = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_BillTo = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_Supplier = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tpurchaseorder";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BillTo", varBillToID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShippTo", varShipTOID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tpurchaseorder");

                if (varReportTypeID == 22 || varReportTypeID == 12) // supplier specific // Standard New
                {
                    BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_PurchaseFrom, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varOrganizationUnitID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
                    (myReportDocument.ReportDefinition.ReportObjects["LoginPO"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;
                    if (varReportTypeID == 22)
                    {
                        if (varBillToID != 0)
                        {
                            BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_BillTo, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varBillToID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
                            (myReportDocument.ReportDefinition.ReportObjects["BillToOU"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varBillTo;
                        }
                    }
                    if (varShipTOID != 0)
                    {
                        BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_ShipTo, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Shipping_Address, varShipTOID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
                        (myReportDocument.ReportDefinition.ReportObjects["ShipToOU"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varShipTO;
                    }
                    BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_Supplier, BL_Common.Common.Enum_Auto_admin_infotype.Address, 0, varSupplierOfficeID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);
                }

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchaseorder"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Order_Register, varReportTypeID);
                    if (varReportTypeID == 5 || varReportTypeID == 12)
                    {
                        BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Material_Management);

                        myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    }

                    if (varReportTypeID == 22 || varReportTypeID == 12)
                    {
                        myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt_PurchaseFrom.Tables[0]);
                        if (varReportTypeID == 22)
                        {
                            if (varBillToID != 0)
                            {
                                myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRpt_BillTo.Tables[0]);
                            }
                        }
                        if (varShipTOID != 0)
                        {
                            myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 03"].SetDataSource(SQL_ReportDataSet_SubRpt_ShipTo.Tables[0]);
                        }
                        myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt_Supplier.Tables[0]);
                    }

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchaseorder"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Export_Purchase_Order
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
                   short varSoftwareSubComponentID,
                   int varOrganizationUnitID,
                    int varPurchasingOrganizationID,
                   int varPurchaseOrderID,
                   int varReferenceID,
                   int varCompanyID,
                   DataSet SQL_ReportDataSet_SubRpt1,
                   //-----------------------------------------------------------------
                   short varModuleSoftwaresubcomponentID,
                   int varModuleID,
                   int varModuleReferenceID,
                   int varGroupTCDID,
                   byte varReportTypeID,
                   byte varAmendmentNo,
                   DateTime varTransactionDate,
                    int varSupplierOfficeID,
                    int varBillToID,
                    int varShipTOID,
                    int varDurationID,
                    string varBillTo,
                    string varShipTO,
                    string varDuration,
                   DataTable Sql_MyDataTable_ScreenLabelInformation
           )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_PurchaseFrom = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_ShipTo = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_BillTo = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt_Supplier = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tpurchaseorder";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchasingOrganizationID", varPurchasingOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseOrderID", varPurchaseOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tpurchaseorder");

                if (varReportTypeID == 22 || varReportTypeID == 12) // supplier specific
                {
                    BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_PurchaseFrom, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varOrganizationUnitID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
                    (myReportDocument.ReportDefinition.ReportObjects["LoginPO"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;
                    if (varReportTypeID == 22)
                    {
                        if (varBillToID != 0)
                        {
                            BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_BillTo, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varBillToID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
                            (myReportDocument.ReportDefinition.ReportObjects["BillToOU"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varBillTo;
                        }
                    }
                    if (varShipTOID != 0)
                    {
                        BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_ShipTo, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Shipping_Address, varShipTOID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit);
                        (myReportDocument.ReportDefinition.ReportObjects["ShipToOU"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varShipTO;
                    }
                    BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt_Supplier, BL_Common.Common.Enum_Auto_admin_infotype.Address, 0, varSupplierOfficeID, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);
                }

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchaseorder"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Order_Register, varReportTypeID);
                    if (varReportTypeID == 5 || varReportTypeID == 12)
                    {
                        BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Material_Management);

                        myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    }

                    if (varReportTypeID == 22 || varReportTypeID == 12)
                    {
                        myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt_PurchaseFrom.Tables[0]);
                        if (varReportTypeID == 22)
                        {
                            if (varBillToID != 0)
                            {
                                myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRpt_BillTo.Tables[0]);
                            }
                        }
                        if (varShipTOID != 0)
                        {
                            myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 03"].SetDataSource(SQL_ReportDataSet_SubRpt_ShipTo.Tables[0]);
                        }
                        myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt_Supplier.Tables[0]);
                    }

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchaseorder"]);

                    Session["Report"] = myReportDocument;
                    //page = HttpContext.Current.CurrentHandler as Page;
                    //ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sale
          (
              System.Web.SessionState.HttpSessionState Session,
              Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varDirectSaleID,
                int varReferenceID,
                int varCustomerBranchID,
                bool varForExport,
                int InvoiceTypeID,
                int SituationID
           )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt4 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt5 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt6 = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt7 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_TItemDirectSale";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_TItemDirectSale");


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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt4, "usp_rpt_select_MM_TItemDirectSale_KD");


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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt3, "usp_rpt_select_tcddetail");
                //Sub report 3

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_TItemDirectSale"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    //myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, 0);

                    if (InvoiceTypeID == 2)  //for Export rpt
                    {
                        
                        if (myReportDocument.Subreports["rpt_mm_TCDDetails"] != null)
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
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varSoftwareSubComponentID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varDirectSaleID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);

                            SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt6, "usp_rpt_select_tcddetail");
                        }
                        if (myReportDocument.Subreports["rpt_select_GST_Info"] != null)
                        {
                            SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                            SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_GST_InFo";
                            SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                            if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                            }
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSSCID", varSoftwareSubComponentID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varDirectSaleID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", 0);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", 0);
                            SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", objLogin_Information.LoginOrganizationID);
                            SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt7, "usp_rpt_select_GST_Info");

                        }

                       // SQL_ReportDataSet_SubRpt6 = null;// need to remove line after vedia testing done
                        if (SQL_ReportDataSet_SubRpt6 !=null && SQL_ReportDataSet_SubRpt6.Tables.Count > 0)
                        {
                            myReportDocument.Subreports["rpt_mm_TCDDetails"].SetDataSource(SQL_ReportDataSet_SubRpt6.Tables["usp_rpt_select_tcddetail"]);
                        }

                        //SQL_ReportDataSet_SubRpt7 = null;// need to remove line after vedia testing done
                        if (SQL_ReportDataSet_SubRpt7 != null && SQL_ReportDataSet_SubRpt7.Tables.Count > 0)
                        {
                            myReportDocument.Subreports["rpt_select_GST_Info"].SetDataSource(SQL_ReportDataSet_SubRpt7.Tables["usp_rpt_select_GST_Info"]);
                        }
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_TItemDirectSale"]);


                    }
                    else if(InvoiceTypeID==1 && SituationID == 1)
                    {
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_TItemDirectSale"]);

                    }
                    //else if(InvoiceTypeID == 1 && SituationID == 1)
                    //{
                    //    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_TItemDirectSale"]);
                    //}
                    else     //for Standard rpt
                    {
                        if (myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt"] != null)
                            myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);

                        if (myReportDocument.Subreports["rpt_pp_Subrpt_Tax_Attribute.rpt"] != null)
                            myReportDocument.Subreports["rpt_pp_Subrpt_Tax_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables[0]);

                        if (myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 01"] != null)
                            myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables[0]);

                        if (myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 02"] != null)
                            myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRpt5.Tables[0]);

                        (myReportDocument.ReportDefinition.ReportObjects["txtCompanyName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;
                        (myReportDocument.ReportDefinition.ReportObjects["OUName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;
                        if (SituationID == 0)
                        {
                            myReportDocument.Subreports["rpt_mm_TDireectSale_KD.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt4.Tables[0]);
                        }
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_TItemDirectSale"]);
                    }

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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sale_Certificates
         (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
               int varDirectSaleID,
               int varReferenceID,
               int varCustomerBranchID,
               bool varForExport,
               int InvoiceTypeID,
               int SituationID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_TItemDirectSale_Certificates";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", SituationID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_TItemDirectSale_CertificateofOrigin");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_TItemDirectSale_CertificateofOrigin"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, 0);

                    if (InvoiceTypeID == 2)  //for Export rpt
                    {
                        myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_TItemDirectSale_CertificateofOrigin"]);
                    }
                   

                   // if (varForExport == false)
                   // {
                        Session["Report"] = myReportDocument;
                        page = HttpContext.Current.CurrentHandler as Page;
                        ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale + ");", true);
                   // }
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

        
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Sale_Invoice
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
              short varSoftwareSubComponentID,
              int varDirectSaleID,
              int varReferenceID,
              int varCustomerBranchID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_TItemDirectSaleInvoice";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_TItemDirectSaleInvoice");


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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt4, "usp_rpt_select_MM_TItemDirectSale_KD");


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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt3, "usp_rpt_select_tcddetail");
                //Sub report 3

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_TItemDirectSaleInvoice"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale, 0);

                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Tax_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRpt5.Tables[0]);

                    (myReportDocument.ReportDefinition.ReportObjects["txtCompanyName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;
                    (myReportDocument.ReportDefinition.ReportObjects["OUName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;
                    myReportDocument.Subreports["rpt_mm_TDireectSale_KD.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt4.Tables[0]);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_TItemDirectSaleInvoice"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectSale + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Request_for_qutation
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varCompanyID,
            int varOrganizationUnitID,
            int varRequestForQuotationID,
            int varRFQSupplierDetailID,
            int varAmendmentNo,
            int varRFQID,
            int varReferenceID,
            DataTable Sql_MyDataTable_ScreenLabelInformation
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_trequestforquotation";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequestForQuotationID", varRequestForQuotationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_trequestforquotation");

                //Subreport
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_trequestforquotation_supplierdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQSupplierDetailID", varRFQSupplierDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RFQID", varRFQID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_MM_trequestforquotation_supplierdetail");
                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_trequestforquotation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequestForQuotation, 0);
                    myReportDocument.Subreports["rpt_subrpt_Supplier_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_MM_trequestforquotation_supplierdetail"]);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_trequestforquotation"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder + ");", true);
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









        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Goods_Reciepts
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varGoodsReceiptID,
                int varReferenceID,
                DataSet SQL_ReportDataSet_SubRpt1,
                //-----------------------------------------------------------------
                short varModuleSoftwaresubcomponentID,
                int varModuleID,
                int varModuleReferenceID,
                int varGroupTCDID,
                DateTime varTransactionDate,
                byte varSituationID
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tgoodsreceipt";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GoodsReceiptID", varGoodsReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tgoodsreceipt");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tgoodsreceipt"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    // BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_tcd_information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Material_Management);
                    //  myReportDocument.Subreports["rpt_subrpt_tcd_information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    //  myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, 0);


                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tgoodsreceipt"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_Evaluation
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
                int varSupplierID,
                int varMonthID,
                int varYearID,
                int varCompanyID
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_MSupplier_Evaluation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MonthID", varMonthID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@YearID", varYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_MSupplier_Evaluation");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_MSupplier_Evaluation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    // BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_tcd_information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Material_Management);
                    //  myReportDocument.Subreports["rpt_subrpt_tcd_information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    //myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, 0);


                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_MSupplier_Evaluation"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier + ");", true);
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
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_rpt_GateEntry
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varGateEntryID,
                int varReferenceID,
                DateTime varTransactionDate,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tgateentry";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GateEntryID", varGateEntryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tgateentry");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tgateentry"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tgateentry"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGateEntry + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Scheduling_Agreement
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
                 short varSoftwareSubComponentID,
                 int varOrganizationUnitID,
                 int varSchedulingAgreementID,
                 int varReferenceID,
                 int varCompanyID,
                 DataSet SQL_ReportDataSet_SubRpt1,
                 //-----------------------------------------------------------------
                 short varModuleSoftwaresubcomponentID,
                 int varModuleID,
                 int varModuleReferenceID,
                 int varGroupTCDID,
                 byte varAmendmentNo,
                 DateTime varTransactionDate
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tschedulingagreement";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SchedulingAgreementID", varSchedulingAgreementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tschedulingagreement");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tschedulingagreement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Material_Management);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);


                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tschedulingagreement"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TSchedulingAgreement + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Release_Slip
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varOrganizationUnitID,
                int varReleaseSlipID,
                int varReferenceID,
                int varCompanyID,
                DataSet SQL_ReportDataSet_SubRpt1,
                //-----------------------------------------------------------------
                short varModuleSoftwaresubcomponentID,
                int varModuleID,
                int varModuleReferenceID,
                int varGroupTCDID,
                byte varAmendmentNo,
                DateTime varTransactionDate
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_treleaseslip";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReleaseSlipID", varReleaseSlipID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_treleaseslip");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_treleaseslip"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Material_Management);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_treleaseslip"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TReleaseSlip + ");", true);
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
            int varPriceListID,
            int varParentPriceListID,
            int varVersionNo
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_mpricelist";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PriceListID", varPriceListID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPriceListID", varParentPriceListID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_mpricelist");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_mpricelist"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_mpricelist"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Opening_Stock
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varSoftwareSubComponentID,
            int varOpeningStockID,
            int varReferenceID,
            int varOrganizationUnitID,
            int varWarehouseID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_topeningstock";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OpeningStockID", varOpeningStockID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_topeningstock");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_topeningstock"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    if (varOrganizationUnitID == Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
                    {
                        myReportDocument.ReportDefinition.Sections["secFieldHeader"].SectionFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.Sections["secFieldDetail"].SectionFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.Sections["secFieldHeader1"].SectionFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.Sections["secFieldDetail1"].SectionFormat.EnableSuppress = false;
                    }
                    else
                    {
                        myReportDocument.ReportDefinition.Sections["secFieldHeader"].SectionFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.Sections["secFieldDetail"].SectionFormat.EnableSuppress = false;
                        myReportDocument.ReportDefinition.Sections["secFieldHeader1"].SectionFormat.EnableSuppress = true;
                        myReportDocument.ReportDefinition.Sections["secFieldDetail1"].SectionFormat.EnableSuppress = true;
                    }

                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_topeningstock"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TOpeningStock + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Request
      (
          System.Web.SessionState.HttpSessionState Session,
          Page page, ReportDocument myReportDocument,
          short varSoftwareSubComponentID,
          int varOrganizationUnitID,
          int varRequestID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tPurchaserequest";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequestID", varRequestID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tPurchaserequest");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tPurchaserequest"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tPurchaserequest"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TRequest + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_qotation
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
                 short varSoftwareSubComponentID,
                 int varOrganizationUnitID,
                 int varPurchaseQuotationID,
                 int varReferenceID,
                 int varCompanyID,
                 DataSet SQL_ReportDataSet_SubRpt1,
                 //-----------------------------------------------------------------
                 short varModuleSoftwaresubcomponentID,
                 int varModuleID,
                 int varModuleReferenceID,
                 int varGroupTCDID,
                 byte varReportTypeID,
                 byte varAmendmentNo,
                 DateTime varTransactionDate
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tpurchasequotation";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseQuotationID", varPurchaseQuotationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReportTypeID", varReportTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tpurchasequotation");

                //SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                //SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_Admin_mclassdetailInformation";
                //SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                //Subreport
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt2, BL_Common.Common.Enum_Auto_admin_infotype.Address, 0, varModuleID, varModuleReferenceID, varSoftwareSubComponentID);



                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchasequotation"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);

                    BL_Reports.Reports.Set_Common_Report_Activity_For_SubReport(myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"], BL_Common.Common.Enum_SoftwareComponent.Material_Management);
                    myReportDocument.Subreports["rpt_subrpt_TCD_Information.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);

                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchasequotation"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MUOM_Group
           (
               System.Web.SessionState.HttpSessionState Session,
                Page page, ReportDocument myReportDocument,
                short varSoftwareSubComponentID,
                int varUOMGroupID,
                int varParentUOMGroupID,
                byte varAmendmentNo,
                DataTable Sql_MyDataTable_ScreenLabelInformation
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_muomgroup";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UOMGroupID", varUOMGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentUOMGroupID", varParentUOMGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_muomgroup");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_muomgroup"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_muomgroup"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Transfer_Note
      (
          System.Web.SessionState.HttpSessionState Session,
          Page page, ReportDocument myReportDocument,
          short varSoftwareSubComponentID,
          int varCompanyID,
          int varOrganizationUnitID,
          int varStockTransferNoteID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_LO_tstocktransfernote";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockTransferNoteID", varStockTransferNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_LO_tstocktransfernote");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_LO_tstocktransfernote"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_LO_tstocktransfernote"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Transfer_Order
      (
          System.Web.SessionState.HttpSessionState Session,
          Page page, ReportDocument myReportDocument,
          short varSoftwareSubComponentID,
          int varCompanyID,
          int varOrganizationUnitID,
          int varStockTransferOrderID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tstocktransferorder";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockTransferOrderID", varStockTransferOrderID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tstocktransferorder");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tstocktransferorder"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)(varSoftwareSubComponentID), 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tstocktransferorder"]);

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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Transfer_Receipt
           (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
               short varSoftwareSubComponentID,
               int varCompanyID,
               int varOrganizationUnitID,
               int varStockTransferReceiptID,
               int varReferenceID,
               short varStockTransferNoteSoftwareSubComponentID,
               int varStockTransferNoteID,
               int varStockTransferNoteReferenceID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_LO_tstocktransferreceipt";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockTransferReceiptID", varStockTransferReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockTransferNoteSoftwareSubComponentID", varStockTransferNoteSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockTransferNoteID", varStockTransferNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockTransferNoteReferenceID", varStockTransferNoteReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_LO_tstocktransferreceipt");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_LO_tstocktransferreceipt"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)(short)varSoftwareSubComponentID, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_LO_tstocktransferreceipt"]);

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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Direct_Stock_Transfer
   (
       System.Web.SessionState.HttpSessionState Session,
       Page page, ReportDocument myReportDocument,
       short varSoftwareSubComponentID,
       int varCompanyID,
       int varOrganizationUnitID,
       int varDirectStockTransferID,
       int varReferenceID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tdirectstocktransfer";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectStockTransferID", varDirectStockTransferID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tdirectstocktransfer");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tdirectstocktransfer"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)(short)varSoftwareSubComponentID, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tdirectstocktransfer"]);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Transfer_Request
   (
       System.Web.SessionState.HttpSessionState Session,
       Page page, ReportDocument myReportDocument,
       short varSoftwareSubComponentID,
       int varCompanyID,
       int varOrganizationUnitID,
       int varStockTransferRequestID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tstocktransferrequest";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockTransferRequestID", varStockTransferRequestID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tstocktransferrequest");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tstocktransferrequest"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)(short)varSoftwareSubComponentID, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tstocktransferrequest"]);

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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Export_Stock_Transfer_Request
   (
       System.Web.SessionState.HttpSessionState Session,
       Page page, ReportDocument myReportDocument,
       short varSoftwareSubComponentID,
       int varCompanyID,
       int varOrganizationUnitID,
       int varStockTransferRequestID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tstocktransferrequest";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockTransferRequestID", varStockTransferRequestID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tstocktransferrequest");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tstocktransferrequest"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)(short)varSoftwareSubComponentID, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tstocktransferrequest"]);

                    Session["Report"] = myReportDocument;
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Return
      (
          System.Web.SessionState.HttpSessionState Session,
          Page page, ReportDocument myReportDocument,
          short varSoftwareSubComponentID,
          int varCompanyID,
          int varOrganizationUnitID,
          int varPurchaseReturnID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tpurchasereturn";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseReturnID", varPurchaseReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tpurchasereturn");
                BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt1, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varPurchaseReturnID, varReferenceID, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchasereturn"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    //  myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchasereturn"]);


                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Purchase_Return_New
          (
               System.Web.SessionState.HttpSessionState Session,
               Page page, ReportDocument myReportDocument,
              short varSoftwareSubComponentID,
        int varCompanyID,
        int varOrganizationUnitID,
        int varPurchaseReturnID,
        int varReferenceID,
        int varSupplierID,
        int varCurrencyID,
        int varSupplierBranchID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tpurchasereturn";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PurchaseReturnID", varPurchaseReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tpurchasereturn");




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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varSupplierBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);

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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varSupplierBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);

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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", (int)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varPurchaseReturnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt3, "usp_rpt_select_tcddetail");
                //Sub report 3

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchasereturn"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn, 0);

                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Tax_Attribute.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables[0]);
                    myReportDocument.Subreports["rpt_pp_Subrpt_Address_Attribute.rpt - 02"].SetDataSource(SQL_ReportDataSet_SubRpt5.Tables[0]);

                    (myReportDocument.ReportDefinition.ReportObjects["txtCompanyName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOUName;
                    (myReportDocument.ReportDefinition.ReportObjects["OUName"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganizationUnit;

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tpurchasereturn"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseReturn + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Adjustment
   (
       System.Web.SessionState.HttpSessionState Session,
       Page page, ReportDocument myReportDocument,
       short varSoftwareSubComponentID,
       int varCompanyID,
       int varOrganizationUnitID,
       int varStockAdjustmentID,
       int varWarehouseID,
       int varReferenceID,
        byte varAdjustmentTypeID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tstockadjustment";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockAdjustmentID", varStockAdjustmentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tstockadjustment");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tstockadjustment"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tstockadjustment"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockAdjustment + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Status_Conversion
        (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           int varCompanyID,
           int varOrganizationUnitID,
           int varStockStatusConversionID,
           int varWarehouseID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_tstockstatusconversion";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockStatusConversionID", varStockStatusConversionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_tstockstatusconversion");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tstockstatusconversion"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_tstockstatusconversion"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockStatusConversion + ");", true);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Movement_Register
       (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            short varScopeLevelID,
            string varScopeLevel,
            short varMovementTypeID,
            string varMovementType,
            string varSelectionTypeScopeLevel,
            int varItemID,
            int varItemtypeID,
            string varItemtypeCode,
            string varItemtype,
            int varItemgroupID,
            string varItemgroupCode,
            string varItemgroup,
            int varItemcategoryID,
            string varItemcategoryCode,
            string varItemcategory,
            byte varItemSelectionTypeID,
            string varItemSelectionType,
            string varItemDataSetName,
            string varItemTableName,
            DataSet varItemxmlText,
            byte varCompanySelectionTypeID,
            int varCompanyID,
            string varCompanyDataSetName,
            string varCompanyTableName,
            DataSet varCompanyxmlText,
            byte varOUSelectionTypeID,
            int varOrganizationUnitID,
            string varOUDataSetName,
            string varOUTableName,
            DataSet varOUxmlText,
            byte varWHSelectionTypeID,
            int varWarehouseID,
            string varWHDataSetName,
            string varWHTableName,
            DataSet varWHxmlText,
            int varSupplierID,
            string varSupplierCode,
            string varSupplier,
            int varCustomerID,
            string varCustomerCode,
            string varCustomer,
            string varSSCDataSetName,
            string varSSCTableName,
            DataSet varSSCxmlText,
            DateTime varFromDate,
            DateTime varToDate,
            byte varGroupByID,
            string varGroupBy,
            bool varSSCSelectedItemAll,
            bool varConsiderActualStock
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_mm_itemmovement";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ScopeLevelID", varScopeLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MovementTypeID", varMovementTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", (varItemxmlText == null ? "" : varItemxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanySelectionTypeID", varCompanySelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyDataSetName", varCompanyDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyTableName", varCompanyTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyxmlText", (varCompanyxmlText == null ? "" : varCompanyxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", (varOUxmlText == null ? "" : varOUxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHSelectionTypeID", varWHSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHDataSetName", varWHDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHTableName", varWHTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WHxmlText", (varWHxmlText == null ? "" : varWHxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCDataSetName", varSSCDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCTableName", varSSCTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SSCxmlText", (varSSCxmlText == null ? "" : varSSCxmlText.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@All", varSSCSelectedItemAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderActualStock", varConsiderActualStock);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_mm_itemmovement");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_mm_itemmovement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);




                    myReportDocument.DataDefinition.FormulaFields["GroupByValue"].Text = varGroupByID.ToString();

                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCustomerText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomerCode, varCustomer);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHrdOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitcode, varOrgunit);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHrdWarehouse"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varWarehousecode, varWarehouse);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdSupplierText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierCode, varSupplier);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypeCode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrditemcategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemcategoryCode, varItemcategory);
                    //(myReportDocument.ReportDefinition.ReportObjects["txtHrdItem"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemcode, varItem);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemgroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemgroupCode, varItemgroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varSelectionTypeScopeLevel;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrScopeLevelText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varScopeLevel;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemselectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrMovementTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varMovementType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.DataDefinition.FormulaFields["ConsiderActualStock"].Text = varConsiderActualStock.ToString();

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_mm_itemmovement"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pending_Sale_Order
    (
        System.Web.SessionState.HttpSessionState Session,
        Page page, ReportDocument myReportDocument,
        int varOrganizationUnitID,
        int varSalesOrganizationID,
        string varSalesOrganizationCode,
        string varSalesOrganization,
        int varDistributionChannelID,
        string varDistributionChannelCode,
        string varDistributionChannel,
        byte varOrderselectiontype,
        int varSalesmanID,
        int varPaytermID,
        int varCustomerID,
        int varItemtypeID,
        int varItemgroupID,
        int varItemcategoryID,
        int varItemID,
        DateTime varFromDate,
        DateTime varToDate,
        byte varItemSelectionTypeID,
        string varItemDataSetName,
        string varItemTableName,
        DataSet varItemxmlText,
        byte varOUSelectionTypeID,
        string varOUDataSetName,
        string varOUTableName,
        DataSet varOrgxmlText,
        //-------------------------
        string varCustomercode,
        string varCustomer,
        string varOrgunitcode,
        string varOrgunit,
        string varWarehousecode,
        string varWarehouse,
        string varSuppliercode,
        string varSupplier,
        string varPaytermcode,
        string varPayterm,
        string varItemtypecode,
        string varItemtype,
        string varItemCategorycode,
        string varItemCategory,
        string varItemcode,
        string varItem,
        string varItemgroupcode,
        string varItemgroup,
        string varOrgselection,
        string varItemselection,
        byte varGroupByID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_sd_Pending_Sale_Order";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SalesmanID", varSalesmanID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaytermID", varPaytermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", varItemxmlText == null ? "" : varItemxmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", varOrgxmlText == null ? "" : varOrgxmlText.GetXml());


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_sd_Pending_Sale_Order");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_sd_Pending_Sale_Order"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Pending_Sales_Order, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSOText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSalesOrganizationCode, varSalesOrganization);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrDCText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varDistributionChannelCode, varDistributionChannel);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdCustomer"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varCustomercode, varCustomer);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdOrgunit"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varOrgunitcode, varOrgunit);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdPayterm"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPaytermcode, varPayterm);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdSalesman"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSuppliercode, varSupplier);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemtype"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypecode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrditemcategory"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategorycode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItem"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemcode, varItem);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemgroup"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemgroupcode, varItemgroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdOrgselection"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOrgselection;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdItemselection"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemselection;
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    myReportDocument.DataDefinition.FormulaFields["GroupBy"].Text = varGroupByID.ToString();
                    //if (varGroupByID != 0)
                    //{
                    //    switch (varGroupByID)
                    //    {
                    //        case (byte)BL_Common.Common.Enum_Auto_Common_GroupBy.Item:
                    //            {
                    //                BL_Reports.Reports.Set_GroupBy_OrderBy(myReportDocument, BL_Common.Common.Enum_Auto_Common_GroupBy.Item.ToString(), "usp_rpt_select_sd_Pending_Sale_Order", "", "Item");
                    //            }
                    //            break;
                    //        case (byte)BL_Common.Common.Enum_Auto_Common_GroupBy.Party:
                    //            {
                    //                BL_Reports.Reports.Set_GroupBy_OrderBy(myReportDocument, BL_Common.Common.Enum_Auto_Common_GroupBy.Party.ToString(), "usp_rpt_select_sd_Pending_Sale_Order", "", "Party");
                    //            }
                    //            break;
                    //    }
                    //}

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_sd_Pending_Sale_Order"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.Pending_Sales_Order + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Pending_Purchase_Order
         (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varOrganizationUnitID,
            int varItemID,
            byte varOrderselectiontypeID,
            byte varItemSelectionTypeID,
            byte varOUSelectionTypeID,
            int varItemtypeID,
            int varItemgroupID,
            int varItemcategoryID,
            int varPaytermID,
            int varSupplierID,
            DateTime varFromDate,
            DateTime varToDate,
            string varItemDataSetName,
            string varItemTableName,
            DataSet varItemxmlText,
            string varOUDataSetName,
            string varOUTableName,
            DataSet varOUxmlText,
            DateTime varAsOnDate,
            bool varConsiderRequiredDate,
            ///////////////////////////////
            string varSupplierCode,
            string varSupplier,
            string varPaytermcode,
            string varPayterm,
            string varItemtypecode,
            string varItemtype,
            string varItemCategorycode,
            string varItemCategory,
            string varItemgroupcode,
            string varItemgroup,
            string varOrgselection,
            string varItemselection,
            string varOrderType,
            byte varGroupByID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_mm_Pending_Purchase_Order";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrderselectiontypeID", varOrderselectiontypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemSelectionTypeID", varItemSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUSelectionTypeID", varOUSelectionTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemtypeID", varItemtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemgroupID", varItemgroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemcategoryID", varItemcategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PaytermID", varPaytermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ConsiderRequiredDate", varConsiderRequiredDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemDataSetName", varItemDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTableName", varItemTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemxmlText", varItemxmlText == null ? "" : varItemxmlText.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUDataSetName", varOUDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUTableName", varOUTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUxmlText", varOUxmlText == null ? "" : varOUxmlText.GetXml());

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_mm_Pending_Purchase_Order");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_mm_Pending_Purchase_Order"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Purchase_Order, 0);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrPayTermText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varPaytermcode, varPayterm);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemtypecode, varItemtype);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemCategorycode, varItemCategory);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varItemgroupcode, varItemgroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrItemSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varItemselection;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrOrderTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOrderType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varSupplierCode, varSupplier);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHrdOrgselectionText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varOrgselection;

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAsOnDate.ToShortDateString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);

                    myReportDocument.DataDefinition.FormulaFields["GroupByValue"].Text = varGroupByID.ToString();
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    //if (varGroupByID != 0)
                    //{
                    //    switch (varGroupByID)
                    //    {
                    //        case (byte)BL_Common.Common.Enum_Auto_Common_GroupBy.Item:
                    //            {
                    //                myReportDocument.DataDefinition.FormulaFields["GroupByValue"].Text = varGroupByID.ToString();
                    //                //BL_Reports.Reports.Set_GroupBy_OrderBy(myReportDocument, BL_Common.Common.Enum_Auto_Common_GroupBy.Item.ToString(), "usp_rpt_select_mm_Pending_Purchase_Order", "", "Item");
                    //                //myReportDocument.DataDefinition.FormulaFields["GroupBy"].Text = "{" + varTableName + "." + varGroupBy + "}";
                    //            }
                    //            break;
                    //        case (byte)BL_Common.Common.Enum_Auto_Common_GroupBy.Party:
                    //            {
                    //                //BL_Reports.Reports.Set_GroupBy_OrderBy(myReportDocument, BL_Common.Common.Enum_Auto_Common_GroupBy.Party.ToString(), "usp_rpt_select_mm_Pending_Purchase_Order", "", "Party");
                    //                //myReportDocument.DataDefinition.FormulaFields["GroupBy"].Text = "{" + varTableName + "." + varGroupBy + "}";
                    //            }
                    //            break;
                    //    }
                    //}
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_mm_Pending_Purchase_Order"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Purchase_Order + ");", true);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Issue
            (
         System.Web.SessionState.HttpSessionState Session,
         Page page, ReportDocument myReportDocument,
         short varSoftwareSubComponentID,
         int varCompanyID,
         int varOrganizationUnitID,
         int varStockIssueID,
         int varWarehouseID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_WM_tstockissue";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockIssueID", varStockIssueID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_WM_tstockissue");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_WM_tstockissue"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_WM_tstockissue"]);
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Item_Loss_In_Transit
          (
             System.Web.SessionState.HttpSessionState Session,
             Page page, ReportDocument myReportDocument,
             short varSoftwareSubComponentID,
             short varItemLossInTransitSSCID,
             int varCompanyID,
             int varOrganizationUnitID,
             int varItemLossInTransitID,
             int varWarehouseID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SD_titemlossintransit";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemLossInTransitSSCID", varItemLossInTransitSSCID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemLossInTransitID", varItemLossInTransitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SD_titemlossintransit");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SD_titemlossintransit"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)varSoftwareSubComponentID, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SD_titemlossintransit"]);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Receipt
        (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           int varCompanyID,
           int varOrganizationUnitID,
           int varStockReceiptID,
           int varWarehouseID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_WM_tstockreceipt";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StockReceiptID", varStockReceiptID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_WM_tstockreceipt");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_WM_tstockreceipt"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_WM_tstockreceipt"]);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MItem_Information
        (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           byte varReportTypeID,
           bool varConsiderLoginInfo,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_mitem";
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

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_mitem");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_mitem"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, varReportTypeID);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_mitem"]);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplier_Details
        (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           short varSoftwareSubComponentID,
           short varReportTypeID,
           bool varConsiderLoginInfo,
           DataTable Sql_MyDataTable_ScreenLabelInformation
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_mm_msupplier";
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

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_mm_msupplier");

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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);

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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_Branch_Info);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt3, "usp_rpt_select_Admin_mclassdetailInformation");



                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_mm_msupplier"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, varReportTypeID);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt - 01"].SetDataSource(SQL_ReportDataSet_SubRpt3.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_mm_msupplier"]);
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

        #region Unbilled Delivery //For Supplier
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_Unbilled_Delivery
        (
            System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_unbilled_receipt";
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

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyID", varModuleId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartySelectionTypeID", varModuleSelectionTypeId);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AsOnDate", varAsOnDate);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyGroupID", varModuleGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyCategoryID", varModuleCategoryID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyDataSetName", varModuleDataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyTableName", varModuleTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PartyxmlText", (varModulexmlText == null ? "" : varModulexmlText.GetXml()));


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_unbilled_receipt");


                //BL_Reports.Reports.SubReport_Admin_MClassDetailInformation(Session, SQL_ReportDataSet_SubRpt1, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_Auto_admin_infosubtype.Biling_Address, varCustomerComplaintID, 0, varSoftwareSubComponentID);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_unbilled_receipt"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return, 0);
                    //myReportDocument.DataDefinition.FormulaFields["SSCValue"].Text = varGroupByID.ToString();
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrCurrencyText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varCurrency;
                    (myReportDocument.ReportDefinition.ReportObjects["TxtHdrSelectionTypeText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varModuleSelectionType;
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierGroupText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varModuleGroupCode, varModuleGroup);
                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrSupplierCategoryText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Selection(varModuleCategoryCode, varModuleCategory);

                    (myReportDocument.ReportDefinition.ReportObjects["txtHdrAsondateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varAsOnDate.ToShortDateString();
                    (myReportDocument.ReportDefinition.ReportObjects["txtFromToDate"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = BL_Reports.Reports.Set_Report_Date_Selection(objLogin_Information.LoginLanguageID, varFromDate, varToDate, BL_Reports.Reports.Enum_Report_Date_Selection_Type.StartEndDate);
                    myReportDocument.ReportDefinition.Sections["secGroupHeader"].SectionFormat.EnableNewPageBefore = varIndividualPages;
                    //myReportDocument.Subreports["rpt_subrpt_ClassInformation.rpt"].SetDataSource(SQL_ReportDataSet_SubRpt1.Tables["usp_rpt_select_Admin_mclassdetailInformation"]);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_unbilled_receipt"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase + ");", true);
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

        #region  Grid Search

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_For_Bussiness_Process
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSoftwareSubComponentUsageID,
                short varSoftwareSubComponentID,
                byte varSituationID,
                out DataSet returnDataSet
            )
        {

            returnDataSet = new DataSet();
            SqlDataAdapter returnDataAdapter;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Auto_softwaresubcomponent_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentUsageID", varSoftwareSubComponentUsageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                returnDataSet = null;
                returnDataAdapter = null;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
        }

        #endregion

        #region GenerateBarcodeForItem
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_GenerateBarcodeForItem(System.Web.SessionState.HttpSessionState Session,
            Page page, ReportDocument myReportDocument,
            int varSoftwareSubComponentID,
            int varRefDocSoftwareSubComponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            string varReceivingOU,
            string varGRNo,
            string varFromTransactionNumber,
            string varToTransactionNumber)
        {
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TItemBarcode";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", varRefDocSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromTransactionNumber", varFromTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToTransactionNumber", varToTransactionNumber);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_MM_TItemBarcode");
                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_select_MM_TItemBarcode"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    // first method
                    //#region --old method
                    //LinearCrystal barcode = new LinearCrystal(); 
                    //barcode.Type = BarcodeType.CODE128;
                    //barcode.BarHeight = 70; //50 pixel
                    //barcode.ImageFormat = System.Drawing.Imaging.ImageFormat.Png;
                    //barcode.TextFont = new System.Drawing.Font("Arial", 13); 

                    //foreach (DataRow dr in SQL_ReportDataSet.Tables["usp_select_MM_TItemBarcode"].Rows)
                    //{
                    //    barcode.Data = (string)dr["BarcodeNo"];
                    //    byte[] imageData = barcode.drawBarcodeAsBytes();
                    //    dr["Barcode"] = imageData;
                    //}

                    //#endregion

                    if (varSoftwareSubComponentID ==Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.MM_TProduceItem))
                    {
                        if (varFromTransactionNumber == "QR")
                        {

                            BarcodeLib.Barcode.QRCode QRcode = new BarcodeLib.Barcode.QRCode();
                            foreach (DataRow dr in SQL_ReportDataSet.Tables["usp_select_MM_TItemBarcode"].Rows)
                            {
                                //string varMFG = "#MFG - " + ((string)dr["ManufacturingDate"]).Replace("#", "");
                                //string varExp = "#EXP - " + ((string)dr["ExpiryDate"]).Replace("#", "");
                                //string varLOT = "#LOT - " + ((string)dr["LotNumber"]).Replace("#", "");
                                //string varPCS = "#PCS - " + ((string)dr["Qty"]).Replace("#", "");
                                //string varREF = "#REF - " + ((string)dr["ItemCode"]).Replace("#", "");
                                //string varITEM = "#ITEM - " + ((string)dr["BarcodeLabel"]).Replace("#", "");
                                //string varBARCODE = "#BARCODE - " + ((string)dr["BarcodeNo"]).Replace("#", "");

                                QRcode.Data = (string)(dr["QRScan"] == null ? "": dr["QRScan"]);

                                QRcode.ModuleSize = 5;
                                QRcode.LeftMargin = 0;
                                QRcode.RightMargin = 0;
                                QRcode.TopMargin = 0;
                                QRcode.BottomMargin = 0;
                                
                                
                                QRcode.Encoding = BarcodeLib.Barcode.QRCodeEncoding.Auto;
                                QRcode.Version = BarcodeLib.Barcode.QRCodeVersion.V1;
                                QRcode.ECL = BarcodeLib.Barcode.QRCodeErrorCorrectionLevel.L;
                                QRcode.ImageFormat = System.Drawing.Imaging.ImageFormat.Png;
                                
                                byte[] imageData = QRcode.drawBarcodeAsBytes();
                                dr["Barcode"] = imageData;
                            }
                        }
                        else
                        {
                            #region --new method
                            BarcodeLib.Barcode.Linear barcode = new BarcodeLib.Barcode.Linear();
                            barcode.BarHeight = 70; //50 pixel
                            barcode.ImageFormat = System.Drawing.Imaging.ImageFormat.Png;
                            barcode.TextFont = new System.Drawing.Font("Arial", 13);

                            foreach (DataRow dr in SQL_ReportDataSet.Tables["usp_select_MM_TItemBarcode"].Rows)
                            {
                                if (dr["BarcodeNo"].ToString().Contains("_"))
                                {
                                    barcode.Type = BarcodeLib.Barcode.BarcodeType.CODE128;
                                }
                                else
                                {
                                    barcode.Type = BarcodeLib.Barcode.BarcodeType.CODE39;
                                }

                                barcode.Data = (string)dr["BarcodeNo"];
                                byte[] imageData = barcode.drawBarcodeAsBytes();
                                dr["Barcode"] = imageData;
                            }

                            #endregion
                        }
                    }
                    else
                    {
                        #region --new method
                        BarcodeLib.Barcode.Linear barcode = new BarcodeLib.Barcode.Linear();
                       
                        barcode.BarHeight = 70; //50 pixel
                        barcode.ImageFormat = System.Drawing.Imaging.ImageFormat.Png;
                        barcode.TextFont = new System.Drawing.Font("Arial", 13);

                        foreach (DataRow dr in SQL_ReportDataSet.Tables["usp_select_MM_TItemBarcode"].Rows)
                        {
                            if (dr["BarcodeNo"].ToString().Contains("_"))
                            {
                                barcode.Type = BarcodeLib.Barcode.BarcodeType.CODE128;
                            }
                            else
                            {
                                barcode.Type = BarcodeLib.Barcode.BarcodeType.CODE39;
                            }

                            barcode.Data = (string)dr["BarcodeNo"];
                            byte[] imageData = barcode.drawBarcodeAsBytes();
                            dr["Barcode"] = imageData;
                                                      
                        }

                        #endregion

                    }


                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    //if (varRefDocSoftwareSubComponentID == (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TDirectOUStockTransfer)
                    //{
                    //    // (myReportDocument.ReportDefinition.ReportObjects["OU1"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varReceivingOU;
                    //    // (myReportDocument.ReportDefinition.ReportObjects["OU2"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varReceivingOU;
                    //    (myReportDocument.ReportDefinition.ReportObjects["OU1"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGRNo;
                    //    (myReportDocument.ReportDefinition.ReportObjects["OU2"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGRNo;
                    //}
                    //else
                    //{
                    //    (myReportDocument.ReportDefinition.ReportObjects["OU1"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGRNo;
                    //    (myReportDocument.ReportDefinition.ReportObjects["OU2"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGRNo;


                    //}
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_select_MM_TItemBarcode"]);
                    myReportDocument = BL_Common.Common_Report.Set_Common_Report_Activity(Session, myReportDocument);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer1", "Open_Report_Viewer1(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                SQL_ReportDataSet = null;
            }
        }

        #endregion


        #region GeneratePackingBarcodeForDirectSale
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Show_RPT_PP_GeneratePackingBarcodeForDirectSaleItem(System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           int varDirectSaleID,
           int varReferenceID
          )
        {
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_TItemDirectSale_PackingBarcode";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DirectSaleID", varDirectSaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);


                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_select_MM_TItemDirectSale_PackingBarcode");
                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_select_MM_TItemDirectSale_PackingBarcode"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {

                    // first method

                    BarcodeLib.Barcode.Linear barcode = new BarcodeLib.Barcode.Linear();
                    barcode.BarHeight = 70; //50 pixel
                    barcode.ImageFormat = System.Drawing.Imaging.ImageFormat.Png;
                    barcode.TextFont = new System.Drawing.Font("Arial", 13);
                    // barcode.bo = Color.Blue;


                    //barcode. = "Free 3 of 9 Regular";

                    foreach (DataRow dr in SQL_ReportDataSet.Tables["usp_select_MM_TItemDirectSale_PackingBarcode"].Rows)
                    {
                        if (dr["BarcodeNo"].ToString().Contains("_"))
                        {
                            barcode.Type = BarcodeLib.Barcode.BarcodeType.CODE128;
                        }
                        else
                        {
                            barcode.Type = BarcodeLib.Barcode.BarcodeType.CODE39;
                        }

                        barcode.Data = (string)dr["BarcodeNo"];
                        byte[] imageData = barcode.drawBarcodeAsBytes();
                        dr["Barcode"] = imageData;

                    }

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_select_MM_TItemDirectSale_PackingBarcode"]);
                    myReportDocument = BL_Common.Common_Report.Set_Common_Report_Activity(Session, myReportDocument);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer1", "Open_Report_Viewer1(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_GenerateBarcodeForImpression + ");", true);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                SQL_ReportDataSet = null;
            }
        }

        #endregion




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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Goods_Reciepts_IR
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
           string varGoodsReceiptNo
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_rpt_Select_MM_tgoodsreceipt_Inspection";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GoodsReceiptNo", varGoodsReceiptNo);

                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "Usp_rpt_Select_MM_tgoodsreceipt_Inspection");


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["Usp_rpt_Select_MM_tgoodsreceipt_Inspection"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument = BL_Reports.Reports.Set_Common_Report_Activity(Session, myReportDocument, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt, 0);
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["Usp_rpt_Select_MM_tgoodsreceipt_Inspection"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt + ");", true);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Stock_Picklist(System.Web.SessionState.HttpSessionState Session, Page page, ReportDocument myReportDocument,string TransactionNo)
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
            SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            int SituationId = 0;
            try
            {
               
                if (myReportDocument.Subreports["rpt_MM_MStockRequirement_InstockNew"] != null)
                {
                    SituationId = 0;
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_StockRequirement";
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", TransactionNo);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationId", SituationId);

                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }

                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_StockRequirement");
                }

                if (myReportDocument.Subreports["rpt_MM_MStockRequirement_OutofStockNew"] != null)
                {
                    SituationId = 1;
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_StockRequirement";
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", TransactionNo);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationId", SituationId);

                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }

                    SQL_MyDataAdapter.Fill(SQL_ReportDataSet_SubRpt2, "usp_rpt_select_StockRequirement");
                }

                if (SQL_ReportDataSet != null)
                {
                    myReportDocument.Subreports["rpt_MM_MStockRequirement_InstockNew"].SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_StockRequirement"]);
                }

                if (SQL_ReportDataSet_SubRpt2 != null)
                {
                    myReportDocument.Subreports["rpt_MM_MStockRequirement_OutofStockNew"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_StockRequirement"]);
                }


                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_StockRequirement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                //{
                //    myReportDocument.Subreports["rpt_MM_MStockRequirement_InstockNew"].SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_StockRequirement"]);

                  
                //}
                //else
                //{
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_StockRequirement"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                //{
                //    myReportDocument.Subreports["rpt_MM_MStockRequirement_OutofStockNew"].SetDataSource(SQL_ReportDataSet_SubRpt2.Tables["usp_rpt_select_StockRequirement"]);

                //}
                //else
                //{
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}


                Session["Report"] = myReportDocument;
                page = HttpContext.Current.CurrentHandler as Page;
                ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MStockRequirement + ");", true);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_TCommon_BacodePrint
     (
         System.Web.SessionState.HttpSessionState Session,
         Page page, ReportDocument myReportDocument,
              short varSoftwareSubComponentID,
              int varRefdocID,
              int varRefdocReferenceID,
              byte varSituationID
      )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_MM_PrintBarcode";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefdocID", varRefdocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefdocReferenceID", varRefdocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_MM_PrintBarcode");
                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_MM_PrintBarcode"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_MM_PrintBarcode"]);

                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TGoodsReceipt + ");", true);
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




        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_MSupplierRegistration_Form
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
                  int varSupplierID,
          int varSituationID
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SupplierRegistration_Form";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SupplierRegistration_Form");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SupplierRegistration_Form"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SupplierRegistration_Form"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier + ");", true);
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
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful MM_Approved_Supplier_List
       (
           System.Web.SessionState.HttpSessionState Session,
           Page page, ReportDocument myReportDocument,
                  int varSupplierID,
          int varSituationID
        )
        {
            DataSet SQL_ReportDataSet = new DataSet();
            DataSet SQL_ReportDataSet_SubRpt3 = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = 0;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_SupplierRegistration_Form";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_rpt_select_SupplierRegistration_Form");

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(SQL_ReportDataSet.Tables["usp_rpt_select_SupplierRegistration_Form"], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    myReportDocument.SetDataSource(SQL_ReportDataSet.Tables["usp_rpt_select_SupplierRegistration_Form"]);
                    Session["Report"] = myReportDocument;
                    page = HttpContext.Current.CurrentHandler as Page;
                    ScriptManager.RegisterStartupScript(page, page.GetType(), "Show_ReportViewer", "Open_Report_Viewer(" + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier + ");", true);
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

