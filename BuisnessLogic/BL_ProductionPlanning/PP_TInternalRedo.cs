using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace BL_ProductionPlanning
{
  
    public class PP_TInternalRedo
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public DataSet Get_PP_TInternalRedo
    (
        DateTime varFromDate,
        DateTime varToDate

    )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TInternalRedo";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@In_Datetime", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@To_DateTime", varToDate);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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


        

            public int Save_Information_pp_TnternalRedo
           (
               System.Web.SessionState.HttpSessionState Session,
                int varCreatedByID, int varModifyByID,
               DataSet SQL_MyDataSet_Detail_Information
           )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InternalRedoID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_PP_TInternalRedo";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Parameters.AddWithValue("@InternalRedoID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InternalRedoID"]));
                                          
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InternalRedoID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                         
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_PP_TInternalRedo";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                       
                        //SQL_MyCommand.Parameters.AddWithValue("@In_Datetime", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["In_Datetime"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["In_Datetime"]));
                        SQL_MyCommand.Parameters.AddWithValue("@In_Datetime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["In_Datetime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["In_Datetime"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Client", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Client"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Unit", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Unit"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TrayColor", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TrayColor"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FromProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromProcessID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToProcessID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FromTechnicianNameID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromTechnicianNameID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@MistakeProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MistakeProcessID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@MistakeTechnicianNameID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MistakeTechnicianNameID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@MistakeReasonIDUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MistakeReasonIDUserDefineTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TypeID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@Out_Datetime", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Out_Datetime"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Out_Datetime"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Out_Datetime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Out_Datetime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Out_Datetime"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Ageing", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Ageing"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InternalRedoID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                        
                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_PP_TInternalRedo";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@InternalRedoID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InternalRedoID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@In_Datetime", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["In_Datetime"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["In_Datetime"]));
                        SQL_MyCommand.Parameters.AddWithValue("@In_Datetime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["In_Datetime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["In_Datetime"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobEntryReferenceID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Client", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Client"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Unit", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Unit"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TrayColor", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TrayColor"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FromProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromProcessID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToProcessID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FromTechnicianNameID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromTechnicianNameID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@MistakeProcessID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MistakeProcessID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@MistakeTechnicianNameID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MistakeTechnicianNameID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@MistakeReasonIDUserDefineTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MistakeReasonIDUserDefineTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@TypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TypeID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@Out_Datetime", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Out_Datetime"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Out_Datetime"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Out_Datetime", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Out_Datetime"] == DBNull.Value ? objLogin_Information.NullDate : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Out_Datetime"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModificationDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["In_Datetime"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModificationDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Parameters.AddWithValue("@Ageing", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Ageing"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch (Exception ex)
            {
                returnval = -1;
            }
            return returnval;
        }



        public DataSet Select_PP_MBasePoint_Setup(
             int varSituationID,
             int varBasePointID,
              int varTypeID
          )
        {
          
            DataSet returnDataSet = new DataSet();
            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_Auto_PP_BasePoint_Setup";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BasePointID", varBasePointID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TypeID", varTypeID);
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


        



 public int PP_MBasePoint_Setup_Update
(
  System.Web.SessionState.HttpSessionState Session,
                 int varSituationID,
             int varBasePointID,
             int varTypeID,
              DataSet SQL_MyDataSet_Detail_Information
 )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                    SQL_MyCommand = new SqlCommand();
                    SQL_MyCommand.CommandText = "usp_Select_Auto_PP_BasePoint_Setup";
                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                    SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                    SQL_MyCommand.Parameters.AddWithValue("@BasePointID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BasePointID"]));
                    SQL_MyCommand.Parameters.AddWithValue("@Point", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Point"]));
                    SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                    SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    {
                        SQL_MyCommand.Connection.Open();
                    }

                    SQL_MyCommand.ExecuteNonQuery();


                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch (Exception ex)
            {
                returnVal = -1;
            }
            finally
            {
                if (SQL_MyCommand != null)
                {
                    if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }


























    }
}
