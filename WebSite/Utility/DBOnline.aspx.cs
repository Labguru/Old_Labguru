using Microsoft.Web.Administration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DentaSoft
{
    public partial class DBOnline : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DentaSoftConnectionString"].ConnectionString);
                SqlCommand cmd = new SqlCommand();
                if (Request["Flag"] != null)
                {
                    if (Request["Flag"] == "5")
                    {
                        ddlAppPool.Visible = true;
                        FillAppPools();
                        return;
                    }
                    Exprot.Visible = true;
                    if (Request["Flag"] == "1")
                    {
                        cmd.CommandText = "SELECT name as [Database Name],state_desc as [Database State],create_date as [Database Created Date] FROM sys.databases ORDER BY 1";
                    }
                    else if (Request["Flag"] == "2")
                    {
                        cmd.CommandText = "SELECT CONVERT(sysname, SERVERPROPERTY('servername')) as [DB Server Name],SERVERPROPERTY('InstanceName') AS [Instance Name],SERVERPROPERTY('ProductVersion') AS [ProductVersion]," +
                                          " SERVERPROPERTY('ProductLevel') AS [ProductLevel],SERVERPROPERTY('Edition') AS Edition,CASE WHEN SERVERPROPERTY('EngineEdition') = 1 THEN 'Personal or Desktop Engine' " +
                                          " WHEN SERVERPROPERTY('EngineEdition') = 2 THEN 'Standard'  WHEN SERVERPROPERTY('EngineEdition') = 3 THEN 'Enterprise'  WHEN SERVERPROPERTY('EngineEdition') = 4 " +
                                          " THEN 'Express' WHEN SERVERPROPERTY('EngineEdition') = 5 THEN 'SQL Database' END AS [EngineEdition], SERVERPROPERTY('ComputerNamePhysicalNetBIOS') AS [HostName],SERVERPROPERTY('HadrManagerStatus') [ServerProperty]";
                    }

                    else if (Request["Flag"] == "3")
                    {
                        cmd.CommandText = "  SELECT CONVERT(sysname, SERVERPROPERTY('servername')) as [DB Server Name],SERVERPROPERTY('InstanceName') AS [Instance Name],m.system_cache_kb," +
                                           " m.system_memory_state_desc,sqlserver_start_time,deadlock_monitor_serial_number,cpu_count, cpu_ticks, m.total_physical_memory_kb," +
                                           " m.total_page_file_kb,m.available_page_file_kb FROM sys.dm_os_sys_info, sys.dm_os_sys_memory m  ";
                    }
                    else if (Request["Flag"] == "4")
                    {
                        cmd.CommandText = "EXEC sys.sp_who";
                    }
                    else if (Request["Flag"] == "6")
                    {
                        cmd.CommandText = "select LoginID,b.Description as [Customer], LoginDateTime from Admin_PortalUser_Login_History a inner join PP_MCustomer b on b.CustomerID = a.CustomerID";
                    }

                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.Connection = con;
                    con.Open();
                    SqlDataReader reader;

                    DataTable MenuDataTable;
                    reader = cmd.ExecuteReader();
                    MenuDataTable = new DataTable("DBTest");
                    ViewState["MenuDataTable"] = MenuDataTable;
                    MenuDataTable.Load(reader);
                    reader.Close();
                    reader = cmd.ExecuteReader();
                    grdTest.DataSource = reader;
                    grdTest.DataBind();
                    con.Dispose();
                }
            }


        }
        protected void grdTest_Sorting(object sender, GridViewSortEventArgs e)
        {

        }
        public void FillAppPools()
        {
            //ServerManager serverManager = new ServerManager();
            //ApplicationPoolCollection appPools = serverManager.ApplicationPools;
            //int i = 0;
            //foreach (ApplicationPool ap in appPools)
            //{
            //    ddlAppPool.Items.Insert(i, new ListItem(ap.Name, ap.Name));
            //    i++;
            //}
            ddlAppPool.Items.Insert(0,new ListItem ("Labguru_Laxmi","Labguru Laxmi"));
            ddlAppPool.Items.Insert(0, new ListItem("Labguru_uat", "Labguru Illusion"));
            
                
        }

        protected void ddlAppPool_SelectedIndexChanged(object sender, EventArgs e)
        {
            RecycleAppPool();
        }

        public void RecycleAppPool()
        {
            ServerManager serverManager = new ServerManager();
            ApplicationPool appPool = serverManager.ApplicationPools[ddlAppPool.SelectedItem.Value];
            if (appPool != null)
            {
                if (appPool.State == ObjectState.Stopped)
                {
                    appPool.Start();
                }
                else
                {
                    appPool.Recycle();
                }
            }
        }
        protected void ExportToExcel(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = (ViewState["MenuDataTable"] as DataTable).Copy();

            if ((ViewState["MenuDataTable"] as DataTable).Rows.Count > 0)
            {
                string FileName = "Export";

                string attachment = "attachment; filename=" + FileName + ".xls";
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                foreach (DataColumn dc in dt.Columns)
                {
                    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
                int i;
                foreach (DataRow dr in dt.Rows)
                {
                    sTab = "";
                    for (i = 0; i < dt.Columns.Count; i++)
                    {
                        HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                }
                HttpContext.Current.Response.End();
            }
        }



    }
}