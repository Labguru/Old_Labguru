using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
namespace BL_Admin
{
   public class Admin_MDataBaseBackUp
    {
        SqlCommand SQL_MyCommand;
        public string Save_BackUpFile
           (
            string varFolderPath,
            string varDataBaseName
            )
        {

            string returnval = "";

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_Dentasoft_backup_New";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Parameters.AddWithValue("@Path_Prefix", varFolderPath);
                SQL_MyCommand.Parameters.AddWithValue("@DataBaseName", varDataBaseName);
                string varConnString = BL_Common.Login_Information.varConnectionString.Replace("Labguru", varDataBaseName); // to be changed in the last

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                returnval = "";
            }
            catch (SqlException ex)
            {
                returnval = ex.Message;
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
