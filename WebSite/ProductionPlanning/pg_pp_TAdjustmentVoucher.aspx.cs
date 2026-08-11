using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TAdjustmentVoucher : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["DENTASOFTConnectionString"].ConnectionString;
            SqlConnection conn = new SqlConnection(ConnString);
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(query, conn);

            DataTable myDataTable = new DataTable();

            conn.Open();
            try
            {
                adapter.Fill(myDataTable);
            }
            finally
            {
                conn.Close();
            }

            return myDataTable;
        }


        protected void grdCreditDocumentInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdCreditDocumentInformation.DataSource = GetDataTable("SELECT top 10 Discontinued AS [ImpressionCode], Discontinued AS [EmployeeName], ProductName AS [Unit], ProductName AS [Color], productname AS [GT], Productname As [RT], productname as [R1GT], productname as [R1RT], productname as [R2GT], productname as [R2RT]FROM Table_1");
        }

        protected void grdDebitDocumentInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdDebitDocumentInformation.DataSource = GetDataTable("SELECT top 10 Discontinued AS [ImpressionCode], Discontinued AS [EmployeeName], ProductName AS [Unit], ProductName AS [Color], productname AS [GT], Productname As [RT], productname as [R1GT], productname as [R1RT], productname as [R2GT], productname as [R2RT]FROM Table_1");
        }
    }
}
