using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace BL_Account
{
    public class FI_AA_MAssetInformation
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
             System.Web.SessionState.HttpSessionState Session,
             byte varStatusID,
             int varAssetClassDefinationID,
             string varCode,
             string varDescription,
             int varNumberingsystemID,
             DateTime varCapitalizationDate,
             bool varDeactivate,
            //int varCompanyID ,                                	
            //int varAssetLocationID,                           	
             bool IsExistingAsset,
             byte varCurrencyID,
             //int varCostCenterID,
             string varRemark,
             bool varAutomaticNumberingSystem,
            //short varRefDocSoftwareSubComponentID,
            //int varRefDocID,
            //int varRefDocReferenceID,
             DataSet SQL_MyDataSet_Detail_Information_Document,
             DataSet SQL_MyDataSet_Detail_Information,
             DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
             DataSet SQL_MyDataSet_LanguageSetting_Information,
             bool varAuthorize,
             out string varAssetInformationCode,
             out int varAssetInformationID
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, 0, 0, varDescription, varRemark);
                    varDescription = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_FI_AA_MAssetInformation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@AssetClassDefinationID", varAssetClassDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CapitalizationDate", varCapitalizationDate);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", objLogin_Information.LoginFinancialYearID);
                //SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                //SQL_MyCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyCommand.Parameters.AddWithValue("@IsExistingAsset", IsExistingAsset);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                //SQL_MyCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@AssetInformationCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@AssetInformationCode"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@AssetInformationID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@AssetInformationID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.ExecuteNonQuery();

                varAssetInformationCode = SQL_MyCommand.Parameters["@AssetInformationCode"].Value.ToString();
                varAssetInformationID = Convert.ToInt32(SQL_MyCommand.Parameters["@AssetInformationID"].Value);

                // BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, 0, varAssetInformationID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //} if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                  
                if (returnval == 0 && SQL_MyDataSet_Detail_Information_Document != null)
                {
                    returnval = Save_Detail_Information_Document(Session, varAssetInformationID, SQL_MyDataSet_Detail_Information_Document, SQL_MyTran,SQL_MyCommand.Connection);
                }
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(Session, varAssetInformationID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);

                    if (varAuthorize == true)
                    {
                        returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, varAssetInformationID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varAssetInformationCode = "";
                varAssetInformationID = 0;

            }
            catch
            {
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//

                returnval = -1;
                varAssetInformationCode = "";
                varAssetInformationID = 0;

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
            int varAssetInformationID,
            int varAssetClassDefinationID,
            string varCode,
            string varDescription,
            DateTime varCapitalizationDate,
            bool varDeactivate,
            //int varCompanyID,
            //int varAssetLocationID,
            bool IsExistingAsset,
            byte varCurrencyID,
            //int varCostCenterID,
            string varRemark,
            bool varAutomaticNumberingSystem,
            bool varAuthorize,
            DataSet SQL_MyDataSet_Detail_Information_Document,
            DataSet SQL_MyDataSet_Detail_Information,
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
            DataSet SQL_MyDataSet_LanguageSetting_Information

        )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    if (SQL_MyDataSet_LanguageSetting_Information == null)
                    {
                        //SQL_MyDataSet_LanguageSetting_Information = BL_Common.MultiLanguage.Search(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, varAssetInformationID, 0);
                    }
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, varAssetInformationID, 0, varDescription, varRemark);
                    varDescription = arr[0].ToString();
                    varRemark = arr[1].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_FI_AA_MAssetInformation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);
                SQL_MyCommand.Parameters.AddWithValue("@AssetClassDefinationID", varAssetClassDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CapitalizationDate", varCapitalizationDate);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", objLogin_Information.LoginFinancialYearID);
                SQL_MyCommand.Parameters.AddWithValue("@IsExistingAsset", IsExistingAsset);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                //SQL_MyCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//
                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, 0, varAssetInformationID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (returnVal == 0 && SQL_MyDataSet_Detail_Information_Document != null)
                {
                    returnVal = Save_Detail_Information_Document(Session, varAssetInformationID, SQL_MyDataSet_Detail_Information_Document, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varAssetInformationID, SQL_MyDataSet_Detail_Information, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand.Connection);

                    if (varAuthorize == true && returnVal == 0)
                    {
                        returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, varAssetInformationID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                    }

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

                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete
            (int varAssetInformationID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_FI_AA_MAssetInformation ";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {

            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                 System.Web.SessionState.HttpSessionState Session,
                 int varAssetInformationID,
                 byte varStatusID,
                 int varAssetClassDefinationID,
                 string varCode,
                 string varDescription,
                 DateTime varCapitalizationDate,
                 bool varDeactivate,
            //int varCompanyID,
            //int varAssetLocationID,
                 bool IsExistingAsset,
             //int varCostCenterID,
                 string varRemark,
                 bool varShowAll,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_AA_MAssetInformation ";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetClassDefinationID", varAssetClassDefinationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CapitalizationDate", varCapitalizationDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", objLogin_Information.LoginFinancialYearID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsExistingAsset", IsExistingAsset);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CostCenterID", varCostCenterID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);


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

        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varAssetInformationTagDetailID,
                int varAssetInformationID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_aa_massetinformation_tagdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetInformationTagDetailID", varAssetInformationTagDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {

                objLogin_Information = null;
            }

            return returnDataSet;
        }

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varAssetInformationID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            int varAssetInformationTagDetailID;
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
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationTagDetailID"]), 0, Convert.ToInt16(i), SQL_MyTran,SQL_MyTran.Connection, varTagDescription,varRefDocNumber,varManufacture,varBarCodeNumber,varAssetSerialNumber,varWarrentyNumber,varModel, varRemark);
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
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationTagDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_aa_massetinformation_tagdetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetInformationTagDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationTagDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);

                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }
                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationTagDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_aa_massetinformation_tagdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TagCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LegacyCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LegacyCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagDescription", varTagDescription);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DepreciationCategoryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepreciationCategoryID"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InServiceDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InServiceDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InServiceDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InServiceDate"]));

                        }

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterID"]));
                        
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BusinessUsePercentage", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BusinessUsePercentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagCost", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TagCost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InventoryCycleDurationID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InventoryCycleDurationID"]));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalTypeID"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalTypeID", BL_Common.Common.Const_Zero_Value_In_String_DataType);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalTypeID"]));

                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleValue"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleValue", BL_Common.Common.Const_Zero_Value_In_String_DataType);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleValue"]));

                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalvageValue"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalvageValue", BL_Common.Common.Const_Zero_Value_In_String_DataType);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalvageValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalvageValue"]));

                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeDepericiationAmount"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeDepericiationAmount", BL_Common.Common.Const_Zero_Value_In_String_DataType);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeDepericiationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeDepericiationAmount"]));

                        }
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalTypeID"]));
                        // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleValue"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalvageValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalvageValue"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeDepericiationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeDepericiationAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetBookValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetBookValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocNumber", varRefDocNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Manufacture", varManufacture);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarCodeNumber", varBarCodeNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetSerialNumber", varAssetSerialNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarrentyNumber", varWarrentyNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Model", varModel);
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Disposed"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Disposed", BL_Common.Common.Const_Zero_Value_In_String_DataType);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Disposed", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Disposed"]));

                        }
                        // SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Disposed", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Disposed"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalDate"]));

                        }

                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalDate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@AssetInformationTagDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@AssetInformationTagDetailID"].Direction = ParameterDirection.Output;


                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        varAssetInformationTagDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@AssetInformationTagDetailID"].Value);

                        //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                        //{
                        //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, 0, varAssetInformationTagDetailID, 0, Convert.ToInt16(i), true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyConnection);
                        //}
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationTagDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_aa_massetinformation_tagdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetInformationTagDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationTagDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TagCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LegacyCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LegacyCode"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagDescription", varTagDescription);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DepreciationCategoryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepreciationCategoryID"]));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InServiceDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InServiceDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InServiceDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InServiceDate"]));

                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetLocationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetLocationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CostCenterID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CostCenterID"]));
                        
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BusinessUsePercentage", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BusinessUsePercentage"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TagCost", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TagCost"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InventoryCycleDurationID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InventoryCycleDurationID"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalTypeID"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalTypeID", BL_Common.Common.Const_Zero_Value_In_String_DataType);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalTypeID"]));

                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleValue"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleValue", BL_Common.Common.Const_Zero_Value_In_String_DataType);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleValue"]));

                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalvageValue"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalvageValue", BL_Common.Common.Const_Zero_Value_In_String_DataType);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalvageValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalvageValue"]));

                        }
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeDepericiationAmount"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeDepericiationAmount", BL_Common.Common.Const_Zero_Value_In_String_DataType);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeDepericiationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeDepericiationAmount"]));

                        }
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DisposalTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DisposalTypeID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SaleValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SaleValue"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalvageValue", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalvageValue"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CumulativeDepericiationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CumulativeDepericiationAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetBookValue", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetBookValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocNumber", varRefDocNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Manufacture", varManufacture);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BarCodeNumber", varBarCodeNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetSerialNumber", varAssetSerialNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@WarrentyNumber", varWarrentyNumber);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Model", varModel);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Document
             (
                  System.Web.SessionState.HttpSessionState Session,
                  int varAssetDocumentDetailID,
                  int varAssetInformationID,
                  short varRefDocSoftwaresubcomponentID,
                  string varRefDocNoFrom,
                  string varRefDocNoTo,
                  DateTime varRefDocDateFrom,
                  DateTime varRefDocDateTo,
                  decimal varAmountFrom,
                  byte varSearchLevelID,
                  bool varGetDetail,
                  DataSet varDataSet,
                  out DataSet returnDataSet,
                  out SqlDataAdapter returnDataAdapter
                 )
        {

            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_aa_massetinformation_documentdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetDocumentDetailID", varAssetDocumentDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocNoFrom", varRefDocNoFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocNoTo", varRefDocNoTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocDateFrom", varRefDocDateFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocDateTo", varRefDocDateTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmountFrom", varAmountFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SearchLevelID", varSearchLevelID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetDetail", varGetDetail);

                if (varDataSet == null)
                {
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlDataSet", "");
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", "");
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", "");
                }
                else
                {
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmlDataSet", varDataSet.GetXml());
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataSet.DataSetName);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varDataSet.Tables[0].TableName);
                }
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

                objLogin_Information = null;
            }
        }

        public int Save_Detail_Information_Document
            (
                System.Web.SessionState.HttpSessionState Session,
                int varAssetInformationID,
                DataSet SQL_MyDataSet_Detail_Information_Document,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows.Count; i++)
                {



                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["AssetDocumentDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["Delete"]) == true)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_aa_massetinformation_documentdetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetDocumentDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["AssetDocumentDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);

                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }
                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["AssetDocumentDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AssetInformationDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_aa_massetinformation_documentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["RefDocDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PendingCapitalizationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["PendingCapitalizationAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CapitalizationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["CapitalizationAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["AssetDocumentDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_aa_massetinformation_documentdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssetDocumentDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["AssetDocumentDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["RefDocSoftwaresubcomponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["RefDocID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["RefDocReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["RefDocDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PendingCapitalizationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["PendingCapitalizationAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CapitalizationAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information_Document.Tables[0].Rows[i]["CapitalizationAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
          (
              System.Web.SessionState.HttpSessionState Session,
              int varAssetInformationID,
              int varCompanyID,
              int varAssetLocationID,
              string varCodeDescription,
              DateTime varTransactionDate,
              byte varStatusID,
              bool varDeactivate,
              bool varShowAll,
              byte varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter)
        {

            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_aa_massetinformation_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful TagDetail_QuickSearch
          (
              System.Web.SessionState.HttpSessionState Session,
              int varAssetInformationID,
              string varCodeDescription,
              int varCompanyID,
              int varAssetLocationID,
              DateTime varTransactiondate,
              bool varDisposed,
              bool varShowAll,
              byte varSituationID,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter)
        {

            returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_aa_massetinformation_tagdetail_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetInformationID", varAssetInformationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AssetLocationID", varAssetLocationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactiondate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Disposed", varDisposed);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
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

        public bool Check_For_FI_AA_MAssetInformation_Deactivate(int varAssetInformationID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_FI_AA_MAssetInformation_deactivate](" + varAssetInformationID + ")";
                return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_FI_AA_MAssetinformation(
            System.Web.SessionState.HttpSessionState Session,
            int varReferenceID,
            byte varCurrencyID,
            DateTime varTransactionDate,
            short varRefDocSoftwaresubcomponentID,
            int varRefDocID,
            int varRefDocReferenceID,
            int varRefDocDetailID,
            decimal varAmount,
            byte varSituationID,
            out bool varValid,
            out byte varOutPutSituationID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_FI_aa_massetinformation";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@RefDocDetailID", varRefDocDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit, 1));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt, 10));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                varOutPutSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutPutSituationID"].Value);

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