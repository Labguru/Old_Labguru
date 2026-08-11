using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;

namespace BL_ProductionPlanning
{
    public class PP_MPriceList
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;
        DataSet SQL_ReportDataSet;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varParentPriceListID,
                byte varStatusID,
                byte varPriceListTypeID,
                string varCode,
                string varDescription,
                byte varVersionno,
                byte varCurrencyID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varCreatedbyID,
                int varModifyByID,
             string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                out string varPriceListCode,
                out int varPriceListID,
                bool varAmend,
                bool varAuthorize,
                bool IsSaleOrder, bool varstandardprice, bool chkIsFixed
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_mpricelist";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentPriceListID", varParentPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Versionno", varVersionno);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@IsSaleOrder", IsSaleOrder);


                SQL_MyCommand.Parameters.AddWithValue("@standardprice", varstandardprice);
                SQL_MyCommand.Parameters.AddWithValue("@IsFixed", chkIsFixed);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PriceListCode", SqlDbType.VarChar, 15));
                SQL_MyCommand.Parameters["@PriceListCode"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PriceListID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PriceListID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varPriceListCode = SQL_MyCommand.Parameters["@PriceListCode"].Value.ToString();
                varPriceListID = Convert.ToInt32(SQL_MyCommand.Parameters["@PriceListID"].Value);



                //New Added Code//
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varSoftwareSubComponentID, varPriceListID, varLoginLanguageID, varCreatedbyID, varAmend, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                    if (returnval == 0 && varAmend == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, varPriceListID, varParentPriceListID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned), false, SQL_MyTran, null) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
                    }

                    if (returnval == 0 && varAuthorize == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, varPriceListID, varParentPriceListID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), false, SQL_MyTran, null) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }
                    }
                }

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varPriceListCode = "";
                varPriceListID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varPriceListCode = "";
                varPriceListID = 0;
                SQL_MyCommand.Transaction.Rollback();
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


        public int Update
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varParentPriceListID,
                int varPriceListID,
                byte varPriceListTypeID,
                string varCode,
                string varDescription,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varModifyByID,
             string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varAuthorize,
                bool IsSaleOrder, bool varstandardprice, bool chkIsFixed
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_mpricelist";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PriceListID", varPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentPriceListID", varParentPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@IsSaleOrder", IsSaleOrder);
                SQL_MyCommand.Parameters.AddWithValue("@standardprice", varstandardprice);
                SQL_MyCommand.Parameters.AddWithValue("@IsFixed", chkIsFixed);
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();

                //New Added Code//

                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@PriceListID"].Value, varLoginLanguageID, varModifyByID, false, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                if (returnVal == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, varPriceListID, varParentPriceListID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), false, SQL_MyTran, null) == 0)
                    {
                        returnVal = 0;
                    }
                    else
                    {
                        returnVal = -1;
                    }
                }
                if (returnVal == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnVal = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnVal;
        }

        public int Delete(int varPriceListID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_mpricelist";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PriceListID", varPriceListID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                SQL_MyCommand.Connection.Dispose();
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varStatusID,
                byte varPriceListTypeID,
                string varCode,
                string varDescription,
                byte varVersionNo,
                byte varCurrencyID,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                bool varVersionWise,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_mpricelist";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionWise", varVersionWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
        }


        public DataSet Import_PriceList
            (
                string varFileType,
                string varFilePath,
                System.Web.SessionState.HttpSessionState Session
)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet My_Return_DataSet = new DataSet();
            DataSet My_Excel_DataSet = new DataSet();
            DataTable My_Excel_DataTable;


            string varexcelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties=Excel 12.0;Persist Security Info=False";
            //OleDbConnection conn = new OleDbConnection(BL_Common.Form_Common_Method.Get_Excel_ConnectionString(varFileType, varFilePath));
            OleDbConnection conn = new OleDbConnection(varexcelConnectionString);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                string sheet = "Sheet1$";

                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;

                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);

                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);

                oad.Fill(My_Excel_DataTable);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_import_PriceList";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", objLogin_Information.LoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginFinancialYearID", objLogin_Information.LoginFinancialYearID);


                SQL_MyDataAdapter.Fill(My_Return_DataSet);

                conn.Close();
                return My_Return_DataSet;
            }

            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                My_Return_DataSet = null;
                throw ex;
            }
        }

        public DataSet Search_Detail_Information
            (
                short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varPriceListID,
                bool varReferenceWise,
                bool varProductWise,
                int varProductCategoryID,
                int varProductGroupID,
                decimal varPricingFactor,
                byte varRoundTypeID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MPriceListdetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PriceListID", varPriceListID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceWise", varReferenceWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductWise", varProductWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductCategoryID", varProductCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductGroupID", varProductGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PricingFactor", varPricingFactor);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);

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

        public DataSet Search_PriceListDetail_DateWise //bob
           (
                DateTime varFromDate,
                DateTime varToDate,
                int varSituationID
           )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_mpricelist_DateWise";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                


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


