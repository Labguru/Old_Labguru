using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
   public class PP_TMaterial_OpeningInformation
    {
   
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        //SqlCommand SQL_MyCommand;
        //SqlTransaction SQL_MyTran;
        const byte pconstDataSet_Table_PP_TMaterial_OpeningInformation_RecievedLabMaterial = 0;
        const byte pconstDataSet_Table_PP_TMaterial_OpeningInformation_RecievedCustomerMaterial = 1;

      
       
           public int Save_Detail_Information
            (
            short varSoftwareSubComponentID,
            byte  varLoginRoleTypeID,
            int  varLoginReferenceID,
            byte varLoginLanguageID,
            int varCreatedByID,
            int varModifyByID,
            DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;
           // int varMaterialOpeingInformationID = 0;
           
          try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialInformationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    //{
                    //    SQL_MyCommand_DetailInformation = new SqlCommand();
                    //    SQL_MyCommand_DetailInformation.Parameters.Clear();
                    //    SQL_MyCommand_DetailInformation.CommandText = "usp_delete_common_Material_Info";
                    //    SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialInformationID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleSoftwareSubComponentID", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleSoftwareSubComponentID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleID"]));
                    //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModuleReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ModuleReferenceID"]));

                    //    SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                    //    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand_DetailInformation.Connection.Open();
                    //    }

                    //    SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    //    //}
                    //}
                    ////$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialOpeingInformationID"].ToString()) == 0)
                          && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TMaterial_OpeningInformation";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginOrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OpeningQuantity ",Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OpeningQuantity"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varModifyByID);


                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialOpeingInformationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {

                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.Parameters.Clear();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_TMaterial_OpeningInformation";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        //SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaterialOpeingInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaterialOpeingInformationID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OpeningQuantity", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OpeningQuantity"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                }
                //if (returnVal == 0)
                //{
                //    SQL_MyCommand_DetailInformation.Transaction.Commit();
                //}
                //else
                //{
                //    SQL_MyCommand_DetailInformation.Transaction.Rollback();
                //}

            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                //SQL_MyCommand_DetailInformation.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }



        public DataSet Search_Detail_Information
            (
              short varSoftwareSubComponentID,  
              byte varOrganizationLanguageID,
              byte varLoginLanguageId,
              int varLoginOrganizationUnitID,
              int varLoginUserid,
              int varReferenceID, 
              byte varMaterialTypeID,
              int  varMaterialID,
              int   varCustomerID,
              bool varOnlyNonZeroQuantity
                         )
           {
               DataSet returnDataSet = new DataSet();

               try
               {
                   SQL_MyDataAdapter = new SqlDataAdapter();
                   SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                   SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_pp_tmaterial_OpeningInformation";
                   SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                   SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                   SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                   if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                   {
                       SQL_MyDataAdapter.SelectCommand.Connection.Open();
                   }
                   SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                   SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                   SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageId);
                   SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                   SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                   SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                   SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaterialTypeID", varMaterialTypeID);
                   SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MaterialID", varMaterialID);
                   SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                   SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OnlyNonZeroQuantity", varOnlyNonZeroQuantity);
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
    }
}


    

