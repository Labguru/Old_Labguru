using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class ProductionPlanning_Reports
    {
        //public DataTable ProductionPlanning_Get_Report_DataTable(BL_Common.Common.Enum_Auto_Report_Account enumAuto_Report_Account, int varHirarchyLevel, params object[] arrArgument)
        //{
        //    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
        //    DataTable SQL_MyDataTable = new DataTable();
        //    try
        //    {
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Open();
        //        }

        //        switch (enumAuto_Report_Account)
        //        {
        //            case BL_Common.Common.Enum_Auto_Report_Account.Account_Detail:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_FI_ACC_MAccountGroup_ChartOfAccont";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", Convert.ToString(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", Convert.ToString(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartofaccountID", Convert.ToInt32(arrArgument[5]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentgroupID", Convert.ToInt32(arrArgument[6]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particular", Convert.ToString(arrArgument[7]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", false);
        //                        break;
        //                    case 2:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_fi_acc_maccountgroup";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", Convert.ToString(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", Convert.ToString(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartofaccountID", Convert.ToInt32(arrArgument[5]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentgroupID", Convert.ToInt32(arrArgument[6]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particular", Convert.ToString(arrArgument[7]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", false);
        //                        break;
        //                }
        //                break;
        //            case BL_Common.Common.Enum_Auto_Report_Account.Activity_Event:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_pp_tevent";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[3]));
        //                        break;
        //                }
        //                break;

        //            case BL_Common.Common.Enum_Auto_Report_Account.Activity_Task:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_pp_ttask";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[4]));
        //                        break;
        //                }
        //                break;
        //            case BL_Common.Common.Enum_Auto_Report_Account.InVoice_By_Account:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_rm_acc_tcustomerorderInvoice";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[4]));
        //                        break;
        //                }
        //                break;
        //            case BL_Common.Common.Enum_Auto_Report_Account.Sale_Order_By_Account:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_sd_tsaleorder";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[4]));
        //                        break;
        //                }
        //                break;
        //            case BL_Common.Common.Enum_Auto_Report_Account.Accounts_Detail:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_ProductionPlanning_maccount";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", Convert.ToInt16(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CrmAccountID", Convert.ToInt32(arrArgument[5]));
        //                        break;

        //                }
        //                break;
        //            case BL_Common.Common.Enum_Auto_Report_Account.Generate_Lead_Throughout_Campaign:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_ProductionPlanning_tCampaign";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", Convert.ToInt16(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[4]));
        //                        break;
                            
        //                }
        //                break;
        //            case BL_Common.Common.Enum_Auto_Report_Account.Cases_By_Status:
        //            case BL_Common.Common.Enum_Auto_Report_Account.Cases_By_Origin:
        //            case BL_Common.Common.Enum_Auto_Report_Account.Cases_By_Priority:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_ProductionPlanning_tcase";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[4]));
        //                        break;

        //                    case 2:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_pp_tsolution";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[4]));
        //                        break;
        //                }
        //                break;




        //            case BL_Common.Common.Enum_Auto_Report_Account.Pipeline_by_Stage:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_ProductionPlanning_topportunity";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OpportunityID", Convert.ToInt32(arrArgument[5]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClosingByThisMonth", Convert.ToBoolean(arrArgument[6]));
        //                        break;
        //                }
        //                break;

        //            case BL_Common.Common.Enum_Auto_Report_Account.Potentials_Closing_by_this_Month:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_ProductionPlanning_topportunity";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OpportunityID", Convert.ToInt32(arrArgument[5]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClosingByThisMonth", Convert.ToBoolean(arrArgument[6]));
        //                        break;
        //                }
        //                break;

        //            case BL_Common.Common.Enum_Auto_Report_Account.Lost_Potentials:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_ProductionPlanning_topportunity";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OpportunityID", Convert.ToInt32(arrArgument[5]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClosingByThisMonth", Convert.ToBoolean(arrArgument[6]));
        //                        break;
        //                }
        //                break;

        //            case BL_Common.Common.Enum_Auto_Report_Account.Potentials_by_IndustryType:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_ProductionPlanning_topportunity";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OpportunityID", Convert.ToInt32(arrArgument[5]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClosingByThisMonth", Convert.ToBoolean(arrArgument[6]));
        //                        break;
        //                }
        //                break;

        //            case BL_Common.Common.Enum_Auto_Report_Account.Open_Potentials:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_ProductionPlanning_topportunity";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OpportunityID", Convert.ToInt32(arrArgument[5]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClosingByThisMonth", Convert.ToBoolean(arrArgument[6]));
        //                        break;
        //                }
        //                break;

        //            case BL_Common.Common.Enum_Auto_Report_Account.Pipeline_by_Probability:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_ProductionPlanning_topportunity";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OpportunityID", Convert.ToInt32(arrArgument[5]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClosingByThisMonth", Convert.ToBoolean(arrArgument[6]));
        //                        break;
        //                }
        //                break;

        //            case BL_Common.Common.Enum_Auto_Report_Account.Lead_Reports:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_pp_tlead";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayTodaysLeadOnly", false);
        //                        break;
        //                }
        //                break;

        //            case BL_Common.Common.Enum_Auto_Report_Account.Todays_Leads:
        //                switch (varHirarchyLevel)
        //                {
        //                    case 1:
        //                        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_rpt_select_pp_tlead";
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(arrArgument[0]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(arrArgument[1]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", Convert.ToByte(arrArgument[2]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(arrArgument[3]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", Convert.ToInt16(arrArgument[4]));
        //                        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DisplayTodaysLeadOnly", true);
        //                        break;
        //                }
        //                break;
        //        }
        //        SQL_MyDataAdapter.Fill(SQL_MyDataTable);
        //    }
        //    catch(Exception ex)
        //    {
        //        SQL_MyDataTable = null;
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //    }
        //    return SQL_MyDataTable;
        //}
    }
}
