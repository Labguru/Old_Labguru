//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
namespace BL_MaterialManagement
{
    public class MM_MSupplier_BankDetail
    {
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand;
        SqlTransaction SQL_MyTran;

        //Grid New Code
        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierID
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_mm_msupplier_bankdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);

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
                objLogin_Information = null;
            }
            return returnDataSet;
        }


        //Grid New Code
        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail                
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;
            int varSupplierBankDetailID;
            string varBankName;
            string varBranchDescription;
            string varAccountName;
            string varRemark;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 

                    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString();
                    varBankName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankName"].ToString();
                    varBranchDescription = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BranchDescription"].ToString();
                    varAccountName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountName"].ToString();

                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierBankDetailID"]), 0, Convert.ToInt16(i + 1), SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString(), null, null, null, null, null, null, null, null, null, null, null, null, null, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankName"].ToString(), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BranchDescription"].ToString(), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountName"].ToString());
                    //    varRemark = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"].ToString();
                    //    varBankName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankName1"].ToString();
                    //    varBranchDescription = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BranchDescription1"].ToString();
                    //    varAccountName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountName1"].ToString();
                        
                    //}

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierBankDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_mm_msupplier_bankdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierBankDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierBankDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierID", varSupplierID);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierBankDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierBankDetailID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_mm_msupplier_bankdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierID", varSupplierID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BankName", varBankName);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BranchCode", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BranchCode"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BranchDescription", varBranchDescription);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CountryID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CountryID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BankAccount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankAccount"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AccountName", varAccountName);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AccountTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountTypeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MICRCode", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MICRCode"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IFSCCode", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IFSCCode"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IBAN", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IBAN"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SWIFTCode", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SWIFTCode"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Default", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Default"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Deactivate", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Deactivate"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@SupplierBankDetailID", SqlDbType.Int));
                        SQL_MyCommand_Detail_Information.Parameters["@SupplierBankDetailID"].Direction = ParameterDirection.Output;

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                        varSupplierBankDetailID = Convert.ToInt32(SQL_MyCommand_Detail_Information.Parameters["@SupplierBankDetailID"].Value);

                       
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierBankDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_mm_msupplier_bankdetail";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierBankDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierBankDetailID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BankName", varBankName);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BranchCode", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BranchCode"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BranchDescription", varBranchDescription);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CountryID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CountryID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@BankAccount", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankAccount"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AccountName", varAccountName);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@AccountTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccountTypeID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@MICRCode", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MICRCode"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IFSCCode", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IFSCCode"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@IBAN", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IBAN"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SWIFTCode", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SWIFTCode"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Remark", varRemark);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Default", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Default"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Deactivate", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Deactivate"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }
                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();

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
            finally
            {
                SQL_MyCommand_Detail_Information.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete
            (
                int varSupplierID,
                int varSupplierDetailID
            )
         {
            int returnval = 0;
            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_mm_msupplier_bankdetail";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierBankDetailID", varSupplierDetailID);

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
                SQL_MyCommand.Connection.Dispose();
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Bank_Detail_Code
       (
            int varExcludeSupplierBankDetailID,
            string varBankAccount,
            string varIFSCCode,
            string varSWIFTCode,
            string varMICRCode,
            string varIBAN,
            out bool varBankAccount_Exists,
            out bool varIFSCCode_Exists,
            out bool varSWIFTCode_Exists,
            out bool varMICRCode_Exists,
            out bool varIBAN_Exists
       )
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnValue= BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            try
            {
                
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_MM_msupplier_bankdetail_UK";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@ExcludeSupplierBankDetailID", varExcludeSupplierBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@BankAccount", varBankAccount);
                SQL_MyCommand.Parameters.AddWithValue("@IFSCCode", varIFSCCode);
                SQL_MyCommand.Parameters.AddWithValue("@SWIFTCode", varSWIFTCode);
                SQL_MyCommand.Parameters.AddWithValue("@MICRCode", varMICRCode);
                SQL_MyCommand.Parameters.AddWithValue("@IBAN", varIBAN);


                SQL_MyCommand.Parameters.Add(new SqlParameter("@BankAccount_Exists", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@BankAccount_Exists"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@IFSCCode_Exists", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@IFSCCode_Exists"].Direction = ParameterDirection.Output;

                
                SQL_MyCommand.Parameters.Add(new SqlParameter("@SWIFTCode_Exists", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@SWIFTCode_Exists"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@MICRCode_Exists", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@MICRCode_Exists"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@IBAN_Exists", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@IBAN_Exists"].Direction = ParameterDirection.Output;

                




                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();

                varBankAccount_Exists = Convert.ToBoolean(SQL_MyCommand.Parameters["@BankAccount_Exists"].Value);

                varIFSCCode_Exists = Convert.ToBoolean(SQL_MyCommand.Parameters["@IFSCCode_Exists"].Value);

                varSWIFTCode_Exists = Convert.ToBoolean(SQL_MyCommand.Parameters["@SWIFTCode_Exists"].Value);

                varMICRCode_Exists = Convert.ToBoolean(SQL_MyCommand.Parameters["@MICRCode_Exists"].Value);

                varIBAN_Exists = Convert.ToBoolean(SQL_MyCommand.Parameters["@IBAN_Exists"].Value);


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
            return returnValue;
        }




    }
}