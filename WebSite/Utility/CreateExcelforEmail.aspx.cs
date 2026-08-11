using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DentaSoft.Utility
{
    public partial class CreateExcelforEmail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            ds = new BL_Common.Form_Common_Method().Get_SALESANALYSIS_EMAIL();

            if (ds.Tables[1].Rows.Count > 0)
            {
                var serverFolderPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.SalesAnalysisMail);
                string folderPath = serverFolderPath.Tables[0].Rows[0]["PhysicalFilePath"].ToString();
                string FileNameDate = DateTime.Now.Date.Date.Year + "_" + DateTime.Now.Date.Date.Month + "_" + DateTime.Now.Date.Date.Day;
                string CompleteFileName = folderPath + "SalesAnalysis_" + FileNameDate + ".xlsx";
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                var existingFile = new FileInfo(CompleteFileName);
                if (existingFile.Exists)
                    existingFile.Delete();
                using (ExcelPackage pck = new ExcelPackage(existingFile))
                {
                    for (int i = 1; i < ds.Tables.Count; i++)
                    {
                        if(i == 1)
                        {
                            ds.Tables[i].TableName = "Fall";
                        }
                        else
                        {
                            ds.Tables[i].TableName = "Growth";
                        }
                        ExcelWorksheet ws = pck.Workbook.Worksheets.Add(ds.Tables[i].TableName);
                        ws.Cells["A1"].LoadFromDataTable(ds.Tables[i], true);                       
                    }
                    pck.Save();
                }
            }
        }

    }
}