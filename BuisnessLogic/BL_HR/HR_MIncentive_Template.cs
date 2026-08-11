using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace BL_HR
{
    public class HR_MIncentive_Template
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlCommand SQL_MyCommand_DetailInformation;
        SqlTransaction SQL_MyTran;

        public int Insert
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,

                int varParentIncentiveTemplateID,
                byte varStatusID,
                int varIncentiveTypeID,
                string varCode,
                string varDescription,
                byte varVersionno,

                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varCreatedbyID,
                int varModifyByID,
                string varRemark,

                DataSet SQL_MyDataSet_Detail_Information,
                out int varIncentiveID,
                bool varAmend,
                bool varAuthorize
            )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_Save_HR_MIncentiveTemplate";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@ParentIncentiveTemplateID", varParentIncentiveTemplateID);
                SQL_MyCommand.Parameters.AddWithValue("@IncentiveTemplateID", 0);
                SQL_MyCommand.Parameters.AddWithValue("@IncentiveTypeID", varIncentiveTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@Versionno", varVersionno);
                SQL_MyCommand.Parameters.AddWithValue("@IsLastVersion", 0);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@UserID", varCreatedbyID);

                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@IncentiveTemplateID_out", SqlDbType.Int));
                SQL_MyCommand.Parameters["@IncentiveTemplateID_out"].Direction = ParameterDirection.Output;
                //New Added Code//

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }

                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                varIncentiveID = Convert.ToInt32(SQL_MyCommand.Parameters["@IncentiveTemplateID_out"].Value);



                //New Added Code//
                if (returnval == 0)
                {
                    returnval = Save_Detail_Information(varIncentiveID, varCreatedbyID, varAmend, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                    if (returnval == 0 && varAmend == true)
                    {
                        if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, varIncentiveID, varParentIncentiveTemplateID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned), false, SQL_MyTran, null) == 0)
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
                        if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, varIncentiveID, varParentIncentiveTemplateID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), false, SQL_MyTran, null) == 0)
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

                varIncentiveID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch (Exception ex)
            {
                returnval = -1;
                varIncentiveID = 0;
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
                int varIncentiveTemplateID,
                int varParentIncentiveTemplateID,
                int varIncentiveTypeID,
                string varCode,
                string varDescription,
                DateTime varEffectiveFrom,
                DateTime varEffectiveTo,
                int varModifyByID,
                string varRemark,
                bool varAutomaticNumberingSystem,
                DataSet SQL_MyDataSet_Detail_Information,
                bool varAuthorize,
                byte varStatusID, byte varVersionno
            )
        {
            int returnVal = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_save_HR_MIncentiveTemplate";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyCommand.Parameters.AddWithValue("@ParentIncentiveTemplateID", varParentIncentiveTemplateID);
                SQL_MyCommand.Parameters.AddWithValue("@IncentiveTemplateID", varIncentiveTemplateID);
                SQL_MyCommand.Parameters.AddWithValue("@IncentiveTypeID", varIncentiveTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@IsLastVersion", 0);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveFrom", varEffectiveFrom);
                SQL_MyCommand.Parameters.AddWithValue("@EffectiveTo", varEffectiveTo);
                SQL_MyCommand.Parameters.AddWithValue("@UserID", varModifyByID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@Versionno", varVersionno);
                //New Added Code//
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@IncentiveTemplateID_out", SqlDbType.Int));
                SQL_MyCommand.Parameters["@IncentiveTemplateID_out"].Direction = ParameterDirection.Output;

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
                    returnVal = Save_Detail_Information((int)SQL_MyCommand.Parameters["@IncentiveTemplateID_out"].Value, varModifyByID, false, SQL_MyDataSet_Detail_Information, SQL_MyTran);
                }
                if (returnVal == 0 && varAuthorize == true)
                {
                    if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, varIncentiveTemplateID, varParentIncentiveTemplateID, 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), false, SQL_MyTran, null) == 0)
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
            catch (Exception ex)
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

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search
            (
                short varSoftwareSubComponentID,
                byte varStatusID,
                byte varIncentiveTypeID,
                string varCode,
                string varDescription,
                byte varVersionNo,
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
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MIncentiveTemplate";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncentiveTypeID", varIncentiveTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Code", varCode);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Description", varDescription);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@VersionNo", varVersionNo);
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
            catch (Exception e)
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
            (int varIncentiveTemplateID
            )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_MIncentiveTemplatedetail";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncentiveTemplateID", varIncentiveTemplateID);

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

        public int Save_Detail_Information
            (
                int varIncentiveID,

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
                    if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentiveTemplateDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true)) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_Save_HR_MIncentiveTemplatedetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentiveTemplateDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentiveTemplateDetailID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentiveTemplateID", varIncentiveID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromSlab", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromSlab"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToSlab", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToSlab"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Incentive", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Incentive"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentivePercentage", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentivePercentage"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDeleted", 1);

                        //SQL_MyCommand_DetailInformation.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for insert 
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentiveTemplateDetailID"].ToString()) == 0) || varAmend == true)
                        && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //&& Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualRate"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ActualRate"]) != 0)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_Save_HR_MIncentiveTemplatedetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentiveTemplateDetailID", 0);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentiveTemplateID", varIncentiveID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromSlab", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromSlab"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToSlab", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToSlab"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Incentive", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Incentive"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentivePercentage", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentivePercentage"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDeleted", 0);

                        SQL_MyCommand_DetailInformation.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand_DetailInformation.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand_DetailInformation.Connection.Open();
                        }

                        SQL_MyCommand_DetailInformation.ExecuteNonQuery();
                    }
                    //$$$ Check case for update
                    else if (((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentiveTemplateDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)) && varAmend == false)
                    {
                        SQL_MyCommand_DetailInformation = new SqlCommand();
                        SQL_MyCommand_DetailInformation.CommandText = "usp_Save_HR_MIncentiveTemplateDetail";
                        SQL_MyCommand_DetailInformation.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand_DetailInformation.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand_DetailInformation.Transaction = SQL_MyTran;

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentiveTemplateDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentiveTemplateDetailID"]));

                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentiveTemplateID", varIncentiveID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@FromSlab", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FromSlab"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@ToSlab", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ToSlab"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Incentive", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Incentive"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IncentivePercentage", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["IncentivePercentage"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"]);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@UserID", varCreatedByID);
                        SQL_MyCommand_DetailInformation.Parameters.AddWithValue("@IsDeleted", 0);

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
            catch (Exception ex1)
            {
                returnVal = -1;
            }
            return returnVal;
        }



        #region verify incentive

        public DataSet Search_Verify_Incentive_GetDetail
          (
             int varIncentiveTypeParentID,
               int varIncentiveTypeID,
               int varOrganizationUnitID,
               int varEmployeeID,
               DateTime varFromDate,
               DateTime varToDate,
               int varSituationID, int varLoginUserID
            , int VarLoginCompanyID,int varOUID

          )
        {
            DataSet returnDataSet = new DataSet();
            SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_get_HR_TEmployeeIncentiveSummary";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncentiveTypeParentID", varIncentiveTypeParentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncentiveTypeID", varIncentiveTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeIncentivePaymentID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", 0);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);
                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception e)
            {


            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            return returnDataSet;
        }

        public int Save_Verify_Incentive
           (
               System.Web.SessionState.HttpSessionState Session,
               DataSet SQL_MyDataSet_Detail_Information,
             int varIncentiveTypeParentID,
               int varIncentiveTypeID,
               int varLoginUserID,
                int varSituationID,
             DateTime varFromDate,
             DateTime varToDate

           )
        {
            int returnval = 0;

            try
            {
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_HR_TEmployeeIncentiveSummary_Status";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@IncentiveTypeParentID", varIncentiveTypeParentID);
                SQL_MyCommand.Parameters.AddWithValue("@IncentiveTypeID", varIncentiveTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIncentivePaymentID", 0);
                SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyCommand.Parameters.AddWithValue("@ixml", SQL_MyDataSet_Detail_Information.GetXml());
                SQL_MyCommand.Parameters.AddWithValue("@UserID", varLoginUserID);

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
                //New Added Code//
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
            return returnval;
        }


        #endregion

        #region Payment incentive

        public DataSet Search_Payment_Incentive_GetDetail
          (
             int varIncentiveTypeParentID,
               int varIncentiveTypeID,
               int varOrganizationUnitID,
               int varEmployeeID,
               DateTime varFromDate,
               DateTime varToDate,
               int varSituationID,
               int varEmployeeIncentivePaymentID,
               int varReferenceID, int varLoginUserID
            , int VarLoginCompanyID
          )
        {
            DataSet returnDataSet = new DataSet();
            SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_get_HR_TEmployeeIncentiveSummary";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncentiveTypeParentID", varIncentiveTypeParentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncentiveTypeID", varIncentiveTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeIncentivePaymentID", varEmployeeIncentivePaymentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ReferenceID", varReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOrganizationUnitID);
                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception e)
            {


            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            return returnDataSet;
        }

        public int Save_Payment_Incentive
           (
               System.Web.SessionState.HttpSessionState Session,
                int varSoftwareSubComponentID,
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                decimal varAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                DataSet SQL_MyDataSet_Detail_Information,
                int varIncentiveTypeParentID,
                int varIncentiveTypeID,
                int varLoginUserID,
                int varSituationID,
                DateTime varFromDate,
                DateTime varToDate,

                out string varProcessEmployeePaymentReceiptTransactionNumber,
                out int varProcessEmployeePaymentReceiptID,
                out int varProcessEmployeePaymentReceiptReferenceID

           )
        {
            int returnval = 0;
            varProcessEmployeePaymentReceiptTransactionNumber = "";
            varProcessEmployeePaymentReceiptID = 0;
            varProcessEmployeePaymentReceiptReferenceID = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_insert_HR_TEmployeeIncentive_Payment";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand.Parameters.AddWithValue("@StatusID", varStatusID);
                SQL_MyCommand.Parameters.AddWithValue("@NumberingsystemID", varNumberingsystemID);
                SQL_MyCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);

                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@AutomaticNumberingSystem", varAutomaticNumberingSystem);
                SQL_MyCommand.Parameters.AddWithValue("@Month", "");
                SQL_MyCommand.Parameters.AddWithValue("@Year", 0);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);
                //SQL_MyCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                //SQL_MyCommand.Parameters.AddWithValue("@ToDate", varToDate);
                //Output Parameter
                SQL_MyCommand.Parameters.Add(new SqlParameter("@ProcessEmployeePaymentReceiptTransactionNumber", SqlDbType.VarChar, 20));
                SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptTransactionNumber"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeIncentiveID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@EmployeeIncentiveID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Parameters.Add(new SqlParameter("@EmployeeIncentiveReferenceID", SqlDbType.Int, 20));
                SQL_MyCommand.Parameters["@EmployeeIncentiveReferenceID"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();
                varProcessEmployeePaymentReceiptTransactionNumber = SQL_MyCommand.Parameters["@ProcessEmployeePaymentReceiptTransactionNumber"].Value.ToString();
                varProcessEmployeePaymentReceiptID = Convert.ToInt32(SQL_MyCommand.Parameters["@EmployeeIncentiveID"].Value);
                varProcessEmployeePaymentReceiptReferenceID = Convert.ToInt32(SQL_MyCommand.Parameters["@EmployeeIncentiveReferenceID"].Value);


                SqlCommand SQL_MyCommand1 = new SqlCommand();
                SQL_MyCommand1.CommandText = "usp_update_HR_TEmployeeIncentiveSummary_Status";
                SQL_MyCommand1.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand1.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand1.Parameters.AddWithValue("@IncentiveTypeParentID", varIncentiveTypeParentID);
                SQL_MyCommand1.Parameters.AddWithValue("@IncentiveTypeID", varIncentiveTypeID);
                SQL_MyCommand1.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyCommand1.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyCommand1.Parameters.AddWithValue("@EmployeeIncentivePaymentID", varProcessEmployeePaymentReceiptID);
                SQL_MyCommand1.Parameters.AddWithValue("@ReferenceID", objLogin_Information.LoginReferenceID);
                SQL_MyCommand1.Parameters.AddWithValue("@SituationID", varSituationID);
                SQL_MyCommand1.Parameters.AddWithValue("@ixml", SQL_MyDataSet_Detail_Information.GetXml());
                SQL_MyCommand1.Parameters.AddWithValue("@UserID", varLoginUserID);

                SQL_MyCommand1.Transaction = SQL_MyTran;
                SQL_MyCommand1.Connection = SQL_MyTran.Connection;

                SQL_MyCommand1.ExecuteNonQuery();

                if (returnval == 0)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentive_Payment, varProcessEmployeePaymentReceiptID, objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
            return returnval;
        }


        public int Update_Payment_Incentive
           (
               System.Web.SessionState.HttpSessionState Session,
                int varSoftwareSubComponentID,
                int varOrganizationUnitID,
                byte varStatusID,
                int varNumberingsystemID,
                string varTransactionNumber,
                DateTime varTransactionDate,
                string varReferenceEntryNumber,
                DateTime varEntryDate,
                decimal varAmount,
                string varRemark,
                bool varAutomaticNumberingSystem,
                bool varAuthorize,
                byte varPaymentReceiptRouteID,
                byte varPaymentReceiptModeID,
                int varBankDetailID,
                int varCashDetailID,
                string varInstrumentNumber,
                DateTime varInstrumentDate,
                byte varCurrencyID,
                decimal varExchangeRate,
                DataSet SQL_MyDataSet_Detail_Information,
                int varIncentiveTypeParentID,
                int varIncentiveTypeID,
                int varLoginUserID,
                int varSituationID,
                DateTime varFromDate,
                DateTime varToDate,

                int varProcessEmployeePaymentReceiptID,
                 int varProcessEmployeePaymentReceiptReferenceID

           )
        {
            int returnval = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandText = "usp_Update_HR_TEmployeeIncentive_Payment";
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginRoleTypeID", objLogin_Information.LoginRoleTypeID);
                SQL_MyCommand.Parameters.AddWithValue("@OrganizationUnitID", varOrganizationUnitID);
                SQL_MyCommand.Parameters.AddWithValue("@LoginReferenceID", objLogin_Information.LoginReferenceID);

                SQL_MyCommand.Parameters.AddWithValue("@Transactiondate", varTransactionDate);
                SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", varReferenceEntryNumber);
                SQL_MyCommand.Parameters.AddWithValue("@EntryDate", varEntryDate);

                SQL_MyCommand.Parameters.AddWithValue("@Amount", varAmount);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", varRemark);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", objLogin_Information.LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptRouteID", varPaymentReceiptRouteID);
                SQL_MyCommand.Parameters.AddWithValue("@PaymentReceiptModeID", varPaymentReceiptModeID);
                SQL_MyCommand.Parameters.AddWithValue("@BankDetailID", varBankDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@CashDetailID", varCashDetailID);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentNumber", varInstrumentNumber);
                SQL_MyCommand.Parameters.AddWithValue("@InstrumentDate", varInstrumentDate);
                SQL_MyCommand.Parameters.AddWithValue("@CurrencyID", varCurrencyID);
                SQL_MyCommand.Parameters.AddWithValue("@ExchangeRate", varExchangeRate);

                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIncentiveID", varProcessEmployeePaymentReceiptID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeIncentiveReferenceID", varProcessEmployeePaymentReceiptReferenceID);


                SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);
                SQL_MyCommand.Connection.Open();

                //New Added Code//
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;
                //New Added Code//

                SQL_MyCommand.ExecuteNonQuery();


                if (varAuthorize == true)
                {
                    returnval = BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_TIncentive_Payment, varProcessEmployeePaymentReceiptID, varProcessEmployeePaymentReceiptReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize), 0, true, 0, SQL_MyTran, SQL_MyCommand.Connection);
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
            return returnval;
        }

        #endregion

        #region Adhoc incentive

        public DataSet Search_Adhoc_Incentive_GetDetail
          (
             int varIncentiveTypeParentID,
               int varIncentiveTypeID,
               int varEmployeeID,
               DateTime varFromDate,
               DateTime varToDate, int varLoginUserID
            , int VarLoginCompanyID,
            int varOUID

          )
        {
            DataSet returnDataSet = new DataSet();
            SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {

                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_HR_TEmployeeAdhocIncentive";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;

                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;


                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncentiveTypeParentID", varIncentiveTypeParentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@IncentiveTypeID", varIncentiveTypeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", VarLoginCompanyID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OUID", varOUID);
                SQL_MyDataAdapter.Fill(returnDataSet);

            }
            catch (Exception e)
            {


            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            }
            return returnDataSet;
        }

        public int Save_Adhoc_Incentive
           (
               System.Web.SessionState.HttpSessionState Session,
               DataSet SQL_MyDataSet_Detail_Information,
               int varLoginUserID

           )
        {
            int returnval = 0;

            try
            {
                SQL_MyDataSet_Detail_Information.Tables[0].TableName = "Table";
                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_Save_HR_TEmployeeAdhocIncentive";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@ixml", SQL_MyDataSet_Detail_Information.GetXml());
                SQL_MyCommand.Parameters.AddWithValue("@UserID", varLoginUserID);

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
                //New Added Code//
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
            return returnval;
        }


        #endregion
    }
}
