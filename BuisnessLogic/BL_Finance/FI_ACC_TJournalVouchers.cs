using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;
namespace BL_Finance
{
    public class FI_ACC_TJournalVouchers
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
             (System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginReferenceID,
                byte varLoginLanguageID,
                short varVoucherTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varParticulars,
                int varCreatedByID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                out string varJournalVoucherNo,
                out int varJournalvoucherID,
                out int varJournalvoucherReferenceID,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                int DocumentProcessID,
                string SourceEntry)
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_FI_acc_tjournalvoucher";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@VoucherNo", varVoucherNo);
                SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherDate", varJournalVoucherDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                SQL_MyCommand.Parameters.AddWithValue("@DocumentProcessID", DocumentProcessID);
                SQL_MyCommand.Parameters.AddWithValue("@SourceEntry", SourceEntry);

                //New Added Code//
                //Output Parameter
                //New Added Code//

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@journalvoucherNo", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@journalvoucherNo"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@journalvoucherID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@journalvoucherID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@journalvoucherReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@journalvoucherReferenceID"].Direction = ParameterDirection.Output;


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
                varJournalVoucherNo = SQL_MyCommand.Parameters["@journalvoucherNo"].Value.ToString();
                varJournalvoucherID = Convert.ToInt32(SQL_MyCommand.Parameters["@journalvoucherID"].Value);
                varJournalvoucherReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@journalvoucherReferenceID"].Value);
                //New Added Code//
                returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, varJournalvoucherReferenceID, varJournalvoucherID, varCreatedByID, varVoucherTypeSoftwareSubComponentID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyDataSet_CostCenterDetail_Information);

                if (returnval == 0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varVoucherTypeSoftwareSubComponentID, varJournalvoucherID, varJournalvoucherReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varJournalVoucherNo = "";
                varJournalvoucherID = 0;
                varJournalvoucherReferenceID = 0;
            }
            catch
            {
                returnval = -1;
                varJournalVoucherNo = "";
                varJournalvoucherID = 0;
                varJournalvoucherReferenceID = 0;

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
            (System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varJournalVoucherID,
                int varReferenceID,
                string varJournalVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varParticulars,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                short varVoucherTypeSoftwareSubComponentID,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
            int DocumentProcessID,
            string SourceEntry)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_FI_acc_tjournalvoucher";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherID", varJournalVoucherID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherNo", varJournalVoucherNo);
                SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherDate", varJournalVoucherDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);

                SQL_MyCommand.Parameters.AddWithValue("@DocumentProcessID", DocumentProcessID);
                SQL_MyCommand.Parameters.AddWithValue("@SourceEntry", SourceEntry);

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
                returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varReferenceID, varJournalVoucherID, varModifyByID, varVoucherTypeSoftwareSubComponentID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyDataSet_CostCenterDetail_Information);

                if (returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varVoucherTypeSoftwareSubComponentID, varJournalVoucherID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
            }
            catch
            {
                returnVal = -1;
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

        public int Delete
            (int varJournalVoucherID, int varReferenceID, int cmbVoucherType, int varLoginUserID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_FI_acc_tjournalvoucher";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherID", varJournalVoucherID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", cmbVoucherType);
                SQL_MyCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);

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
            }
            catch
            {
                returnval = -1;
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                int varJournalVoucherID,
                int varReferenceID,
                short varVoucherTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varJournalVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varParticulars,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                //usp_select_FI_acc_tjournalvoucher                
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_TJournalVoucher";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherID", varJournalVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherNo", varJournalVoucherNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherDate", varJournalVoucherDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particulars", varParticulars);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_QuickSearch
    (
        short varSoftwareSubcomponentID,
        byte varOrganizationLanguageID,
        byte varLoginLanguageid,
        byte varLoginRoleTypeID,
        int varLoginOrganizationUnitID,
        short varLoginUserID,
        int varJournalVoucherID,
        int varReferenceID,
        short varVoucherTypeSoftwareSubComponentID,
        int varNumberingsystemDetailID,
        string varJournalVoucherNo,
        DateTime varJournalVoucherDate,
        string varReferenceEntryNo,
        DateTime varReferenceEntryDate,
        string varParticulars,
        int varSupplierID,
        out DataSet returnDataSet,
        out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                //usp_select_FI_acc_tjournalvoucher                
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_TJournalVoucher_QuickSearch";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherID", varJournalVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherNo", varJournalVoucherNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherDate", varJournalVoucherDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SupplierID", varSupplierID);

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

        public DataSet Search_Detail_Information
           (System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
               byte varLoginLanguageid,
               int varLoginUserID,
               int varJournalVoucherDetailID,
               int varReferenceID,
               int JournalVoucherID,
               short varVoucherTypeSoftwareSubComponentID,
               int varFromCopy
           )
        {

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_tjournalvoucherdetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherDetailID", varJournalVoucherDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherID", JournalVoucherID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromCopy", varFromCopy);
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

        //Added by sudhir 
        public DataSet Get_PP_MCustomer_detail
   (
       System.Web.SessionState.HttpSessionState Session,
       int varGeneralLedgerAccountID,
       int varCompanyID,
       int varSituationID,
       int varOrganizationUnitID
   )
        {

            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "Usp_get_PP_MCustomer_detail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralLedgerAccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                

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

        //Sudhir 

        public int Save_Detail_Information
            (System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varReferenceID,
                int varJournalVoucherID,
                int varCreatedByID,
                short varVoucherTypeSoftwareSubComponentID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                DataSet SQL_MyDataSet_CostCenterDetail_Information
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int returnVal = 0;
            int varJournalVoucherDetailID = 0;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_acc_tjournalvoucherdetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JournalVoucherDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JournalVoucherID", varJournalVoucherID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        BL_General.Common_CostCenterDetail.RemoveCostCenter_Detail_Information(Session, varVoucherTypeSoftwareSubComponentID, varJournalVoucherID, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"]), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_acc_tjournalvoucherdetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JournalVoucherID", varJournalVoucherID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Hidden_Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Hidden_BaseAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentNumber"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PaymentModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentModeID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"]));
                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PartyNature", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyNature"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyNature"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceiptCategory", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PartyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocNo"]) == "" ? "" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MICRno", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MICRno"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankName"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo"]) == "" ? "" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsPDC", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsPDC"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate"]));
                        }


                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvNo1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo1"]) == "" ? "" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo1"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate1"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate1", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate1", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate1"]));
                        }

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@JournalVoucherDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@JournalVoucherDetailID"].Direction = ParameterDirection.Output;
                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        varJournalVoucherDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@JournalVoucherDetailID"].Value);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, varVoucherTypeSoftwareSubComponentID, varJournalVoucherID, varReferenceID, varJournalVoucherDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                        }
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_acc_tjournalvoucherdetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JournalVoucherDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Hidden_Amount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BaseAmount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Hidden_BaseAmount"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentNumber"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PaymentModeID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PaymentModeID"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@InstrumentDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["InstrumentDate"]));
                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MICRno", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MICRno"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BankName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BankName"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PartyNature", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyNature"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyNature"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReceiptCategory", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptCategory"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocSoftwareSubComponentID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocSoftwareSubComponentID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PartyID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PartyID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"].ToString() == "" ? "0" : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocReferenceID"].ToString()));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RefDocNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocNo"]) == "" ? "" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RefDocNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo"]) == "" ? "" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo"]));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate"]));
                        }
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsPDC", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsPDC"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvNo1", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo1"]) == "" ? "" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvNo1"]));
                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate1"].ToString() == DBNull.Value.ToString())
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate1", objLogin_Information.NullDate);
                        }
                        else
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate1", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate1"]));
                        }

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }
                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        varJournalVoucherDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JournalVoucherDetailID"]);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information(Session, varVoucherTypeSoftwareSubComponentID, varJournalVoucherID, varReferenceID, varJournalVoucherDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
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
            return returnVal;
        }


        public string Check_For_fi_acc_TVoucher(System.Web.SessionState.HttpSessionState Session, int varJournalVoucherID, int varReferenceID, int varSituationID, string varSupplierNo, int ReceiptCategory, int cmbVoucherType, int varJournalVoucherDetailID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            string varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_Check_For_fi_acc_TVoucher](" + varJournalVoucherID + "," + varReferenceID + "," + varSituationID + ",'" + varSupplierNo + "'," + ReceiptCategory + "," + cmbVoucherType + "," + varJournalVoucherDetailID + ")";
                return varRetValue = Convert.ToString(SQL_MyCommand.ExecuteScalar());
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







        #region JV Provistion



        public int FI_ACC_TJvprovision_Insert
            (System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               byte varLoginRoleTypeID,
               int varLoginOrganizationUnitID,
               int varLoginReferenceID,
               byte varLoginLanguageID,
               short varVoucherTypeSoftwareSubComponentID,
               int varNumberingsystemDetailID,
               string varVoucherNo,
               DateTime varJournalVoucherDate,
               string varReferenceEntryNo,
               DateTime varReferenceEntryDate,
               string varParticulars,
               int varCreatedByID,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               DataSet SQL_MyDataSet_Detail_Information,
               DateTime varReversalEntryDate,
               bool varchkReversalEntry,
               string varoldVoucherNo,
               bool varIsReversal,
               out string varJournalVoucherNo,
               out int varJVProvisionID,
               out int varJournalvoucherReferenceID,
               DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_FI_Acc_TJVProvision";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@VoucherNo", varVoucherNo);
                if(varchkReversalEntry==true)
                {
                    SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherDate", varReversalEntryDate);
                }
                else
                {
                    SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherDate", varJournalVoucherDate);
                }
               
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@IsReversalEntry", varIsReversal);

                SQL_MyCommand.Parameters.Add(new SqlParameter("@journalvoucherNo", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@journalvoucherNo"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JVProvisionID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@JVProvisionID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@JVProvisionReferenceID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@JVProvisionReferenceID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varJournalVoucherNo = SQL_MyCommand.Parameters["@journalvoucherNo"].Value.ToString();
                varJVProvisionID = Convert.ToInt32(SQL_MyCommand.Parameters["@JVProvisionID"].Value);
                varJournalvoucherReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@JVProvisionReferenceID"].Value);

                returnval = FI_ACC_TJVProvision_Save_Detail_Information(Session, varSoftwareSubComponentID, varJournalvoucherReferenceID, varJVProvisionID, varCreatedByID, 
                    varVoucherTypeSoftwareSubComponentID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyDataSet_CostCenterDetail_Information, varchkReversalEntry);

                if(returnval == 0 && varchkReversalEntry == true)
                {
                    
                    returnval = Update_fi_acc_TJVprovision_ReversalEntry(varJVProvisionID, varJournalvoucherReferenceID, varoldVoucherNo, SQL_MyTran);
  
                }
                if (returnval == 0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varVoucherTypeSoftwareSubComponentID, varJVProvisionID, varJournalvoucherReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
                varJournalVoucherNo = "";
                varJVProvisionID = 0;
                varJournalvoucherReferenceID = 0;
            }
            catch
            {
                returnval = -1;
                varJournalVoucherNo = "";
                varJVProvisionID = 0;
                varJournalvoucherReferenceID = 0;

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



        public int FI_ACC_TJvprovision_Update
           (System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               int varJVProvisionID,
               int varReferenceID,
               string varJournalVoucherNo,
               DateTime varJournalVoucherDate,
               string varReferenceEntryNo,
               DateTime varReferenceEntryDate,
               string varParticulars,
               int varModifyByID,
               bool varAutomaticNumberingSystem,
               short varVoucherTypeSoftwareSubComponentID,
               DataSet SQL_MyDataSet_Detail_Information,
               DataSet SQL_MyDataSet_CostCenterDetail_Information)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_FI_Acc_TJVProvision";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JVProvisionID", varJVProvisionID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherNo", varJournalVoucherNo);
                SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherDate", varJournalVoucherDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);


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

                returnVal = FI_ACC_TJVProvision_Save_Detail_Information(Session, varSoftwareSubComponentID, varReferenceID, varJVProvisionID, varModifyByID, varVoucherTypeSoftwareSubComponentID, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyDataSet_CostCenterDetail_Information,false);

                if (returnVal == 0)
                {
                    returnVal = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, varVoucherTypeSoftwareSubComponentID, varJVProvisionID, varReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnVal == 0)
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
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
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


        public int FI_ACC_TJvprovision_Delete(int varJVProvisionID, int varReferenceID, int cmbVoucherType)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_fi_acc_JVProvision";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@JVProvisionID", varJVProvisionID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@JVProvisionSoftwareSubComponentID", BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJVProvision);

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
            }
            catch
            {
                returnval = -1;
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
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TJvprovision_Search
            (
                short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                int JVProvisionID,
                int varReferenceID,
                short varVoucherTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varJournalVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varParticulars,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_Acc_TJVProvision";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JVProvisionID", JVProvisionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherNo", varJournalVoucherNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherDate", varJournalVoucherDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", 0);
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful FI_ACC_TJvprovision_QuickSearch
            (
                short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                short varLoginUserID,
                int JVProvisionID,
                int varReferenceID,
                short varVoucherTypeSoftwareSubComponentID,
                int varNumberingsystemDetailID,
                string varJournalVoucherNo,
                DateTime varJournalVoucherDate,
                string varReferenceEntryNo,
                DateTime varReferenceEntryDate,
                string varParticulars,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_Acc_TJVProvision";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JVProvisionID", JVProvisionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NumberingsystemDetailID", varNumberingsystemDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherNo", varJournalVoucherNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JournalVoucherDate", varJournalVoucherDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryNo", varReferenceEntryNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceEntryDate", varReferenceEntryDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", 1);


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

        public DataSet FI_ACC_TJvprovision_Search_Detail_Information
           (System.Web.SessionState.HttpSessionState Session,
               short varSoftwareSubComponentID,
               byte varOrganizationLanguageID,
               byte varLoginLanguageid,
               int varLoginUserID,
               int varJVProvisionDetailID,
               int varReferenceID,
               int JVProvisionID,
               short varVoucherTypeSoftwareSubComponentID,
               bool varFromCopy,
               int varFromCopyVoucherType
           )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_Acc_TJVProvisiondetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JVProvisionDetailID", varJVProvisionDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@JVProvisionID", JVProvisionID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromCopy", varFromCopy); 
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@varFromCopyVoucherType", varFromCopyVoucherType);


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


        //rupesh 29Oct2020
        public int Update_fi_acc_TJVprovision_ReversalEntry
            (
                int varJVProvisionID,
                int varJournalvoucherReferenceID,
                string varJournalVoucherNo,
                SqlTransaction SQL_MyTran
              )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_fi_acc_TJVprovision_ReversalEntry";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.Parameters.AddWithValue("@JVProvisionID", varJVProvisionID);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceID", varJournalvoucherReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@JournalVoucherNo", varJournalVoucherNo);
              
                SQL_MyCommand.Connection = SQL_MyTran.Connection;
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                
                SQL_MyCommand.ExecuteNonQuery();

             
              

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
        //rupesh end

        public int FI_ACC_TJVProvision_Save_Detail_Information
            (System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varReferenceID,
                int varJVProvisionID,
                int varCreatedByID,
                int varVoucherTypeSoftwareSubComponentID,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                DataSet SQL_MyDataSet_CostCenterDetail_Information,
                bool varchkReversalEntry
            )
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            int returnVal = 0;
            int varJVProvisionDetailID = 0;
            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {

                   
                    if (varchkReversalEntry == true)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_Acc_TJVProvisiondetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JVProvisionID", varJVProvisionID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                       
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceNo"]) == "" ? "" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceNo"]));
                        
                        int varDebitCreditID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitCreditID"]);
                        if (varDebitCreditID == 1)//credit
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", 2);
                                
                        }
                        else if (varDebitCreditID == 2)//debit
                        {
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", 1);
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"] = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]) * (-1);
                        }
                        
 
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccrualID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccrualID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Reversalentry", varchkReversalEntry);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OldRefDocSoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OldRefDocID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OldRefDocReferenceID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OldRefDocDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID"]));

                        //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate"].ToString() == DBNull.Value.ToString())
                        //{
                        //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate", objLogin_Information.NullDate);
                        //}
                        //else
                        //{
                        //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate"]));
                        //} 
                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@JVProvisionDetailID", SqlDbType.Int));
                        SQL_MyCommand_DetailInformation.Parameters["@JVProvisionDetailID"].Direction = ParameterDirection.Output;
                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        varJVProvisionDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@JVProvisionDetailID"].Value);

                        if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                        {
                            BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information_JVProvision(Session, varSoftwareSubComponentID, varJVProvisionID, varReferenceID, varJVProvisionDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitCreditID"]),
                                 Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]),
                                 Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccrualID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information, 
                                 i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection, varchkReversalEntry);
                        }
                    }
                    else
                    {
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitCreditID"]) == Convert.ToByte(BL_Common.Common.Enum_DebitCredit.Credit))
                        {
                            SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"] = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]) * (-1);
                            // SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseAmount"] = Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["BaseAmount"]) * (-1);
                        }


                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_Acc_TJVProvisiondetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JVProvisionDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JVProvisionID", varJVProvisionID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@VoucherTypeSoftwareSubComponentID", varVoucherTypeSoftwareSubComponentID);
                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                            BL_General.Common_CostCenterDetail.RemoveCostCenter_Detail_Information(Session, varSoftwareSubComponentID, varJVProvisionID, varReferenceID, Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID"]), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection);
                            //}
                        }
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_Acc_TJVProvisiondetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JVProvisionID", varJVProvisionID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]));

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceNo"]) == "" ? "" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceNo"]));
                            
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitCreditID"]));
                            

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccrualID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccrualID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Reversalentry", varchkReversalEntry);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OldRefDocSoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OldRefDocID", 0);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OldRefDocReferenceID", 0);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OldRefDocDetailID", 0);
                            //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate"].ToString() == DBNull.Value.ToString())
                            //{
                            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate", objLogin_Information.NullDate);
                            //}
                            //else
                            //{
                            //    SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SupplierInvDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SupplierInvDate"]));
                            //} 
                            SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@JVProvisionDetailID", SqlDbType.Int));
                            SQL_MyCommand_DetailInformation.Parameters["@JVProvisionDetailID"].Direction = ParameterDirection.Output;
                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                            varJVProvisionDetailID = Convert.ToInt32(SQL_MyCommand_DetailInformation.Parameters["@JVProvisionDetailID"].Value);

                            if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                            {
                                BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information_JVProvision(Session, varSoftwareSubComponentID, varJVProvisionID, varReferenceID, varJVProvisionDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitCreditID"]),
                                     Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]),
                                     Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccrualID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information,
                                     i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection, varchkReversalEntry);
                            }
                        }

                        //$$$ Check case for update
                        if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_Acc_TJVProvisiondetail";
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@JVProvisionDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@GeneralLedgerAccountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CurrencyID", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Amount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExchangeRate", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ReferenceNo", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceNo"]) == "" ? "" : Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReferenceNo"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreditDebitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitCreditID"]));
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AccrualID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccrualID"]));


                            //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }
                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                            varJVProvisionDetailID = Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["JVProvisionDetailID"]);

                            if (returnVal == 0 && SQL_MyDataSet_CostCenterDetail_Information != null)
                            {

                                BL_General.Common_CostCenterDetail.SaveCostCenter_Detail_Information_JVProvision(Session, varSoftwareSubComponentID, varJVProvisionID, varReferenceID, varJVProvisionDetailID, Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Amount"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DebitCreditID"]),
                                    Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExchangeRate"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CurrencyID"]),
                                    Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["AccrualID"]), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["GeneralLedgerAccountID"]), false, objLogin_Information.NullDate, objLogin_Information.NullDate, SQL_MyDataSet_CostCenterDetail_Information,
                                    i.ToString(), SQL_MyTran, SQL_MyCommand_DetailInformation.Connection, varchkReversalEntry);
                            }
                        }
                    }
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
            return returnVal;
        }


        #endregion





        public DataSet JV_Voucher_DashBoard(int varLoginOrganizationUnitID, int varMonth, int varYear)
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_fi_acc_TJV_Voucher_DashBoard";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Month", varMonth);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Year", varYear);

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





        #region MIS Mapping
        public int Save_MIS_Information(DataSet SQL_MyDataSet_Detail_Information, int varCreatedByID)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MISMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_ACC_MGeneralLedgerAccount_MISMapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MISMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MISMappingID"]));

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);


                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MISMappingID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_ACC_MGeneralLedgerAccount_MISMapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpenseledgerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpenseledgerID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayableledgerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayableledgerID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MISMappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_ACC_MGeneralLedgerAccount_MISMapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MISMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MISMappingID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ExpenseledgerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ExpenseledgerID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayableledgerID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayableledgerID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remarks", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);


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
            catch (Exception ex)
            {
                returnVal = -1;
            }
            return returnVal;
        }


        public DataSet Search_Detail_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            DataSet returnDataSet = new DataSet();

            try
            {

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();

                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_ACC_MGeneralLedgerAccount_MISMapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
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

        #endregion


        #region JV PROVISION REPORT
        public DataSet JV_Voucher_Report(int varGeneralledgeraccountID, DateTime varFromDate, DateTime varTodate,int TransactionTypeID)
        {
            DataSet returnDataSet = new DataSet();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_fi_acc_TJVProvision_Report";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GeneralLedgerAccountID", varGeneralledgeraccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varTodate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionTypeID", TransactionTypeID);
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
        #endregion


        public DataSet JV_Import(string varFileType, string varFilePath, int varLoginCompanyID, int chatofaccountID, int varOrganizationUnitID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet My_Return_DataSet = new DataSet();
            DataSet My_Excel_DataSet = new DataSet();
            DataTable My_Excel_DataTable;


            string varexcelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties=Excel 12.0;Persist Security Info=False";
            OleDbConnection conn = new OleDbConnection(varexcelConnectionString);
            try
            {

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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_VOUCHER_ImportData";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadDataSetName", My_Excel_DataSet.DataSetName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadTableName", My_Excel_DataSet.Tables[0].TableName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadxmlText", My_Excel_DataSet.GetXml());
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ChartofaccountID", chatofaccountID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);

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


        public string Get_JVProvision_Validation()
        {            
            string varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            try
            {                
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_JVProvision_Validation]()";
                return varRetValue = Convert.ToString(SQL_MyCommand.ExecuteScalar());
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

    }
}