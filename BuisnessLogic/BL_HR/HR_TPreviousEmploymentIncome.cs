using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_HR
{
    public class HR_TPreviousEmploymentIncome
    {
       // SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Save
            (short varSoftwareSubComponentID,
                int varTaxYearID,
                short varCreatedbyID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnval = 0;

            try
            {
                //New Added Code//

                returnval = Save_Detail_Information(varSoftwareSubComponentID, varTaxYearID, varCreatedbyID, SQL_MyDataSet_Detail_Information);
                //New Added Code//
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;

            }
            catch
            {
                returnval = -1;

            }

            return returnval;
        }

        //done
        public DataSet Search
             (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varPreviousEmploymentIncomeID,
                int varTaxYearID,
                int varEmployeeID,
                 out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_tpreviousemploymentincome";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PreviousEmploymentIncomeID", varPreviousEmploymentIncomeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TaxYearID", varTaxYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);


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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        //done

        public int Save_Detail_Information
            (short varSoftwareSubComponentID,
                int varTaxYearID,
                short varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal = 0;

            try
            {

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PreviousEmploymentIncomeID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {

                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_tpreviousemploymentincome";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PreviousEmploymentIncomeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PreviousEmploymentIncomeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TaxYearID", varTaxYearID);


                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PreviousEmploymentIncomeID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_tpreviousemploymentincome";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TaxYearID", varTaxYearID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PreviousEmployerName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PreviousEmployerName"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PreviousEmployerTAN", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PreviousEmployerTAN"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmploymentFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmploymentFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmploymentTo", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmploymentTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TotalTaxableSalary", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalTaxableSalary"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncomeTaxDeducted", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncomeTaxDeducted"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    else if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PreviousEmploymentIncomeID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_tpreviousemploymentincome";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PreviousEmploymentIncomeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PreviousEmploymentIncomeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TaxYearID", varTaxYearID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PreviousEmployerName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PreviousEmployerName"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PreviousEmployerTAN", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PreviousEmployerTAN"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmploymentFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmploymentFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmploymentTo", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmploymentTo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TotalTaxableSalary", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TotalTaxableSalary"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncomeTaxDeducted", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncomeTaxDeducted"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }
                if (returnVal == 0)
                    SQL_MyCommand_DetailInformation.Transaction.Commit();
                else
                    SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand_DetailInformation.Connection.Dispose();
            }
            return returnVal;
        }

        ////doin left

        public int Check_for_exist
            (
            DataSet SQL_MyDataSet_Detail_Information,
            short varSoftwaresubcomponentID,
            out string varModuleCodeInvoiceNo,//blank
            out int varEmployeeID,//zero
            out int varModuleReferenceID,//zero
            out DateTime varEffectiveFrom,
            out DateTime varEffectiveTo,
            out bool varIsCrashed

            )
        {
            int returnval = 0;
            varIsCrashed = false;
            varModuleCodeInvoiceNo = "";
            varEmployeeID = 0;
            varModuleReferenceID = 0;

            try
            {
                string varxmltext;

                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandText = "usp_common_check_for_effectivefrom_effectiveto";
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                varxmltext = SQL_MyDataSet_Detail_Information.GetXml();
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@xmltext", varxmltext);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwaresubcomponentID", varSoftwaresubcomponentID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleCodeInvoiceNo", varModuleCodeInvoiceNo); //blank in this case
                SQL_MyCommand_DetailInformation.Parameters["@ModuleCodeInvoiceNo"].Direction = ParameterDirection.Output;


                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", varEmployeeID);  //varModuleID
                SQL_MyCommand_DetailInformation.Parameters["@ModuleID"].Direction = ParameterDirection.Output;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);//zero here
                SQL_MyCommand_DetailInformation.Parameters["@ModuleReferenceID"].Direction = ParameterDirection.Output;
                //Output Parameter

                SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@EffectiveFrom", SqlDbType.SmallDateTime));
                SQL_MyCommand_DetailInformation.Parameters["@EffectiveFrom"].Direction = ParameterDirection.Output;

                SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@EffectiveTo", SqlDbType.SmallDateTime));
                SQL_MyCommand_DetailInformation.Parameters["@EffectiveTo"].Direction = ParameterDirection.Output;

                SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@IsCrashed", SqlDbType.Bit));
                SQL_MyCommand_DetailInformation.Parameters["@IsCrashed"].Direction = ParameterDirection.Output;

                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                varEmployeeID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@ModuleID"].Value);
                varEffectiveFrom = Convert.ToDateTime(SQL_MyCommand_DetailInformation.Parameters["@EffectiveFrom"].Value);
                varEffectiveTo = Convert.ToDateTime(SQL_MyCommand_DetailInformation.Parameters["@EffectiveTo"].Value);
                varIsCrashed = Convert.ToBoolean(SQL_MyCommand_DetailInformation.Parameters["@IsCrashed"].Value);
                //SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
            //returnDataAdapter = SQL_MyDataAdapter;
            return returnval;
        }

    }
}
