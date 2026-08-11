using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_TBulkInvoice
    {
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlCommand SQL_MyCommand_Detail_Information;
        SqlTransaction SQL_MyTran; //Grid New Code 
        DataSet SQL_ReportDataSet;
        //SqlCommand SQL_MyCommand;

        public DataSet Search_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varLoginWarehouseID,
                int varLoginReferenceID,
                DateTime varTransactionDate,
                int varCustomerAreaID,
                int varCustomerID,
                DateTime varFromDate,
                DateTime varToDate,
                DataSet varxmltext, string varMultiCity, bool varIs3Shape, int varParentCust,bool chkExludePendingCase
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_TCustomerInvoice_Bulk";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginWarehouseID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerAreaID", varCustomerAreaID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@MultiCity", varMultiCity);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Is3Shape", varIs3Shape);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentCustomerID", varParentCust);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@chkExludePendingCase", chkExludePendingCase);
                if (varxmltext == null)
                {
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", "");
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", "");
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", "");
                }
                else
                {
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", varxmltext.GetXml());
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varxmltext.DataSetName);
                    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varxmltext.Tables[1].TableName);
                }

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

        public DataSet Search_Detail_Information_FC
            (
                DateTime varTransactionDate,
                int varLoginOrganizationUnitID,
                int varLoginCompanyID,
                int varLoginReferenceID,
                int varSituationID,
                DataSet varxmltext
            )
        {
            DataSet returnDataSet = new DataSet();
            

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "USP_Insert_CDI_FinanceCharge_Bulk";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
      
                //if (varxmltext == null)
                //{
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", "");
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", "");
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", "");
                //}
                //else
                //{
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", varxmltext.GetXml());
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varxmltext.DataSetName);
                //    SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varxmltext.Tables[1].TableName);
                //}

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

        public DataSet Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                string varPreFix,
                string varSufFix,
                int varStartingFrom,
                DateTime varTransactionDate,
              int varNumberingSystemID,
                string varDataBaseName,
                string varTableName,
                DataSet XML_PP_MSearchScanDocumentDetail,
                byte varCompanyNatureID,
                out int returnval,
                bool Is3Shape,
                 DateTime varEntryDate,
                 bool IsPatientwise
             )
        {
            DataSet returnDataSet = new DataSet();
            returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                //  SQL_MyCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                if (!IsPatientwise)
                {
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_insert_PP_TCustomerInvoice_Bulk";
                }
                else
                {
                    SQL_MyDataAdapter.SelectCommand.CommandText = "usp_insert_PP_TCustomerInvoice_Patientwise_Bulk";
                }
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PreFix", varPreFix);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SufFix", varSufFix);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StartingFrom", varStartingFrom);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DataSetName", varDataBaseName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TableName", varTableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingSystemID", varNumberingSystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", (XML_PP_MSearchScanDocumentDetail == null ? "" : XML_PP_MSearchScanDocumentDetail.GetXml()));
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyNatureID", varCompanyNatureID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", objLogin_Information.LoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Is3Shape", Is3Shape);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);//chkExludePendingCase


                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyDataAdapter.SelectCommand.Connection.BeginTransaction();
                SQL_MyDataAdapter.SelectCommand.Transaction = SQL_MyTran;

                //SQL_MyCommand.ExecuteNonQuery();
                SQL_MyDataAdapter.Fill(returnDataSet);

                SQL_MyDataAdapter.SelectCommand.Transaction.Commit();

            }
            catch (SqlException ex)
            {

                SQL_MyDataAdapter.SelectCommand.Transaction.Rollback();
                returnDataSet = null;
                returnval = ex.Number;
            }
            catch
            {
                returnDataSet = null;
                returnval = -1;
                SQL_MyDataAdapter.SelectCommand.Transaction.Rollback();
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

        public int InsertCDI
            (
                System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                DateTime varTransactionDate,
                int varLoginReferenceID,
                int varLoginCompanyID,
                DataSet SQL_MyDataSet_Detail_Information,
                out int returnval
             )
        {
            
            DataSet returnDataSet = new DataSet();
            returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CUstomerID"]) != 0) && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                    {

                        try
                        {
                                SqlCommand SQL_MyCommand = new SqlCommand();
                                SQL_MyCommand.CommandText = "USp_Insert_CDI_FinanceCharge";
                                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CUstomerID"]));
                                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                                SQL_MyCommand.Parameters.AddWithValue("@TransactionDate", varTransactionDate);
                                SQL_MyCommand.Parameters.AddWithValue("@PreviousBalance", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PreviousBalance"]));
                                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                                SQL_MyCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);

                                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                                {
                                    SQL_MyCommand.Connection.Open();
                                }
                                SQL_MyCommand.ExecuteNonQuery();
                        }
                        catch (SqlException ex)
                        {
                            returnval = ex.Number;
                            throw;
                        }
                       
                    }
                }
                
            return returnval;
        }

        public DataSet Insert_New
           (
               System.Web.SessionState.HttpSessionState Session,
                int varOrganizationUnitID,
                DateTime varTransactionDate,
                int varCustomerAreaID,
                DateTime varFromDate,
                DateTime varToDate,
                int varCustomerID,
                bool varIs3Shape,
                int varParentCustomerID,
                int varNumberingsystemDetailID
                
            )
        {
            DataSet returnDataSet = new DataSet();
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                //  SQL_MyCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_insert_PP_TCustomerInvoice_Bulk_2020";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iLoginOrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iLoginUserID", objLogin_Information.LoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iLoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iTransactionDate", varTransactionDate);


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iCustomerAreaID", varCustomerAreaID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iFromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iCustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iIs3Shape", varIs3Shape);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iParentCustomerID", varParentCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@iNumberingsystemDetailID", varNumberingsystemDetailID);

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyDataAdapter.SelectCommand.Connection.BeginTransaction();
                SQL_MyDataAdapter.SelectCommand.Transaction = SQL_MyTran;

                //SQL_MyCommand.ExecuteNonQuery();
                SQL_MyDataAdapter.Fill(returnDataSet);

                SQL_MyDataAdapter.SelectCommand.Transaction.Commit();

            }
            catch (SqlException ex)
            {

                SQL_MyDataAdapter.SelectCommand.Transaction.Rollback();
                returnDataSet = null;
                returnval = ex.Number;
            }
            catch
            {
                returnDataSet = null;
                returnval = -1;
                SQL_MyDataAdapter.SelectCommand.Transaction.Rollback();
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
        public DataSet Get_InvalidJobEntry_Detail_Information(int varOUID, DateTime varFromDate, DateTime varToDate, int varParentCustomerID)////VivEk
        {
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_ReportDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "USP_SELECT_INVALIDJOBENTRY_BRFOREINVOICE";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentCustomerID", varParentCustomerID);
                SQL_MyDataAdapter.Fill(SQL_ReportDataSet);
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
            }
            return SQL_ReportDataSet;
        }
    }
}
