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
    public partial class pg_fi_acc_TBankCashDetail : System.Web.UI.Page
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
        protected void grdAddressInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdAddressInformation.DataSource = GetDataTable("SELECT Attribute as [InformationType], '' As [Description] FROM Table_2");
        }
        protected void grdContactInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdContactInformation.DataSource = GetDataTable("SELECT Attribute as [InformationType], '' As [Description] FROM Table_3");
        }
        protected void grdBankBookInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdBankBookInformation.DataSource = GetDataTable("SELECT Discontinued as [Edit], Discontinued as [Delete], Productname AS [BankCode], Productname As [Description], Productname As [BankAccountNo], Productname As [AccountType], Productname As [Currency], Productname As [FinanceBook], Productname As [CreaditLimit] FROM Table_1");
        }
        protected void grdCashBookDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdCashBookDetail.DataSource = GetDataTable("SELECT ProductName as [CashCode], Productname as [Description], Productname AS [Currency], Productname As [FinanceBook], Productname As [Remark], Productname As [AccountBalance] FROM Table_1");
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Fill_Combo();
        }
        protected void grdBankBookInformation_PreRender(object sender, EventArgs e)
        {
            foreach (GridDataItem item in grdBankBookInformation.Items)
                for (int i = 0; i <= 0; i++)
                {
                    item.Edit = true;
                }
            grdBankBookInformation.Rebind();
        }
        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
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
