using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;
using System.IO;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_common_DBStatus : System.Web.UI.Page
    {
        #region Varibles_Declaration
        const byte pconstDataSet_Table_pp_TCheckSMSEmailStatus = 0;

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
                finally
                {

                }
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void ViewChechSMSEmail_Report()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Admin_TDataBase_Status(txtStatus.Text.Trim());

            ViewState["PP_ChckSMSEmailStatus_DataSet"] = SQL_MyDataSet_Detail_Information;
            grdChckSMSEmailStatus.DataSource = SQL_MyDataSet_Detail_Information;
            grdChckSMSEmailStatus.DataBind();
        }


        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                //if (txtStatus.Text != "")
                //{
                    ViewChechSMSEmail_Report();
                //}
                //else
                //{
                //    ajxmngr.Alert("Please Provide Query ");
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
    }
}
