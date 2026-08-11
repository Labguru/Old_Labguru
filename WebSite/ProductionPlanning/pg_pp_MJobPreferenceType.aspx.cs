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
    public partial class pg_pp_MJobPreferenceType : System.Web.UI.Page
    {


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

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            
        }

        protected void btnExit_Click(object sender, EventArgs e)
        {
            Response.Redirect("pg_Exit.aspx");
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            
        }

        protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        {
            
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            //if ((bool)ViewState["SetReadOnlyColumn"] == true)
            //{
            //    for (int i = 0; i < grdItemInformation.Items.Count; i++)
            //    {
            //        BL_Common.Form_Common_Method.Set_Edit_Delete_Column(grdItemInformation, (Session["SD_MPriceListDetail"] as DataSet), pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
            //    }
            //    ViewState["SetReadOnlyColumn"] = false;
            //}
        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            //    bool varReferenceWise = true;
            //    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfReferencePriceList.Value), false, varReferenceWise);
        }

        protected void grdPreferenceQuestions_NeedDataSource(object source, EventArgs e)
        {
            grdPreferenceQuestions.DataSource = GetDataTable("Select * from auto_pp_jobpreference");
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
    }
}
