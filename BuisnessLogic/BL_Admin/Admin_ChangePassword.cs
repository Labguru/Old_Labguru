using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_Admin
{
   public class Admin_ChangePassword
    {      
        SqlDataAdapter SQL_MyDataAdapter;

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Admin_ChangePassword_Changed
        (
            byte varApplicationID,
            int varUserID,
            string varPassword_Old,
            string varPassword,
            byte varSituationID,
            out bool varChanged_SuccessFully
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_check_Admin_changepassword_changed";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ApplicationID", varApplicationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Password_Old", varPassword_Old);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Password", varPassword);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                //Output Parameter

                SQL_MyDataAdapter.SelectCommand.Parameters.Add(new SqlParameter("@Changed_SuccessFully", SqlDbType.Bit));
                SQL_MyDataAdapter.SelectCommand.Parameters["@Changed_SuccessFully"].Direction = ParameterDirection.Output;
                
                SQL_MyDataAdapter.Fill(returnDataSet);

                varChanged_SuccessFully = Convert.ToBoolean(SQL_MyDataAdapter.SelectCommand.Parameters["@Changed_SuccessFully"].Value);

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                varChanged_SuccessFully = false;              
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
