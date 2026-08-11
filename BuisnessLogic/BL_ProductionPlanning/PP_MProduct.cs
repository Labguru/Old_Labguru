using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
    public class PP_MProduct
    {
        SqlCommand SQL_MyCommand;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public int Insert
            (short varSoftwareSubComponentID,
            byte varLoginLanguageID,
            string varCode,
            string varDescription,
            int varProductCategoryID,
            int varProductGroupID,
            int varProductBrandID,
            bool varRequiredAlloy,
            int varAlloyID,
            bool varUserCanChangeAlloy,
            bool varTeethNumber1,
            bool varTeethNumber2,
            bool varTeethNumber3,
            bool varTeethNumber4,
            bool varTeethNumber5,
            bool varTeethNumber6,
            bool varTeethNumber7,
            bool varTeethNumber8,
            bool varTeethNumber9,
            bool varTeethNumber10,
            bool varTeethNumber11,
            bool varTeethNumber12,
            bool varTeethNumber13,
            bool varTeethNumber14,
            bool varTeethNumber15,
            bool varTeethNumber16,
            bool varTeethNumber17,
            bool varTeethNumber18,
            bool varTeethNumber19,
            bool varTeethNumber20,
            bool varTeethNumber21,
            bool varTeethNumber22,
            bool varTeethNumber23,
            bool varTeethNumber24,
            bool varTeethNumber25,
            bool varTeethNumber26,
            bool varTeethNumber27,
            bool varTeethNumber28,
            bool varTeethNumber29,
            bool varTeethNumber30,
            bool varTeethNumber31,
            bool varTeethNumber32,
            int varCreatedbyID,
            int varModifyByID,
            bool varAutomaticNumberingSystem,
            string varLegacyCode,
            bool varIsPremium,
            bool varIsDesigningProduct,
            bool varSkipProcess,
            double varMaxPoint,
            int varProduteDesign,
            int varHours,
            bool varPrintWarrantyCard,
            int varWarrantyCardTemplate,
            bool varSMS_Download,
            int varSMS_Download_Min,
            bool varSMS_Upload,
            int varSMS_Upload_Min,
            bool varDeactivate,
            bool varRequiredShared,
            bool varSupplierWarrantyCard, int varProductTypeID,
            string varDescriptionOtherLang,
           int varSalesCategoryID,
           int varDentalTypeID, bool varDoNotPrintonJobCart,
            int varRestorationTypeID, bool varDoNotcount,
            DataSet SQL_MyDataSet_Detail_Information,
            out string varProductCode,
            bool skipSMS,
            bool skipEmail,
            string JobDesign,
             int varAlignerStageID,
           string JobStage, double varMaxDiscountPercentage
            , string varHSN, bool varUnlimitedUnits,string WarrantyText,
           bool varIsCheckQualityMeasuring,
                int varQualityMeasuringID,
                bool varExcludeInInvoice,
                int TreatmentDuration)
        {
            int returnval = 0;
            int varProductID = 0;
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_PP_MProduct";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ProductCategoryID", varProductCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@ProductGroupID", varProductGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@RequiredAlloy", varRequiredAlloy);
                SQL_MyCommand.Parameters.AddWithValue("@AlloyID", varAlloyID);
                SQL_MyCommand.Parameters.AddWithValue("@UserCanChangeAlloy", varUserCanChangeAlloy);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber1", varTeethNumber1);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber2", varTeethNumber2);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber3", varTeethNumber3);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber4", varTeethNumber4);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber5", varTeethNumber5);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber6", varTeethNumber6);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber7", varTeethNumber7);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber8", varTeethNumber8);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber9", varTeethNumber9);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber10", varTeethNumber10);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber11", varTeethNumber11);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber12", varTeethNumber12);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber13", varTeethNumber13);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber14", varTeethNumber14);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber15", varTeethNumber15);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber16", varTeethNumber16);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber17", varTeethNumber17);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber18", varTeethNumber18);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber19", varTeethNumber19);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber20", varTeethNumber20);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber21", varTeethNumber21);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber22", varTeethNumber22);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber23", varTeethNumber23);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber24", varTeethNumber24);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber25", varTeethNumber25);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber26", varTeethNumber26);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber27", varTeethNumber27);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber28", varTeethNumber28);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber29", varTeethNumber29);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber30", varTeethNumber30);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber31", varTeethNumber31);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber32", varTeethNumber32);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyCommand.Parameters.AddWithValue("@IsPremium", varIsPremium);
                SQL_MyCommand.Parameters.AddWithValue("@IsDesigningProduct", varIsDesigningProduct);
                SQL_MyCommand.Parameters.AddWithValue("@SkipProcess", varSkipProcess);
                SQL_MyCommand.Parameters.AddWithValue("@MaxPoint", varMaxPoint);
                SQL_MyCommand.Parameters.AddWithValue("@ProduteDesignId", varProduteDesign);
                SQL_MyCommand.Parameters.AddWithValue("@HoursID", varHours);
                SQL_MyCommand.Parameters.AddWithValue("@PrintWarrantyCard", varPrintWarrantyCard);
                SQL_MyCommand.Parameters.AddWithValue("@WarrantyCardTemplateId", varWarrantyCardTemplate);

                SQL_MyCommand.Parameters.AddWithValue("@SMS_Download", varSMS_Download);
                SQL_MyCommand.Parameters.AddWithValue("@SMS_Download_Min", varSMS_Download_Min);
                SQL_MyCommand.Parameters.AddWithValue("@SMS_Upload", varSMS_Upload);
                SQL_MyCommand.Parameters.AddWithValue("@SMS_Upload_Min", varSMS_Download_Min);
                SQL_MyCommand.Parameters.AddWithValue("@ProductBrandID", varProductBrandID);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@RequiredShared", varRequiredShared);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierWarrantyCard", varSupplierWarrantyCard);
                SQL_MyCommand.Parameters.AddWithValue("@ProductTypeID", varProductTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@DescriptionOtherLang", varDescriptionOtherLang);
                SQL_MyCommand.Parameters.AddWithValue("@SalesCategoryID", varSalesCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@DentalTypeID", varDentalTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@DoNotPrintonJobCart", varDoNotPrintonJobCart);

                SQL_MyCommand.Parameters.AddWithValue("@RestorationTypeID", varRestorationTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Do_not_CountUnitin_InvoiceCharge_asper_arch", varDoNotcount);


                SQL_MyCommand.Parameters.AddWithValue("@SkipSMS", skipSMS);
                SQL_MyCommand.Parameters.AddWithValue("@SkipEmail", skipEmail);
                SQL_MyCommand.Parameters.AddWithValue("@JobDesign", JobDesign);
                SQL_MyCommand.Parameters.AddWithValue("@Aligner_StageID", varAlignerStageID);
                SQL_MyCommand.Parameters.AddWithValue("@JobStageIDs", JobStage);
                SQL_MyCommand.Parameters.AddWithValue("@MaxDiscountPercentage", varMaxDiscountPercentage);
                SQL_MyCommand.Parameters.AddWithValue("@HSN", varHSN);
                SQL_MyCommand.Parameters.AddWithValue("@UnlimitedUnits", varUnlimitedUnits);
                SQL_MyCommand.Parameters.AddWithValue("@WarrantyText", WarrantyText);
                SQL_MyCommand.Parameters.AddWithValue("@IsCheckQualityMeasuring", varIsCheckQualityMeasuring);
                SQL_MyCommand.Parameters.AddWithValue("@QualityMeasuringID", varQualityMeasuringID);
                SQL_MyCommand.Parameters.AddWithValue("@ExcludeInInvoice", varExcludeInInvoice);
                SQL_MyCommand.Parameters.AddWithValue("@TreatmentDuration", TreatmentDuration);




                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProductID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ProductID"].Direction = ParameterDirection.Output;
                //New Added Code//

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProductCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@ProductCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                varProductCode = SQL_MyCommand.Parameters["@ProductCode"].Value.ToString();
                varProductID = Convert.ToInt32(SQL_MyCommand.Parameters["@ProductID"].Value);
                //New Added Code//
                returnval = Save_Detail_Information(varProductID, varCreatedbyID, SQL_MyDataSet_Detail_Information, SQL_MyTran);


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
                varProductCode = "";
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varProductCode = "";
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
            (int varProductID,
                string varCode,
                string varDescription,
                int varProductGroupID,
                int varProductCategoryID,
                int varProductBrandID,
                int varLanguageID,
                bool varRequiredAlloy,
                int varAlloyID,
                bool varUserCanChangeAlloy,
                bool varTeethNumber1,
                bool varTeethNumber2,
                bool varTeethNumber3,
                bool varTeethNumber4,
                bool varTeethNumber5,
                bool varTeethNumber6,
                bool varTeethNumber7,
                bool varTeethNumber8,
                bool varTeethNumber9,
                bool varTeethNumber10,
                bool varTeethNumber11,
                bool varTeethNumber12,
                bool varTeethNumber13,
                bool varTeethNumber14,
                bool varTeethNumber15,
                bool varTeethNumber16,
                bool varTeethNumber17,
                bool varTeethNumber18,
                bool varTeethNumber19,
                bool varTeethNumber20,
                bool varTeethNumber21,
                bool varTeethNumber22,
                bool varTeethNumber23,
                bool varTeethNumber24,
                bool varTeethNumber25,
                bool varTeethNumber26,
                bool varTeethNumber27,
                bool varTeethNumber28,
                bool varTeethNumber29,
                bool varTeethNumber30,
                bool varTeethNumber31,
                bool varTeethNumber32,
                int varModifyByID,
                bool varAutomaticNumberingSystem,
                string varLegacyCode,
                bool varIsPremium,
                bool varIsDesigningProduct,
                bool varSkipProcess,
                double varMaxPoint,
                int varProduteDesign,
                int varHours,
                bool varPrintWarrantyCard,
                int varWarrantyCardTemplate,
                bool varSMS_Download,
                int varSMS_Download_Min,
                bool varSMS_Upload,
                int varSMS_Upload_Min,
                bool varDeactivate,
                bool varRequiredShared,
                bool varSupplierWarrantyCard, int varProductTypeID,
                string varDescriptionOtherLang,
                int varSalesCategory,
                int varDentalTypeID, bool varDoNotPrintonJobCart,

                DataSet SQL_MyDataSet_Detail_Information,
                int varRestorationTypeID, bool varDoNotcount,
                bool skipSMS,
            bool skipEmail,
            string JobDesign,
            int varAlignerStageID,
           string JobStage,
           double varMaxDiscountPercentage
            , string varHSN, bool varUnlimitedUnits,string WarrantyText,
            bool varIsCheckQualityMeasuring,
                int varQualityMeasuringID,
                bool varExcludeInInvoice,
                 int TreatmentDuration
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_PP_MProduct";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ProductGroupID", varProductGroupID);
                SQL_MyCommand.Parameters.AddWithValue("@ProductCategoryID", varProductCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@LanguageID", varLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@RequiredAlloy", varRequiredAlloy);
                SQL_MyCommand.Parameters.AddWithValue("@AlloyID", varAlloyID);
                SQL_MyCommand.Parameters.AddWithValue("@UserCanChangeAlloy", varUserCanChangeAlloy);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber1", varTeethNumber1);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber2", varTeethNumber2);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber3", varTeethNumber3);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber4", varTeethNumber4);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber5", varTeethNumber5);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber6", varTeethNumber6);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber7", varTeethNumber7);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber8", varTeethNumber8);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber9", varTeethNumber9);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber10", varTeethNumber10);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber11", varTeethNumber11);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber12", varTeethNumber12);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber13", varTeethNumber13);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber14", varTeethNumber14);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber15", varTeethNumber15);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber16", varTeethNumber16);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber17", varTeethNumber17);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber18", varTeethNumber18);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber19", varTeethNumber19);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber20", varTeethNumber20);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber21", varTeethNumber21);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber22", varTeethNumber22);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber23", varTeethNumber23);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber24", varTeethNumber24);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber25", varTeethNumber25);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber26", varTeethNumber26);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber27", varTeethNumber27);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber28", varTeethNumber28);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber29", varTeethNumber29);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber30", varTeethNumber30);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber31", varTeethNumber31);
                SQL_MyCommand.Parameters.AddWithValue("@TeethNumber32", varTeethNumber32);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@LegacyCode", varLegacyCode);
                SQL_MyCommand.Parameters.AddWithValue("@IsPremium", varIsPremium);
                SQL_MyCommand.Parameters.AddWithValue("@IsDesigningProduct", varIsDesigningProduct);
                SQL_MyCommand.Parameters.AddWithValue("@SkipProcess", varSkipProcess);
                SQL_MyCommand.Parameters.AddWithValue("@MaxPoint", varMaxPoint);
                SQL_MyCommand.Parameters.AddWithValue("@ProduteDesignId", varProduteDesign);
                SQL_MyCommand.Parameters.AddWithValue("@HoursID", varHours);
                SQL_MyCommand.Parameters.AddWithValue("@PrintWarrantyCard", varPrintWarrantyCard);
                SQL_MyCommand.Parameters.AddWithValue("@WarrantyCardTemplateId", varWarrantyCardTemplate);
                SQL_MyCommand.Parameters.AddWithValue("@SMS_Download", varSMS_Download);
                SQL_MyCommand.Parameters.AddWithValue("@SMS_Download_Min", varSMS_Download_Min);
                SQL_MyCommand.Parameters.AddWithValue("@SMS_Upload", varSMS_Upload);
                SQL_MyCommand.Parameters.AddWithValue("@SMS_Upload_Min", varSMS_Upload_Min);
                SQL_MyCommand.Parameters.AddWithValue("@ProductBrandID", varProductBrandID);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@RequiredShared", varRequiredShared);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierWarrantyCard", varSupplierWarrantyCard);
                SQL_MyCommand.Parameters.AddWithValue("@ProductTypeID", varProductTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@DescriptionOtherLang", varDescriptionOtherLang);
                SQL_MyCommand.Parameters.AddWithValue("@SalesCategoryID", varSalesCategory);
                SQL_MyCommand.Parameters.AddWithValue("@DentalTypeID", varDentalTypeID);

                SQL_MyCommand.Parameters.AddWithValue("@RestorationTypeID", varRestorationTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Do_not_CountUnitin_InvoiceCharge_asper_arch", varDoNotcount);

                SQL_MyCommand.Parameters.AddWithValue("@DoNotPrintonJobCart", varDoNotPrintonJobCart);

                SQL_MyCommand.Parameters.AddWithValue("@SkipSMS", skipSMS);
                SQL_MyCommand.Parameters.AddWithValue("@SkipEmail", skipEmail);
                SQL_MyCommand.Parameters.AddWithValue("@JobDesign", JobDesign);
                SQL_MyCommand.Parameters.AddWithValue("@Aligner_StageID", varAlignerStageID);
                SQL_MyCommand.Parameters.AddWithValue("@JobStageIDs", JobStage);
                SQL_MyCommand.Parameters.AddWithValue("@MaxDiscountPercentage", varMaxDiscountPercentage);
                SQL_MyCommand.Parameters.AddWithValue("@HSN", varHSN);
                SQL_MyCommand.Parameters.AddWithValue("@UnlimitedUnits", varUnlimitedUnits);
                SQL_MyCommand.Parameters.AddWithValue("@WarrantyText", WarrantyText);
                SQL_MyCommand.Parameters.AddWithValue("@IsCheckQualityMeasuring", varIsCheckQualityMeasuring);
                SQL_MyCommand.Parameters.AddWithValue("@QualityMeasuringID", varQualityMeasuringID);
                SQL_MyCommand.Parameters.AddWithValue("@ExcludeInInvoice", varExcludeInInvoice);
                SQL_MyCommand.Parameters.AddWithValue("@TreatmentDuration", TreatmentDuration);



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
                returnVal = Save_Detail_Information(varProductID, varModifyByID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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
            (int varProductID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_delete_PP_MProduct";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ProductID", varProductID);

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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varProductID,
                string varCode,
                string varDescription,
                 int varProductGroupID,
                int varProductCategoryID,
                bool varRequiredAlloy,
                int varAlloyID,
                bool varForQuickSearch,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProduct";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductGroupID", varProductGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductCategoryID", varProductCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequiredAlloy", varRequiredAlloy);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AlloyID", varAlloyID);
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
            catch (Exception ex)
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



        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_MProduct_Search_Customerwise
           (string varDescription,
                 int varCustomerID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProduct_CustomerWise";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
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
                    SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                }
            }
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_ProductListForCustomer
          (short varSoftwareSubComponentID,
              byte varOrganizationLanguageID,
              byte varLoginLanguageid,
              int varProductID,
              string varCode,
              string varDescription,
              int varProductGroupID,
              int varProductCategoryID,
              bool varRequiredAlloy,
              int varAlloyID,
              bool varForQuickSearch,
              out DataSet returnDataSet,
              out SqlDataAdapter returnDataAdapter)
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProduct";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductGroupID", varProductGroupID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductCategoryID", varProductCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RequiredAlloy", varRequiredAlloy);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AlloyID", varAlloyID);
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

        public DataSet Search_Detail_Information
           (byte varOrganizationLanguageID,
               byte varLoginLanguageid,
               int varProductID,
               int ProcessPlanID,
               int varOrganizationUnitID
           )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_mproduct_processplan";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProductID", varProductID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ProcessPlanID", ProcessPlanID);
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

        public int Save_Detail_Information
           (int varProductID,
               int varCreatedByID,
               DataSet SQL_MyDataSet_Detail_Information,
               SqlTransaction SQL_MyTran)
        {
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    {
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)
                        //{
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_PP_MProduct_ProcessPlan";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Product_ProcessPlanID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Product_ProcessPlanID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", varProductID);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }
                    //$$$ Check case for insert 
                    //if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"].ToString() != "")
                    //{
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"].ToString()) == 0)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanID"].ToString() == "") && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_PP_MProduct_ProcessPlan";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", varProductID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefault"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CaseTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseTypeID"]));
                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_PP_MProduct_ProcessPlan";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProductID", varProductID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ProcessPlanID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProcessPlanID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@OrganizationUnitID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["OrganizationUnitID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Product_ProcessPlanID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Product_ProcessPlanID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDefault", Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IsDefault"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CaseTypeID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["CaseTypeID"]));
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Product_FeedBack
                (
                    short varSoftwareSubComponentID,
                    byte varOrganizationLanguageID,
                    byte varLoginLanguageid,
                    int varFeedBackID,
                    string varCodeDescription,
                    out DataSet returnDataSet,
                    out SqlDataAdapter returnDataAdapter
            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_PP_MProduct_FeedBack";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FeedBackID", varFeedBackID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);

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



    }
}