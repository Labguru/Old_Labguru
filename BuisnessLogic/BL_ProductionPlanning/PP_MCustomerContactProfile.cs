using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
    public class PP_MCustomerContactProfile
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran; //Grid New Code

        public int Insert
            (
                short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varUseOnlyHeadOffice,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varCustomerContactProfileCode,
                out int varCustomerContactProfileID,
                DataSet SQL_MyDataSet_DetailInformation_Event, //Grid New Code
                DataSet SQL_MyDataSet_DetailInformation_Attribute //Grid New Code
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MCustomerContactProfile";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@UseOnlyHeadOffice", varUseOnlyHeadOffice);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerContactProfileCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@CustomerContactProfileCode"].Direction = ParameterDirection.Output;

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerContactProfileID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@CustomerContactProfileID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varCustomerContactProfileCode = SQL_MyCommand.Parameters["@CustomerContactProfileCode"].Value.ToString();
                varCustomerContactProfileID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerContactProfileID"].Value);
                returnval = Save_Detail_Information_Event(varCustomerContactProfileID, varCreatedByID, SQL_MyDataSet_DetailInformation_Event, SQL_MyDataSet_DetailInformation_Attribute, SQL_MyTran);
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
                varCustomerContactProfileCode = "";
                varCustomerContactProfileID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varCustomerContactProfileCode = "";
                varCustomerContactProfileID = 0;
                SQL_MyCommand.Transaction.Rollback();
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
        (
            int varCustomerContactProfileID,
            string varCode,
            string varDescription,
            bool varUseOnlyHeadOffice,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            DataSet SQL_MyDataSet_DetailInformation_Event, //Grid New Code
            DataSet SQL_MyDataSet_DetailInformation_Attribute //Grid New Code
        )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MCustomerContactProfile";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerContactProfileID", varCustomerContactProfileID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@UseOnlyHeadOffice", varUseOnlyHeadOffice);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                returnVal = Save_Detail_Information_Event(varCustomerContactProfileID, varModifyByID, SQL_MyDataSet_DetailInformation_Event, SQL_MyDataSet_DetailInformation_Attribute, SQL_MyTran);
                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //Grid New Code
            }
            catch (SqlException ex)
            {
                SQL_MyCommand.Transaction.Rollback();
                returnVal = ex.Number;
            }
            catch
            {
                SQL_MyCommand.Transaction.Rollback();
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
            (int varCustomerContactProfileID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MCustomerContactProfile";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerContactProfileID", varCustomerContactProfileID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
             (
                    short varSoftwareSubComponentID,
                    byte varOrganizationLanguageID,
                    byte varLoginLanguageid,
                    int varCustomerContactProfileID,
                    string varCode,
                    string varDescription,
                    bool varUseOnlyHeadOffice,
                    bool varForQuickSearch,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
             )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomerContactProfile";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerContactProfileID", varCustomerContactProfileID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UseOnlyHeadOffice", varUseOnlyHeadOffice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);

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

        //Grid New Code
        //Attribute
        public DataSet Search_Detail_Information_Attribute
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varCustomerContactProfileID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomerContactProfile_Attribute";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerContactProfileID", varCustomerContactProfileID);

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
            }
            return returnDataSet;
        }

        public DataSet Search_Detail_Information_Event
            (
                int varProfileEventID,
                int varCustomerContactProfileID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomerContactProfile_Event";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProfileEventID", varProfileEventID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerContactProfileID", varCustomerContactProfileID);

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
            }
            return returnDataSet;
        }

        //Event
        public int Save_Detail_Information_Event
            (
                int varCustomerContactProfileID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_DetailInformation_Event,
                DataSet SQL_MyDataSet_DetailInformation_Attribute,
                SqlTransaction SQL_MyTran
            )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["ProfileEventID"]) != 0) && ((bool)SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["Select"] == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MCustomerContactProfile_Event";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProfileEventID", Convert.ToInt32(SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["ProfileEventID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerContactProfileID", varCustomerContactProfileID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    else if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["ProfileEventID"]) != 0) && ((bool)SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["Select"] == true))
                    {
                        returnVal = Save_Detail_Information_Attribute(Convert.ToInt32(SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["ProfileEventID"]), varCreatedByID, SQL_MyDataSet_DetailInformation_Attribute.Tables[0].Select("ProfileEventID=" + Convert.ToInt32(SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["ProfileEventID"])), SQL_MyTran);
                    }
                    //$$$ Check case for insert 
                    else if (((bool)SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["Select"] == true) && (Convert.ToInt32(SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["ProfileEventID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomerContactProfile_Event";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromSoftwareSubComponentID", (short)(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerContactProfileID", varCustomerContactProfileID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["SoftwareSubComponentID"]));

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ProfileEventID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@ProfileEventID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        returnVal = Save_Detail_Information_Attribute(Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@ProfileEventID"].Value), varCreatedByID, SQL_MyDataSet_DetailInformation_Attribute.Tables[0].Select("ProfileEventID=" + Convert.ToInt32(SQL_MyDataSet_DetailInformation_Event.Tables[0].Rows[i]["ProfileEventID"])), SQL_MyTran);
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

        public int Save_Detail_Information_Attribute
            (int varProfileEventID,
                int varCreatedByID,
                DataRow[] SQL_MyData_DetailInformation,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyData_DetailInformation.Length; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyData_DetailInformation[i]["ProfileAttributeID"]) != 0) && (bool)SQL_MyData_DetailInformation[i]["Select"] == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MCustomerContactProfile_Attribute";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProfileAttributeID", Convert.ToInt32(SQL_MyData_DetailInformation[i]["ProfileAttributeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProfileEventID", varProfileEventID);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if (((bool)SQL_MyData_DetailInformation[i]["Select"] == true) && (Convert.ToInt32(SQL_MyData_DetailInformation[i]["ProfileAttributeID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomerContactProfile_Attribute";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Contact_Profile));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProfileEventID", varProfileEventID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeID", Convert.ToInt32(SQL_MyData_DetailInformation[i]["AttributeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ForSMS", Convert.ToBoolean(SQL_MyData_DetailInformation[i]["ForSMS"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ForEmail", Convert.ToBoolean(SQL_MyData_DetailInformation[i]["ForEmail"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update 
                    if (((bool)SQL_MyData_DetailInformation[i]["Select"] == true) && (Convert.ToInt32(SQL_MyData_DetailInformation[i]["ProfileAttributeID"]) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MCustomerContactProfile_Attribute";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProfileAttributeID", Convert.ToInt32(SQL_MyData_DetailInformation[i]["ProfileAttributeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProfileEventID", varProfileEventID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeID", Convert.ToInt32(SQL_MyData_DetailInformation[i]["AttributeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ForSMS", Convert.ToBoolean(SQL_MyData_DetailInformation[i]["ForSMS"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ForEmail", Convert.ToBoolean(SQL_MyData_DetailInformation[i]["ForEmail"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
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
    }
}
