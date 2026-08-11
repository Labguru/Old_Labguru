using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_Admin
{
    public class Admin_MRolePrivilege
    {
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlTransaction SQL_MyTran;
        const string pconst_Prefix = "InterfaceprivilegeID_";
        const string pconst_OldName = "_Old";
        const string pconst_varPrefix = "InterfaceprivilegeID_";
        const string pconst_SHORTCLOSE = "SHORT CLOSE";
        const string pconst_DISCOUNT = "DISCOUNT";
        const string pconst_DISCOUNTP = "DISCOUNT %";
        const string pconst_PAYMENTLIMIT = "PAYMENT LIMIT";
        const string pconstDataSet_Table1 = "Table1";
        const string pconst_ExportToExcel = "EXPORT TO EXCEL SP";

        public int Admin_MRolePrivilege_SavePrivilegesInformation
        (
            System.Web.SessionState.HttpSessionState Session,
            int varRoleID,
            DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal = 0;
            string varPrivilegeTable;
            string varPrivilege;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            SQL_MyCommand_Detail_Information = new SqlCommand();
            SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
            try
            {
                for (int z = 0; z < SQL_MyDataSet_Detail_Information.Tables.Count; z++)
                {
                    varPrivilegeTable = SQL_MyDataSet_Detail_Information.Tables[z].TableName;
                    if (pconstDataSet_Table1 != varPrivilegeTable)
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows.Count; i++)
                        {
                            for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table1].Rows.Count; j++)
                            {
                                varPrivilege = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table1].Rows[j]["DescriptionWithoutSpace"].ToString();

                                if ((bool)SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName] == false && (bool)SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege] == true)
                                {

                                    SQL_MyCommand_Detail_Information = new SqlCommand();
                                    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                    SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_mroleprivilege";
                                    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Roleid", varRoleID);
                                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InterfaceprivilegeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][pconst_varPrefix + varPrivilege]));
                                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Value", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]));
                                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                                    SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                                    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                                    {
                                        SQL_MyCommand_Detail_Information.Connection.Open();
                                    }

                                    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                                }

                                if ((bool)SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName] == true && (bool)SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege] == false)
                                {

                                    SQL_MyCommand_Detail_Information = new SqlCommand();
                                    SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                    SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_mroleprivilege";
                                    SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Roleid", varRoleID);
                                    SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InterfaceprivilegeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][pconst_varPrefix + varPrivilege]));

                                    SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                                    if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                                    {
                                        SQL_MyCommand_Detail_Information.Connection.Open();
                                    }

                                    SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                                }

                            }
                        }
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
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_Detail_Information.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }


        //Grid New Code
        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varRoleTypeID,
                int varRoleID,
                int varMenuItemID,
                byte varInterfaceTypeID)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mroleprivilege";
                //SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mroleprivilege_NEW";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoleTypeID", varRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoleID", varRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MenuItemID", varMenuItemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@InterfacetypeID", varInterfaceTypeID);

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
                objLogin_Information = null;
            }
            return returnDataSet;
        }



        public int Admin_MRolePrivilege_SaveSpecialPrivilegesInformation
            (
                System.Web.SessionState.HttpSessionState Session,
                int varRoleID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            int returnVal = 0;
            string varPrivilege;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varPrivilegeTable;
            try
            {
                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataSet_Detail_Information != null)
                {
                    for (int z = 0; z < SQL_MyDataSet_Detail_Information.Tables.Count; z++)
                    {
                        varPrivilegeTable = SQL_MyDataSet_Detail_Information.Tables[z].TableName;
                        if (pconstDataSet_Table1 != varPrivilegeTable)
                        {
                            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows.Count; i++)
                            {
                                for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table1].Rows.Count; j++)
                                {
                                    varPrivilege = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table1].Rows[j]["Description"].ToString();
                                    SQL_MyCommand_Detail_Information.Parameters.Clear();
                                   // if (varPrivilege == pconst_DISCOUNT || varPrivilege == pconst_DISCOUNTP || varPrivilege == pconst_PAYMENTLIMIT || varPrivilege == pconst_ExportToExcel)
                                  if (varPrivilege == pconst_DISCOUNT || varPrivilege == pconst_DISCOUNTP || varPrivilege == pconst_PAYMENTLIMIT )
                                    {
                                        if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName]) != 0 && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]) == 0))
                                        {
                                            SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_mroleprivilege";
                                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Roleid", varRoleID);
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InterfaceprivilegeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][pconst_varPrefix + varPrivilege]));

                                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                                            {
                                                SQL_MyCommand_Detail_Information.Connection.Open();
                                            }

                                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                                        }
                                        else if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName]) == 0 && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]) != 0)
                                        {
                                            SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_mroleprivilege";
                                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Roleid", varRoleID);
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InterfaceprivilegeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][pconst_varPrefix + varPrivilege]));
                                            //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Value", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]));
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Value", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]));
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                                            {
                                                SQL_MyCommand_Detail_Information.Connection.Open();
                                            }

                                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                                        }

                                        else if (
                                               (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName].ToString()) != Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]))
                                           && (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName]) != 0 && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]) != 0)
                                           )
                                        {
                                            SQL_MyCommand_Detail_Information.CommandText = "usp_update_Admin_mroleprivilege";
                                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Roleid", varRoleID);
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InterfaceprivilegeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][pconst_varPrefix + varPrivilege]));
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Value", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]));
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                                            {
                                                SQL_MyCommand_Detail_Information.Connection.Open();
                                            }

                                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                                        }
                                    }
                                    else
                                    {
                                        if (((bool)SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName] == false && (bool)SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege] == true))
                                        {
                                            SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_mroleprivilege";
                                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Roleid", varRoleID);
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InterfaceprivilegeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][pconst_varPrefix + varPrivilege]));
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Value", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]));
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                                            {
                                                SQL_MyCommand_Detail_Information.Connection.Open();
                                            }

                                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                                        }

                                        else if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName]) != 0 && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]) == 0) || ((bool)SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName] == true && (bool)SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege] == false))
                                        {
                                            SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_mroleprivilege";
                                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Roleid", varRoleID);
                                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InterfaceprivilegeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][pconst_varPrefix + varPrivilege]));

                                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                                            {
                                                SQL_MyCommand_Detail_Information.Connection.Open();
                                            }

                                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                                        }

                                    }

                                }


                                //else if (varPrivilege == pconst_DISCOUNTP)
                                //{

                                //    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName].ToString()) == 0 && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]) != 0)
                                //    {

                                //        SQL_MyCommand_Detail_Information = new SqlCommand();
                                //        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                //        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_Admin_mroleprivilege";
                                //        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                                //        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Roleid", varRoleID);
                                //        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InterfaceprivilegeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][pconst_varPrefix + varPrivilege]));
                                //        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Value", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege]));
                                //        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                                //        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                                //        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                                //        {
                                //            SQL_MyCommand_Detail_Information.Connection.Open();
                                //        }

                                //        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                                //    }

                                //    if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[varPrivilegeTable].Rows[i][varPrivilege + pconst_OldName]) != 0 && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][varPrivilege]) == 0)
                                //    {

                                //        SQL_MyCommand_Detail_Information = new SqlCommand();
                                //        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                //        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_Admin_mroleprivilege";
                                //        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                                //        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Roleid", varRoleID);
                                //        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InterfaceprivilegeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_varPrefix + varPrivilege]));

                                //        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                                //        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                                //        {
                                //            SQL_MyCommand_Detail_Information.Connection.Open();
                                //        }

                                //        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                                //    }

                                //    if (
                                //            (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][varPrivilege + pconst_OldName].ToString()) != Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][varPrivilege]))
                                //        && (Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][varPrivilege + pconst_OldName]) != 0 && Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][varPrivilege]) != 0)
                                //        )
                                //    {

                                //        SQL_MyCommand_Detail_Information = new SqlCommand();
                                //        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                //        SQL_MyCommand_Detail_Information.CommandText = "usp_update_Admin_mroleprivilege";
                                //        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                                //        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Roleid", varRoleID);
                                //        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@InterfaceprivilegeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_varPrefix + varPrivilege]));
                                //        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Value", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][varPrivilege]));
                                //        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                                //        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                                //        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                                //        {
                                //            SQL_MyCommand_Detail_Information.Connection.Open();
                                //        }

                                //        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                                //    }
                                //}
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch (Exception e)
            {
                returnVal = -1;
            }
            finally
            {
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_Detail_Information.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnVal;
        }


        //Grid New Code
        public DataSet Search_Detail_SpecialPrivilegeInformation
            (
                System.Web.SessionState.HttpSessionState Session,
                int varRoleID,
                int varSoftwareSubcomponentID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MRolespecialprivilege";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoleID", varRoleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);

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
                objLogin_Information = null;
            }
            return returnDataSet;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Admin_MRolePrivililege_Discount_Allowed
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwaresubcomponentID,
                int varLoginRoleID,
                decimal varTotalInvoiceAmount,
                decimal varTotalDiscountAmount,
                out bool varValid,
                out decimal varValue,
                out byte OutputSituationID)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                varValid = false;
                OutputSituationID = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_Admin_mroleprivilege_Discount_Allowed";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@RoleID", varLoginRoleID);
                SQL_MyCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@TotalAmount", varTotalInvoiceAmount);
                SQL_MyCommand.Parameters.AddWithValue("@TotalDiscount", varTotalDiscountAmount);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Value", SqlDbType.Money));
                SQL_MyCommand.Parameters["@Value"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                OutputSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutputSituationID"].Value);
                varValue = Convert.ToDecimal(SQL_MyCommand.Parameters["@Value"].Value);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Admin_MRolePrivililege_Payment_Allowed
           (
               System.Web.SessionState.HttpSessionState Session,
               short varSoftwaresubcomponentID,
               int varLoginRoleID,
               decimal varPaymentAmount,
               out bool varValid,
               out decimal varValue,
               out byte OutputSituationID)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                varValid = false;
                OutputSituationID = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_check_Admin_mroleprivilege_Payment_Allowed";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@RoleID", varLoginRoleID);
                SQL_MyCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwaresubcomponentID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentAmount", varPaymentAmount);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Valid", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@Valid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@Value", SqlDbType.Money));
                SQL_MyCommand.Parameters["@Value"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@Valid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@Valid"].Value);
                OutputSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutputSituationID"].Value);
                varValue = Convert.ToDecimal(SQL_MyCommand.Parameters["@Value"].Value);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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





        public DataSet Search_Documnet_SubCategory
           (
               int varSoftwareSubComponentID,
               int varSituationID, int varDocumnetCategoryID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Document";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumnetCategoryID", varDocumnetCategoryID);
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



        public DataSet Search_Detail_Information1(int varDocumnetSubCategoryID, int varDocumnetCategoryID, int varSituationID, int varStatusID)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_DM_TDocumentdetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentSubCategoryID", varDocumnetSubCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DocumentCategoryID", varDocumnetCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);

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

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int vaDocumentSubCategoryID,
                 int vaDocumentCategoryID,
                DataSet SQL_MyDataSet_Detail_Information

            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();


            int returnval = 0;
            int varDocumentID = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_Detail_Information.CommandText = "usp_insert_DM_TDocument";
                SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                //SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentID", vaDocumentCategoryID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentCategoryID", vaDocumentCategoryID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentSubCategoryID", vaDocumentSubCategoryID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@DocumentID", SqlDbType.Int));
                SQL_MyCommand_Detail_Information.Parameters["@DocumentID"].Direction = ParameterDirection.Output;

                SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_Detail_Information.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                varDocumentID = Convert.ToInt32(SQL_MyCommand_Detail_Information.Parameters["@DocumentID"].Value);

                returnval = Save_Detail_Information(varDocumentID, objLogin_Information.LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                if (returnval == 0)
                {
                    SQL_MyCommand_Detail_Information.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand_Detail_Information.Transaction.Rollback();
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;

                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;

                SQL_MyCommand_Detail_Information.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_Detail_Information.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnval;
        }


        public int Save_Detail_Information
           (
                int varDocumentID,
                int varCreatedByID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran
           )
        {
            int returnVal = 0;



            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DocumentDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))

                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_insert_DM_TDocumentdetail";
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentID", varDocumentID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FileName", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileName"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FileType", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileType"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@FileSize", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileSize"]));
                        //SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@FileContent", DBNull.Value));
                        //SQL_MyCommand_Detail_Information.Parameters["@FileContent"].DbType = DbType.Binary;
                        //SQL_MyCommand_Detail_Information.Parameters["@FileContent"].Value = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileContent"] is byte[] ? SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileContent"] : DBNull.Value;
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@PhysicalFilePath", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PhysicalFilePath"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@VirtualFilePath", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["VirtualFilePath"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@StatusID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StatusID"].ToString());
                        SQL_MyCommand_Detail_Information.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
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





        public int Update
            (int varDocumentdetailID, int varStatusID, string varStatus,int varModifybyID
            )
        {
            int returnVal = 0;
            try
            {
                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.CommandText = "usp_update_DM_TDocumentdetail";
                SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@DocumentdetailID", varDocumentdetailID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@Status", varStatus);
                SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", varModifybyID); 
                SQL_MyCommand_Detail_Information.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_Detail_Information.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;
                SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                if (returnVal == 0)
                {
                    SQL_MyCommand_Detail_Information.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand_Detail_Information.Transaction.Rollback();
                }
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
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand_Detail_Information.Connection.Dispose();
                }
            }
            return returnVal;
        }

    }
}
