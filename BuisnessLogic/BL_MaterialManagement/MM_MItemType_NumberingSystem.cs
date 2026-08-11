//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace BL_MaterialManagement
{
   public class MM_MItemType_NumberingSystem
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlTransaction SQL_MyTran; //Grid New Code       

        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
               int varItemTypeID,
               int varNumberingSystemID,
               int varReferenceItemTypeID,
               bool varPreexists
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitemtype_numberingsystem";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingSystemID", varNumberingSystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceItemTypeID", varReferenceItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PrExists", varPreexists); 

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
                objLogin_Information = null;
            }
            return returnDataSet;
        }
        //Grid New Code

        //Grid New Code
        public int SaveDetailInformation
            (
            System.Web.SessionState.HttpSessionState Session,
            DataSet SQL_MyDataSet_Detail_Information
               )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;
            SQL_MyCommand_Detail_Information = new SqlCommand();
            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand_Detail_Information.Connection.Open();
            }

            SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
            SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   
                    
                    //$$$ Check case for insert 
                    if (((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true) && ((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select_Old"] == false) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingSystemID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_MM_mitemtype_numberingsystem";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModuleID", varModuleID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);


                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemTypeID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTypeID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NumberingSystemID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingSystemID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                       
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();

                    }

                    //$$$ Check case for update

                    if ((((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true)) && ((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select_Old"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingSystemID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_update_MM_mitemtype_numberingsystem";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModuleID", varModuleID);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]);
                        //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemTypeID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTypeID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@NumberingSystemID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingSystemID"]);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();

                    }
                    if ((((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == false)) && ((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select_Old"] == true) && ((int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NumberingSystemID"] != 0))
                    {
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_MM_mitemtype_numberingsystem";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemTypeID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTypeID"]);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();

                    }
                }
                SQL_MyCommand_Detail_Information.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand_Detail_Information.Connection.Dispose();
                objLogin_Information = null;
            }

            return returnVal;
        }
        //Grid New Code


        public int DeleteDetailInformation
            (
               DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] == true)) && ((bool)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select_Old"] == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_MM_mitemtype_numberingsystem";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemTypeID", (int)SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemTypeID"]);
                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        SQL_MyCommand_Detail_Information.Parameters.Clear();

                    }
                }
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
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_Detail_Information.Connection.Dispose();
                }
            }
            return returnval;
        }


        //public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful ItemType_NumberingSystem_search
        //    (short varSoftwareSubcomponentID,
        //        byte objLogin_Information.OrganizationLanguageID,
        //        byte objLogin_Information.LoginLanguageID,
        //        int LoginCompanyID,
        //        int LoginOrganizationUnitID,
        //        int SalesOrganizationID,
        //        int WarehouseID,
        //        int PurchasingOrganizationID,
        //        bool DisplayBlank,
        //        bool ShowManual,
        //        out DataSet returnDataSet,
        //        out SqlDataAdapter returnDataAdapter)
        //{
        //    returnDataSet = new DataSet();

        //    try
        //    {
        //        SQL_MyDataAdapter = new SqlDataAdapter();
        //        SQL_MyDataAdapter.SelectCommand = new SqlCommand();
        //        SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_mitemtype_Quicksearch";
        //        SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //        SQL_MyDataAdapter.SelectCommand.Connection.Open();

        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PreExists", varPreExists);
        //        SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);

        //        returnDataAdapter = SQL_MyDataAdapter;
        //        SQL_MyDataAdapter.Fill(returnDataSet);

        //        if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
        //        {
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //        }
        //        else
        //        {
        //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //        }
        //    }
        //    catch
        //    {
        //        returnDataSet = null;
        //        returnDataAdapter = null;
        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    finally
        //    {
        //        if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyDataAdapter.SelectCommand.Connection.Close();
        //        }
        //    }
        //}



    }
}
