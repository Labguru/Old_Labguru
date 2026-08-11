using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL_ProductionPlanning
{
    public class ReportComponent
    {
        public ReportDocument Export_PP_Delivery(ReportDocument myReportDocument, Job_Delivery_Input objInput)
        {
            try
            {

                PP_Common_Reports obj = new PP_Common_Reports();
                myReportDocument = obj.Show_RPT_PP_Delivery_Challan_Bulk_Export(null, null, myReportDocument, objInput.SSCID, 1, 1, 1,
               objInput.OrganizationUnitID, objInput.LoginUserID, objInput.RefDocID, objInput.CompanyID, objInput.RefDocReferenceID, "", "", false, 0, 0, null);
            }
            catch (Exception)
            {
                return myReportDocument;
            }
            return myReportDocument;
        }
        public ReportDocument Export_PP_JobOut(ReportDocument myReportDocument, Job_Delivery_Input objInput)
        {
            try
            {

                PP_Common_Reports obj = new PP_Common_Reports();
                myReportDocument = obj.Export_RPT_PP_JobOut_Challan(null, null, myReportDocument, objInput.SSCID, 1, 1, 1,
               objInput.OrganizationUnitID, objInput.LoginUserID, objInput.RefDocID, objInput.CompanyID, objInput.RefDocReferenceID, "", "", false, 0, 0, null);
            }
            catch (Exception)
            {
                return myReportDocument;
            }
            return myReportDocument;
        }

        public ReportDocument Export_PP_JobDispatch(ReportDocument myReportDocument, Job_Delivery_Input objInput)
        {
            try
            {

                PP_Common_Reports obj = new PP_Common_Reports();
                myReportDocument = obj.Export_PP_JobDispatch(null, null, myReportDocument, objInput.SSCID, 1, 1, 1,
               objInput.OrganizationUnitID, objInput.LoginUserID, objInput.RefDocID, objInput.CompanyID, objInput.RefDocReferenceID, "", "", false, 0, 0, null);
            }
            catch (Exception)
            {
                return myReportDocument;
            }
            return myReportDocument;
        }
    }

    public class Job_Delivery_Input
    {
        
        public short QueueID { get; set; }
        public short SSCID { get; set; }
        public int RefDocID { get; set; }
        public int RefDocReferenceID { get; set; }
        public string TransactionNumber { get; set; }
        public int FolderID { get; set; }
        public int CompanyID { get; set; }

        public string CompanyCode { get; set; }
        
        public int OrganizationUnitID { get; set; }
        public short LoginUserID { get; set; }
        public string FilePath { get; set; }

        public string StorageConnectionString { get; set; }

        public string AzureFolderPath { get; set; }
        public string AzurePath { get; set; }

        

    }
}
