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

namespace DentaSoft.Account
{
    public partial class pg_fi_aa_TSuspensionPeriod : System.Web.UI.Page
    {
        ////clsGeneral objclsGeneral = new clsGeneral();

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
        protected void AssetInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdAssetInformation.DataSource = GetDataTable("SELECT Productname AS [AssetNo], Productname AS [TagNo], Productname AS [DepnCategory], Productname AS [CostCenter], productname AS [AssetLocation]  FROM Table_1");
        }
        protected void grdAssetDetails_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdAssetDetails.DataSource = GetDataTable("SELECT Productname AS [SuspensionNo], Productname AS [Description], Productname AS [AssetNo], Productname AS [TagNo], StartDate AS [SuspensionStartDate], StartDate AS [SuspensionEndDate], Productname AS [DepnCategory], Productname AS [CostCenter], productname AS [AssetLocation] FROM Table_1");
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Fill_Combo();
        }
        protected void Fill_Combo()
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
