using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;

namespace DentaSoft.Account
{
    public partial class pg_acc_MAssetDisposal : System.Web.UI.Page
    {
        public DataTable GetDataTable(string query)
        {
            String ConnString = ConfigurationManager.ConnectionStrings["METACUBEConnectionString"].ConnectionString;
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

        protected void grdAssetInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdAssetInformation.DataSource = GetDataTable("SELECT Discontinued AS [Edit], Discontinued AS [Delete], ProductName AS [AssetNo], ProductName AS [AssetDescription], ProductName AS [TagNo], ProductName AS [TagDescription], ProductName AS [AssetLocationCode], ProductName AS [AssetClassCode], ProductName AS [CostCenter], ProductName AS [AssetCost], ProductName AS [CumulativeDepretiation], ProductName AS [AssetBookValue], ProductName AS [RetirementType], ProductName AS [RetirementDate], ProductName AS [Customer], ProductName AS [SaleValue], UnitsInStock AS [GainLoss], ProductName AS [InvoiceNo], ProductName AS [Remark] FROM Table_1");
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
        }
        protected void btnExit_Click(object sender, EventArgs e)
        {
        }
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
        }
        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
        }
        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
        }
    }
}
