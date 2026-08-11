using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace BL_HR
{
    public class HR_MPayScale_MScaleValue
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session, 
                short varSoftwareSubComponentID,
                int varPayScaleID,
                byte varStatusID,
                byte varFrequencyID,
                byte varVersionNo,
                DateTime varEffectiveFrom,
                string varComments,
                short varCreatedbyID,
                short varModifyByID,
            
                DataSet SQL_MyDataSet_Detail_Information,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                //out string varPriceListCode,
                out int varPayScaleValueID,
                bool varAmend
            )
        {
            int returnval = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();                
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_mpayscale_scalevalue";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                //SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                //SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                //SQL_MyCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);
                //SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                //SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                //SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                //SQL_MyCommand.Parameters.AddWithValue("@Versionno", varVersionno);
                //SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                //SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                //SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                //SQL_MyCommand.Parameters.AddWithValue("@ReferencePayScaleValueID", varReferencePayScaleValueID);
                //SQL_MyCommand.Parameters.AddWithValue("@PricingFactor", varPricingFactor);
                //SQL_MyCommand.Parameters.AddWithValu  e("@RoundTypeID", varRoundTypeID);
                //SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                //SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                //SQL_MyCommand.Parameters.AddWithValue("@AuthorizationByID", varAuthorizationByID);
                //SQL_MyCommand.Parameters.AddWithValue("@AuthorizationDate", varAuthorizationDate);
                //SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //-------------------
                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@PayScaleID", varPayScaleID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@FrequencyID", varFrequencyID);
                SQL_MyCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedbyID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                
                //SQL_MyCommand.Parameters.AddWithValue("@PayScaleValueID",out varPayScaleValueID);

                //Output Parameter
                //SQL_MyCommand.Parameters.Add(new SqlParameter("@PriceListCode", SqlDbType.VarChar, 15));
                //SQL_MyCommand.Parameters["@PriceListCode"].Direction = ParameterDirection.Output;

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@PayScaleValueID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@PayScaleValueID"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();
                //varPriceListCode = SQL_MyCommand.Parameters["@PriceListCode"].Value.ToString();
                varPayScaleValueID = Convert.ToInt32(SQL_MyCommand.Parameters["@PayScaleValueID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnval = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,varSoftwareSubComponentID, 0, varPayScaleValueID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                //New Added Code//
                returnval = Save_Detail_Information(Session, varSoftwareSubComponentID, (int)SQL_MyCommand.Parameters["@PayScaleValueID"].Value,  varCreatedbyID, varAmend, SQL_MyDataSet_Detail_Information, SQL_MyTran,SQL_MyCommand.Connection);
                //if (varIsAuthorize == true)
                //{
                //    returnval = BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale_MScaleValue, varPayScaleValueID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, 0, true, 0, SQL_MyTran);
                //}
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
                varPayScaleValueID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varPayScaleValueID= 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            finally
            {
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
                objLogin_Information = null;
            }
            return returnval;
        }


        public int Update
            (
            System.Web.SessionState.HttpSessionState Session,
            short varSoftwareSubComponentID,
            //    byte varLoginLanguageID,
            //    int varPayScaleValueID,
            //    byte varPriceListTypeID,
            //    byte varCurrencyID,
            //    string varCode,
            //    string varDescription,
            //    DateTime varEffectiveFrom,
            //    DateTime varEffectiveTo,
            //    int varReferencePayScaleValueID,
            //    decimal varPricingFactor,
            //    byte varRoundTypeID,
                //short varModifyByID,
                int varPayScaleValueID,
                byte varFrequencyID,
                DateTime varEffectiveFrom,
                string varComments,
                short varModifyByID,
                bool varIsAuthorize,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                DataSet SQL_MyDataSet_Detail_Information

                
            )
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_HR_mpayscale_scalevalue";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                //SQL_MyCommand.Parameters.AddWithValue("@PayScaleValueID", varPayScaleValueID);
                //SQL_MyCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);
                //SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                //SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                //SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                //SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                //SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                //SQL_MyCommand.Parameters.AddWithValue("@ReferencePayScaleValueID", varReferencePayScaleValueID);
                //SQL_MyCommand.Parameters.AddWithValue("@PricingFactor", varPricingFactor);
                //SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                //SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                SQL_MyCommand.Parameters.AddWithValue("@PayScaleValueID", varPayScaleValueID);
                SQL_MyCommand.Parameters.AddWithValue("@FrequencyID", varFrequencyID);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@Comments", varComments);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,varSoftwareSubComponentID, 0, varPayScaleValueID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (returnVal == 0)
                {
                    returnVal = Save_Detail_Information(Session, varSoftwareSubComponentID, varPayScaleValueID, varModifyByID, false, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);//(int)SQL_MyCommand.Parameters["@PayScaleValueID"].Value
                }
                //if (varIsAuthorize == true && returnVal == 0)
                //{
                //    returnVal = BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale_MScaleValue, varPayScaleValueID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), (short)objLogin_Information.LoginUserID, 0, true, 0, SQL_MyTran);
                //}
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
                objLogin_Information = null;
            }
            return returnVal;
        }


        public int Delete(
            int varPayScaleValueID,
            int varPayScaleID
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_HR_mpayscale_scalevalue";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@PayScaleValueID", varPayScaleValueID);
                SQL_MyCommand.Parameters.AddWithValue("@PayScaleID", varPayScaleID);

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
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

        public DataSet Search
            (
                System.Web.SessionState.HttpSessionState Session,
                //short varSoftwareSubComponentID,
                //byte varOrganizationLanguageID,
                //byte varLoginLanguageid,
                //byte varPriceListTypeID,
                //byte varStatusID,
                //string varCode,
                //string varDescription,
                //byte varVersionNo,
                //byte varCurrencyID,
                //DateTime varEffectiveFrom,
                //DateTime varEffectiveTo,
                //bool varVersionWise,
                //bool varForQuickSearch,
            byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varPayScaleValueID,
                int varPayScaleID,
                byte varVersionNo,
                bool varVersionNoWise,
                out SqlDataAdapter returnDataAdapter
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_mpayscale_scalevalue";

                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PriceListTypeID", varPriceListTypeID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionWise", varVersionWise);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ForQuickSearch", varForQuickSearch);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayScaleValueID", varPayScaleValueID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayScaleID", varPayScaleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNoWise", varVersionNoWise);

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
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                objLogin_Information = null;
            }
            returnDataAdapter = SQL_MyDataAdapter;
            return returnDataSet;
        }

        public DataSet Search_Detail_Information
            (
                //short varSoftwareSubcomponentID,
                //byte varOrganizationLanguageID,
                //byte varLoginLanguageID,
                //int varPayScaleValueID,
                //bool varReferenceWise,
                //decimal varPricingFactor,
                //byte varRoundTypeID
                System.Web.SessionState.HttpSessionState Session, 
            short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varPayScaleValueDetailID,
                int varPayScaleValueID
            )
        {
            DataSet returnDataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_hr_mpayscale_scalevaluedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayScaleValueID", varPayScaleValueID);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceWise", varReferenceWise);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PricingFactor", varPricingFactor);
                //SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayScaleValueDetailID", varPayScaleValueDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@PayScaleValueID", varPayScaleValueID);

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
        //to be checked
        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session, 
                short varSoftwareSubComponentID,
                int varPayScaleValueID,
                //byte varLoginLanguageID,
                short varCreatedByID,
                bool varAmend,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                SqlConnection SQL_MyConnection)
        {
            int returnVal = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayScaleValueDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_HR_mpayscale_scalevaluedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayScaleValueDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayScaleValueDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayScaleValueID", varPayScaleValueID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayScaleValueDetailID"].ToString()) == 0) || varAmend == true)
                            && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_hr_mpayscale_scalevaluedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        ////SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LanguageID", varLoginLanguageID);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayScaleValueID", varPayScaleValueID);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumQuantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumQuantity"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumQuantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumQuantity"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UnitRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UnitRate"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PricingFactor", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PricingFactor"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RoundTypeID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RoundTypeID"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ActualRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualRate"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FixedRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FixedRate"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumRate"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumRate"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayScaleValueID", varPayScaleValueID);// Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayScaleValueID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LowerLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Increment", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Increment"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UpperLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MidPoint", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MidPoint"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ComparisionRatio", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ComparisionRatio"]));
                        //deleted ---- SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayScaleValueDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_hr_mpayscale_scalevaluedetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayScaleValueDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayScaleValueDetailID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ItemID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ItemID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UOMID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UOMID"]));
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumQuantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumQuantity"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumQuantity", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumQuantity"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UnitRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UnitRate"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PricingFactor", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PricingFactor"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@RoundTypeID", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["RoundTypeID"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ActualRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualRate"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FixedRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FixedRate"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MinimumRate"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumRate", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MaximumRate"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark1", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark1"]);
                        //SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", varCreatedByID);

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@PayScaleValueDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PayScaleValueDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@LowerLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["LowerLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Increment", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Increment"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UpperLimit", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UpperLimit"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MidPoint", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MidPoint"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ComparisionRatio", Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ComparisionRatio"]));
                       //deleted SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SerialNo", Convert.ToInt16(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SerialNo"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", varCreatedByID);

                        //SQL_MyCommand_DetailInformation.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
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

    }
}
