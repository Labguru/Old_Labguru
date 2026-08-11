using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CrystalDecisions.Shared;
using CrystalDecisions.CrystalReports.Engine;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;

namespace BL_Common
{
    public static class Common_Report
    {
        public enum Enum_Report_Date_Selection_Type : byte
        {
            AsOnDate = 1,
            StartEndDate = 2,
            CompareStartEndDate = 3,
        }

        public static void Set_Company_Logo(System.Web.SessionState.HttpSessionState Session, ReportDocument myReportDocument)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow drow;
            DataTable dtReportDataTable = new DataTable("Image");
            dtReportDataTable.Columns.Add("LoginCompanyLogo", System.Type.GetType("System.Byte[]"));
            dtReportDataTable.Columns.Add("eSolutionLogo", System.Type.GetType("System.Byte[]"));
            drow = dtReportDataTable.NewRow();
            drow[0] = objLogin_Information.LoginCompanyLogo;
            drow[1] = objLogin_Information.LoginCompanyLogo;
            dtReportDataTable.Rows.Add(drow);
            dtReportDataTable.AcceptChanges();

            for (int i = 0; i < myReportDocument.Database.Tables.Count; i++)
            {
                if (myReportDocument.Database.Tables[i].Name.Contains("Image") == true)
                {
                    myReportDocument.Database.Tables["Image"].SetDataSource(dtReportDataTable);
                    return;
                }
            }
        }
        public static void Set_Company_Logo_AutoInvoice(byte[] varComoanyLogo, ReportDocument myReportDocument)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow drow;
            DataTable dtReportDataTable = new DataTable("Image");
            dtReportDataTable.Columns.Add("LoginCompanyLogo", System.Type.GetType("System.Byte[]"));
            dtReportDataTable.Columns.Add("eSolutionLogo", System.Type.GetType("System.Byte[]"));
            drow = dtReportDataTable.NewRow();
            drow[0] = varComoanyLogo;
            drow[1] = varComoanyLogo;
            dtReportDataTable.Rows.Add(drow);
            dtReportDataTable.AcceptChanges();

