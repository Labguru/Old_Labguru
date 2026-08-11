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
    public partial class pg_acc_MGeneralLedgerAccount_CostCenterConfiguration : System.Web.UI.Page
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

        protected void grdCostCenter_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdCostCenter.DataSource = GetDataTable("SELECT ProductName AS [CostCenter], ProductName AS [Distribution] FROM Table_1");
        }
       
        protected void grdExcludeCostCenter_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdExcludeCostCenter.DataSource = GetDataTable("SELECT ProductName AS [CostCenter], ProductName AS [AllowSubCostCenter] FROM Table_1");
        }
        protected void grdValidCostCenter_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdValidCostCenter.DataSource = GetDataTable("SELECT ProductName AS [CostCenter], ProductName AS [AllowSubCostCenter] FROM Table_1");
        }

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbPosting, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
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
        protected void btnAddOrganizationUnitwiseInformation_Click(object sender, EventArgs e)
        {
            Response.Redirect("pg_acc_MGeneralLedgerAccount_OrganizationUnitInfo.aspx");
        }
        protected void chkCostCenterStructureIsPredefined_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCostCenterStructureIsPredefined.Checked == true)
            {
                chkCostCenterInformationAbideByFollowingRules.Enabled = false;
                grdValidCostCenter.Enabled = false;
                grdExcludeCostCenter.Enabled = false;

                chkAllowChangeOfDistributionAtVoucherLevel.Enabled = true;
                grdCostCenter.Enabled = true;

            }
            else
            {
                chkCostCenterInformationAbideByFollowingRules.Enabled = true;
                grdValidCostCenter.Enabled = true;
                grdExcludeCostCenter.Enabled = true;
                chkAllowChangeOfDistributionAtVoucherLevel.Enabled = false;
            }
        }


        protected void chkCostCenterInformationAbideByFollowingRules_CheckedChanged1(object sender, EventArgs e)
        {
            if (chkCostCenterInformationAbideByFollowingRules.Checked == true)
            {
                chkCostCenterStructureIsPredefined.Enabled = false;
                grdCostCenter.Enabled = false;

                grdValidCostCenter.Enabled = true;
                grdExcludeCostCenter.Enabled = true;
            }
            else
            {
                chkCostCenterStructureIsPredefined.Enabled = true;
                grdCostCenter.Enabled = true;
            }
        }
        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyCode.Text != "")
            {
                DataRow My_DataRow = null; 
                DataSet My_DataSet = new DataSet();
               // SqlDataAdapter My_SqlDataAdapter;
                //Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCompanyCode.Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
                hdfCompanyID.Value = My_DataRow["ID"].ToString();
                txtCompanyCode.Text = My_DataRow["Code"].ToString();
                txtCompanyDescription.Text = My_DataRow["Description"].ToString();
            }
            else
            {
                txtCompanyCode.Text = "";
                txtCompanyDescription.Text = "";
                hdfCompanyID.Value = "";
            }
        }
    }
}
