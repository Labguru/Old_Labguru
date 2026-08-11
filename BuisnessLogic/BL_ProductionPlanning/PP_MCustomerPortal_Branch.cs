using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;


namespace BL_ProductionPlanning
{
    public class PP_MCustomerPortal_Branch
    {
        SqlDataAdapter SQL_MyDataAdapter;

        public DataSet Search_PP_MCustomerPortal_Branch_Information
           (
            System.Web.SessionState.HttpSessionState Session,
            int varCustomerID,
            int varCustomerPortalID,
            int varCustomerBranchID
           )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_PortalInfo_Branch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }
            return returnDataSet;
        }

        public DataSet Search_PP_MCustomerPortal_Branch_Doctor_Information
          (
           System.Web.SessionState.HttpSessionState Session,
           int varCustomerID,
           int varCustomerPortalID,
           int varCustomerBranchID
          )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_PortalInfo_Branch_Doctor";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }
            return returnDataSet;
        }

        public static int SaveCustomer_Branch_Detail_Information
         (
            System.Web.SessionState.HttpSessionState Session,
            int varCustomerPortalID,
            DataSet SQL_MyDataSet_Customer_BranchDetail_Information,
            DataSet SQL_MyDataSet_CustomerBranchDoctor_Detail_Information,
            string varRowIndex,
            SqlTransaction SQL_MyTran,
            SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (SQL_MyDataSet_Customer_BranchDetail_Information.Tables.Contains(varRowIndex))
                {

                    for (int i = 0; i < SQL_MyDataSet_Customer_BranchDetail_Information.Tables[varRowIndex].Rows.Count; i++)
                    {

                        if ((Convert.ToInt32(SQL_MyDataSet_Customer_BranchDetail_Information.Tables[varRowIndex].Rows[i]["CustomerPortalID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Customer_BranchDetail_Information.Tables[varRowIndex].Rows[i]["select"]) == false))
                        {

                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MCustomer_PortalInfo_Branch";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID",Convert.ToInt32(SQL_MyDataSet_Customer_BranchDetail_Information.Tables[varRowIndex].Rows[i]["CustomerBranchID"]));


                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }

                        if ((Convert.ToInt32(SQL_MyDataSet_Customer_BranchDetail_Information.Tables[varRowIndex].Rows[i]["CustomerPortalID"].ToString()) == 0)
                                && (Convert.ToBoolean(SQL_MyDataSet_Customer_BranchDetail_Information.Tables[varRowIndex].Rows[i]["select"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomer_PortalInfo_Branch";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", Convert.ToInt32(SQL_MyDataSet_Customer_BranchDetail_Information.Tables[varRowIndex].Rows[i]["CustomerBranchID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                            if (SQL_MyDataSet_CustomerBranchDoctor_Detail_Information != null)
                            {
                                SaveCustomer_Branch_Doctor_Detail_Information(Session, varCustomerPortalID, SQL_MyDataSet_CustomerBranchDoctor_Detail_Information, (varRowIndex + i.ToString()), SQL_MyTran, SQL_MyTran.Connection);
                            }                            
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Customer_BranchDetail_Information.Tables[varRowIndex].Rows[i]["CustomerPortalID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Customer_BranchDetail_Information.Tables[varRowIndex].Rows[i]["select"]) == true))
                        {
                            if (SQL_MyDataSet_CustomerBranchDoctor_Detail_Information != null)
                            {
                                SaveCustomer_Branch_Doctor_Detail_Information(Session, varCustomerPortalID, SQL_MyDataSet_CustomerBranchDoctor_Detail_Information, (varRowIndex + i.ToString()), SQL_MyTran, SQL_MyTran.Connection);
                            }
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


        public static int SaveCustomer_Branch_Doctor_Detail_Information
         (
            System.Web.SessionState.HttpSessionState Session,
            int varCustomerPortalID,
            DataSet SQL_MyDataSet_CustomerBranchDoctor_Detail_Information,
            string varRowIndex,
            SqlTransaction SQL_MyTran,
            SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (SQL_MyDataSet_CustomerBranchDoctor_Detail_Information.Tables.Contains(varRowIndex))
                {

                    for (int i = 0; i < SQL_MyDataSet_CustomerBranchDoctor_Detail_Information.Tables[varRowIndex].Rows.Count; i++)
                    {

                        if ((Convert.ToInt32(SQL_MyDataSet_CustomerBranchDoctor_Detail_Information.Tables[varRowIndex].Rows[i]["CustomerPortalID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_CustomerBranchDoctor_Detail_Information.Tables[varRowIndex].Rows[i]["select"]) == false))
                        {

                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MCustomer_PortalInfo_Branch_Doctor";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", Convert.ToInt32(SQL_MyDataSet_CustomerBranchDoctor_Detail_Information.Tables[varRowIndex].Rows[i]["CustomerBranchID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DoctorID", Convert.ToInt32(SQL_MyDataSet_CustomerBranchDoctor_Detail_Information.Tables[varRowIndex].Rows[i]["DoctorID"]));


                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }

                        if ((Convert.ToInt32(SQL_MyDataSet_CustomerBranchDoctor_Detail_Information.Tables[varRowIndex].Rows[i]["CustomerPortalID"].ToString()) == 0)
                                && (Convert.ToBoolean(SQL_MyDataSet_CustomerBranchDoctor_Detail_Information.Tables[varRowIndex].Rows[i]["select"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomer_PortalInfo_Branch_Doctor";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", Convert.ToInt32(SQL_MyDataSet_CustomerBranchDoctor_Detail_Information.Tables[varRowIndex].Rows[i]["CustomerBranchID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DoctorID", Convert.ToInt32(SQL_MyDataSet_CustomerBranchDoctor_Detail_Information.Tables[varRowIndex].Rows[i]["DoctorID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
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

        public static int RemoveCustomer_Branch_Detail_Information
         (
            int varCustomerPortalID,
            SqlTransaction SQL_MyTran,
            SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;        
            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MCustomer_PortalInfo_Branch";
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", 0);


                SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomer_PortalInfo_Branch_quicksearch
         (
          System.Web.SessionState.HttpSessionState Session,
          int varCustomerID,
          int varCustomerPortalID,
          int varCustomerBranchID,
          string varCodeDescription,
          out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter
         )
        {
            returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_PortalInfo_Branch_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);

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
            }
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MCustomer_PortalInfo_Branch_Doctor_quicksearch
        (
         System.Web.SessionState.HttpSessionState Session,
         int varCustomerID,
         int varCustomerPortalID,
         int varCustomerBranchID,
         string varCodeDescription,
         out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter

        )
        {
            returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_PortalInfo_Branch_Doctor_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);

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
            }
        }


    }
}
