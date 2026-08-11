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

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_TStockTransferOrder : System.Web.UI.Page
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
        protected void OrderDetails_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            grdOrderDetails.DataSource = GetDataTable("SELECT Productname AS [KitCode], Productname AS [ItemCode], Productname AS [ItemDescription], Productname AS UOM, 0 AS [RequiredQty], StartDate As [RequiredDate], 0 AS [PendingQty], productname AS [ShippingWHCode], Productname AS [ReceivingWHCode], 0 AS [StockAvailabel], Productname AS [Remark] FROM Table_1");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Fill_Combo();
        }
        protected void Fill_Combo()
        {
            //BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_refdoctype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 3006, 3006, BL_Common.Login_Information.LoginLanguageID, true);//Software Subcomponet ID is required
        }
        private void Clear_Page_Control()
        {
            cmbOrderType.Text = "";
            cmbNumberingType.Text = "";
            cmbOrderNo.Text = "";
            dtpOrderDate.Clear();
            txtReferenceEntryNumber.Text = "";
            dtpEntryDate.Clear();
            cmbRefDocType.Text = "";
            cmbRefDocNo.Text = "";
            cmbShippingPoint.Text = "";
            cmbReceivingPoint.Text = "";
            txtParticulars.Text = "";
            
            cmbKit.Text = "";
            txtQuantity.Text = "";

            lblCreatedBy.Text = "";
            lblCreationDate.Text = "";
            lblModificationDate.Text = "";
            lblModifyBy.Text = "";
        }

        private void Set_Control_Value_From_DataSet()
        {
            DataSet ds = new DataSet();
            cmbOrderType.SelectedValue = ds.Tables[0].Rows[0]["OrderType"].ToString();
            cmbNumberingType.SelectedValue = ds.Tables[0].Rows[0]["NumberingTypeID"].ToString();
            cmbOrderNo.SelectedValue = ds.Tables[0].Rows[0]["OrderNo"].ToString();
            //dtpOrderDate.Clear();
            txtReferenceEntryNumber.Text = ds.Tables[0].Rows[0]["ReferenceEntryNumber"].ToString();
            //dtpEntryDate.Clear();
            cmbRefDocType.SelectedValue = ds.Tables[0].Rows[0]["RefDocTypeID"].ToString();
            cmbRefDocNo.SelectedValue = ds.Tables[0].Rows[0]["RefDocNoID"].ToString();
            cmbShippingPoint.SelectedValue = ds.Tables[0].Rows[0]["ShippingPointID"].ToString();
            cmbReceivingPoint.SelectedValue = ds.Tables[0].Rows[0]["ReceivingPointID"].ToString();
            txtParticulars.Text = ds.Tables[0].Rows[0]["Remark"].ToString();

            cmbKit.SelectedValue = ds.Tables[0].Rows[0]["KitID"].ToString();
            txtQuantity.Text = ds.Tables[0].Rows[0]["Quantity"].ToString();

            lblCreatedBy.Text = ds.Tables[0].Rows[0]["CreatedBy"].ToString();
            lblCreationDate.Text = ds.Tables[0].Rows[0]["CreationDate"].ToString();
            lblModificationDate.Text = ds.Tables[0].Rows[0]["ModificationDate"].ToString();
            lblModifyBy.Text = ds.Tables[0].Rows[0]["ModifyBy"].ToString();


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
