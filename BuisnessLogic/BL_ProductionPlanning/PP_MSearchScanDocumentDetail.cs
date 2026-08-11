using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace BL_ProductionPlanning
{
 public class PP_MSearchScanDocumentDetail
    {
         //SqlCommand SQL_MyCommand_DetailInformation;
        SqlDataAdapter SQL_MyDataAdapter;
        //SqlTransaction SQL_MyTran;


        public DataSet Search_Detail_Information
         (
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                int varDocumentTemplateID,
                DateTime varFromDate,
                DateTime varToDate,
                bool varGetDetail,
                DataSet XML_PP_MSearchScanDocumentDetail
         )
        {
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_MSearchScanClassDetailInformation";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwaresubcomponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageid", varLoginLanguageid);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ClassManagementID", varDocumentTemplateID);                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@GetDetail", varGetDetail);                
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@xmltext", (XML_PP_MSearchScanDocumentDetail == null ? null : XML_PP_MSearchScanDocumentDetail.GetXml()));
                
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

        public byte[] Get_Image
            (
               int varScanClassDetailInformationID,
		       short varSoftwaresubcomponentID,
                string varDBCode
            )
        {
            
            byte[] varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                string varConnString = BL_Common.Login_Information.varConnectionString.Replace("Labguru", varDBCode); // to be changed in the last

                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(varConnString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_Get_Admin_MScanClassDetailInformation_Image] (" + varScanClassDetailInformationID + "," + varSoftwaresubcomponentID + ")";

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


        public byte[] Get_RX_Image
             (
                int varModuleID,
                int varModuleReferenceID,
                short varSoftwaresubcomponentID,
                string varDBCode
             )
        {

            byte[] varRetValue;
            SqlCommand SQL_MyCommand = new SqlCommand();
            try
            {
                string varConnString = BL_Common.Login_Information.varConnectionString.Replace("Labguru", varDBCode); // to be changed in the last

                SQL_MyCommand.CommandType = CommandType.Text;
                SQL_MyCommand.Connection = new SqlConnection(varConnString);
                if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyCommand.Connection.Open();
                }


                SQL_MyCommand.CommandText = "select [dbo].[fn_Get_PP_TJobEntry_RX_Image] (" + varModuleID + "," + varModuleReferenceID + "," + varSoftwaresubcomponentID + ")";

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
