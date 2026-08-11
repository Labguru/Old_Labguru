using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using RestSharp;

namespace BL_ProductionPlanning
{
    public class PP_MCustomer_Branch_Info
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                    short varSoftwareSubComponentID,
                    byte varLoginLanguageID,
                    int varCustomerID,
                    string varCode,
                    string varDescription,
                    bool varHeadOffice,
                    string varlegacy,
                    int varSalesAreaID,
                    string varContactPerson,
                    string varParticulars,
                    int varCreatedbyID,
                    int varModifyByID,
                     int varPayTermID,
                    int varGroupTCDID,
                    byte varOfficeCurrencyID,
                    int varParentPricelistID,
                    string varTechnicalSupportNo,
                    bool varIsUserMapping,
                    out string varBranchCode,
                    DataSet SQL_MyDataSet_Address_Information,
                    DataSet SQL_MyDataSet_Doctor_Information,
                    DataSet SQL_MyDataSet_User_Information,
                    string varCustomer,
                    int varWarrantyCardTypeID,
                    bool varIsBilling_Shiiping_address,
                    int varGSTStateID,
                    string varCustomerSupportNo,
                    string varCostCenter,
                    string varBusinessUnit,
                    string varHeartlandOfficeID,
                    string varHeartlandEmailID
            )
        {
            int returnval = 0;
            varBranchCode = "";
            int varCustomerBranchID = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_Mcustomer_branch_info";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@IsHeadOffice", varHeadOffice);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerAreaID", varSalesAreaID);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OfficeCurrencyID", varOfficeCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentPricelistID", varParentPricelistID);
                SQL_MyCommand.Parameters.AddWithValue("@TechnicalSupportNo", varTechnicalSupportNo);
                SQL_MyCommand.Parameters.AddWithValue("@Legacy", varlegacy);
                SQL_MyCommand.Parameters.AddWithValue("@IsUserMapping", varIsUserMapping);
                SQL_MyCommand.Parameters.AddWithValue("@WarrantyCardTypeID", varWarrantyCardTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@IsBilling_Shiiping_address", varIsBilling_Shiiping_address);
                SQL_MyCommand.Parameters.AddWithValue("@GSTStateID", varGSTStateID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerSupportNo", varCustomerSupportNo);
                SQL_MyCommand.Parameters.AddWithValue("@CostCenter", varCostCenter);
                SQL_MyCommand.Parameters.AddWithValue("@BusinessUnit", varBusinessUnit);
                SQL_MyCommand.Parameters.AddWithValue("@Heartland_OfficeID", varHeartlandOfficeID);
                SQL_MyCommand.Parameters.AddWithValue("@Heartland_EmailID", varHeartlandEmailID);
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.Parameters.Add(new SqlParameter("@BranchCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@BranchCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerBranchID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@CustomerBranchID"].Direction = ParameterDirection.Output;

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
                varBranchCode = SQL_MyCommand.Parameters["@BranchCode"].Value.ToString();
                varCustomerBranchID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerBranchID"].Value);
                if (returnval == 0)
                {
                    returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassDetailInformation(varSoftwareSubComponentID, varLoginLanguageID, varCustomerBranchID, 0, varModifyByID, SQL_MyDataSet_Address_Information, true, SQL_MyTran);
                    returnval = Save_PP_MCustomer_Branch_Doctor(varCustomerBranchID, varCreatedbyID, varModifyByID, SQL_MyDataSet_Doctor_Information, SQL_MyTran);
                    returnval = Save_PP_MCustomer_Branch_User(varCustomerID, varCustomerBranchID, varCreatedbyID, varModifyByID, SQL_MyDataSet_User_Information, SQL_MyTran, varCustomer);
                    returnval = UpdatePP_MCustomer_Branch_Info(varCustomerBranchID, SQL_MyTran);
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
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//

                returnval = ex.Number;
                //varcustomer_branch_infoCode = "";

            }
            catch
            {
                //New Added Code//
                SQL_MyCommand.Transaction.Rollback();
                //New Added Code//

                returnval = -1;
                //varcustomer_branch_infoCode = "";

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
        (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varCustomerID,
                int varCustomerBranchID,
                string varCode,
                string varDescription,
                bool varHeadOffice,
                string varlegacy,
                int varSalesAreaID,
                string varContactPerson,
                string varParticulars,
                int varModifyByID,
                int varPayTermID,
                int varGroupTCDID,
                byte varOfficeCurrencyID,
                int varParentPricelistID,
                string varTechnicalSupportNo,
                bool varIsUserMapping, bool varIsDeactivate,
                DataSet SQL_MyDataSet_Address_Information,
                DataSet SQL_MyDataSet_Doctor_Information,
                DataSet SQL_MyDataSet_User_Information,
                string varCustomer,
                int varWarrantyCardTypeID,
                bool varIsBilling_Shiiping_address,
                int varGSTStateID, string varCustomerSupportNo,
                string varCostCenter,
                string varBusinessUnit,
                string varHeartlandOfficeID,
                string varHeartlandEmailID
        )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_Mcustomer_branch_info";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@IsHeadOffice", varHeadOffice);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerAreaID", varSalesAreaID);
                SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", varContactPerson);
                SQL_MyCommand.Parameters.AddWithValue("@Particulars", varParticulars);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@OfficeCurrencyID", varOfficeCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentPricelistID", varParentPricelistID);
                SQL_MyCommand.Parameters.AddWithValue("@TechnicalSupportNo", varTechnicalSupportNo);
                SQL_MyCommand.Parameters.AddWithValue("@Legacy", varlegacy);
                SQL_MyCommand.Parameters.AddWithValue("@IsUserMapping", varIsUserMapping);
                SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", varIsDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@WarrantyCardTypeID", varWarrantyCardTypeID);

                SQL_MyCommand.Parameters.AddWithValue("@IsBilling_Shiiping_address", varIsBilling_Shiiping_address);
                SQL_MyCommand.Parameters.AddWithValue("@GSTStateID", varGSTStateID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerSupportNo", varCustomerSupportNo);
                SQL_MyCommand.Parameters.AddWithValue("@CostCenter", varCostCenter);
                SQL_MyCommand.Parameters.AddWithValue("@BusinessUnit", varBusinessUnit);
                SQL_MyCommand.Parameters.AddWithValue("@Heartland_OfficeID", varHeartlandOfficeID);
                SQL_MyCommand.Parameters.AddWithValue("@Heartland_EmailID", varHeartlandEmailID);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.ExecuteNonQuery();
                //New Added Code//                

                if (returnVal == 0)
                {
                    returnVal = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassDetailInformation(varSoftwareSubComponentID, varLoginLanguageID, varCustomerBranchID, 0, varModifyByID, SQL_MyDataSet_Address_Information, true, SQL_MyTran);
                    returnVal = Save_PP_MCustomer_Branch_Doctor(varCustomerBranchID, varModifyByID, varModifyByID, SQL_MyDataSet_Doctor_Information, SQL_MyTran);
                    returnVal = Save_PP_MCustomer_Branch_User(varCustomerID, varCustomerBranchID, varModifyByID, varModifyByID, SQL_MyDataSet_User_Information, SQL_MyTran, varCustomer);
                    returnVal = UpdatePP_MCustomer_Branch_Info(varCustomerBranchID, SQL_MyTran);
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
            (int varCustomerID,
                int varCustomerBranchID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_Mcustomer_branch_info";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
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
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCustomerID,
                int varCustomerBranchID,
                string varCode,
                string varDescription,

                int varCustomerAreaID,
                bool varShowParentCustomerBranchOnly,
                int varParentCustomerID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            returnDataSet = new DataSet();

            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_Mcustomer_branch_info";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerAreaID", varCustomerAreaID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowOnlyParentBranchCustomer", varShowParentCustomerBranchOnly);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentCustomerID", varParentCustomerID);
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

        public static int Save_PP_MCustomer_Branch_Doctor
           (int varCustomerBranchID,
            int varCreatedbyID,
            int varModifyByID,
            //out string varDoctorCode,
            //out int varDoctorID,
            DataSet SQL_MyDataSet_DetailInformation,
            SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_DetailInformation.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 

                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DoctorID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MCustomer_Branch_Doctor";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DoctorID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DoctorID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DoctorID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomer_Branch_Doctor";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Description"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MobileNo", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["MobileNo"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmailID", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EmailID"].ToString());
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QueryNotAllowed", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["QueryNotAllowed"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpNotClear", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ImpNotClear"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Margin", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Margin"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OcclusalClearance", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["OcclusalClearance"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImplantPartsNeeded", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ImplantPartsNeeded"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PathOfInsertionUndercut", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["PathOfInsertionUndercut"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Shade", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Shade"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StumpShade", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["StumpShade"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RedoReason", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["RedoReason"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PhotosRequired", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["PhotosRequired"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConfirmPrep", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ConfirmPrep"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConfirmBiteReg", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ConfirmBiteReg"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BiteRegNeeded", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["BiteRegNeeded"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignedCustomerNo", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AssignedCustomerNo"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsImportant", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["IsImportant"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LicenseNumber", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["LicenseNumber"].ToString());

                        //Output Parameter
                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@DoctorCode", SqlDbType.NVarChar, 20));
                        SQL_MyCommand_DetailInformation.Parameters["@DoctorCode"].Direction = ParameterDirection.Output;

                        SQL_MyCommand_DetailInformation.Parameters.Add(new SqlParameter("@DoctorID", SqlDbType.Int, 15));
                        SQL_MyCommand_DetailInformation.Parameters["@DoctorID"].Direction = ParameterDirection.Output;
                        //out put parameteer ..

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DoctorID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MCustomer_Branch_Doctor";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@DoctorID", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["DoctorID"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Description", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Description"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MobileNo", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["MobileNo"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@EmailID", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["EmailID"].ToString());
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@QueryNotAllowed", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["QueryNotAllowed"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImpNotClear", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ImpNotClear"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Margin", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Margin"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OcclusalClearance", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["OcclusalClearance"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ImplantPartsNeeded", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ImplantPartsNeeded"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PathOfInsertionUndercut", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["PathOfInsertionUndercut"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Shade", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Shade"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@StumpShade", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["StumpShade"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RedoReason", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["RedoReason"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PhotosRequired", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["PhotosRequired"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConfirmPrep", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ConfirmPrep"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ConfirmBiteReg", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["ConfirmBiteReg"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BiteRegNeeded", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["BiteRegNeeded"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@AssignedCustomerNo", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["AssignedCustomerNo"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsImportant", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["IsImportant"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LicenseNumber", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["LicenseNumber"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Deactivated", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Deactivated"].ToString());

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

        public static int Save_PP_MCustomer_Branch_User
           (int varCustomerID,
            int varCustomerBranchID,
            int varCreatedbyID,
            int varModifyByID,
            DataSet SQL_MyDataSet_DetailInformation,
            SqlTransaction SQL_MyTran,
            string varCustomer)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;

            try
            {

                for (int i = 0; i < SQL_MyDataSet_DetailInformation.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 

                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["MappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MCustomer_Branch_User_Mapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["MappingID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", varCustomerBranchID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //  if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                        {
                            try
                            {

                                DataSet ds = new DataSet();
                                ds = new BL_Common.Form_Common_Method().CommoteChat_Activity(Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["UserID"]), varCustomerBranchID,4);

                                string TransactionNumber = "", Code = "";

                                var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Mobile/Cometchat_RemoveMember");

                                for (int k = 0; k < ds.Tables[0].Rows.Count; k++)
                                {
                                    TransactionNumber = ds.Tables[0].Rows[k]["TransactionNumber"].ToString();
                                    Code = ds.Tables[0].Rows[k]["Code"].ToString();

                                    client.Timeout = -1;
                                    var request = new RestRequest(Method.POST);
                                    request.AlwaysMultipartFormData = true;
                                    request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + TransactionNumber + "\",\"Code\":\"" + Code + "\"}");
                                    IRestResponse response = client.Execute(request);
                                    Console.WriteLine(response.Content);
                                }

                            }
                            catch
                            {

                            }
                        }
                    }

                    //$$$ Check case for insert 
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["MappingID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MCustomer_Branch_User_Mapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["UserID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();

                        // if (Convert.ToBoolean(ConfigurationManager.AppSettings["FireBaseApplicable"]) == true)
                        if (Convert.ToBoolean(ConfigurationManager.AppSettings["Chat_21Applicable"]) == true)
                        {
                            try
                            {

                                DataSet ds = new DataSet();
                                ds = new BL_Common.Form_Common_Method().CommoteChat_Activity(Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["UserID"]), varCustomerBranchID,4);

                                string TransactionNumber = "", Code = "";

                                var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Mobile/Cometchat_AddMember");

                                for (int k = 0; k < ds.Tables[0].Rows.Count; k++)
                                {
                                    TransactionNumber = ds.Tables[0].Rows[k]["TransactionNumber"].ToString();
                                    Code = ds.Tables[0].Rows[k]["Code"].ToString();

                                    client.Timeout = -1;
                                    var request = new RestRequest(Method.POST);
                                    request.AlwaysMultipartFormData = true;
                                    request.AddParameter("Cometchat", "{\"TransactionNumber\":\"" + TransactionNumber + "\",\"Code\":\"" + Code + "\"}");
                                    IRestResponse response = client.Execute(request);
                                    Console.WriteLine(response.Content);
                                }

                            }
                            catch
                            {

                            }
                        }
                    }
                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["MappingID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MCustomer_Branch_User_Mapping";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MappingID", SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["MappingID"].ToString());
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerID", varCustomerID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", Convert.ToInt32(SQL_MyDataSet_DetailInformation.Tables[0].Rows[i]["UserID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varModifyByID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Customer_Branch_Doctor_Information
         (short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageid,
             int varDoctorID,
             int varCustomerID,
             int varCustomerBranchID,
             string varCode,
             string varDescription,
             bool varForQuickSearch,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter)
        {
            returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_Branch_Doctor";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

        }
        //------------ Milind Bane Start -------------------------------------------------------------------------
        
        public DataSet PP_Mcustomer_Branch_Info_AI(int CustomerBranchId,int CustomerId)
        {
            DataSet returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_Mcustomer_Branch_Info_AI";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchId", CustomerBranchId);                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", CustomerId);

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

        public DataSet PP_Mcustomer_Doctor_Info_AI(int CustomerBranchId, int CustomerId,int DoctorId)
        {
            DataSet returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_MCustomer_Branch_Doctor_AI";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchId", CustomerBranchId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", CustomerId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DoctorId", DoctorId);
                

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



        public int Update_PP_Mcustomer_Doctor_Info_AI
         (string varQualification,
            string varYearOfExperience,
            string varSpeciality,
            string varOtherTreatmentArea,
            string varEducation,
            string varPastExperience,
            string varLanguageSpoken,
            string varProfessionalMembership,
            string varRegistratorNo,
            int varLoginuserID,
            int varCustomerBranchId,
            int varCustomerId,
            int varDoctorID)
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_Branch_Doctor_AI";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@Qualification", varQualification);
                SQL_MyCommand.Parameters.AddWithValue("@YearOfExperience", varYearOfExperience);
                SQL_MyCommand.Parameters.AddWithValue("@Speciality", varSpeciality);
                SQL_MyCommand.Parameters.AddWithValue("@OtherTreatmentArea", varOtherTreatmentArea);
                SQL_MyCommand.Parameters.AddWithValue("@Education", varEducation);
                SQL_MyCommand.Parameters.AddWithValue("@PastExperience", varPastExperience);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageSpoken", varLanguageSpoken);
                SQL_MyCommand.Parameters.AddWithValue("@ProfessionalMembership", varProfessionalMembership);
                SQL_MyCommand.Parameters.AddWithValue("@RegistratorNo", varRegistratorNo);
                SQL_MyCommand.Parameters.AddWithValue("@LoginuserID", varLoginuserID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerBranchId", varCustomerBranchId);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerId", varCustomerId);
                SQL_MyCommand.Parameters.AddWithValue("@DoctorID", varDoctorID);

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
        //-------------Milind Bane End ----------------------------------------------------------------------------

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Customer_Branch_User_Information
         (short varSoftwareSubComponentID,
             byte varOrganizationLanguageID,
             byte varLoginLanguageid,
             int varUserID,
             int varCustomerID,
             int varCustomerBranchID,
             string varCode,
             string varDescription,
             bool varForQuickSearch,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter)
        {
            returnDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_Branch_User_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UserID", varUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerBranchID", varCustomerBranchID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }

        }

        public bool Check_For_HeadOffice_Exists
            (
               int varCustomerID,
               int varBranchID
            )
        {
            bool varReturnValue = true;
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "select [dbo].fn_PP_MCustomer_Branch_Info_HeadOffice_Exists(" + varCustomerID + "," + varBranchID + ")";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                varReturnValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varReturnValue = false;
            }
            catch
            {
                returnval = -1;
                varReturnValue = false;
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

        public bool Check_For_Pricelist_Exists
     (
        int varCustomerID,
        int varPricelistID
     )
        {
            bool varReturnValue = true;
            int returnval = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "select [dbo].fn_PP_MCustomer_Branch_Info_Pricelist_Exists(" + varCustomerID + "," + varPricelistID + ")";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                varReturnValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varReturnValue = false;
            }
            catch
            {
                returnval = -1;
                varReturnValue = false;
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

        //Neha
        public bool Check_JobEntryExist
            (
                int varBranchID,
                //string varDoctorName,
                int varDoctorID,
                int varSituationID//vivek
            )
        {

            bool varRetValue = false;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.CommandText = "select [dbo].[fn_check_JobEntryExist] (" + varBranchID + ",'" + varDoctorID + "','" + varSituationID + "')";

                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            }
            catch (Exception)
            {
                varRetValue = false;
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return varRetValue;

        }



        public static int UpdatePP_MCustomer_Branch_Info
          (int varCustomerBranchID,
           SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;
            SqlCommand SQL_MyCommand_DetailInformation;
            try
            {
                SQL_MyCommand_DetailInformation = new SqlCommand();
                SQL_MyCommand_DetailInformation.CommandText = "usp_UpdatePP_MCustomer_Branch_Info";
                SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@BranchID", varCustomerBranchID);

                SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand_DetailInformation.Connection.Open();
                }

                SQL_MyCommand_DetailInformation.ExecuteNonQuery();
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

    }
}
