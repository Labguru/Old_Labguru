//CHANGED BY HEMANT
using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;


namespace BL_Account
{
    public class FI_ACC_MTCD
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (System.Web.SessionState.HttpSessionState Session,
                byte varStatusID,
                int varParentTCDID,
                byte varTCDTaxCategoryID,
                byte varTCDSubCategoryID,
                string varCode,
                string varDescription,
                string varReversalDescription,
                bool varDeactivate,
                byte varTCDTypeID,
                byte varAmendmentNo,
                byte varTCDBasisID,
                byte varTCDAppliedOnID,
                byte varTCDAccountRuleID,
                bool varIsFixed,
                byte varCalculationTypeID,
                bool varHasEffectOnNetRate,
                bool varSupplierIsMandatory,
                decimal varValue,
                byte varRoundTypeID,
                bool varSlabBased,
                byte varSlabBasisID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_TCDSlabDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAmend,
                bool varAuthorize,
                out string varTCDCode,
                out int varTCDID,
                out int varOutPutParentTCDID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            int returnval = 0;
            varTCDID = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, 0, 0, varDescription, varReversalDescription, varRemark);
                    varDescription = arr[0].ToString();
                    varReversalDescription = arr[1].ToString();
                    varRemark = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_FI_acc_mtcd";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD);
                SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentTCDID", varParentTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDTaxCategoryID", varTCDTaxCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDSubCategoryID", varTCDSubCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalDescription", varReversalDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyCommand.Parameters.AddWithValue("@TCDBasisID", varTCDBasisID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAppliedOnID", varTCDAppliedOnID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAccountRuleID", varTCDAccountRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@IsFixed", varIsFixed);
                SQL_MyCommand.Parameters.AddWithValue("@CalculationTypeID", varCalculationTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@HasEffectOnNetRate", varHasEffectOnNetRate);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierIsMandatory", varSupplierIsMandatory);
                SQL_MyCommand.Parameters.AddWithValue("@Value", varValue);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SlabBased", varSlabBased);
                SQL_MyCommand.Parameters.AddWithValue("@SlabBasisID", varSlabBasisID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);

                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@TCDCode", SqlDbType.NVarChar, 20));
                SQL_MyCommand.Parameters["@TCDCode"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@TCDID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@TCDID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@OutPutParentTCDID", SqlDbType.Int, 15));
                SQL_MyCommand.Parameters["@OutPutParentTCDID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varTCDCode = SQL_MyCommand.Parameters["@TCDCode"].Value.ToString();
                varTCDID = Convert.ToInt32(SQL_MyCommand.Parameters["@TCDID"].Value);
                varOutPutParentTCDID = Convert.ToInt32(SQL_MyCommand.Parameters["@OutPutParentTCDID"].Value);

                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null && varAmend == false)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, Convert.ToInt16(BL_Common.Common.Enum_SituationID.I18nParent_Description), varOutPutParentTCDID, 0, varAmend, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                //if (returnval == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, 0, varTCDID, 0, varAmend, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (returnval == 0 && SQL_MyDataSet_Detail_Information != null)
                {
                    returnval = Save_Detail_Information(Session, varTCDID, varAmend, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varSlabBased == true)
                {
                    if (SQL_MyDataSet_TCDSlabDetail_Information != null && returnval == 0)
                    {
                        returnval = Slab_Save_Detail_Information(Session, varTCDID, varAmend, SQL_MyDataSet_TCDSlabDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                else
                {
                    returnval = Slab_Delete(varTCDID, SQL_MyTran, SQL_MyCommand.Connection);
                }

                if (returnval == 0)
                {
                    if (returnval == 0 && varAmend == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, varTCDID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Amend), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnval = 0;
                        }
                        else
                        {
                            returnval = -1;
                        }

                        if (returnval == 0 && varAuthorize == true)
                        {
                            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, varTCDID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                            {
                                returnval = 0;
                            }
                            else
                            {
                                returnval = -1;
                            }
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
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                varTCDCode = "";
                varTCDID = 0;
                varOutPutParentTCDID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                varTCDCode = "";
                varTCDID = 0;
                varOutPutParentTCDID = 0;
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
            (System.Web.SessionState.HttpSessionState Session,
                int varTCDID,
                int varParentTCDID,
                byte varTCDTaxCategoryID,
                byte varTCDSubCategoryID,
                string varCode,
                string varDescription,
                string varReversalDescription,
                bool varDeactivate,
                byte varTCDTypeID,
                byte varTCDBasisID,
                byte varTCDAppliedOnID,
                byte varTCDAccountRuleID,
                bool varIsFixed,
                byte varCalculationTypeID,
                bool varHasEffectOnNetRate,
                bool varSupplierIsMandatory,
                decimal varValue,
                byte varRoundTypeID,
                bool varSlabBased,
                byte varSlabBasisID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varUpdateReferenceData_Slab,
                bool varUpdateReferenceData_Detail,
                DataSet SQL_MyDataSet_Detail_Information,
                DataSet SQL_MyDataSet_TCDSlabDetail_Information,
                DataSet SQL_MyDataSet_LanguageSetting_Information,
                bool varAuthorize)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                {
                    ArrayList arr = new ArrayList();
                    arr = BL_Common.MultiLanguage.Interchange_Data_Languagewise(Session, SQL_MyDataSet_LanguageSetting_Information, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, varTCDID, 0, varDescription, varReversalDescription, varRemark);
                    varDescription = arr[0].ToString();
                    varReversalDescription = arr[1].ToString();
                    varRemark = arr[2].ToString();
                }

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_update_FI_acc_mtcd";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TCDID", varTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentTCDID", varParentTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDTaxCategoryID", varTCDTaxCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDSubCategoryID", varTCDSubCategoryID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@ReversalDescription", varReversalDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDBasisID", varTCDBasisID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAppliedOnID", varTCDAppliedOnID);
                SQL_MyCommand.Parameters.AddWithValue("@TCDAccountRuleID", varTCDAccountRuleID);
                SQL_MyCommand.Parameters.AddWithValue("@IsFixed", varIsFixed);
                SQL_MyCommand.Parameters.AddWithValue("@CalculationTypeID", varCalculationTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@HasEffectOnNetRate", varHasEffectOnNetRate);
                SQL_MyCommand.Parameters.AddWithValue("@SupplierIsMandatory", varSupplierIsMandatory);
                SQL_MyCommand.Parameters.AddWithValue("@Value", varValue);
                SQL_MyCommand.Parameters.AddWithValue("@RoundTypeID", varRoundTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@SlabBased", varSlabBased);
                SQL_MyCommand.Parameters.AddWithValue("@SlabBasisID", varSlabBasisID);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData_Slab", varUpdateReferenceData_Slab);
                SQL_MyCommand.Parameters.AddWithValue("@UpdateReferenceData_Detail", varUpdateReferenceData_Detail);


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;


                SQL_MyCommand.ExecuteNonQuery();

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, Convert.ToInt16(BL_Common.Common.Enum_SituationID.I18nParent_Description), varParentTCDID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}

                //if (returnVal == 0 && SQL_MyDataSet_LanguageSetting_Information != null)
                //{
                //    returnVal = BL_Common.MultiLanguage.Save_Other_Language_Information(Session,(short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, 0, varTCDID, 0, false, SQL_MyDataSet_LanguageSetting_Information.Tables[0], SQL_MyTran, SQL_MyCommand.Connection);
                //}
                if (returnVal == 0 && SQL_MyDataSet_Detail_Information != null)
                {
                    returnVal = Save_Detail_Information(Session, (int)SQL_MyCommand.Parameters["@TCDID"].Value, false, SQL_MyDataSet_Detail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                }
                if (varSlabBased == true)
                {
                    if (SQL_MyDataSet_TCDSlabDetail_Information != null && returnVal == 0)
                    {
                        returnVal = Slab_Save_Detail_Information(Session, varTCDID, false, SQL_MyDataSet_TCDSlabDetail_Information, SQL_MyTran, SQL_MyCommand.Connection);
                    }
                }
                else
                {
                    returnVal = Slab_Delete(varTCDID, SQL_MyTran, SQL_MyCommand.Connection);
                }

                // this is the case when TCD screen is in edit mode but TCD slab is in Insert mode..so record modifier of the first screen 
                // will be the record creator in the second screen ..........

                if (returnVal == 0)
                {
                    if (returnVal == 0 && varAuthorize == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD, varTCDID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), 0, false, 0, SQL_MyTran, SQL_MyCommand.Connection) == 0)
                        {
                            returnVal = 0;
                        }
                        else
                        {
                            returnVal = -1;
                        }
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
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Delete
            (
             int varTCDID,
             int varParentTCDID)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_FI_acc_mtcd";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TCDID", varTCDID);
                SQL_MyCommand.Parameters.AddWithValue("@ParentTCDID", varParentTCDID);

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
                if (SQL_MyCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyCommand.Connection.Dispose();
                }
            }
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (System.Web.SessionState.HttpSessionState Session,
                int varTCDID,
                byte varStatusID,
                byte varTCDTaxCategoryID,
                byte varTCDSubCategoryID,
                string varCode,
                string varDescription,
                string varReversalDescription,
                byte varTCDTypeID,
                byte varAmendmentNo,
                bool varAmendmentWise,
                byte varTCDBasisID,
                byte varTCDAppliedOnID,
                byte varTCDAccountRuleID,
                byte varCalculationTypeID,
                string varRemark,
                bool varDeactivate,
                bool varShowAll,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mtcd";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubcomponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDID", varTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDTaxCategoryID", varTCDTaxCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDSubCategoryID", varTCDSubCategoryID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReversalDescription", varReversalDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentNo", varAmendmentNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@AmendmentWise", varAmendmentWise);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDBasisID", varTCDBasisID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDAppliedOnID", varTCDAppliedOnID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDAccountRuleID", varTCDAccountRuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalculationTypeID", varCalculationTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);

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
                objLogin_Information = null;
            }

        }

        public DataSet Search_Detail_Information
            (System.Web.SessionState.HttpSessionState Session,
               int varTCDID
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mtcddetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@HeaderTCDID", varTCDID);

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

        public int Save_Detail_Information
            (
                System.Web.SessionState.HttpSessionState Session,
                int varTCDID,
                bool varAmend,
                DataSet SQL_MyDataSet_Detail_Information,
                SqlTransaction SQL_MyTran,
                System.Data.SqlClient.SqlConnection SQL_MyConnection)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            int returnVal = 0;

            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && varAmend != true)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_Fi_acc_mtcddetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HeaderTCDID", varTCDID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDDetailID"].ToString()) == 0 || varAmend == true)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false)
                        {
                            SQL_MyCommand_DetailInformation = new SqlCommand();
                            SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand_DetailInformation.CommandText = "usp_insert_Fi_acc_mtcddetail";
                            SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentTCDID"]));  //varTCDID
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HeaderTCDID", varTCDID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                            SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

                            SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                            if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand_DetailInformation.Connection.Open();
                            }

