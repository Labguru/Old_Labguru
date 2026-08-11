using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MapScanDocuments : System.Web.UI.Page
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

        protected void grdScanDocumentInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdScanDocumentInformation.DataSource = GetDataTable("SELECT top 10 Discontinued AS [Default], Discontinued AS [NumberingType], ProductName AS [NumberingTypeDescription], ProductName AS [Prefix], productname AS [Suffix], Productname As [StartingFrom], productname as [LastGeneratedNo], productname as [effectivefrom], productname as [Effectiveto],productname as [Currency] FROM Table_1");
        }

        protected void grdScanDocumentInformation_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem item in grdScanDocumentInformation.Items)
                for (int i = 0; i <= 0; i++)
                {
                    item.Edit = true;
                }
            grdScanDocumentInformation.Rebind();
        }
    }
}
