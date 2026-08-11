using System;
using System.Data;
using System.Data.SqlClient;


namespace BL_Account
{
    public class FI_AA_TAssetInitialBalance
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                 System.Web.SessionState.HttpSessionState Session,
                 byte varStatusID,
                 DataSet SQL_MyDataSet_Detail_Information,
                 DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                 bool varAuthorize,
                 out int varAssetInitialBalanceReferenceID
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
           try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_fi_aa_tassetinitialbalance";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@AssetInitialBalanceReferenceID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@AssetInitialBalanceReferenceID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.ExecuteNonQuery();

                varAssetInitialBalanceReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@AssetInitialBalanceReferenceID"].Value);

                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varAssetInitialBalanceReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);

                    if (varAuthorize == true)
                    {
                        returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance, varAssetInitialBalanceReferenceID, varAssetInitialBalanceReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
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
                SQL_MyCommand.Transaction.Rollback();
                returnval = ex.Number;
                varAssetInitialBalanceReferenceID = 0;

            }
            catch
            {
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//

                returnval = -1;
                varAssetInitialBalanceReferenceID = 0;

            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnval;
        }


        public int Update
        (
            System.Web.SessionState.HttpSessionState Session,
            int varReferenceID,
            bool varAuthorize,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
        )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                returnVal = Save_Detail_Information(Session, varReferenceID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);

                if (varAuthorize == true && returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance, varReferenceID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }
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
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                //if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                //{
                //    SQL_MyCommand.Connection.Dispose();
                //}
            }
            return returnVal;
        }

        public int Delete
               (
                int varReferenceID
               )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_fi_aa_tassetinitialbalance";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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
            (
                 System.Web.SessionState.HttpSessionState Session,
                 int varReferenceID,
                 byte varStatusID,
                 out DataSet returnDataSet,
                 out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                returnDataSet = new DataSet();

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_fi_aa_tassetinitialbalance";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);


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
                objLogin_Information = null;
            }

        }


        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varReferenceID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            int varAssetInitialBalanceID;
            string varAssetDescription;
            string varTagDescription;
            string varRefDocNumber;
            string varManufacture;
            string varBarCodeNumber;
            string varAssetSerialNumber;
            string varWarrentyNumber;
            string varModel;
            string varRemark;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    varAssetDescription = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetDescription"].ToString();
                    varTagDescription = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TagDescription"].ToString();
                    varRefDocNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocNumber"].ToString();
                    varManufacture = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Manufacture"].ToString();
                    varBarCodeNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarCodeNumber"].ToString();
                    varAssetSerialNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetSerialNumber"].ToString();
                    varWarrentyNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarrentyNumber"].ToString();
                    varModel = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Model"].ToString();
                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();

                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationTagDetailID"]), 0, Convert.ToInt16(i), SQL_MyTran, SQL_MyTran.Connection, varTagDescription, varRemark, varRefDocNumber, varManufacture, varBarCodeNumber, varAssetSerialNumber, null, null, null, null, null, null, varWarrentyNumber, varModel, null, null, null, null, null, null);
                    //    varAssetDescription = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetDescription1"].ToString();
                    //    varTagDescription = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TagDescription1"].ToString();
                    //    varRefDocNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocNumber1"].ToString();
                    //    varManufacture = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Manufacture1"].ToString();
                    //    varBarCodeNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BarCodeNumber1"].ToString();
                    //    varAssetSerialNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetSerialNumber1"].ToString();
                    //    varWarrentyNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["WarrentyNumber1"].ToString();
                    //    varModel = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Model1"].ToString();
                    //    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();


                    //}


                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInitialBalanceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_aa_tassetinitialbalancedetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetInitialBalanceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInitialBalanceID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);

                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }
                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInitialBalanceID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_fi_aa_tassetinitialbalancedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetClassDefinationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetClassDefinationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LegacyCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LegacyCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetDescription", varAssetDescription);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TagCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagDescription", varTagDescription);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DepreciationCategoryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepreciationCategoryID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CapitalizationDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CapitalizationDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CapitalizationDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CapitalizationDate"]));

                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetCost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetCost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeDepreciationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeDepreciationAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetBookValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetBookValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InventoryCycleDurationID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InventoryCycleDurationID"]));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InServiceDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InServiceDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InServiceDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InServiceDate"]));

                        }

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BusinessUsePercentage", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BusinessUsePercentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagCost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TagCost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalTypeID"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalDate"]));

                        }
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalvageValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalvageValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocNumber", varRefDocNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Manufacture", varManufacture);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarCodeNumber", varBarCodeNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetSerialNumber", varAssetSerialNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarrentyNumber", varWarrentyNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Model", varModel);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@AssetInitialBalanceID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@AssetInitialBalanceID"].Direction = ParameterDirection.Output;


                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        varAssetInitialBalanceID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@AssetInitialBalanceID"].Value);

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, 0, varAssetInitialBalanceID, 0, Convert.ToInt16(i), true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyConnection);
                        //}
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInitialBalanceID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_fi_aa_tassetinitialbalancedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetInitialBalanceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInitialBalanceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetClassDefinationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetClassDefinationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LegacyCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LegacyCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetDescription", varAssetDescription);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TagCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagDescription", varTagDescription);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DepreciationCategoryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepreciationCategoryID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CapitalizationDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CapitalizationDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CapitalizationDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CapitalizationDate"]));

                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetCost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetCost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeDepreciationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeDepreciationAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetBookValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetBookValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetStatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetStatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InventoryCycleDurationID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InventoryCycleDurationID"]));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InServiceDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InServiceDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InServiceDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InServiceDate"]));

                        }

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BusinessUsePercentage", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BusinessUsePercentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagCost", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TagCost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalvageValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalvageValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocNumber", varRefDocNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Manufacture", varManufacture);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarCodeNumber", varBarCodeNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetSerialNumber", varAssetSerialNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarrentyNumber", varWarrentyNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Model", varModel);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationTagDetailID"]), 0, Convert.ToInt16(i), false, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyConnection);
                        //}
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


        public DataSet Search_Detail_Information
             (
                  System.Web.SessionState.HttpSessionState Session,
                  int varAssetInitialBalanceID,
                  int varReferenceID,
                  int varAssetClassDefinationID,
                  int varAssetLocationID,
                  int varCompanyID,
                  string varAssetCodeFrom,
                  string varAssetCodeTo,
                  byte varStatusID
                 )
        {

            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_fi_aa_tassetinitialbalancedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetInitialBalanceID", varAssetInitialBalanceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetClassDefinationID", varAssetClassDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetCodeFrom", varAssetCodeFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetCodeTo", varAssetCodeTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }

            return returnDataSet;
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_FI_AA_TAssetinitialBalance(
              System.Web.SessionState.HttpSessionState Session,
              int varCalendarID,
              DataSet varDataSet,
              byte varSituationID,
              out bool varValid,
              out string varOutputAssetDescription,
              out string varOutputAssetTagDescription,
              out byte varOutPutSituationID,
              int varPageOrganizationUnitID
              )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_FI_aa_tassetinitialbalance";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                //Output Parameter
                if (varDataSet == null)
                {
                    SQL_MyCommand.Parameters.AddWithValue("@xmlDataSet", "");
                    SQL_MyCommand.Parameters.AddWithValue("@DataSetName", "");
                    SQL_MyCommand.Parameters.AddWithValue("@TableName", "");
                }
                else
                {
                    SQL_MyCommand.Parameters.AddWithValue("@xmlDataSet", varDataSet.GetXml());
                    SQL_MyCommand.Parameters.AddWithValue("@DataSetName", varDataSet.DataSetName);
                    SQL_MyCommand.Parameters.AddWithValue("@TableName", varDataSet.Tables[0].TableName);
                }
                SQL_MyCommand.Parameters.AddWithValue("@PageOrganizationUnitID", varPageOrganizationUnitID);
                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit, 1));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutputAssetDescription", SqlDbType.VarChar, 50));
                SQL_MyCommand.Parameters["@OutputAssetDescription"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutputAssetTagDescription", SqlDbType.VarChar, 50));
                SQL_MyCommand.Parameters["@OutputAssetTagDescription"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt, 10));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                varOutPutSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutPutSituationID"].Value == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyCommand.Parameters["@OutPutSituationID"].Value);
                varOutputAssetDescription = Convert.ToString(SQL_MyCommand.Parameters["@OutputAssetDescription"].Value);
                varOutputAssetTagDescription = Convert.ToString(SQL_MyCommand.Parameters["@OutputAssetTagDescription"].Value);

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
        }
    }
}