                            SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        }
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true) && varAmend != true)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_Fi_acc_mtcddetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TCDDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ParentTCDID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ParentTCDID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@HeaderTCDID", varTCDID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifybyID", objLogin_Information.LoginUserID);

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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        //================================== functions for TCD slab Insertion ==============================================================

        public int Slab_Save_Detail_Information
             (System.Web.SessionState.HttpSessionState Session,
                 int varTCDID,
                 bool varAmend,
                 DataSet SQL_MyDataSet_TCDSlabDetail_Information,
                 SqlTransaction SQL_MyTran,
                 System.Data.SqlClient.SqlConnection SQL_MyConnection)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    if ((Convert.ToInt32(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["TCDSlabDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["Delete"]) == true) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_delete_FI_acc_mtcd_slabdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDSlabDetailID", Convert.ToInt32(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["TCDSlabDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDID", varTCDID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                        //}
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["TCDSlabDetailID"].ToString()) == 0 || varAmend == true)
                        && (Convert.ToBoolean(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_insert_FI_acc_mtcd_slabdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDID", varTCDID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumUnits", Convert.ToDecimal(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["MinimumUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumUnits", Convert.ToDecimal(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["MaximumUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumValue", Convert.ToDecimal(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["MinimumValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumValue", Convert.ToDecimal(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["MaximumValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDValue", Convert.ToDecimal(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["TCDValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyConnection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["TCDSlabDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["Edit"]) == true) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandText = "usp_update_FI_acc_mtcd_slabdetail";
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDSlabDetailID", Convert.ToInt32(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["TCDSlabDetailID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDID", Convert.ToInt32(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["TCDID"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumUnits", Convert.ToDecimal(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["MinimumUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumUnits", Convert.ToDecimal(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["MaximumUnits"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MinimumValue", Convert.ToDecimal(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["MinimumValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@MaximumValue", Convert.ToDecimal(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["MaximumValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@TCDValue", Convert.ToDecimal(SQL_MyDataSet_TCDSlabDetail_Information.Tables[0].Rows[i]["TCDValue"]));
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);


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
            finally
            {
                objLogin_Information = null;
            }
            return returnVal;
        }

        public int Slab_Delete
           (
            int varTCDID,
            SqlTransaction SQL_MyTran,
            SqlConnection SQL_MyConnection)
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_delete_FI_acc_mtcd_slabdetail";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@TCDSlabDetailID", 0);
                SQL_MyCommand.Parameters.AddWithValue("@TCDID", varTCDID);

                SQL_MyCommand.Connection = SQL_MyConnection;
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyCommand.Transaction = SQL_MyTran;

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
            return returnval;
        }

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful QuickSearch
           (System.Web.SessionState.HttpSessionState Session,
             int varParentTCDID,
             int varTCDID,
             string varCodeDescription,
             byte varTCDTypeID,
             bool varDeactivate,
             bool varShowAll,
             byte varSituationID,
             out DataSet returnDataSet,
             out SqlDataAdapter returnDataAdapter)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

            returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();

                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_FI_acc_mtcd_quicksearch";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCD);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", objLogin_Information.OrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", objLogin_Information.LoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ParentTCDID", varParentTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDID", varTCDID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CodeDescription", varCodeDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TCDTypeID", varTCDTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Deactivate", varDeactivate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ShowAll", varShowAll);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);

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

        public byte Check_FI_ACC_MTCD
          (
            int varParentTCDID
          )
        {
            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyCommand.CommandText = "select " + BL_Common.Common.Const_Database_User + ".[fn_check_FI_ACC_MTCD] (" + varParentTCDID + ")";
                return Convert.ToByte(SQL_MyCommand.ExecuteScalar());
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