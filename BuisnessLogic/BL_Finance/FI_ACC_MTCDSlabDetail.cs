using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Finance
{
    public class FI_ACC_MTCDSlabDetail
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
                byte varLanguageID,
                int varTCDID,
                byte varTCDSlabBasisID,
                short varCreatedbyID,
                short varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information,
                out int varTCDSlabID)
        {
            int returnval = 0;
            

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_FI_acc_mtcd_slab";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDID", varTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDSlabBasisID", varTCDSlabBasisID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@TCDSlabID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@TCDSlabID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//
                SQL_MyCommand.ExecuteNonQuery();
                varTCDSlabID = Convert.ToInt32(SQL_MyCommand.Parameters["@TCDSlabID"].Value);
                //New Added Code//
                returnval = Save_Detail_Information(varSoftwareSubComponentID, varTCDSlabID, varTCDID, SQL_MyDataSet_Detail_Information, SQL_MyTran);


                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varTCDSlabID = 0;
            }
            catch
            {
                returnval = -1;
                varTCDSlabID = 0;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }

        public int Update
            (short varSoftwareSubComponentID,
                int varTCDSlabID,
                int varTCDID,
                byte varTCDSlabBasisID,
                short varModifyByID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_FI_acc_mtcd_slab";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TCDSlabID", varTCDSlabID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDID", varTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDSlabBasisID", varTCDSlabBasisID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//
                
                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//
                returnVal = Save_Detail_Information(varSoftwareSubComponentID, varTCDSlabID, varTCDID, SQL_MyDataSet_Detail_Information, SQL_MyTran);
               
                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnVal;
        }

        public int Delete
            (int varTCDSlabID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_FI_acc_mtcd_slab";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TCDSlabID", varTCDSlabID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch
            {
                returnval = -1;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID, 
                int  varTCDID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mtcd_slab";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDID", varTCDID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
        }

        public DataSet Search_Detail_Information
            (
                short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLanguageID,
                int varTCDID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mtcd_slabdetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDID", varTCDID);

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
                int varTCDSlabID,
                int varTCDID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDSlabDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_acc_mtcd_slabdetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDSlabDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDSlabDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDSlabID", varTCDSlabID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                     if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDSlabID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDSlabDetailID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_acc_mtcd_slabdetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDSlabID", varTCDSlabID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumQuantity", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumQuantity"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumQuantity", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumQuantity"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumValue"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumValue"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDValue"]));

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDSlabDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_acc_mtcd_slabdetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDSlabDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDSlabDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDSlabID", varTCDSlabID); SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumQuantity", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumQuantity"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumQuantity", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumQuantity"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumValue"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumValue"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDValue"]));

                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }
    }
}