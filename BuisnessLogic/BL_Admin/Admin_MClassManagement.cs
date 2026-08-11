using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Admin
{
    public class Admin_MClassManagement
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran; //Grid New Code

        public int Insert
            (   short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                byte varInfoTypeID,
                byte varInfosubtypeID,
                string varCode,
                string varDescription,
                bool varIsDeactivate,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_DetailInformation_Module, //Grid New Code
                DataSet SQL_MyDataSet_DetailInformation_Attribute, //Grid New Code
                DataSet SQL_MyDataSet_DetailInformation_Attribute_ValidRange, //Grid New Code,
                out string varClassManagementCode
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_Admin_MClassManagement";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@InfosubtypeID", varInfosubtypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", varIsDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ClassManagementCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ClassManagementCode"].Direction = ParameterDirection.Output;

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ClassManagementID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ClassManagementID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varClassManagementCode = SQL_MyCommand.Parameters["@ClassManagementCode"].Value.ToString();
                returnval = SaveDetailInformation_Module(Convert.ToInt32(SQL_MyCommand.Parameters["@ClassManagementID"].Value), varCreatedbyID, SQL_MyDataSet_DetailInformation_Module, SQL_MyTran);
                if (returnval == 0)
                {
                    returnval = SaveDetailInformation_Attribute(Convert.ToInt32(SQL_MyCommand.Parameters["@ClassManagementID"].Value), varCreatedbyID, SQL_MyDataSet_DetailInformation_Attribute, SQL_MyDataSet_DetailInformation_Attribute_ValidRange, SQL_MyTran);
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
                returnval = ex.Number;
                varClassManagementCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varClassManagementCode = "";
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
            (   int varClassManagementID,
                string varCode,
                string varDescription,
                bool varIsDeactivate,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_DetailInformation_Module, //Grid New Code
                DataSet SQL_MyDataSet_DetailInformation_Attribute, //Grid New Code
                DataSet SQL_MyDataSet_DetailInformation_Attribute_ValidRange //Grid New Code
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_Admin_MClassManagement";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", varIsDeactivate);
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
                
                returnVal = SaveDetailInformation_Module(varClassManagementID, varModifyByID, SQL_MyDataSet_DetailInformation_Module, SQL_MyTran);
                if (returnVal == 0)
                {
                    returnVal = SaveDetailInformation_Attribute(varClassManagementID, varModifyByID, SQL_MyDataSet_DetailInformation_Attribute, SQL_MyDataSet_DetailInformation_Attribute_ValidRange, SQL_MyTran);
                }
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
            (int varClassManagementID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_Admin_MClassManagement";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);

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
             (  short varSoftwareSubComponentID,
                 byte varOrganizationLanguageID,
                 byte varLoginLanguageid,
                 byte varInfoTypeID,
                 byte varInfosubtypeID,
                 string varCode,
                 string varDescription,
                 short varApplicableToSSCID,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MClassManagement";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfosubtypeID", varInfosubtypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ApplicableToSSCID", varApplicableToSSCID);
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
                int varClassManagementID,
                byte varInfoTypeID,
                byte varLoginLanguageID,
                bool varCopyFrom
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mclass_attribute";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CopyFrom", varCopyFrom);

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

        public DataSet Search_Detail_Information_Attribute_ValidRange
            (
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                byte varInfoTypeID,
                int varClassManagementID,
                bool varCopyFrom
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mclass_attribute_validrange";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CopyFrom", varCopyFrom);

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

        public DataSet Search_Detail_Information_Module
            (   int varClassManagementID,
                byte varLoginLanguageID,
                short varSoftwareSubComponentUsageID,
                bool varCopyFrom
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mclass_applicableto";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentUsageID", varSoftwareSubComponentUsageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CopyFrom", varCopyFrom);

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
        
        //Atrribue
        public int SaveDetailInformation_Attribute
            (
                int varClassManagementID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_DetailInformation,
                DataSet SQL_MyDataSet_DetailInformation_ValidRange,
                SqlTransaction SQL_MyTran
            )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_DetailInformation.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassAttributeID"]) != 0) && ((bool)SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Select"] == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Admin_mclass_attribute";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassAttributeID"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    else if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassAttributeID"]) != 0) && ((bool)SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Select"] == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_Admin_mclass_attribute";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassAttributeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SequenceNo", Convert.ToByte(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["SequenceNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Compulsory", Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Compulsory"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        returnVal = SaveDetailInformation_Attribute_ValidRange(Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassAttributeID"]), varCreatedByID, SQL_MyDataSet_DetailInformation_ValidRange.Tables[0].Select("AttributeID=" + Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeID"])), SQL_MyTran);
                    }
                    //$$$ Check case for insert 
                    else if (((bool)SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Select"] == true) && (Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassAttributeID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "[usp_insert_Admin_mclass_attribute]";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SequenceNo", Convert.ToByte(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["SequenceNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Compulsory", Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Compulsory"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ValidRange", Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ValidRange"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@ClassAttributeID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@ClassAttributeID"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        returnVal = SaveDetailInformation_Attribute_ValidRange(Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@ClassAttributeID"].Value), varCreatedByID, SQL_MyDataSet_DetailInformation_ValidRange.Tables[0].Select("AttributeID=" + Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AttributeID"])), SQL_MyTran);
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

        public int SaveDetailInformation_Attribute_ValidRange
            (int varClassAttributeID,
                int varCreatedByID,
                DataRow[] SQL_MyData_DetailInformation,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyData_DetailInformation.Length; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyData_DetailInformation[i]["ClassAttributeID"]) != 0) && (bool)SQL_MyData_DetailInformation[i]["Select"] == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Admin_mclass_attribute_validrange";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", varClassAttributeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassValidRangeID", Convert.ToInt32(SQL_MyData_DetailInformation[i]["ClassValidRangeID"]));
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if (((bool)SQL_MyData_DetailInformation[i]["Select"] == true) && (Convert.ToInt32(SQL_MyData_DetailInformation[i]["ClassAttributeID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_mclass_attribute_validrange";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassAttributeID", varClassAttributeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AttributeValidRangeID", Convert.ToInt32(SQL_MyData_DetailInformation[i]["AttributeValidRangeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyData_DetailInformation[i]["IsDefault"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update 
                    if (((bool)SQL_MyData_DetailInformation[i]["Select"] == true) && (Convert.ToInt32(SQL_MyData_DetailInformation[i]["ClassAttributeID"]) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_Admin_mclass_attribute_validrange";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassValidRangeID", Convert.ToInt32(SQL_MyData_DetailInformation[i]["ClassValidRangeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyData_DetailInformation[i]["IsDefault"]));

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

        //Module
        public int SaveDetailInformation_Module
            (int varClassManagementID,
               int varCreatedByID,
                DataSet SQL_MyDataSet_DetailInformation,
                SqlTransaction SQL_MyTran
            )
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_DetailInformation.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (((bool)SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Select"] == false) && (Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassManagementID"]) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Admin_mclass_applicableto";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["SoftwareSubComponentID"]));

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if (((bool)SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Select"] == true) && (Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassManagementID"]) == 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Admin_mclass_applicableto";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["SoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["IsDefault"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    if (((bool)SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Select"] == true) && (Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ClassManagementID"]) != 0))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_Update_Admin_mclass_applicableto";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ClassManagementID", varClassManagementID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["SoftwareSubComponentID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["IsDefault"]));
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

        public DataSet SearchClassForRegular
                    (short varSoftwareSubComponentID,
                        byte varOrganizationLanguageID,
                        byte varLoginLanguageid,
                        byte varInfoTypeID,
                        int varModuleID,
                        int varModuleReferenceID,
                        string varDescription
                    )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_GetclassmanagementForRegular";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);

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

        public DataSet Search_Attribute_ValidRange
           (
               short varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
               byte varLoginLanguageID,
               int varAttributeID,
               byte varInfoTypeID,
               string varValidRange_Text,
               decimal varValidRange_Number,
               DateTime varValidRange_Date
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mattribute_validrange_Quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AttributeID", varAttributeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InfoTypeID", varInfoTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ValidRange_Text", varValidRange_Text);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ValidRange_Number", varValidRange_Number);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ValidRange_Date", varValidRange_Date);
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

        public bool Check_For_ClassManagement_Mapping(int varClassManagementID, short varSoftwareSubComponentID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_Admin_MClassManagement_exist] (" + varClassManagementID + "," + varSoftwareSubComponentID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = false;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }

        public bool Check_For_Default_ApplicableTo_Exists(byte varInfoType, short varSoftwareSubComponentID, int varExcludeClassManagementID)
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_Default_ApplicableTo_Exists] (" + varInfoType + "," + varSoftwareSubComponentID + ", " + varExcludeClassManagementID + ")";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = false;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;
        }

        public bool Check_For_Admin_MClassManagement_Deactivate(int varClassManagementID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_Admin_MClassManagement_deactivate](" + varClassManagementID + ")";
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
    }
}
