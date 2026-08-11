using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;

namespace WS_DentaSoft
{
    /// <summary>
    /// Summary description for WS_CallCenter
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class WS_CallCenter : System.Web.Services.WebService
    {

        #region Get_Screen_Initial_Information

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

        #endregion

        #region CC_MRequiredClientConfirmation

        [WebMethod]
        public int CC_MRequiredCutomerConfirmation_Save
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginReferenceID,
                int varOrganizationUnitID,
                int varRequestCreatedByID,
                int varRequestModifyByID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_CallCenter.CallCenter.Initialize_ClsCC_MRequiredClientConfirmation();
            return BL_CallCenter.CallCenter.ClsCC_MRequiredClientConfirmation.Save_Detail_Information((short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginReferenceID, varOrganizationUnitID, varRequestCreatedByID,
                                                                                    varRequestModifyByID, SQL_MyDataSet_Detail_Information);
            
        }



        [WebMethod]
        public int CC_MRequiredCutomerConfirmation_Save_AssignedToEmployee
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubComponentID,
                byte varLoginRoleTypeID,
                int varLoginReferenceID,
                int varOrganizationUnitID,
                int varRequestCreatedByID,
                int varRequestModifyByID,
                DataSet SQL_MyDataSet_Detail_Information)
        {
            BL_CallCenter.CallCenter.Initialize_ClsCC_MRequiredClientConfirmation();
            return BL_CallCenter.CallCenter.ClsCC_MRequiredClientConfirmation.Save_Detail_Information_AssignedToEmployee((short)varSoftwareSubComponentID, varLoginRoleTypeID, varLoginReferenceID, varOrganizationUnitID, varRequestCreatedByID,
                                                                                    varRequestModifyByID, SQL_MyDataSet_Detail_Information);

        }


        [WebMethod]
        public DataSet CC_MRequired_Customer_Confirmation_Search_Detail_Information
            (BL_Common.Common.Enum_SoftwareSubComponent varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageid,
                byte varLoginRoleTypeID,
                int varLoginOrganizationUnitID,
                int varLoginUserid,
                int varCustomerConfirmationID,
                int varReferenceID,
                int varRequestedEmployeeID,
                int varAssignToEmployeeID,
                DateTime varAssignedDate,
                int varJobEntryID,
                int varJobEntryReferenceID,
                int varCountryID,
                int varCustomerID,
                int varBranchID,
                string varReferenceEntryNo,
                byte varAssignedUnAssignedID,
                DateTime varFromDate,
                DateTime varToDatetime,
                out SqlDataAdapter returnDataAdapter)
        {
            DataSet Sql_MyDataSet;
            BL_CallCenter.CallCenter.Initialize_ClsCC_MRequiredClientConfirmation();
            Sql_MyDataSet = BL_CallCenter.CallCenter.ClsCC_MRequiredClientConfirmation.Search((short)varSoftwareSubcomponentID, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid ,
                                                                                                varCustomerConfirmationID, varReferenceID, varRequestedEmployeeID, varAssignToEmployeeID, varAssignedDate, varJobEntryID, varJobEntryReferenceID, varCountryID, varCustomerID, varBranchID,
                                                                                                varReferenceEntryNo,varAssignedUnAssignedID, varFromDate, varToDatetime, out returnDataAdapter);

            return Sql_MyDataSet;
        }

        #endregion

    }
}
