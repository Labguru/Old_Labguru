using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient; 

namespace BL_ProductionPlanning
{
    public class PP_MTeethNumberingSystem
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                byte varTeeth1,
                byte varTeeth2,
                byte varTeeth3,
                byte varTeeth4,
                byte varTeeth5,
                byte varTeeth6,
                byte varTeeth7,
                byte varTeeth8,
                byte varTeeth9,
                byte varTeeth10,
                byte varTeeth11,
                byte varTeeth12,
                byte varTeeth13,
                byte varTeeth14,
                byte varTeeth15,
                byte varTeeth16,
                byte varTeeth17,
                byte varTeeth18,
                byte varTeeth19,
                byte varTeeth20,
                byte varTeeth21,
                byte varTeeth22,
                byte varTeeth23,
                byte varTeeth24,
                byte varTeeth25,
                byte varTeeth26,
                byte varTeeth27,
                byte varTeeth28,
                byte varTeeth29,
                byte varTeeth30,
                byte varTeeth31,
                byte varTeeth32,
                string varUL,
                string varUR,
                string varLL,
                string varLR,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                out string varTeethNumberingSystemCode)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MTeethNumberingSystem";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth1", varTeeth1);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth2", varTeeth2);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth3", varTeeth3);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth4", varTeeth4);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth5", varTeeth5);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth6", varTeeth6);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth7", varTeeth7);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth8", varTeeth8);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth9", varTeeth9);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth10", varTeeth10);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth11", varTeeth11);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth12", varTeeth12);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth13", varTeeth13);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth14", varTeeth14);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth15", varTeeth15);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth16", varTeeth16);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth17", varTeeth17);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth18", varTeeth18);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth19", varTeeth19);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth20", varTeeth20);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth21", varTeeth21);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth22", varTeeth22);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth23", varTeeth23);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth24", varTeeth24);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth25", varTeeth25);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth26", varTeeth26);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth27", varTeeth27);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth28", varTeeth28);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth29", varTeeth29);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth30", varTeeth30);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth31", varTeeth31);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth32", varTeeth32);
                SQL_MyCommand.Parameters.AddWithValue("@UL", varUL);
                SQL_MyCommand.Parameters.AddWithValue("@UR", varUR);
                SQL_MyCommand.Parameters.AddWithValue("@LL", varLL);
                SQL_MyCommand.Parameters.AddWithValue("@LR", varLR);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@TeethNumberingSystemCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@TeethNumberingSystemCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varTeethNumberingSystemCode = SQL_MyCommand.Parameters["@TeethNumberingSystemCode"].Value.ToString();
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varTeethNumberingSystemCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varTeethNumberingSystemCode = "";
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
            (int varTeethNumberingSystemID,
                string varCode,
                string varDescription,
                byte varTeeth1,
                byte varTeeth2,
                byte varTeeth3,
                byte varTeeth4,
                byte varTeeth5,
                byte varTeeth6,
                byte varTeeth7,
                byte varTeeth8,
                byte varTeeth9,
                byte varTeeth10,
                byte varTeeth11,
                byte varTeeth12,
                byte varTeeth13,
                byte varTeeth14,
                byte varTeeth15,
                byte varTeeth16,
                byte varTeeth17,
                byte varTeeth18,
                byte varTeeth19,
                byte varTeeth20,
                byte varTeeth21,
                byte varTeeth22,
                byte varTeeth23,
                byte varTeeth24,
                byte varTeeth25,
                byte varTeeth26,
                byte varTeeth27,
                byte varTeeth28,
                byte varTeeth29,
                byte varTeeth30,
                byte varTeeth31,
                byte varTeeth32,
                string varUL,
                string varUR,
                string varLL,
                string varLR,
                int varModifyByID,
                bool varAutomaticNumberingSystem)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MTeethNumberingSystem";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TeethNumberingSystemID", varTeethNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);                
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth1", varTeeth1);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth2", varTeeth2);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth3", varTeeth3);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth4", varTeeth4);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth5", varTeeth5);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth6", varTeeth6);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth7", varTeeth7);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth8", varTeeth8);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth9", varTeeth9);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth10", varTeeth10);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth11", varTeeth11);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth12", varTeeth12);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth13", varTeeth13);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth14", varTeeth14);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth15", varTeeth15);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth16", varTeeth16);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth17", varTeeth17);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth18", varTeeth18);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth19", varTeeth19);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth20", varTeeth20);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth21", varTeeth21);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth22", varTeeth22);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth23", varTeeth23);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth24", varTeeth24);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth25", varTeeth25);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth26", varTeeth26);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth27", varTeeth27);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth28", varTeeth28);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth29", varTeeth29);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth30", varTeeth30);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth31", varTeeth31);
                SQL_MyCommand.Parameters.AddWithValue("@Teeth32", varTeeth32);
                SQL_MyCommand.Parameters.AddWithValue("@UL", varUL);
                SQL_MyCommand.Parameters.AddWithValue("@UR", varUR);
                SQL_MyCommand.Parameters.AddWithValue("@LL", varLL);
                SQL_MyCommand.Parameters.AddWithValue("@LR", varLR);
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
                SQL_MyCommand.Transaction.Commit();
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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnVal;
        }

        public int Delete
            (int varTeethNumberingSystemID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MTeethNumberingSystem";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TeethNumberingSystemID", varTeethNumberingSystemID);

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
            (short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                string varCode,
                string varDescription,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MTeethNumberingSystem";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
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

    }
}
