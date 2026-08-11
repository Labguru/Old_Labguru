using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using BL_Common;
using System.Data.OleDb;

namespace BL_ProductionPlanning
{
    public class PP_MCustomer
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
               (short varSoftwareSubComponentID,
                byte varLoginLanguageID,
                int varCustomerAccountDefinationID,
                int varCustomerGroupID,
                int varProspectID,
                string varCode,
                string varDescription,
                byte varCustomerLanguageID,
                bool varIsPrimary,
                int varParentCustomerID,
                bool varIsGroupCustomer,
                int varCompanyID,
                int varDownloadInformationID,
                int varCustomerCreditID,
                int varCustomerAreaID,
                bool varOverruleCreditCheck,
                string varOverruleReason,
                DateTime varCustomerWinDate,
                int varTeethNumberingSystemID,
                bool varQualityWise,
                int varQualityFeedBackID,
                int varPreferenceFeedBackID,
                int varPayTermID,
                int varCustomerStatementNoteID,
                byte varCurrencyID,
                int varGroupTCDID,
                byte varUploadScanDocBasedOnID,
                int varEmergencyGroupTCDID,
                int varProductID,
                int varParentPriceListID,
                bool varPrintDeliveryChallan,
                string varShippingDetails,
                string varRemark,
                string varCompanyName,
                string varEmailID,
                int varCreatedbyID,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                decimal varNoOfShipments,
                decimal varRatePerShipment,
                int varCustomerContactProfileID,
                bool varRateFix,
                int varShipmentRateSheetID,
                bool varShippingChargeApply,
                bool varConvenienceFeeApply,
                decimal varConvenienceFee,
                byte varConvenienceFeeCriteria,
                byte varNatureOfBusinessID,
                int varShipmentTypeID,
                bool varBlockDelivery,
                int varBDEID,
                int varSourceID,
                int varEventID,
                string varReference,
                decimal varRating,
                int varDeliveryZone,
                DateTime varPreferCallingTime,
                bool varBlockCSI,
                int varReferencePriceListID,
                int varCategoryID,
                int varPaymentCategoryID,
                out string varCustomerCode,
                out int varCustomerID,
                CUSTOMEROTHERINFO customerotherinfo, bool varPOD,
               out string varerrMsg,
               int GroupCustomerID
            ,int varDefaultOUId
            ,bool IsTransferFlag
            ,string DatabaseName
            ,int ComapnyOUID,
            int varSalesParentPriceListID,
            int varSalesZoneID,
            bool varIsBilling_Shiiping_address,
            int varGSTStateID,
            string varCustType
            )
        {
            int returnval = 0;
            varerrMsg = "";
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerAccountDefinationID", varCustomerAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ProspectID", varProspectID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerLanguageID", varCustomerLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@IsPrimary", varIsPrimary);
                SQL_MyCommand.Parameters.AddWithValue("@ParentCustomerID", varParentCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@IsGroupCustomer", varIsGroupCustomer);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@DownloadInformationID", varDownloadInformationID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerCreditID", varCustomerCreditID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerAreaID", varCustomerAreaID);
                SQL_MyCommand.Parameters.AddWithValue("@OverruleCreditCheck", varOverruleCreditCheck);
                SQL_MyCommand.Parameters.AddWithValue("@OverruleReason", varOverruleReason);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerWinDate", varCustomerWinDate);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumberingSystemID", varTeethNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@QualityWise", varQualityWise);
                SQL_MyCommand.Parameters.AddWithValue("@QualityFeedBackID", varQualityFeedBackID);
                SQL_MyCommand.Parameters.AddWithValue("@PreferenceFeedBackID", varPreferenceFeedBackID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerStatementNoteID", varCustomerStatementNoteID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@UploadScanDocBasedOnID", varUploadScanDocBasedOnID);
                SQL_MyCommand.Parameters.AddWithValue("@EmergencyGroupTCDID", varEmergencyGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentPriceListID", varParentPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@PrintDeliveryChallan", varPrintDeliveryChallan);
                SQL_MyCommand.Parameters.AddWithValue("@ShippingDetails", varShippingDetails);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyName", varCompanyName);
                SQL_MyCommand.Parameters.AddWithValue("@EmailIDForQualityFeedBack", varEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfShipments", varNoOfShipments);
                SQL_MyCommand.Parameters.AddWithValue("@RatePerShipment", varRatePerShipment);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerContactProfileID", varCustomerContactProfileID);

                SQL_MyCommand.Parameters.AddWithValue("@RateFix", varRateFix);
                SQL_MyCommand.Parameters.AddWithValue("@ShipmentRateSheetID", varShipmentRateSheetID);

                SQL_MyCommand.Parameters.AddWithValue("@ShippingChargeApply", varShippingChargeApply);
                SQL_MyCommand.Parameters.AddWithValue("@ConvenienceFeeApply", varConvenienceFeeApply);
                SQL_MyCommand.Parameters.AddWithValue("@ConvenienceFee", varConvenienceFee);
                SQL_MyCommand.Parameters.AddWithValue("@ConvenienceFeeCriteria", varConvenienceFeeCriteria);
                SQL_MyCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyCommand.Parameters.AddWithValue("@ShipmentTypeID", varShipmentTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@BlockDelivery", varBlockDelivery);
                SQL_MyCommand.Parameters.AddWithValue("@BDEID", varBDEID);
                SQL_MyCommand.Parameters.AddWithValue("@SourceID", varSourceID);
                SQL_MyCommand.Parameters.AddWithValue("@EventID", varEventID);
                SQL_MyCommand.Parameters.AddWithValue("@Reference", varReference);
                SQL_MyCommand.Parameters.AddWithValue("@Rating", varRating);
                SQL_MyCommand.Parameters.AddWithValue("@DeliveryZoneID", varDeliveryZone);
                SQL_MyCommand.Parameters.AddWithValue("@PrefereCallingTime", varPreferCallingTime);
                SQL_MyCommand.Parameters.AddWithValue("@BlockCSI", varBlockCSI);
                SQL_MyCommand.Parameters.AddWithValue("@ReferencePriceListID", varReferencePriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@CategoryID", varCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentCategoryID", varPaymentCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@IsPODPrint", varPOD);
                SQL_MyCommand.Parameters.AddWithValue("@CustomizedPriceList", customerotherinfo.CustomizedPriceList);
                SQL_MyCommand.Parameters.AddWithValue("@GroupCustomerID", GroupCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyOUID", ComapnyOUID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerType", varCustType);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@CustomerCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@CustomerID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@CustomerID"].Direction = ParameterDirection.Output;

                if (!IsTransferFlag)
                {
                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                }
                else if(IsTransferFlag)
                {
                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionStringTransfer);
                }

                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varCustomerCode = SQL_MyCommand.Parameters["@CustomerCode"].Value.ToString();
                varCustomerID = Convert.ToInt32(SQL_MyCommand.Parameters["@CustomerID"].Value);


                if (returnval == 0)
                {
                    customerotherinfo.CustomerID = varCustomerID;
                    varerrMsg = CustomerOtherInfo(customerotherinfo, varCurrencyID, SQL_MyTran, varDefaultOUId,IsTransferFlag,DatabaseName, varSalesParentPriceListID, varSalesZoneID, varIsBilling_Shiiping_address, varGSTStateID); 

                }

                if (returnval == 0 && varerrMsg == "")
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
                varCustomerCode = "";
                varCustomerID = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varCustomerCode = "";
                varCustomerID = -1;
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
            short varSoftwareSubComponentID,
            byte varLoginLanguageID,
            int varCustomerID,
            int varCustomerAccountDefinationID,
            int varCustomerGroupID,
            string varCode,
            string varDescription,
            byte varCustomerLanguageID,
            bool varIsPrimary,
            int varParentCustomerID,
            bool varIsGroupCustomer,
            int varCompanyID,
            int varDownloadInformationID,
            int varCustomerCreditID,
            int varCustomerAreaID,
            bool varOverruleCreditCheck,
            string varOverruleReason,
            DateTime varCustomerWinDate,
            int varTeethNumberingSystemID,
            bool varQualityWise,
            int varQualityFeedBackID,
            int varPreferenceFeedBackID,
            int varPayTermID,
            int varCustomerStatementNoteID,
            byte varCurrencyID,
            int varGroupTCDID,
            byte varUploadScanDocBasedOnID,
            int varEmergencyGroupTCDID,
            int varProductID,
            int varParentPriceListID,
            bool varPrintDeliveryChallan,
            string varShippingDetails,
            string varRemark,
            string varCompanyName,
            string varEmailID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            decimal varNoOfShipments,
            decimal varRatePerShipment,
            int varCustomerContactProfileID,
            bool varRateFix,
            int varShipmentRateSheetID,
            bool varShippingChargeApply,
            bool varConvenienceFeeApply,
            decimal varConvenienceFee,
            byte varConvenienceFeeCriteria,
            byte varNatureOfBusinessID,
            int varShipmentTypeID,
            bool varBlockDelivery,
            int varBDID,
            int varSourceID,
            int varEventID,
            string varReference,
            decimal varRating, int varDeliveryZone, DateTime varPreferCallingTime,
            bool varBlockCSI,
            int varReferencePriceListID,
             int varCategoryID,
            int varPaymentCategoryID, bool varPOD, bool varchkcustomizedPricelist,
            int GroupCustomerID,
             string varCustomerEmailID,
            string varCustomerMobileNo,
            int CompanyOUID,
            string varCustType
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MCustomer";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerAccountDefinationID", varCustomerAccountDefinationID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerLanguageID", varCustomerLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@IsPrimary", varIsPrimary);
                SQL_MyCommand.Parameters.AddWithValue("@ParentCustomerID", varParentCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@IsGroupCustomer", varIsGroupCustomer);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@DownloadInformationID", varDownloadInformationID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerCreditID", varCustomerCreditID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerAreaID", varCustomerAreaID);
                SQL_MyCommand.Parameters.AddWithValue("@OverruleCreditCheck", varOverruleCreditCheck);
                SQL_MyCommand.Parameters.AddWithValue("@OverruleReason", varOverruleReason);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerWinDate", varCustomerWinDate);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumberingSystemID", varTeethNumberingSystemID);
                SQL_MyCommand.Parameters.AddWithValue("@QualityWise", varQualityWise);
                SQL_MyCommand.Parameters.AddWithValue("@QualityFeedBackID", varQualityFeedBackID);
                SQL_MyCommand.Parameters.AddWithValue("@PreferenceFeedBackID", varPreferenceFeedBackID);
                SQL_MyCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerStatementNoteID", varCustomerStatementNoteID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@UploadScanDocBasedOnID", varUploadScanDocBasedOnID);
                SQL_MyCommand.Parameters.AddWithValue("@EmergencyGroupTCDID", varEmergencyGroupTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentPriceListID", varParentPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@PrintDeliveryChallan", varPrintDeliveryChallan);
                SQL_MyCommand.Parameters.AddWithValue("@ShippingDetails", varShippingDetails);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyName", varCompanyName);
                SQL_MyCommand.Parameters.AddWithValue("@EmailIDForQualityFeedBack", varEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@NoOfShipments", varNoOfShipments);
                SQL_MyCommand.Parameters.AddWithValue("@RatePerShipment", varRatePerShipment);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerContactProfileID", varCustomerContactProfileID);

                SQL_MyCommand.Parameters.AddWithValue("@RateFix", varRateFix);
                SQL_MyCommand.Parameters.AddWithValue("@ShipmentRateSheetID", varShipmentRateSheetID);

                SQL_MyCommand.Parameters.AddWithValue("@ShippingChargeApply", varShippingChargeApply);
                SQL_MyCommand.Parameters.AddWithValue("@ConvenienceFeeApply", varConvenienceFeeApply);
                SQL_MyCommand.Parameters.AddWithValue("@ConvenienceFee", varConvenienceFee);
                SQL_MyCommand.Parameters.AddWithValue("@ConvenienceFeeCriteria", varConvenienceFeeCriteria);
                SQL_MyCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyCommand.Parameters.AddWithValue("@ShipmentTypeID", varShipmentTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@BlockDelivery", varBlockDelivery);
                SQL_MyCommand.Parameters.AddWithValue("@BDEID", varBDID);
                SQL_MyCommand.Parameters.AddWithValue("@SourceID", varSourceID);
                SQL_MyCommand.Parameters.AddWithValue("@EventID", varEventID);
                SQL_MyCommand.Parameters.AddWithValue("@Reference", varReference);
                SQL_MyCommand.Parameters.AddWithValue("@Rating", varRating);
                SQL_MyCommand.Parameters.AddWithValue("@DeliveryZoneID", varDeliveryZone);
                SQL_MyCommand.Parameters.AddWithValue("@PrefereCallingTime", varPreferCallingTime);
                SQL_MyCommand.Parameters.AddWithValue("@BlockCSI", varBlockCSI);
                SQL_MyCommand.Parameters.AddWithValue("@ReferencePriceListID", varReferencePriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@CategoryID", varCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentCategoryID", varPaymentCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@IsPODPrint", varPOD);
                SQL_MyCommand.Parameters.AddWithValue("@CustomizedPriceList", varchkcustomizedPricelist);
                SQL_MyCommand.Parameters.AddWithValue("@GroupCustomerID", GroupCustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@MobileNo", varCustomerMobileNo);
                SQL_MyCommand.Parameters.AddWithValue("@EmailID", varCustomerEmailID);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyOUID", CompanyOUID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerType", varCustType);

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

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

        public int Delete
            (int varCustomerID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);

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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }
        public int PP_MCustomer_DeactiveCustomerFromExcelFile
            (string varFileType, string varFilePath)
        {
            int returnval = 0;
            string Code = "";
            bool Deactivate = false;
            bool BlockDelivery = false;
            string Remark = "";

            try
            {
                string conn = string.Empty;
                if (varFileType.CompareTo(".xls") == 0)
                    conn = @"provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + varFilePath + ";Extended Properties='Excel 8.0;HRD=Yes;IMEX=1';"; //for below excel 2007  
                else
                    conn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + varFilePath + ";Extended Properties='Excel 12.0;HDR=NO';"; //for above excel 2007  
                using (OleDbConnection con = new OleDbConnection(conn))
                {
                    try
                    {
                      
                        con.Open();
                        OleDbCommand cmd = new OleDbCommand("select * from [Sheet1$]", con);
                        OleDbDataReader dr = cmd.ExecuteReader();
                        dr.Read();
                        while (dr.Read())
                        {
                            if(dr[0].ToString() !="")
                            {
                               
                                Code = dr[0].ToString();
                                Deactivate = Convert.ToBoolean(dr[1].ToString());
                                BlockDelivery = Convert.ToBoolean(dr[2].ToString());
                                Remark = dr[3].ToString();
                                
                                    SQL_MyCommand = new SqlCommand();
                                    SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_Deactivate_FromExcel";
                                    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                                    SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                                    SQL_MyCommand.Parameters.AddWithValue("@Code", Convert.ToString(Code));
                                    SQL_MyCommand.Parameters.AddWithValue("@Deactivate", Convert.ToBoolean(Deactivate));
                                    SQL_MyCommand.Parameters.AddWithValue("@BlockDelivery", Convert.ToBoolean(BlockDelivery));
                                    SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(Remark));

                                    SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                                    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                                    {
                                        SQL_MyCommand.Connection.Open();
                                    }
                                    SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                                    SQL_MyCommand.Transaction = SQL_MyTran;

                                    SQL_MyCommand.ExecuteNonQuery();

                                    if (returnval == 0)
                                    {
                                        SQL_MyCommand.Transaction.Commit();
                                    }
                                    else
                                    {
                                        SQL_MyCommand.Transaction.Rollback();
                                    }
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        returnval = ex.Number;
                        SQL_MyCommand.Transaction.Rollback();
                    }
                    catch (Exception ex)
                    {
                        returnval = -1;
                        SQL_MyCommand.Transaction.Rollback();
                    }
                    finally
                    {
                        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                        {
                            SQL_MyCommand.Connection.Dispose();
                        }
                    }
                }

                return returnval;
            }

            catch (Exception ex)
            {
                returnval = -1;
                SQL_MyCommand.Transaction.Rollback();
            }
            return returnval;
        }
    

            public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varCustomerID,
                int varCustomerAccountDefinationID,
                //int varCustomerGroupID,
                string varCode,
                string varDescription,
                byte varCustomerLanguageID,
                int varParentCustomerID,
                int varCompanyID,
                int varDownloadInformationID,
                int varCustomerCreditID,
                int varCustomerAreaID,
                DateTime varCustomerWinDate,
                int varTeethNumberingSystemID,
                int varQualityFeedBackID,
                int varPreferenceFeedBackID,
                int varPayTermID,
                byte varCurrencyID,
                int varGroupTCDID,
                byte varUploadScanDocBasedOnID,
                int varEmergencyGroupTCDID,
                int varProductID,
                int varParentPriceListID,
                string varShippingDetails,
                string varRemark,
                string varCompanyName,
                int varCustomerStatementNoteID,
                bool varForQuickSearch,
                byte varNatureOfBusinessID,
                decimal varRating,
                int varDeliveryZone,
                int varReferencePriceListID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
                )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerAccountDefinationID", varCustomerAccountDefinationID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerLanguageID", varCustomerLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentCustomerID", varParentCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyID", varCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DownloadInformationID", varDownloadInformationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCreditID", varCustomerCreditID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerAreaID", varCustomerAreaID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerWinDate", varCustomerWinDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TeethNumberingSystemID", varTeethNumberingSystemID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@QualityFeedBackID", varQualityFeedBackID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PreferenceFeedBackID", varPreferenceFeedBackID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayTermID", varPayTermID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GroupTCDID", varGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@UploadScanDocBasedOnID", varUploadScanDocBasedOnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmergencyGroupTCDID", varEmergencyGroupTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentPriceListID", varParentPriceListID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShippingDetails", varShippingDetails);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CompanyName", varCompanyName);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerStatementNoteID", varCustomerStatementNoteID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShipmentTypeID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferencePriceListID", varReferencePriceListID);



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

        public bool Check_GroupCustomer_Exists_ForCompany(int varCompanyID,
                                                          int varExcludeCustomerID
                                                          )
        {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandType = CommandType.Text;
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.CommandText = "select [dbo].[fn_Check_MGroupCustomer_Exists] (" + varCompanyID + "," + varExcludeCustomerID + ")";
            return Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
        }

        public bool Check_SD_MCustomer_Credit_Block(int varCustomerID,
                                                          int varCompanyID
                                                          )
        {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandType = CommandType.Text;
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.CommandText = "select [dbo].[fn_Check_SD_MCustomer_Credit_Block] (" + varCustomerID + "," + varCompanyID + ")";
            return Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
        }
        public DataSet Get_UserPassword(System.Web.SessionState.HttpSessionState Session, string CustomerCode)
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_get_User_Password";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerCode", CustomerCode);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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

        public bool Check_Customer_Exists(
            string CustomerCode,
            string Customer,
            int OrganizationUnitId,
            int CompanyId
            )
        {

            bool varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {

                SQL_MyCommand.CommandType = CommandType.Text;

                SQL_MyCommand.Parameters.AddWithValue("@CustomerCode", CustomerCode);
                SQL_MyCommand.Parameters.AddWithValue("@Customer", Customer);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitId", OrganizationUnitId);
                SQL_MyCommand.Parameters.AddWithValue("@CompanyId", CompanyId);

                SQL_MyCommand.CommandText = "select [dbo].[fn_Check_Customer_Exists]( @CustomerCode, @Customer,@OrganizationUnitId,@CompanyId)";

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionStringTransfer);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                varRetValue = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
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
            return varRetValue;
        }


        public string Check_SD_MCustomer_Credit_Block_New(int varCustomerID, int varCompanyID, int varSituationID)
        {
            SQL_MyCommand = new SqlCommand();
            SQL_MyCommand.CommandType = CommandType.Text;
            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            {
                SQL_MyCommand.Connection.Open();
            }
            SQL_MyCommand.CommandText = "select [dbo].[fn_Check_PP_Mcustomer_Validation] (" + varCustomerID + "," + varCompanyID + "," + varSituationID + ")";
            return Convert.ToString(SQL_MyCommand.ExecuteScalar());
        }

        public DataSet Customer_QuickSearch
            (
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varLoginCompanyID,
                int varLoginOrganizationUnitID,
                int varLoginUserID,
                //int     varLoginReferenceID,
                string varCodeDescription,
                bool varShowParentCustomer,
                bool varIsGroupCustomer,
                bool varShowAll,
                int varParentCustomerID,
                int varExcludeCustomerID,
                byte varNatureOfBusinessID,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_QuickSearch";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowParentCustomer", varShowParentCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsGroupCustomer", varIsGroupCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentCustomerID", varParentCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeCustomerID", varExcludeCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);

                returnDataAdapter = SQL_MyDataAdapter;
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



        public DataSet Customer_QuickSearch_ForJobentry
          (
              short varSoftwareSubComponentID,
              byte varOrganizationLanguageID,
              byte varLoginLanguageid,
              int varLoginCompanyID,
              int varLoginOrganizationUnitID,
              int varLoginUserID,
              //int     varLoginReferenceID,
              string varCodeDescription,
              bool varShowParentCustomer,
              bool varIsGroupCustomer,
              bool varShowAll,
              int varParentCustomerID,
              int varExcludeCustomerID,
              byte varNatureOfBusinessID,
              out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_QuickSearch_ForJobentry";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowParentCustomer", varShowParentCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IsGroupCustomer", varIsGroupCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentCustomerID", varParentCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ExcludeCustomerID", varExcludeCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@NatureOfBusinessID", varNatureOfBusinessID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);

                returnDataAdapter = SQL_MyDataAdapter;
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

        public DataSet Customer_StateWise
            (
                short varSoftwareSubComponentID,
                int varLoginOrganizationUnitID,
                string varCustomer,
                int varStateID,
                int varCityID,
                int varAreaID,
                int varSitutionID,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_StateWise";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Customer", varCustomer);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StateID", varStateID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CityID", varCityID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AreaID", varAreaID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SitutionID", varSitutionID);

                returnDataAdapter = SQL_MyDataAdapter;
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


        public DataSet Search_Detail_Information_ForReport
              (
                  int varLoginUserID,
                  byte varOrganizationLanguageID,
                  byte varLoginLanguageid,
                  int varCustomerAreaID,
                  int varCustomerGroupID,
                  int varOrganizationUnitID,
                  out SqlDataAdapter returnDataAdapter)
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_ForReport";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerAreaID", varCustomerAreaID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerGroupID", varCustomerGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);


                returnDataAdapter = SQL_MyDataAdapter;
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


        public string CustomerOtherInfo(CUSTOMEROTHERINFO customerotherinfo, int varCurrencyID, SqlTransaction SQL_MyTran,int varDefaultOUId,bool IsTransferFlag,
            string DatabaseName, int varSalesParentPriceListID, int varSalesZoneID, bool varIsBilling_Shiiping_address, int varGSTStateID
            )
        {
            string returnval = "";
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_CustomerOther_Detail";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Parameters.AddWithValue("@CustomerID", customerotherinfo.CustomerID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", customerotherinfo.Code);
                SQL_MyCommand.Parameters.AddWithValue("@Description", customerotherinfo.Description);
                SQL_MyCommand.Parameters.AddWithValue("@LocalCurrencyID", customerotherinfo.LoginCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginCompanyChartOfAccountID", customerotherinfo.LoginLoginChartOfAccountID);
                SQL_MyCommand.Parameters.AddWithValue("@AccountGroupID", customerotherinfo.AccountGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", customerotherinfo.ModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@LogingCompanyID", customerotherinfo.varLogingCompanyID);
                SQL_MyCommand.Parameters.AddWithValue("@ControlAccountTypeID", customerotherinfo.ControlAccountTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerAreaID", customerotherinfo.varCustomerAreaID);
                SQL_MyCommand.Parameters.AddWithValue("@DefaultOrganizationId", varDefaultOUId);

                SQL_MyCommand.Parameters.AddWithValue("@MobileNo", customerotherinfo.MobileNO);
                SQL_MyCommand.Parameters.AddWithValue("@EmailID", customerotherinfo.EmailID);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerUserRoleIDPotal", customerotherinfo.CustomerUserRoleIDPortal);
                SQL_MyCommand.Parameters.AddWithValue("@CustomerUserRoleIDMobileApp", customerotherinfo.CustomerUserRoleIDMobileApp);
                SQL_MyCommand.Parameters.AddWithValue("@CreateCustomerUser", customerotherinfo.CreateCustomerUser);
                SQL_MyCommand.Parameters.AddWithValue("@UserPassword", customerotherinfo.UserPassword);
                SQL_MyCommand.Parameters.AddWithValue("@SaleTypeGroupId", customerotherinfo.SaleTypeGroupId);
                SQL_MyCommand.Parameters.AddWithValue("@CostCenterId", customerotherinfo.CostCenterId);
                SQL_MyCommand.Parameters.AddWithValue("@IsTransferFlag", IsTransferFlag);
                SQL_MyCommand.Parameters.AddWithValue("@DatabaseName", DatabaseName);
                SQL_MyCommand.Parameters.AddWithValue("@SalesParentPricelistID", varSalesParentPriceListID);
                SQL_MyCommand.Parameters.AddWithValue("@SalesZoneID", varSalesZoneID);
                SQL_MyCommand.Parameters.AddWithValue("@IsBilling_Shiiping_address", varIsBilling_Shiiping_address);
                SQL_MyCommand.Parameters.AddWithValue("@GSTStateID", varGSTStateID);

                SQL_MyCommand.Transaction = SQL_MyTran;
                SQL_MyCommand.Connection = SQL_MyTran.Connection;


                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                returnval = ex.Message;
            }
            catch
            {
                returnval = "";
            }
            return returnval;
        }





        //public void CustomerOtherInfo(CUSTOMEROTHERINFO customerotherinfo, SqlTransaction SQL_MyTran)
        //{
        //    try
        //    {
        //        SQL_MyCommand = new SqlCommand();
        //        SQL_MyCommand.CommandText = "usp_insert_CustomerOther_Detail";
        //        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
        //        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
        //        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Close();
        //        }
        //        SQL_MyCommand.Connection.Open();

        //        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", customerotherinfo.CustomerID);
        //        SQL_MyCommand.Parameters.AddWithValue("@Code", customerotherinfo.Code);
        //        SQL_MyCommand.Parameters.AddWithValue("@Description", customerotherinfo.Description);
        //        SQL_MyCommand.Parameters.AddWithValue("@LocalCurrencyID", customerotherinfo.LoginCurrencyID);
        //        SQL_MyCommand.Parameters.AddWithValue("@LoginCompanyChartOfAccountID", customerotherinfo.LoginLoginChartOfAccountID);
        //        SQL_MyCommand.Parameters.AddWithValue("@AccountGroupID", customerotherinfo.AccountGroupID);
        //        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", customerotherinfo.ModifyByID);
        //        SQL_MyCommand.Parameters.AddWithValue("@LogingCompanyID", customerotherinfo.varLogingCompanyID);
        //        SQL_MyCommand.ExecuteNonQuery();
        //    }

        //    //SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
        //    //SQL_MyCommand.Transaction = SQL_MyTran;

        //    //SQL_MyCommand.ExecuteNonQuery();

        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    finally
        //    {
        //        if (SQL_MyCommand.Connection.State == ConnectionState.Open)
        //        {
        //            SQL_MyCommand.Connection.Dispose();
        //        }
        //    }
        //}



        public DataSet Customer_Search_Detail_Information
       (
           System.Web.SessionState.HttpSessionState Session,
           int varCustomerID, int ProductID, DateTime varFromDate, DateTime varToDate, bool showcurrent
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_MCustomer_Price_List_Mapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", ProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@showcurrent", showcurrent);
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



      



        public int Save_Detail_Information(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet_Detail_Information, int CustomerID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand.Parameters.Clear();

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString()) != 0) && (Convert.ToInt32(CustomerID) != 0) &&
                        (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        )
                    {
                        SQL_MyCommand.CommandText = "usp_delete_pp_MCustomer_Price_List_Mapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                        && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_insert_pp_MCustomer_Price_List_Mapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ParentPriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentPriceListID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@NewEffectiveFrom", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["NewEffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    ////$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString()) != 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                          && Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"].ToString()) == "")
                    {
                        SQL_MyCommand.CommandText = "usp_update_pp_MCustomer_Price_List_Mapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@MappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MappingID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ParentPriceListID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentPriceListID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveTo"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remarks", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remarks"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception exc)
            {
                throw exc;
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }


       
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PriceList_Search
            (string varDescription,
                int ProductID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MPriceList_IsFixed";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", ProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);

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

        public DataSet DatabaseApiUrl( int DatabaseId)
        {
            DataSet returnDataSet = new DataSet();
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Get_Database_APIURL";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                //SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DatabaseId", DatabaseId);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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
        public DataSet Customer_Search_Discount_Information
      (
          System.Web.SessionState.HttpSessionState Session,
          int varCustomerID, int varDiscountTypeMappingID, int ProductID, DateTime varFromDate, DateTime varToDate, bool showcurrent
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_ProductDiscountTypeMappingDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@DiscountTypeMappingID", varDiscountTypeMappingID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", ProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@showcurrent", showcurrent);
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




        public DataSet PP_MCustomer_WiseProductName_Information
  (
      System.Web.SessionState.HttpSessionState Session,
      int varCustomerID, int ProductID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_ProductMapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", ProductID);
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



        public DataSet PP_MCustomer_DefaultProductMapping
  (
      System.Web.SessionState.HttpSessionState Session,
      int varCustomerID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_DefaultProductMapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                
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


        public DataSet Customer_Search_BillDiscount_Information
 (
     System.Web.SessionState.HttpSessionState Session,
     int varCustomerID, DateTime varFromDate, DateTime varToDate, bool showcurrent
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_DiscountTypeMappingDetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@showcurrent", showcurrent);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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

        public DataSet Customer_Search_DiscountType_Information
(
    System.Web.SessionState.HttpSessionState Session,
    int varCustomerID, int varProductID, DateTime varFromDate, DateTime varToDate, bool showcurrent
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MCustomer_DiscountTypeMapping";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
               
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@showcurrent", showcurrent);
                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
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
        public int Save_CustomerDiscount_Detail_Information(System.Web.SessionState.HttpSessionState Session,
                   DataSet SQL_MyDataSet_Detail_Information, int CustomerID,int DiscountTypeMappingID, int DiscounttypeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand.Parameters.Clear();

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountID"].ToString()) != 0) && (Convert.ToInt32(CustomerID) != 0) &&
                        (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) != System.DBNull.Value && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        )
                    {
                        SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_ProductDiscountTypeMappingDetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@ProductDiscountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                       && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) != System.DBNull.Value
                          && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_ProductDiscountTypeMappingDetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@DiscountTypeMappingID", DiscountTypeMappingID);
                        SQL_MyCommand.Parameters.AddWithValue("@DiscountTypeID", DiscounttypeID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductDiscount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]));

                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDeactivate"]));
                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    ////$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountID"].ToString()) != 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                         && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) != System.DBNull.Value
                          && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_ProductDiscountTypeMappingDetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@ProductDiscountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscountID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ProductDiscount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductDiscount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDeactivate"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception exc)
            {
                throw exc;
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }



        public int Save_PP_MCustomer_WiseProductName(System.Web.SessionState.HttpSessionState Session,
                DataSet SQL_MyDataSet_Detail_Information, int CustomerID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand.Parameters.Clear();

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductMappingID"].ToString()) != 0) && (Convert.ToInt32(CustomerID) != 0) &&
                        (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductCode"]) != System.DBNull.Value && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        )
                    {
                        SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_ProductMapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@ProductMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductMappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductMappingID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                       && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductCode"]) != System.DBNull.Value
                          && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductName"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_ProductMapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerProductCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerProductName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductName"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    ////$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductMappingID"].ToString()) != 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                         && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductCode"]) != System.DBNull.Value
                          && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductName"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_ProductMapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@ProductMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductMappingID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerProductCode", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductCode"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerProductName", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerProductName"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception exc)
            {
                throw exc;
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }


        public int Save_PP_MCustomer_DefaultProductMapping(System.Web.SessionState.HttpSessionState Session,
               DataSet SQL_MyDataSet_Detail_Information, int CustomerID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand.Parameters.Clear();

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DefaultProductMappingID"].ToString()) != 0) && (Convert.ToInt32(CustomerID) != 0) &&
                        (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductCode"]) != System.DBNull.Value && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        )
                    {
                        SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_DefaultProductMapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@ProductMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DefaultProductMappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DefaultProductMappingID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                       && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductCode"]) != System.DBNull.Value
                          && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Product"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_DefaultProductMapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@PurposeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurposeID"]));
                        
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsDeactive", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDeactive"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    ////$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DefaultProductMappingID"].ToString()) != 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                         && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductCode"]) != System.DBNull.Value
                          && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Product"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_DefaultProductMapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@DefaultProductMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DefaultProductMappingID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@PurposeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PurposeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@ProductID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsDeactive", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDeactive"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception exc)
            {
                throw exc;
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Save_CustomerDiscount_BillWiseDetail_Information(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet_Detail_Information, int CustomerID, int DiscounttypeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand.Parameters.Clear();

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscountID"].ToString()) != 0) && (Convert.ToInt32(CustomerID) != 0) &&
                        (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) != System.DBNull.Value && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        )
                    {
                        SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_DiscountTypeMappingDetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CustomerDiscountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscountID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);

                        //SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscountID"].ToString()) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                       && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) != System.DBNull.Value
                          && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_DiscountTypeMappingDetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@DiscountTypeID", DiscounttypeID);
                        
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerDiscount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    ////$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscountID"].ToString()) != 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                         && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) != System.DBNull.Value
                          && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_DiscountTypeMappingDetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CustomerDiscountID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscountID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerDiscount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception exc)
            {
                throw exc;
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }



        public int Save_CustomerDiscount_Type_Information(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet_Detail_Information, int CustomerID, int DiscounttypeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            int returnVal = 0;
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    SQL_MyCommand.Parameters.Clear();

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeMappingID"].ToString()) != 0) && (Convert.ToInt32(CustomerID) != 0) &&
                        (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) != System.DBNull.Value && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        )
                    {
                        SQL_MyCommand.CommandText = "usp_delete_PP_MCustomer_DiscountTypeMapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@DiscountTypeMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeMappingID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);

                        //SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]));

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for insert 

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeMappingID"].ToString()) == 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                       && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_insert_PP_MCustomer_DiscountTypeMapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@DiscountTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerDiscount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                       // SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDeactivate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDeactivate"].ToString());
                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    ////$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeMappingID"].ToString()) != 0)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)
                          && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand.CommandText = "usp_update_PP_MCustomer_DiscountTypeMapping";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@DiscountTypeMappingID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeMappingID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerID", CustomerID);
                        SQL_MyCommand.Parameters.AddWithValue("@DiscountTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DiscountTypeID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerDiscount", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CustomerDiscount"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FromDate", Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ToDate", Convert.IsDBNull(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]) == true ? objLogin_Information.NullDate : Convert.ToDateTime(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToDate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDeactivate"]));
                        SQL_MyCommand.Parameters.AddWithValue("@IsDeactivate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDeactivate"].ToString());
                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception exc)
            {
                throw exc;
            }
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }


    }
}
