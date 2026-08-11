using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MJobEntry_MaterialInfo : System.Web.UI.Page
    {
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

        protected void btnSave_Click(object sender, EventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {

        }

        

        protected void grdCustMaterial_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdCustMaterial.DataSource = GetDataTable("SELECT top 10 Discontinued AS [select], productname AS [Material], unitsinstock AS [Quantity], unitsinstock AS [DeliveredQuantity] FROM Table_1");
        }

        protected void grdIssuedMaterial_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdIssuedMaterial.DataSource = GetDataTable("SELECT top 10 Discontinued AS [select], productname AS [Material], unitsinstock AS [Quantity], unitsinstock AS [ReceivedQuantity] FROM Table_1");
        }
    }
}
