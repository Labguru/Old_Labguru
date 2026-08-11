//Checked 24/07/2010
//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_MaterialManagement
{
    public class MM_MItem_SalesGeneralOrganizationUnit
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                byte varItemID,
                string varOrganizationUnitCode,
                byte varAvailabilityCheckID,
                bool varNegativeStock,
                int varTransportationGroupID,
                decimal varLoadingGroupID,
                decimal varSetupTime,
                decimal varProcessingTimeBaseQty,
                decimal varBaseQuantity,
                string varContainerRequirment,
                out short varRequiredFieldError
                )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnval = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_MM_mitem_salegeneral_organizationunit";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_SalesGeneralOrganizationUnit);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitCode", varOrganizationUnitCode);
                SQL_MyCommand.Parameters.AddWithValue("@AvailabilityCheckID", varAvailabilityCheckID);
                SQL_MyCommand.Parameters.AddWithValue("@NegativeStock", varNegativeStock);
                SQL_MyCommand.Parameters.AddWithValue("@TransportationGroupID", varTransportationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@LoadingGroupID", varLoadingGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@SetupTime", varSetupTime);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessingTimeBaseQty", varProcessingTimeBaseQty);
                SQL_MyCommand.Parameters.AddWithValue("@BaseQuantity", varBaseQuantity);
                SQL_MyCommand.Parameters.AddWithValue("@ContainerRequirment", varContainerRequirment);
                

                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@RequiredFieldError", SqlDbType.SmallInt));
                SQL_MyCommand.Parameters["@RequiredFieldError"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

                SQL_MyCommand.ExecuteNonQuery();

                varRequiredFieldError = Convert.ToInt16(SQL_MyCommand.Parameters["@RequiredFieldError"].Value.ToString());
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varRequiredFieldError = 0;
            }
            catch
            {
                returnval = -1;
                varRequiredFieldError = 0;
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
                objLogin_Information = null;
            }
            return returnval;
        }

        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                int varItemID,
                string varOrganizationUnitCode,
                byte varAvailabilityCheckID,
                bool varNegativeStock,
                int varTransportationGroupID,
                int varLoadingGroupID,
                decimal varSetupTime,
                decimal varProcessingTimeBaseQty,
                decimal varBaseQuantity,
                string varContainerRequirment,
                out short varRequiredFieldError
                )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_MM_mitem_salegeneral_organizationunit";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitCode", varOrganizationUnitCode);
                SQL_MyCommand.Parameters.AddWithValue("@AvailabilityCheckID", varAvailabilityCheckID);
                SQL_MyCommand.Parameters.AddWithValue("@NegativeStock", varNegativeStock);
                SQL_MyCommand.Parameters.AddWithValue("@TransportationGroupID", varTransportationGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@LoadingGroupID", varLoadingGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@SetupTime", varSetupTime);
                SQL_MyCommand.Parameters.AddWithValue("@ProcessingTimeBaseQty", varProcessingTimeBaseQty);
                SQL_MyCommand.Parameters.AddWithValue("@BaseQuantity", varBaseQuantity);
                SQL_MyCommand.Parameters.AddWithValue("@ContainerRequirment", varContainerRequirment);

                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
               // Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@RequiredFieldError", SqlDbType.SmallInt));
                SQL_MyCommand.Parameters["@RequiredFieldError"].Direction = ParameterDirection.Output;

                SQL_MyCommand.ExecuteNonQuery();

                varRequiredFieldError = Convert.ToInt16(SQL_MyCommand.Parameters["@RequiredFieldError"].Value.ToString());
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                varRequiredFieldError = 0;
            }
            catch
            {
                returnVal = -1;
                varRequiredFieldError = 0;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete(int varItemID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_MM_mitem_salegeneral_organizationunit";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                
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

        public DataSet Search
            (
                System.Web.SessionState.HttpSessionState Session,
                int varItemID,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            DataSet returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitem_salegeneral_organizationunit";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem_SalesGeneralOrganizationUnit);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
             

                returnDataAdapter = SQL_MyDataAdapter;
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
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }
    }
}
