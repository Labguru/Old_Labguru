using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Data.SqlClient;
using System.Configuration;

namespace BL_Common
{
    public class HelperOLD
    {             

        public DataSet Get_JobProcess_JobEntry(string varTransactionNo)
        {           
            using (SqlConnection con = new SqlConnection(BL_Common.Login_Information.varConnectionString))
            {
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet returnDataSet = new DataSet();
                try
                {
                    SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                    SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_pp_TJobProcess_JobEntry";
                    SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SQL_MyDataAdapter.SelectCommand.Connection = con;
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNo);

                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Open();
                    }

                    SQL_MyDataAdapter.Fill(returnDataSet);
                    return returnDataSet;
                }
                catch (Exception ex)
                {
                    returnDataSet = null;
                    throw ex;
                }


            }
           
        }

      
    }
}
