//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_SalesDistribution
{
    public class SD_MCustomerItemInformation
    {
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCustomerID,
                string varCustomerItemNumber,
                int varItemCategoryID,
                int varItemGroupID,
                int varItemTypeID,
                byte varMapUnmapID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_sd_mcustomeriteminformation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerItemNumber", varCustomerItemNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemCategoryID", varItemCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemGroupID", varItemGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemTypeID", varItemTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MapUnmapID", varMapUnmapID);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }            
        }


   
        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varCustomerID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail
                //SqlTransaction SQL_MyTran
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;
            int varCustomerItemInformationID;
            //string varCustomerItemNumber = "", 
              string  varCustomerItemName = "", varCustomerGroup = "", varCustomerSubRange = "";
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                
                SQL_MyCommand_Detail_Information = new SqlCommand();
                SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                
                if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_Detail_Information.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand_Detail_Information.Connection.BeginTransaction();
                SQL_MyCommand_Detail_Information.Transaction = SQL_MyTran;


                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    //varCustomerItemNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemNumber"].ToString();
                    varCustomerItemName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemName"].ToString();
                    varCustomerGroup = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerGroup"].ToString();
                    varCustomerSubRange = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSubRange"].ToString();

                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemInformationID"]), 0, Convert.ToInt16(i), SQL_MyTran, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemName"].ToString(), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerGroup"].ToString(), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSubRange"].ToString());
                    //    //varCustomerItemNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemNumber1"].ToString();
                    //    varCustomerItemName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemName1"].ToString();
                    //    varCustomerGroup = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerGroup1"].ToString();
                    //    varCustomerSubRange = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerSubRange1"].ToString();
                    //}

                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemInformationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_sd_mcustomeriteminformation";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerItemInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemInformationID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerID", varCustomerID);

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemInformationID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemInformationID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {


                            //SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.Parameters.Clear();
                            SQL_MyCommand_Detail_Information.CommandText = "usp_insert_sd_mcustomeriteminformation";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerID", varCustomerID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerItemNumber", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemNumber"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerItemName", varCustomerItemName);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerGroup", varCustomerGroup);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerSubRange", varCustomerSubRange);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@CustomerItemInformationID", SqlDbType.Int));
                            SQL_MyCommand_Detail_Information.Parameters["@CustomerItemInformationID"].Direction = ParameterDirection.Output;

                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                            varCustomerItemInformationID = Convert.ToInt32(SQL_MyCommand_Detail_Information.Parameters["@CustomerItemInformationID"].Value);

                            //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                            //{
                            //    //BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation, 0, varCustomerItemInformationID, 0, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
                            //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemInformationID"]), 0, Convert.ToInt16(i), true, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
                            //}
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemInformationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {
                            //SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.Parameters.Clear();
                            SQL_MyCommand_Detail_Information.CommandText = "usp_update_sd_mcustomeriteminformation";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;


                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerItemInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemInformationID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerItemNumber", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemNumber"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerItemName", varCustomerItemName);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerGroup", varCustomerGroup);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CustomerSubRange", varCustomerSubRange);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                           
                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                            //if (SQL_MyDataSet_LanguageSetting_Information_Detail != null && returnVal == 0)
                            //{
                            //    //BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemInformationID"]), 0, Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), false, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
                            //    BL_Common.MultiLanguage.Save_Other_Language_Information_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation, 0, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerItemInformationID"]), 0, Convert.ToInt16(i), false, SQL_MyDataSet_LanguageSetting_Information_Detail, SQL_MyTran, SQL_MyCommand_Detail_Information.Connection);
                            //}
                        }
                    }
                }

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
                objLogin_Information = null;
            }
            return returnVal;
        }



    }
}
