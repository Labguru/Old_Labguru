using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;


namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_MCustomer_InsuranceInformation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Fill_Combo();
        }
        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }
        private void Clear_Page_Control()
        {
            cmbCompany.Text = "";
            cmbCurrency.Text = "";
            cmbInstitutionNumber.Text = "";
            txtAmountInsured.Text = "";
            txtDeductable.Text = "";
            txtLeadMonths.Text = "";
            txtPolicyNumber.Text = "";
            dtpValidTo.Clear();
            lblCustomerCode.Text = "";
            lblCustomerName.Text = "";
                        
        }
        private void Set_Control_Value_From_DataSet()
        {
            DataSet ds = new DataSet();
           
            cmbCompany.SelectedValue = ds.Tables[0].Rows[0]["CompanyID"].ToString();
            cmbCurrency.SelectedValue = ds.Tables[0].Rows[0]["CurrencyID"].ToString();
            cmbInstitutionNumber.SelectedValue = ds.Tables[0].Rows[0]["InstitutionNumberID"].ToString();
            txtAmountInsured.Text = ds.Tables[0].Rows[0]["AmountInsured"].ToString();
            txtDeductable.Text = ds.Tables[0].Rows[0]["Deductable"].ToString();
            txtLeadMonths.Text = ds.Tables[0].Rows[0]["LeadMonths"].ToString();
            txtPolicyNumber.Text = ds.Tables[0].Rows[0]["PolicyNumber"].ToString();
            dtpValidTo.Clear();
            lblCustomerCode.Text = ds.Tables[0].Rows[0]["CustomerCode"].ToString();
            lblCustomerName.Text = ds.Tables[0].Rows[0]["CustomerName"].ToString();
            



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
