using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using BL_Common;

namespace BL_ProductionPlanning
{
   public class PP_MChangePassword
    {
        SqlCommand SQL_MyCommand;
        SqlTransaction SQL_MyTran;

        public int Update_Password(

                int varCustomerPortalID,
                int varCustomerID,
                string varOldPassword,
                string varNewPassword,
                out bool varUpdateSuccessFul
            )
        {
            int retValue = 0;
            try
            {                
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MChangePassword";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerPortalID", varCustomerPortalID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@OldPassword", varOldPassword);
                SQL_MyCommand.Parameters.AddWithValue("@NewPassword", varNewPassword);                

                //Output parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@UpdateSuccessFul", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@UpdateSuccessFul"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varUpdateSuccessFul = Convert.ToBoolean(SQL_MyCommand.Parameters["@UpdateSuccessFul"].Value.ToString());
                SQL_MyCommand.Transaction.Commit();

            }
            catch
            {
                varUpdateSuccessFul = false;
                retValue = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return retValue;
        }
    }
}
