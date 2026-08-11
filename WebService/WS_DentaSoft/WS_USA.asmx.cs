using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using System.Web.UI;
using BL_Common;


namespace WS_DentaSoft
{
    /// <summary>
    /// Summary description for WS_USA
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_USA : System.Web.Services.WebService
    {
        [WebMethod]
        public DataSet Get_Screen_Initial_Information
           (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
               byte varLoginLanguageID,
               int varLoginUserID,
               byte varRoleTypeID)
        {
            DataSet Sql_MyDataSet;
            BL_Common.Common clsCommon = new BL_Common.Common();

            Sql_MyDataSet = clsCommon.Get_Screen_Initial_Information(Session, (short)varSoftwareSubComponentID, varLoginLanguageID, varLoginUserID, varRoleTypeID);

            return Sql_MyDataSet;
        }

        [WebMethod]
        public BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful PP_TJobInquiry_Search
        (
           int varCustomerID,
           string varPateintName,
           string varMobileNo,
           DateTime varFromDate,
           DateTime varToDate,
           string ImpressionNo,int varThirdPartylab,int varStatusID,
           out DataSet returnDataSet,
           out SqlDataAdapter returnDataAdapter
          )
        {
            BL_USA.USA.Initialize_ClsPP_TJobInquiry_USA();

            return BL_USA.USA.ClsPP_TJobInquiry_USA.Search(varCustomerID, varPateintName,
               varMobileNo, varFromDate, varToDate, ImpressionNo, varThirdPartylab, varStatusID, out returnDataSet, out returnDataAdapter);
        }
    }
}
