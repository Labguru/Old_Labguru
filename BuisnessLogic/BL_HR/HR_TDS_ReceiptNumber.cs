using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace BL_HR
{
    public class HR_TDS_ReceiptNumber
    {
        SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
        SqlTransaction SQL_MyTran;

        public DataSet HR_TDS_ReceiptNumber_GetDetails
     (
         int varFinancialYearID,
         int varEmployeeID
     )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TDS_ReceiptNumber";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FinancialYearID", varFinancialYearID);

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





        public int Save_Information_HR_TDS_ReceiptNumberDetails
              (
               int varFinancialYearID, int varCreatedByID, int varModifyByID, DataSet SQL_MyDataSet_Detail_Information

              )
        {
            int returnval = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)


                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDSID"]) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true) && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["EffectiveFrom"]) != System.DBNull.Value)
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_HR_TDS_ReceiptNumber";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@TDSID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDSID"]));

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();

                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDSID"]) == 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))

                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_TDS_ReceiptNumber";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                        SQL_MyCommand.Parameters.AddWithValue("@FinancialYearID", varFinancialYearID);
                        SQL_MyCommand.Parameters.AddWithValue("@QuarterID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QuarterID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReceiptNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDSID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Edit"]) == true)) ;

                    {

                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_HR_TDS_ReceiptNumber";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;


                        SQL_MyCommand.Parameters.AddWithValue("@TDSID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TDSID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@FinancialYearID", varFinancialYearID);
                        SQL_MyCommand.Parameters.AddWithValue("@QuarterID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["QuarterID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ReceiptNumber", Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ReceiptNumber"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
            }
            catch (Exception ex)
            {
                returnval = -1;
            }
            return returnval;
        }




        public int Save_Detail_Information_Declaration_Form
           (
            int varFinancialYearID, int varEmployeeID,
            int varCreatedByID,
            decimal varLifeInsurancPremium,
            decimal varPubilcProvidentFund,
             decimal varOtherSectionsunderChapterVIA,
            decimal varConveyanceallowance,
            decimal varMedicalAllowance, decimal varLeaveTravelallowance,
            decimal varStandardallowance, decimal varIncomefromhouseproperty,
            decimal varIncomefrombusinessandprofession, decimal varIncomefromcapitalgain,
            decimal varIncomefromothersource,
            decimal varHousingLoanPrincipal,
            decimal varTuitionFee,
            decimal varOtherInvestment80C,
            decimal varMedicalInsurancePremiumPaid,
            decimal varHRAExemption

           )
        {
            int returnval = 0;

            try
            {


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_HR_TDeclaration_Form";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", varFinancialYearID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@LifeInsurancPremium", varLifeInsurancPremium);
                SQL_MyCommand.Parameters.AddWithValue("@PubilcProvidentFund", varPubilcProvidentFund);
                SQL_MyCommand.Parameters.AddWithValue("@Conveyanceallowance", varConveyanceallowance);
                SQL_MyCommand.Parameters.AddWithValue("@MedicalAllowance", varMedicalAllowance);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveTravelallowance", varLeaveTravelallowance);
                SQL_MyCommand.Parameters.AddWithValue("@Standardallowance", varStandardallowance);
                SQL_MyCommand.Parameters.AddWithValue("@Incomefromhouseproperty", varIncomefromhouseproperty);
                SQL_MyCommand.Parameters.AddWithValue("@Incomefrombusinessandprofession", varIncomefrombusinessandprofession);
                SQL_MyCommand.Parameters.AddWithValue("@Incomefromcapitalgain", varIncomefromcapitalgain);
                SQL_MyCommand.Parameters.AddWithValue("@Incomefromothersource", varIncomefromothersource);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherSectionsunderChapterVIA", varOtherSectionsunderChapterVIA);

                SQL_MyCommand.Parameters.AddWithValue("@HousingLoanPrincipal", varHousingLoanPrincipal);
                SQL_MyCommand.Parameters.AddWithValue("@TuitionFee", varTuitionFee);
                SQL_MyCommand.Parameters.AddWithValue("@OtherInvestment80C", varOtherInvestment80C);
                SQL_MyCommand.Parameters.AddWithValue("@MedicalInsurancePremiumPaid", varMedicalInsurancePremiumPaid);
                SQL_MyCommand.Parameters.AddWithValue("@HRAExemption", varHRAExemption);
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
            catch (Exception ex)
            {
                returnval = -1;
            }
            return returnval;
        }


        public int Update_Detail_Information_Declaration_Form
           (
                int varFinancialYearID, int varEmployeeID,
                int varCreatedByID,
                decimal varLifeInsurancPremium,
                decimal varPubilcProvidentFund,
                decimal varOtherSectionsunderChapterVIA,
                decimal varConveyanceallowance,
                decimal varMedicalAllowance, decimal varLeaveTravelallowance,
                decimal varStandardallowance, decimal varIncomefromhouseproperty,
                decimal varIncomefrombusinessandprofession, decimal varIncomefromcapitalgain,
                decimal varIncomefromothersource,
                decimal varHousingLoanPrincipal,
                decimal varTuitionFee,
                decimal varOtherInvestment80C,
                decimal varMedicalInsurancePremiumPaid,
                decimal varHRAExemption

           )
        {
            int returnval = 0;

            try
            {


                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_HR_TDeclaration_Form";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", varFinancialYearID);
                SQL_MyCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyCommand.Parameters.AddWithValue("@LifeInsurancPremium", varLifeInsurancPremium);
                SQL_MyCommand.Parameters.AddWithValue("@PubilcProvidentFund", varPubilcProvidentFund);
                SQL_MyCommand.Parameters.AddWithValue("@Conveyanceallowance", varConveyanceallowance);
                SQL_MyCommand.Parameters.AddWithValue("@MedicalAllowance", varMedicalAllowance);
                SQL_MyCommand.Parameters.AddWithValue("@LeaveTravelallowance", varLeaveTravelallowance);
                SQL_MyCommand.Parameters.AddWithValue("@Standardallowance", varStandardallowance);
                SQL_MyCommand.Parameters.AddWithValue("@Incomefromhouseproperty", varIncomefromhouseproperty);
                SQL_MyCommand.Parameters.AddWithValue("@Incomefrombusinessandprofession", varIncomefrombusinessandprofession);
                SQL_MyCommand.Parameters.AddWithValue("@Incomefromcapitalgain", varIncomefromcapitalgain);
                SQL_MyCommand.Parameters.AddWithValue("@Incomefromothersource", varIncomefromothersource);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varCreatedByID);
                SQL_MyCommand.Parameters.AddWithValue("@OtherSectionsunderChapterVIA", varOtherSectionsunderChapterVIA);

                SQL_MyCommand.Parameters.AddWithValue("@HousingLoanPrincipal", varHousingLoanPrincipal);
                SQL_MyCommand.Parameters.AddWithValue("@TuitionFee", varTuitionFee);
                SQL_MyCommand.Parameters.AddWithValue("@OtherInvestment80C", varOtherInvestment80C);
                SQL_MyCommand.Parameters.AddWithValue("@MedicalInsurancePremiumPaid", varMedicalInsurancePremiumPaid);
                SQL_MyCommand.Parameters.AddWithValue("@HRAExemption", varHRAExemption);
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
            catch (Exception ex)
            {
                returnval = -1;
            }
            return returnval;
        }

        public DataSet Search_Detail_Information_PerformanceBonus(System.Web.SessionState.HttpSessionState Session,
        int varEmployeeID, int varCalendarID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TDeclaration_Form";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@EmployeeID", varEmployeeID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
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



        public DataSet HR_TIncomeTax_Slab(System.Web.SessionState.HttpSessionState Session, int varITSlabID , int varCalenderID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Hr_IncomeTax_Slabdetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ITSlabID", varITSlabID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalenderID", varCalenderID);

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


        public DataSet HR_TIncomeTax_Slab_Header(System.Web.SessionState.HttpSessionState Session, int varCalendarID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataSet returnDataSet = new DataSet();
            try
            {
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_HR_TIncomeTax_Slab";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CalendarID", varCalendarID);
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


        public int IncomeTax_Insert
               (System.Web.SessionState.HttpSessionState Session,
                int cmbCalendar,
                string Description,
                string Remarks,
                decimal Health_Edu_Cess,
                int LoginUserID, string varAuthSignName, string varAuthSignFatherName, string varDesignation,
                DataSet SQL_MyDataSet_Detail_Information
           )
        {
            int returnval = 0;
            int ITSlabID = 0;
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_insert_HR_TIncomeTax_Slab";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", cmbCalendar);
                SQL_MyCommand.Parameters.AddWithValue("@Description", Description);
                SQL_MyCommand.Parameters.AddWithValue("@Remarks", Remarks);
                SQL_MyCommand.Parameters.AddWithValue("@Health_Edu_Cess", Health_Edu_Cess); 
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", LoginUserID);

                SQL_MyCommand.Parameters.AddWithValue("@AuthSignName", varAuthSignName);
                SQL_MyCommand.Parameters.AddWithValue("@AuthSignFatherName", varAuthSignFatherName);
                SQL_MyCommand.Parameters.AddWithValue("@Designation", varDesignation);
                //Output Parameter
                // SQL_MyCommand.Parameters.Add(new SqlParameter("@LoginCode", SqlDbType.NVarChar, 20));
                //SQL_MyCommand.Parameters["@LoginCode"].Direction = ParameterDirection.Output;


                SQL_MyCommand.Parameters.Add(new SqlParameter("@ITSlabID", SqlDbType.Int));
                SQL_MyCommand.Parameters["@ITSlabID"].Direction = ParameterDirection.Output;

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                //varTagCode = SQL_MyCommand.Parameters["@LoginCode"].Value.ToString();
                ITSlabID = Convert.ToInt32(SQL_MyCommand.Parameters["@ITSlabID"].Value);
                //varSoftwareSubComponentID = (short)BL_Common.Common.Enum_SoftwareSubComponent.Chat_MGroup;

                returnval = IncomeTax_Insert_Information(Session, ITSlabID, LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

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

        public int IncomeTax_Insert_Information
         (
            System.Web.SessionState.HttpSessionState Session,
            int ITSlabID,
            int varCreatedByID,
            DataSet SQL_MyDataSet_Detail_Information,
            SqlTransaction SQL_MyTran
         )
        {
            int returnVal = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {   //$$$ Check case for delete 
                    //if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserDetailID"].ToString()) != 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == true))
                    //{
                    //    SQL_MyCommand = new SqlCommand();
                    //    SQL_MyCommand.CommandText = "usp_delete_Chat_MLoginDetail";
                    //    SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                    //    SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                    //    SQL_MyCommand.Transaction = SQL_MyTran;

                    //    SQL_MyCommand.Parameters.AddWithValue("@UserDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["UserDetailID"]));
                    //    SQL_MyCommand.Parameters.AddWithValue("@UserID", varGroupID);
                    //    SQL_MyCommand.Connection = SQL_MyTran.Connection;
                    //    if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                    //    {
                    //        SQL_MyCommand.Connection.Open();
                    //    }

                    //    SQL_MyCommand.ExecuteNonQuery();
                    //    //}
                    //}
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ITSlabDetailID"].ToString()) == 0))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_HR_TIncomeTax_SlabDetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@ITSlabID", ITSlabID);
                        SQL_MyCommand.Parameters.AddWithValue("@SlabID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SlabID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Percents", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Percents"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Rebate87A", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rebate87A"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Taxable_Income", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Taxable_Income"]));
                        //SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID);
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", objLogin_Information.LoginUserID); 

                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }

                    //$$$ Check case for update
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ITSlabDetailID"].ToString()) != 0) )
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_HR_TIncomeTax_Slabdetail";
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        //SQL_MyCommand.Parameters.AddWithValue("@ITSlabID", ITSlabID);
                        SQL_MyCommand.Parameters.AddWithValue("@Percents", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Percents"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ITSlabDetailID", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ITSlabDetailID"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Rebate87A", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rebate87A"]));
                        SQL_MyCommand.Parameters.AddWithValue("@Taxable_Income", Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Taxable_Income"]));
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", objLogin_Information.LoginUserID); 

                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }
                        SQL_MyCommand.ExecuteNonQuery();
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

         


        public int IncomeTax_Update
                (
            System.Web.SessionState.HttpSessionState Session,
                int cmbCalendar,                 
                string Remarks,
                decimal Health_Edu_Cess,                
                int ITSlabID, int LoginUserID, string varAuthSignName, string varAuthSignFatherName, string varDesignation,
                DataSet SQL_MyDataSet_Detail_Information
                

            )
        {
            int returnval = 0;
            
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();

                SQL_MyCommand = new SqlCommand();
                SQL_MyCommand.CommandText = "usp_update_HR_TIncomeTax_Slab";
                SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyCommand.CommandType = CommandType.StoredProcedure;

                SQL_MyCommand.Parameters.AddWithValue("@CalendarID", cmbCalendar);
                //SQL_MyCommand.Parameters.AddWithValue("@Description", Description);
                SQL_MyCommand.Parameters.AddWithValue("@Remark", Remarks);
                SQL_MyCommand.Parameters.AddWithValue("@Health_Edu_Cess", Health_Edu_Cess);
                SQL_MyCommand.Parameters.AddWithValue("@CreatedByID", LoginUserID);
                SQL_MyCommand.Parameters.AddWithValue("@ITSlabID", ITSlabID);


                SQL_MyCommand.Parameters.AddWithValue("@AuthSignName", varAuthSignName);
                SQL_MyCommand.Parameters.AddWithValue("@AuthSignFatherName", varAuthSignFatherName);
                SQL_MyCommand.Parameters.AddWithValue("@Designation", varDesignation);

               

                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }
                SQL_MyTran = SQL_MyCommand.Connection.BeginTransaction();
                SQL_MyCommand.Transaction = SQL_MyTran;

                SQL_MyCommand.ExecuteNonQuery();

                //varCode = SQL_MyCommand.Parameters["@LoginCode"].Value.ToString();
                //varUserID = Convert.ToInt32(SQL_MyCommand.Parameters["@ITSlabID"].Value);

                returnval = IncomeTax_Insert_Information(Session, ITSlabID,LoginUserID, SQL_MyDataSet_Detail_Information, SQL_MyTran);

                SQL_MyCommand.Transaction.Commit();
            }
            catch (SqlException ex)
            {
                returnval = ex.Number;
                ITSlabID = 0;
                SQL_MyCommand.Transaction.Rollback();
            }
            catch
            {
                returnval = -1;
                ITSlabID = 0;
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



    }
}