            for (int i = 0; i < myReportDocument.Database.Tables.Count; i++)
            {
                if (myReportDocument.Database.Tables[i].Name.Contains("Image") == true)
                {
                    myReportDocument.Database.Tables["Image"].SetDataSource(dtReportDataTable);
                    return;
                }
            }
        }

        public static ReportDocument Set_Common_Report_Activity(System.Web.SessionState.HttpSessionState Session, ReportDocument myReportDocument)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Set_Company_Logo(Session, myReportDocument);

            for (int i = 0; i < myReportDocument.ReportDefinition.ReportObjects.Count; i++)
            {
                if (myReportDocument.ReportDefinition.ReportObjects[i].Kind == ReportObjectKind.TextObject)
                {
                    switch ((myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Name)
                    {
                        case "txtChallanMessage":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.ReportChallanMessage;
                            }
                            break;
                        case "txtMessage":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.ReportInvoiceMessage;
                            }
                            break;
                        case "txtDomainName":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganization;
                            }
                            break;
                        case "txtCompanyName":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginCompany;
                            }
                            break;
                        case "txtReportDate":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.ServerDate.ToShortDateString();
                            }
                            break;
                        case "txtUserName":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginUser;
                            }
                            break;

                        case "txtMyCompany":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "";
                            }
                            break;
                    }
                }
            }
            return myReportDocument;
        }
        public static ReportDocument Set_Common_Report_Activity_AutoInvoice(ReportDocument myReportDocument,byte[] varCompanyLogo)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Set_Company_Logo_AutoInvoice(varCompanyLogo, myReportDocument);

            for (int i = 0; i < myReportDocument.ReportDefinition.ReportObjects.Count; i++)
            {
                if (myReportDocument.ReportDefinition.ReportObjects[i].Kind == ReportObjectKind.TextObject)
                {
                    switch ((myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Name)
                    {
                        case "txtChallanMessage":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "";
                                //CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.ReportChallanMessage;
        }
                            break;
                        case "txtMessage":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "";
                                //CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.ReportInvoiceMessage;
        }
                            break;
                        case "txtDomainName":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "";
                                //CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginOrganization;
        }
                            break;
                        case "txtCompanyName":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "";
                                //CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginCompany;
        }
                            break;
                        case "txtReportDate":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "";
                                //CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.ServerDate.ToShortDateString();
        }
                            break;
                        case "txtUserName":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "";
                                //CrystalDecisions.CrystalReports.Engine.TextObject).Text = objLogin_Information.LoginUser;
        }
                            break;

                        case "txtMyCompany":
                            {
                                (myReportDocument.ReportDefinition.ReportObjects[i] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = "";
                            }
                            break;
                    }
                }
            }
            return myReportDocument;
        }

        public static string Set_Report_Date_Selection(DateTime varStartDate, DateTime varEndDate, Enum_Report_Date_Selection_Type enumReport_Date_Selection_Type)
        {
            if(enumReport_Date_Selection_Type == Enum_Report_Date_Selection_Type.AsOnDate)
            {
                return "As on date : " + varStartDate.ToShortDateString();
            }
            else if (enumReport_Date_Selection_Type == Enum_Report_Date_Selection_Type.StartEndDate)
            {
                return "From : " + varStartDate.ToShortDateString() + " To : " + varEndDate.ToShortDateString();
            }
            else if (enumReport_Date_Selection_Type == Enum_Report_Date_Selection_Type.CompareStartEndDate)
            {
                return "Comparision Duration - From : " + varStartDate.ToShortDateString() + " To : " + varEndDate.ToShortDateString();
            }
            else
            {
                return "";
            }
        }

        public static void Set_GroupBy_OrderBy(int varSortFieldIndex, ReportDocument myReportDocument, string varGroupBy, byte varOrderByID, string varTableName, string varFieldNameForRealign, string varGroupByText)
        {
            DatabaseFieldDefinition crDatabaseFieldDefinition;
            SortField crSortField;

            crDatabaseFieldDefinition = myReportDocument.Database.Tables[0].Fields[varGroupBy];
            if (crDatabaseFieldDefinition.ValueType == FieldValueType.DateTimeField)
            {
                myReportDocument.DataDefinition.FormulaFields["GroupByDate"].Text = "{" + varTableName + "." + varGroupBy + "}";
                myReportDocument.ReportDefinition.Sections["grpDate"].SectionFormat.EnableSuppress = false;
                myReportDocument.ReportDefinition.Sections["grpDateFooter"].SectionFormat.EnableSuppress = false;
                (myReportDocument.ReportDefinition.ReportObjects["txtGroupByDateText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGroupByText;
            }
            else
            {
                myReportDocument.DataDefinition.FormulaFields["GroupBy"].Text = "{" + varTableName + "." + varGroupBy + "}";
            }
            crSortField = myReportDocument.DataDefinition.SortFields[varSortFieldIndex];

            switch (varOrderByID)
            {
                case (byte)BL_Common.Common.Enum_Auto_Common_OrderBy.Ascending:
                    {
                        crSortField.SortDirection = CrystalDecisions.Shared.SortDirection.AscendingOrder;
                    }
                    break;
                case (byte)BL_Common.Common.Enum_Auto_Common_OrderBy.Descending:
                    {
                        crSortField.SortDirection = CrystalDecisions.Shared.SortDirection.DescendingOrder;
                    }
                    break;
            }
            (myReportDocument.ReportDefinition.ReportObjects["txtGroupByText"] as CrystalDecisions.CrystalReports.Engine.TextObject).Text = varGroupByText;
            //Modified by Nikhil
            if (varGroupBy != BL_Common.Common.Enum_Auto_Common_GroupBy.Transactionnumber.ToString())
            {
                (myReportDocument.ReportDefinition.ReportObjects["txt" + varGroupBy] as CrystalDecisions.CrystalReports.Engine.TextObject).ObjectFormat.EnableSuppress = true;
                (myReportDocument.ReportDefinition.ReportObjects["fld" + varGroupBy] as CrystalDecisions.CrystalReports.Engine.FieldObject).ObjectFormat.EnableSuppress = true;
            }
            //Modified by Nikhil
            if (varFieldNameForRealign != "")
            {
                (myReportDocument.ReportDefinition.ReportObjects["txt" + varFieldNameForRealign] as CrystalDecisions.CrystalReports.Engine.TextObject).Top = (myReportDocument.ReportDefinition.ReportObjects["txt" + varGroupBy] as CrystalDecisions.CrystalReports.Engine.TextObject).Top;
                (myReportDocument.ReportDefinition.ReportObjects["fld" + varFieldNameForRealign] as CrystalDecisions.CrystalReports.Engine.FieldObject).Top = (myReportDocument.ReportDefinition.ReportObjects["fld" + varGroupBy] as CrystalDecisions.CrystalReports.Engine.FieldObject).Top;
            }
        }

        #region Report_Selection_Date_Validation

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Report_Selection_Date_Validation(System.Web.SessionState.HttpSessionState Session, RadAjaxManager ajxmngr, DataTable DataTable_Common_Error_Msg_Session, DateTime varStartingDate, DateTime varEndingDate)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (varEndingDate != objLogin_Information.NullDate && varStartingDate != objLogin_Information.NullDate)
            {
                if (varStartingDate > varEndingDate)
                {
                    ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Start_Date_End_Date_ValidRange]["Description"].ToString());
                    return Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            else
            {
                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Start_Date_End_Date_Compulsory]["Description"].ToString());
                return Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        public static bool Check_For_Security(short enumSoftwareSubComponent, int varLoginUserID, Common.Enum_ScreenPrivilege enumScreenPrivilege)
        {
            try
            {
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static byte[] Get_OULogo(int varLoginOrganizationUnitID)
        {

            byte[] varRetValue=null;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].fn_PP_TGet_OULogo (" + varLoginOrganizationUnitID + ")";

               // varRetValue = (byte[])SQL_MyCommand.ExecuteScalar();
                varRetValue =  SQL_MyCommand.ExecuteScalar() as byte[];
            }

            catch (SqlException ex)
            {
                varRetValue = null;
                throw ex;
            }
            finally
            {
                if (varRetValue == null)
                {
                    // varRetValue = new byte[] { };
                    varRetValue = null;
                }
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }
    }
}
