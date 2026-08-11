using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace BL_ProductionPlanning
{
    public class PP_TAlloyRate
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Save_Detail_Information
            (short varSoftwareSubComponentID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information
                )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();

                SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand_DetailInformation.Connection.BeginTransaction();
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyRateID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {

                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_TAlloyRate";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseTypeDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseTypeDetailID"]));




                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyRateID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {

                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TAlloyRate";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varLoginReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AlloyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Rate_Usa", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate_Usa"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //    //$$$ Check case for update
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AlloyRateID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    //    {

                    //        SQL_MyCommand_DetailInformation.Parameters.Clear();
                    //        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TAlloyRate";

                    //        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    //        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PurchaseTypeDetailID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurchaseTypeDetailID"]));
                    //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                    //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                    //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@NumberingSystemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingSystemDetailID"]));
                    //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                    //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                    //        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);


                    //        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //    }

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


        public DataSet Search_Detail_Information
                  (
                   short varSoftwareSubComponentID,
                   byte varOrganizationLanguageID,
                   byte varLoginLanguageID,
                   int varLoginUserid,
                   int varAlloyRateID,
                   int varReferenceID,
                   int varAlloyID,
                   byte varCurrencyID,
                   DateTime varEffectiveFrom,
                   DateTime varEffectiveTo,
                   bool varShowPresentPriceWithHistory
                  )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();

                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TAlloyRate";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AlloyRateID", varAlloyRateID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AlloyID", varAlloyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowPresentPriceWithHistory", varShowPresentPriceWithHistory);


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
    }
}


