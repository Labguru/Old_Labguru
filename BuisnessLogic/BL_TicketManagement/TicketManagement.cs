using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;


namespace BL_TicketManagement
{
    public class TicketManagement
    {


        #region Property_Variable_Declaration

        private static TM_MChecklist varClsTM_MTicketType;
        private static TM_MTicketSource varClsTM_MTicketSource;
        private static TM_MDueTime varClsTM_MDueTime;
        private static TM_TTicketRegister varClsTM_TTicketRegister;
        private static TM_MQueryPreferences varClsTM_MQueryPreferences;


        #endregion

        #region Property_Declaration

        public static TM_TTicketRegister ClsTM_TTicketRegister
        {
            get
            {
                return varClsTM_TTicketRegister;
            }
        }

        public static TM_MChecklist ClsTM_MTicketType
        {
            get
            {
                return varClsTM_MTicketType;
            }
        }

        public static TM_MTicketSource ClsTM_MTicketSource
        {
            get
            {
                return varClsTM_MTicketSource;
            }
        }

        public static TM_MDueTime ClsTM_MDueTime
        {
            get
            {
                return varClsTM_MDueTime;
            }
        }
        public static TM_MQueryPreferences ClsTM_MQueryPreferences
        {
            get
            {
                return varClsTM_MQueryPreferences;
            }
        }


        #endregion

        #region Class_Initialization

        public static void Initialize_ClsTM_MTicketType()
        {
            varClsTM_MTicketType = new TM_MChecklist();
        }

        public static void Initialize_ClsTM_TTicketRegister()
        {
            varClsTM_TTicketRegister = new TM_TTicketRegister();
        }

        public static void Initialize_ClsTM_MTicketSource()
        {
            varClsTM_MTicketSource = new TM_MTicketSource();
        }

        public static void Initialize_ClsTM_MDueTime()
        {
            varClsTM_MDueTime = new TM_MDueTime();
        }
        public static void Initialize_ClsTM_MQueryPreferences()
        {
            varClsTM_MQueryPreferences = new TM_MQueryPreferences();
        }

        #endregion


        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful TM_Reference_QuickSearch
              (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageId,
                byte varLoginRoleTypeId,
                int varLoginOrganizationUnitID,
                short varLoginUserid,
                int varLoginReferenceID,
                string varTransactionNumber,
                string varTrackingNo,
                short varRefDocSoftwaresubcomponentID,
                int varRefDocID,
                int varRefDocReferenceID,
                byte varGetInformationForID,
                out DataSet returnDataSet,
                out SqlDataAdapter returnDataAdapter
              )
        {
            SqlDataAdapter SQL_MyDataAdapter;
            SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            try
            {
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                returnDataSet = new DataSet();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_list_tm_reference_quicksearch";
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
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageId", varLoginLanguageId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginRoleTypeID", varLoginRoleTypeId);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserid", varLoginUserid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginReferenceID", varLoginReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TransactionNumber", varTransactionNumber);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@TrackingNo", varTrackingNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocSoftwaresubcomponentID", varRefDocSoftwaresubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocID", varRefDocID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefDocReferenceID", varRefDocReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetInformationForID", varGetInformationForID);


                //<< New code for search component .......

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", objLogin_Information.CompanyFirstPhaseTo == 0 ? objLogin_Information.NullDate : objLogin_Information.ServerDate.AddDays(1 - objLogin_Information.CompanyFirstPhaseTo).Date);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", objLogin_Information.ServerDate.Date);

                //>>

                returnDataAdapter = SQL_MyDataAdapter;
                SQL_MyDataAdapter.Fill(returnDataSet);

                if (BL_Common.Form_Common_Method.Get_DataSet_Status(returnDataSet.Tables[0], 0) != BL_Common.Common.Enum_DataSetStatus.DataSet_NotUsable)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    SQL_MyDataAdapter.SelectCommand.Parameters["@FromDate"].Value = objLogin_Information.NullDate;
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

        public static byte[] Get_Image
           (
            short varSoftwaresubcomponentID,
            int varModuleID,
            int varModuleReferenceID
           )
        {

            byte[] varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_Get_PP_Common_ImageDetail_Image] (" + varSoftwaresubcomponentID + "," + varModuleID + "," + varModuleReferenceID + ")";

                varRetValue = (SQL_MyCommand.ExecuteScalar() as byte[]);
            }
            catch (Exception)
            {
                varRetValue = null;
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

    }
}