public DataSet UpdatePriceListFromExcelFile
            (string varFileType, string varFilePath,
                  int SituationID,  System.Web.SessionState.HttpSessionState Session, out string varMessage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet My_Return_DataSet = new DataSet();
            DataSet My_Excel_DataSet = new DataSet();

            DataTable My_Excel_DataTable;
            string connstring = string.Empty;

            if (varFileType.CompareTo(".xls") == 0)
                connstring = @"provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + varFilePath + ";Extended Properties='Excel 8.0;HRD=Yes;IMEX=1';"; //for below excel 2007  
            else
                connstring = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties='Excel 12.0;HDR=YES';"; //for above excel 2007  
                                                                                                                                             // connstring = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties=Excel 12.0;Persist Security Info=False";

            OleDbConnection conn = new OleDbConnection(connstring);
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                string sheet_UpdatePriceList = "UpdatePriceList$";

                OleDbCommand My_OleDbCommand = new OleDbCommand("SELECT * FROM [" + sheet_UpdatePriceList + "]", conn);
                My_OleDbCommand.CommandType = CommandType.Text;
                My_Excel_DataTable = new DataTable();
                My_Excel_DataSet.Tables.Add(My_Excel_DataTable);
                OleDbDataAdapter oad = new OleDbDataAdapter();
                oad.SelectCommand = My_OleDbCommand;
                oad.FillSchema(My_Excel_DataTable, SchemaType.Mapped);
                oad.Fill(My_Excel_DataTable);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_import_Bulk_PriceList";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModifyByID", Convert.ToInt32(objLogin_Information.LoginUserID));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", SituationID);



                SQL_MyDataAdapter.Fill(My_Return_DataSet);
                varMessage = "";
                conn.Close();
                return My_Return_DataSet;
            }
            catch (Exception ex)
            {
                varMessage = ex.Message;
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                return My_Return_DataSet = null;

            }
        }



        public int Save_Detail_Information
            (short varSoftwareSubComponentID,
                int varPriceListID,
                byte varLoginLanguageID,
                int varCreatedByID,
                bool varAmend,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MPriceListdetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", varPriceListID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListDetailID"].ToString()) == 0) || varAmend == true)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        //&& Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualRate"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualRate"]) != 0)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MPriceListdetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListID", varPriceListID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumQuantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumQuantity"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumQuantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumQuantity"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UnitRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UnitRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PricingFactor", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PricingFactor"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RoundTypeID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RoundTypeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ActualRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FixedRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FixedRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiscountPerCen", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountPerCen"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MPriceListdetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PriceListDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PriceListDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumQuantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumQuantity"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumQuantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumQuantity"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UnitRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UnitRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PricingFactor", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PricingFactor"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RoundTypeID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RoundTypeID"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ActualRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FixedRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FixedRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumRate"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DiscountPerCen", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountPerCen"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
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
            return returnVal;
        }


        public DataSet QuickSearch
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varParentPriceListID,
                string varCodeDescription,
                byte varCurrencyID,
                DateTime varTransactionDate,
                int varProductID,
                decimal varQuantity,
                byte varPriceListTypeID,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_MPriceList_QuickSearch";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPriceListID", varParentPriceListID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Quantity", varQuantity);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);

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
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }


        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_PP_MPricelist_Valid
            (
                int varCustomerID,
                DateTime varTransactionDate,
                byte varCurrencyID,
                int varProductID,
                decimal varQuantity,
                decimal varRate,
                out bool varIsValid,
                out decimal varMaximumRate,
                out decimal varMinimumRate)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_Check_PP_MPriceList_Valid";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyCommand.Parameters.AddWithValue("@Quantity", varQuantity);
                SQL_MyCommand.Parameters.AddWithValue("@Rate", varRate);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@IsValid", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@IsValid"].Direction = ParameterDirection.Output;
                SQL_MyCommand.Parameters.Add(new SqlParameter("@MaximumRate", SqlDbType.Decimal));
                SQL_MyCommand.Parameters["@MaximumRate"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@MinimumRate", SqlDbType.Decimal));
                SQL_MyCommand.Parameters["@MinimumRate"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varIsValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@IsValid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@IsValid"].Value);
                varMaximumRate = Convert.ToDecimal(SQL_MyCommand.Parameters["@MaximumRate"].Value == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyCommand.Parameters["@MaximumRate"].Value);
                varMinimumRate = Convert.ToDecimal(SQL_MyCommand.Parameters["@MinimumRate"].Value == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyCommand.Parameters["@MinimumRate"].Value);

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

        //public decimal Get_PP_MPricelist_Rate
        //   (
        //      int varJobEntryID,
        //      int varJobEntryReferenceID,
        //      int varProductID,
        //      int varCustomerID,
        //      int varParentPriceListID,
        //      int varPriceListID,
        //      int varQuantity,
        //      DateTime varTransactionDate
        //   )
        //{
        //    decimal varReturnValue = 0;
        //    int returnval = 0;
        //    try
        //    {
        //        SQL_MyCommand = new SqlCommand();
        //        SQL_MyCommand.CommandText = "select [dbo].[fn_get_PriceList_Rate](" + varJobEntryID + "," + varJobEntryReferenceID + "," + varProductID + "," + varCustomerID + "," + varParentPriceListID + "," + varPriceListID + "," + varQuantity + ",'" + varTransactionDate + "')";


        //        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
        //        {
        //            SQL_MyCommand.Connection.Open();
        //        }

        //        varReturnValue = Convert.ToDecimal(SQL_MyCommand.ExecuteScalar());
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnval = ex.Number;
        //        varReturnValue = 0;
        //    }
        //    catch
        //    {
        //        returnval = -1;
        //        varReturnValue = 0;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //    }
        //    return varReturnValue;
        //}

        public decimal Get_PP_MPricelist_Rate
           (
              int varJobEntryID,
              int varJobEntryReferenceID,
              int varProductID,
              int varCustomerID,
              int varParentPriceListID,
              int varPriceListID,
              int varQuantity,
              DateTime varTransactionDate,
              bool varIsReferenceCustomer
           )
        {
            decimal varReturnValue = 0;
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();

                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryID", varJobEntryID);
                SQL_MyCommand.Parameters.AddWithValue("@JobEntryReferenceID", varJobEntryReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentPriceListID", varParentPriceListID);

                SQL_MyCommand.Parameters.AddWithValue("@PriceListID", varPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@Quantity", varQuantity);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@IsReferenceCustomer", varIsReferenceCustomer);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select [dbo].[fn_get_PriceList_Rate](@JobEntryID,@JobEntryReferenceID,@ProductID,@CustomerID,@ParentPriceListID,@PriceListID,@Quantity,@TransactionDate,@IsReferenceCustomer)";
                //  SQL_MyCommand.CommandText = "select [dbo].[fn_Check_Common_FromDate_ToDate_Crash] (@SoftwareSubComponentID, @ParentModuleID, @FromDate, @ToDate, @ExcludeModuleID)";
                //  SQL_MyCommand.CommandText = "select [dbo].[fn_get_PriceList_Rate](" + varJobEntryID + "," + varJobEntryReferenceID + "," + varProductID + "," + varCustomerID + "," + varParentPriceListID + "," + varPriceListID + "," + varQuantity + ",'" + varTransactionDate + "')";

                varReturnValue = Convert.ToDecimal(SQL_MyCommand.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varReturnValue = 0;
            }
            catch
            {
                returnval = -1;
                varReturnValue = 0;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varReturnValue;
        }
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_SD_MPricelist_Valid_New
           (
               int varCustomerBranchID,
               int varSalesTypeID,
               int varSalesOrganizationID,
               int varDistributionChannelID,
               int varOrganizationUnitID,
               int varWarehouseID,
               int varParentPriceListID,
               int varPriceListID,
               DateTime varTransactionDate,
               byte varCurrencyID,
               int varItemID,
               int varUOMID,
               decimal varUnits,
               decimal varRate,
               byte varSituationID,
               out bool varIsValid,
               out int varValidPriceListID,
               out byte varOutPutSituationID,
               out decimal varMaximumRate,
               out decimal varMinimumRate)
        {
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_Check_SD_mpricelist_Valid";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesTypeID", varSalesTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesOrganizationID", varSalesOrganizationID);
                SQL_MyCommand.Parameters.AddWithValue("@DistributionChannelID", varDistributionChannelID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@WarehouseID", varWarehouseID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentPriceListID", varParentPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@PriceListID", varPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ItemID", varItemID);
                SQL_MyCommand.Parameters.AddWithValue("@UOMID", varUOMID);
                SQL_MyCommand.Parameters.AddWithValue("@Units", varUnits);
                SQL_MyCommand.Parameters.AddWithValue("@Rate", varRate);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@IsValid", SqlDbType.Bit));
                SQL_MyCommand.Parameters["@IsValid"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@ValidPriceListID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ValidPriceListID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutSituationID", SqlDbType.TinyInt));
                SQL_MyCommand.Parameters["@OutPutSituationID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@MaximumRate", SqlDbType.Money));
                SQL_MyCommand.Parameters["@MaximumRate"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@MinimumRate", SqlDbType.Money));
                SQL_MyCommand.Parameters["@MinimumRate"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
                varIsValid = Convert.ToBoolean(SQL_MyCommand.Parameters["@IsValid"].Value == DBNull.Value ? true : SQL_MyCommand.Parameters["@IsValid"].Value);
                varValidPriceListID = Convert.ToInt32(SQL_MyCommand.Parameters["@ValidPriceListID"].Value == DBNull.Value ? 0 : SQL_MyCommand.Parameters["@ValidPriceListID"].Value);
                varOutPutSituationID = Convert.ToByte(SQL_MyCommand.Parameters["@OutPutSituationID"].Value == DBNull.Value ? 0 : SQL_MyCommand.Parameters["@OutPutSituationID"].Value);
                varMaximumRate = Convert.ToDecimal(SQL_MyCommand.Parameters["@MaximumRate"].Value == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyCommand.Parameters["@MaximumRate"].Value);
                varMinimumRate = Convert.ToDecimal(SQL_MyCommand.Parameters["@MinimumRate"].Value == DBNull.Value ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyCommand.Parameters["@MinimumRate"].Value);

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

        public bool Check_SD_mpricelist_parent_Deactivated(int varParentPriceListID, int varPriceListID)
        {
            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State != ConnectionState.Open)
                    SQL_MyCommand.Connection.Open();

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_SD_mpricelist_parent_deactivate](" + varParentPriceListID + "," + varPriceListID + ")";

                return varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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

        //Start...Srinivas

        public int BulkInsert_PP_MPriceList
            (
                string varPriceListCode,
               string varProductCodeAndPrice,
                int varCreatedbyID,
                out int varBulkID ,
                int varPriceListTypeID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_BulkInsert_PP_mpricelist";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SelectedPriceListCode", varPriceListCode);
                SQL_MyCommand.Parameters.AddWithValue("@SelectedProductCodeAndPrice", varProductCodeAndPrice);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);


                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutBulkID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@OutBulkID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varBulkID = Convert.ToInt32(SQL_MyCommand.Parameters["@OutBulkID"].Value);

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
              
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varBulkID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varBulkID = 0;
                SQL_MyCommand.Transaction.Rollback();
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

        public int BulkDelete_PP_MPriceList
            (
                string varPriceListCode,
                string varProductCodeAndPrice,
                int varCreatedbyID,
                out int varBulkID,
                int varPriceListTypeID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_BulkDelete_PP_mpricelist";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SelectedPriceListCode", varPriceListCode);
                SQL_MyCommand.Parameters.AddWithValue("@SelectedProductCodeAndPrice", varProductCodeAndPrice);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutBulkID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@OutBulkID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varBulkID = Convert.ToInt32(SQL_MyCommand.Parameters["@OutBulkID"].Value);

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varBulkID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varBulkID = 0;
                SQL_MyCommand.Transaction.Rollback();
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

        public int BulkUpdate_PP_MPriceList
          (
              string varPriceListCode,
              string varProductCodeAndPrice,
              int varCreatedbyID,
              out int varBulkID,
                int varPriceListTypeID
          )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_BulkUpdate_PP_mpricelist";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SelectedPriceListCode", varPriceListCode);
                SQL_MyCommand.Parameters.AddWithValue("@SelectedProductCodeAndPrice", varProductCodeAndPrice);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutBulkID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@OutBulkID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varBulkID = Convert.ToInt32(SQL_MyCommand.Parameters["@OutBulkID"].Value);

                if (returnval == 0)
                {
                    SQL_MyCommand.Transaction.Commit();
                }
                else
                {
                    SQL_MyCommand.Transaction.Rollback();
                }
                //New Added Code//
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varBulkID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varBulkID = 0;
                SQL_MyCommand.Transaction.Rollback();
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

        public DataSet BulkErrorData_PP_MPriceList(           
            int varBulkID          
            )
        {

            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt1 = new DataSet();
                DataSet SQL_ReportDataSet_SubRpt2 = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_BulkErroLog_PP_mpricelist";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@BulkID", varBulkID);
                
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet, "usp_BulkErroLog_PP_mpricelist");

            }
            catch (Exception ex)
            {
                SQL_ReportDataSet = null;
                throw ex;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
                //  SQL_ReportDataSet = null;
            }
            return SQL_ReportDataSet;
        }
        //End...Srinivas


    }
}
