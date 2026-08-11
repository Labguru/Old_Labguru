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
    public partial class pg_acc_MGeneralLedgeAcc_CompanyInfo : System.Web.UI.Page
    {
        //clsGeneral objclsGeneral = new clsGeneral();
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

        protected void grdCostCenter_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdCostCenter.DataSource = GetDataTable("SELECT ProductName AS [CostCenter], ProductName AS [Distribution] FROM Table_1");
        }
        protected void Fill_Combo()
        {

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbPosting,BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Fill_Combo();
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
