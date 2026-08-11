using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_HR
{
    public class HR_TEmployeeHouseRent
    {
        //SqlCommand SQL_MyCommand;
        //SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;


        public DataSet Search_Detail_Information
        (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varHouseRentID,
                int varTaxYearID,
                int varEmployeeID,
                out SqlDataAdapter SQL_MyDataAdapter
        )
        {
            DataSet returnDataSet = new DataSet();
            SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_thouserent";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@HouseRentID", varHouseRentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TaxYearID", varTaxYearID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID",varEmployeeID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch
            {
                returnDataSet = null;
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

        public int Save_Detail_Information
        (short varSoftwareSubComponentID,
            int varTaxYearID,
            short varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information
        )
        {
            int returnVal = 0;
            //int varHouseRentID;
            //string varDescription = "";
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

                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HouseRentID"].ToString()) != 0 && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HouseRentID"].ToString() != "")
                        {

                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                            {
                                //SQL_MyCommand_DetailInformation = new SqlCommand();
                                SQL_MyCommand_DetailInformation.Parameters.Clear();
                                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_thouserent";
                                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HouseRentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HouseRentID"]));
                                SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand_DetailInformation.Connection.Open();
                                }

                                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            }
                        }
                    }
                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HouseRentID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        //  SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_HR_thouserent";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TaxYearID", varTaxYearID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromMonthID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromMonthID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToMonthID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToMonthID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CityID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CityID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AmountDeclared", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AmountDeclared"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProffSumbmittedAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProffSumbmittedAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@HouseRentID", SqlDbType.Int));
                        //SQL_MyCommand_DetailInformation.Parameters["@HouseRentID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);


                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }


                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HouseRentID"].ToString()) != 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        //SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_HR_thouserent";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HouseRentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["HouseRentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TaxYearID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TaxYearID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromMonthID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromMonthID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToMonthID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToMonthID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CityID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CityID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AmountDeclared", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AmountDeclared"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProffSumbmittedAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProffSumbmittedAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }

                if (returnVal == 0)
                {
                    SQL_MyCommand_DetailInformation.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand_DetailInformation.Transaction.Rollback();
                }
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
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
            }
            return returnVal;
        }
    }
}
