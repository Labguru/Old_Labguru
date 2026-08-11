//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_ProductionPlanning
{
    public class PP_MCustomer_SalesManMapping
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        //SqlTransaction SQL_MyTran;



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
            System.Web.SessionState.HttpSessionState Session,
            int varCustomerSalesManMappingID,
            int varCustomerID,
            int varCompanyID,
            out DataSet returnDataSet,
            out SqlDataAdapter returnDataAdapter
                )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            
            returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_SD_mcustomer_salesmanmapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerSalesManMappingID", varCustomerSalesManMappingID);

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


        public int Save_Detail_Information
            (
            System.Web.SessionState.HttpSessionState Session,
            int varCustomerID,
            int varCompanyID,
            bool varStrictlyCustSalesManMappingRule,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSalesManMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_SD_mcustomer_salesmanmapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerSalesManMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSalesManMappingID"]));

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSalesManMappingID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_SD_mcustomer_salesmanmapping";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_SalesManMapping);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", varCustomerID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", varCompanyID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalesOrganizationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesOrganizationID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalesManEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesManEmployeeID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"] == DBNull.Value ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"])));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StrictlyCustSalesManMappingRule", varStrictlyCustSalesManMappingRule);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                            //SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@CustomerSalesManMappingID", SqlDbType.Int));
                            //SQL_MyCommand_DetailInformation.Parameters["@CustomerSalesManMappingID"].Direction = ParameterDirection.Output;
                            SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            //varCustomerSalesManMappingID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@CustomerSalesManMappingID"].Value);


                            //if (SQL_MyDataSet_ItemAttribute_Information != null)
                            //{
                            //    // returnVal = BL_General.MM_Common_ItemAttribute.Save_Detail_Information(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), varSoftwareSubComponentID, varCustomerSalesManMappingID, varReferenceID, objLogin_Information.LoginUserID, SQL_MyDataSet_ItemAttribute_Information, varTransactionDate, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]),true, SQL_MyTran);
                            //}
                        }
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSalesManMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_SD_mcustomer_salesmanmapping";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                       // SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerSalesManMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSalesManMappingID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerBranchID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CompanyID", varCompanyID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalesOrganizationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesOrganizationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SalesManEmployeeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SalesManEmployeeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EffectiveTo", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"] == DBNull.Value ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"])));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StrictlyCustSalesManMappingRule", varStrictlyCustSalesManMappingRule);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //varCustomerSalesManMappingID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSalesManMappingID"]);


                        //if (SQL_MyDataSet_ItemAttribute_Information != null && returnVal == 0)
                        //{
                        //    returnVal = BL_General.MM_Common_ItemAttribute.Save_Detail_Information(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ClassManagementID"].ToString(), varSoftwareSubComponentID, varCustomerSalesManMappingID, varReferenceID, objLogin_Information.LoginUserID, SQL_MyDataSet_ItemAttribute_Information, varTransactionDate, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString(), false, SQL_MyTran);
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
            finally
            {
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_DetailInformation.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }


        public int Delete
            (int varCustomerID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_SD_mcustomer_salesmanmapping";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerSalesManMappingID", 0);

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
    }
}
