using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace BL_ProductionPlanning
{
    public class PP_CustomerFeedback_Portal
    {
       //SqlCommand SQL_MyCommand;
        SqlDataAdapter SQL_MyDataAdapter;
      //SqlTransaction SQL_MyTran;

        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search(
            BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
            int varLoginOrganizationUnitID,
            int varLoginCompanyID,
            int varCustomerID,
            int varOfficeID,
            int varRefCustomerID,
            string varPatient,
            string varImpNo,
            DateTime varFromDate,
            DateTime varToDate,
            out DataSet returnDataSet
            )
        {
            try
            {
                returnDataSet = new DataSet();
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_Select_PP_CustomerFeedback_Portal";
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginOrganizationUnitID", varLoginOrganizationUnitID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginCompanyID", varLoginCompanyID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@CustomerID", varCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OfficeID", varOfficeID);

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@RefCustomerID", varRefCustomerID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@Patient", varPatient);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ImpNo", varImpNo);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@FromDate", varFromDate);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ToDate", varToDate);

                SQL_MyDataAdapter.Fill(returnDataSet);
                //if (returnDataSet.Tables.Count > 1)
                //{
                //    foreach (DataRow dritem in returnDataSet.Tables[1].Rows)
                //    {
                //        LinearCrystal barcode = new LinearCrystal();
                //        barcode.Type = BarcodeType.CODE128;
                //        barcode.BarHeight = 70; //50 pixel
                //        barcode.ImageFormat = System.Drawing.Imaging.ImageFormat.Png;
                //        barcode.TextFont = new System.Drawing.Font("Arial", 13, FontStyle.Bold);
                //        barcode.Data = dritem["BarcodeNo"].ToString();
                //        byte[] imageData = barcode.drawBarcodeAsBytes();
                //        dritem["Barcode"] = imageData;

                //    }
                //}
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
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
            };
        }
    }
}
