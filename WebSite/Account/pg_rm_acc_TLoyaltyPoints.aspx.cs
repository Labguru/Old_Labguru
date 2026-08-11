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
    public partial class pg_rm_acc_TLoyaltyPoints : System.Web.UI.Page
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
        protected void grdLoyaltyInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdLoyaltyInformation.DataSource = GetDataTable("SELECT ProductName as [Date], Discontinued as [CustomerCode], ProductName as [CustomerName], ProductName as [MembershipID], ProductName as [TotalEarned], ProductName as [TotalRedeemed], ProductName as [Balance], ProductName as [Value], ProductName as [Units], ProductName as [RefDocumentNumber], ProductName as [ReasonCode], ProductName as [Remark] FROM Table_1");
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
