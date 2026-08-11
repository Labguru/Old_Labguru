using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_TCourierRegister
    {
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;

        public DataSet PP_TCourierRegister_Search_Detail_Information
        (
            byte varLoginRoleTypeID,
            int varLoginUserID,
            int varLoginReferenceID,
            int varOrganizationUnitID,
            int varDuration,
            byte varStatusID
        )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TCourierRegister";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Duration", varDuration);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);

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


        public int PP_TCourierRegister_Save_Detail_Information
         (
             int varCreatedByID,
             DataSet SQL_MyDataSet_Detail_Information
            )
        {
            int returnVal = 0;

            try
            {
               
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_TCourierRegister";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CourierRegisterID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CourierRegisterID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JobDeliveryID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JobDeliveryID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DeliveryDate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DeliveryDate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StatusID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShipmentTypeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShipmentTypeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FinalAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FinalAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AlloyWeight", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Weight"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InvoiceNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InvoiceNo"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ShippingbillNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ShippingbillNo"]);

                        SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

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
            finally
            {
                if (SQL_MyCommand_DetailInformation != null)
                {
                    if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyCommand_DetailInformation.Connection.Dispose();
                    }
                }
            }
            return returnVal;
        }


        public DataSet ViewShipmentDashboard_Search_Detail_Information
      (
          byte varLoginRoleTypeID,
          int varLoginUserID,
          int varLoginReferenceID,
          int varOrganizationUnitID,
          int varDuration,
          string varSelectedOU,
          bool varAllOUs
      )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Shipment_Dashboard";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Duration", varDuration);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SelectedOU", varSelectedOU);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AllOUs", varAllOUs);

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
