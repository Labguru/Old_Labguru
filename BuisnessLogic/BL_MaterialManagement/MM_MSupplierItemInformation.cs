//CHANGED BY HEMANT
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_MaterialManagement
{
    public class MM_MSupplierItemInformation
    {
        SqlCommand SQL_MyCommand_Detail_Information;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;
        //Grid New Code
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierID,
                string varSupplierItemNumber,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_mm_msupplieriteminformation";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierItemNumber", varSupplierItemNumber);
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


        //Grid New Code
        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information_Detail)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;
            int varSupplierItemInformationID;
            string varSupplierItemNumber="", varSupplierItemName="", varSupplierGroup="", varSupplierSubRange="";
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
                    varSupplierItemNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemNumber"].ToString();
                    varSupplierItemName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemName"].ToString();
                    varSupplierGroup = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierGroup"].ToString();
                    varSupplierSubRange = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierSubRange"].ToString();

                    //if (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    //{
                    //    SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.Interchange_Data_Languagewise_Detail(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation, 0,Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemInformationID"]), 0,Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]), SQL_MyTran, null, null, SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemNumber"].ToString(), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemName"].ToString(), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierGroup"].ToString(), SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierSubRange"].ToString());
                    //    varSupplierItemNumber = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemNumber1"].ToString();
                    //    varSupplierItemName = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemName1"].ToString();
                    //    varSupplierGroup = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierGroup1"].ToString();
                    //    varSupplierSubRange = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierSubRange1"].ToString();
                    //}

                    //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemInformationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_mm_msupplieriteminformation";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_Detail_Information.Parameters.Clear();
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierItemInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemInformationID"]));
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierID", varSupplierID);

                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemInformationID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemInformationID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {


                            //SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.Parameters.Clear();
                            SQL_MyCommand_Detail_Information.CommandText = "usp_insert_mm_msupplieriteminformation";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_Detail_Information.Parameters.Clear();
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierID", varSupplierID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierItemNumber", varSupplierItemNumber);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierItemName", varSupplierItemName);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierGroup", varSupplierGroup);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierSubRange", varSupplierSubRange);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@StrictlyFollowedPermission", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StrictlyFollowedPermission"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SerialNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);                            

                            SQL_MyCommand_Detail_Information.Parameters.Add(new SqlParameter("@SupplierItemInformationID", SqlDbType.Int));
                            SQL_MyCommand_Detail_Information.Parameters["@SupplierItemInformationID"].Direction = ParameterDirection.Output;

                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_Detail_Information.Connection.Open();
                            }

                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();

                            varSupplierItemInformationID = Convert.ToInt32(SQL_MyCommand_Detail_Information.Parameters["@SupplierItemInformationID"].Value);

                           
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemInformationID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {
                            //SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.Parameters.Clear();
                            SQL_MyCommand_Detail_Information.CommandText = "usp_update_MM_MSupplieriteminformation";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand_Detail_Information.Parameters.Clear();
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierItemInformationID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierItemInformationID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierItemNumber", varSupplierItemNumber);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierItemName", varSupplierItemName);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierGroup", varSupplierGroup);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierSubRange", varSupplierSubRange);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@StrictlyFollowedPermission", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["StrictlyFollowedPermission"]));
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SerialNo", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_Detail_Information.Connection.Open();
                            }
                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();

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



   // GridDetailInformation

        public DataSet Search_Item_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierID,
                int varItemID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            DataSet returnDataSet = new DataSet();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MM_msupplieritem_ouconfiguration";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("SupplierID", varSupplierID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ItemID", varItemID);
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
        public int Save_Item_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varSupplierID,
                int varItemID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_Detail_Information = new SqlCommand();
                        SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_Detail_Information.CommandText = "usp_delete_MM_msupplieritem_ouconfiguration";
                        SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierID", varSupplierID);
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"].ToString());
                        SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"].ToString());

                        SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_Detail_Information.Connection.Open();
                        }

                        SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierID"].ToString() != "")
                    {
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_Detail_Information.CommandText = "usp_insert_MM_msupplieritem_ouconfiguration";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierID", varSupplierID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LeadDays", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LeadDays"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ParentPricelistID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentPricelistID"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_Detail_Information.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand_Detail_Information.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_Detail_Information.Connection.Open();
                            }

                            SQL_MyCommand_Detail_Information.ExecuteNonQuery();
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {
                            SQL_MyCommand_Detail_Information = new SqlCommand();
                            SQL_MyCommand_Detail_Information.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_Detail_Information.CommandText = "usp_update_MM_msupplieritem_ouconfiguration";
                            SQL_MyCommand_Detail_Information.CommandType = CommandType.StoredProcedure;

                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@SupplierID", varSupplierID);
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ItemID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@CompanyID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CompanyID"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@OrganizationUnitID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@LeadDays", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LeadDays"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ParentPricelistID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentPricelistID"].ToString());
                            SQL_MyCommand_Detail_Information.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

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
                objLogin_Information = null;
            }
            return returnVal;
        }
    }
}
