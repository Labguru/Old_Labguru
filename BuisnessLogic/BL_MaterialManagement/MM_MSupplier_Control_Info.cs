using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace BL_MaterialManagement
{
    public class MM_MSupplier_Control_Info
    {
        
        //public int Save_Common_Admin_ClassDetailInformation
        //    (
        //        short varSoftwareSubComponentID,
        //        byte varLanguageID,
        //        int varSupplierID,
        //        int varReferenceID,
        //        short objLogin_Information.LoginUserID,
        //        short objLogin_Information.LoginUserID,
        //        DataSet SQL_MyDataSet_Contact_Information,
        //        bool varCheckForTaxUpdate
        //    )
        //{
        //    int returnval = 0;

        //    try
        //    {
        //        SqlConnection My_Connection;
        //        My_Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

        //        if (My_Connection.State == ConnectionState.Closed)
        //        {
        //            My_Connection.Open();
        //        }

        //        SQL_MyTran = My_Connection.BeginTransaction();

        //        returnval = BL_Common.Common_Admin_ClassDetailInformation.Save_Common_Admin_ClassDetailInformation(varSoftwareSubComponentID, varLanguageID, varSupplierID, varReferenceID, objLogin_Information.LoginUserID, SQL_MyDataSet_Contact_Information, varCheckForTaxUpdate, SQL_MyTran);
        //        if (returnval == 0)
        //        {
        //            SQL_MyTran.Commit();
        //        }
        //        else
        //        {
        //            SQL_MyTran.Rollback();
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        returnval = ex.Number;
        //    }
        //    catch
        //    {
        //        returnval = -1;
        //    }
        //    return returnval;
        //}
    }
}
