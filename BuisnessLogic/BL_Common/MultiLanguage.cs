
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Telerik.Web.UI;
using System.Collections;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace BL_Common
{
    public class MultiLanguage
    {
        //SqlTransaction SQL_MyTran;
        const string ColName_Description = "Description";
        const string ColName_Remark = "Remark";
        const string ColName_ReferenceEntryNumber = "ReferenceEntryNumber";
        const string ColName_SupplierItemNumber = "SupplierItemNumber";
        const string ColName_SupplierItemName = "SupplierItemName";
        const string ColName_SupplierGroup = "SupplierGroup";
        const string ColName_SupplierSubRange = "SupplierSubRange";
        const string ColName_ModuleSerialNo = "ModuleSerialNo";
        const string ColName_ModuleDetailID = "ModuleDetailID_Old";


        private static string varCompulsaryColumnName;
        private static string varAvailableColumn;

        public static string CompulsaryColumnName
        {
            get
            {
                return varCompulsaryColumnName;
            }
        }

        public static string AvailableColumn
        {
            get
            {
                return varAvailableColumn;
            }
        }

        public static void Set_MultiLanguage_Properties(short varSoftwareSubComponent, bool varForHeader)
        {
            if (varForHeader == true)
            {
                switch (varSoftwareSubComponent)
                {
                    case (short)Common.Enum_SoftwareSubComponent.Admin_MRole:
                    case (short)Common.Enum_SoftwareSubComponent.Admin_MCompany:
                    case (short)Common.Enum_SoftwareSubComponent.PP_MProductCategory:
                    case (short)Common.Enum_SoftwareSubComponent.PP_MProductGroup:
                        varCompulsaryColumnName = ColName_Description;
                        varAvailableColumn = ColName_Description;
                        break;
                }
            }
            else
            {
                switch (varSoftwareSubComponent)
                {
                    //case (short)Common.Enum_SoftwareSubComponent.MM_MSupplierItemInformation:
                    //    varCompulsaryColumnName = ColName_SupplierItemName;
                    //    varAvailableColumn = ColName_SupplierItemNumber + "," + ColName_SupplierItemName + "," + ColName_SupplierGroup + "," + ColName_SupplierSubRange;
                    //    break;

                    case (short)Common.Enum_SoftwareSubComponent.FI_ACC_MBankCashAccountDefinition_BankChargeType:

                        varCompulsaryColumnName = ColName_Description;
                        varAvailableColumn = ColName_Description;
                        break;

                }
            }
        }

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Get_OtherLanguage_DetailText(System.Web.SessionState.HttpSessionState Session, DataTable DataTable_Screen_Initial_Information, GridCommandItem item, byte varControlState)
        {
            DataRow[] dr;

            string varControlName = "lnkbtnAddRecord";
            string varFixedColumnText = "lblFixedColumnText";
            string vartblCommandItem = "tblCommandItem";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
            {
                if (varControlName != "")
                {
                    dr = DataTable_Screen_Initial_Information.Select("ControlID = '" + varControlName + "' and ControlState = " + varControlState + "");

                    if (item.FindControl(varControlName) is  LinkButton)
                    {
                        if (dr.Length > 0)
                        {
                            (item.FindControl(varControlName) as LinkButton).Text = dr[0]["ControlValue"].ToString();
                        }
                    }
                }

                if (varFixedColumnText != "")
                {
                    dr = DataTable_Screen_Initial_Information.Select("ControlID = '" + varFixedColumnText + "' and ControlState = " + varControlState + "");

                    if (item.FindControl(varFixedColumnText) is Label)
                    {
                        if (dr.Length > 0)
                        {
                            (item.FindControl(varFixedColumnText) as Label).Text = dr[0]["ControlValue"].ToString();
                        }
                    }
                }
                if (item.FindControl(vartblCommandItem) is System.Web.UI.HtmlControls.HtmlTable)
                {
                    (item.FindControl(vartblCommandItem) as System.Web.UI.HtmlControls.HtmlTable).Attributes["dir"] = "rtl";
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        #region Other_Language_Saving_Validation


        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Other_Language_Saving_Validation(System.Web.SessionState.HttpSessionState Session, RadAjaxManager ajxmngr, ref DataSet SQL_Other_Language_DataSet, DataTable DataTable_Common_Error_Msg_Session, byte varSoftwareComponentID, short varSoftwareSubComponentID, int varModuleID, int varModuleReferenceID, short varSoftwareSubComponent_Functions)
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
            //{
            //    if (SQL_Other_Language_DataSet == null)
            //    {
            //        SQL_Other_Language_DataSet = BL_Common.MultiLanguage.Search(Session, varSoftwareSubComponentID, varModuleID, varModuleReferenceID, varSoftwareSubComponent_Functions);
            //        return Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_Other_Language_DataSet, DataTable_Common_Error_Msg_Session, varSoftwareComponentID, varSoftwareSubComponentID, varModuleID, varModuleReferenceID, varSoftwareSubComponent_Functions);
            //    }
            //    else
            //    {
            //        DataRow[] dr;
            //        dr = SQL_Other_Language_DataSet.Tables[0].Select("LanguageID = " + objLogin_Information.OrganizationLanguageID);

            //        BL_Common.MultiLanguage.Set_MultiLanguage_Properties(varSoftwareComponentID, varSoftwareSubComponentID, true, varSoftwareSubComponent_Functions);
            //        if (BL_Common.MultiLanguage.CompulsaryColumnName != null)
            //        {
            //            string[] varCompulsaryColumn = BL_Common.MultiLanguage.CompulsaryColumnName.Split(',');

            //            for (int i = 0; i < varCompulsaryColumn.Length; i++)
            //            {
            //                if (dr[0][varCompulsaryColumn[i]].ToString() == "")
            //                {
            //                    ajxmngr.Alert(varCompulsaryColumn[i].ToString() + DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CompulsaryField]["Description"].ToString());
            //                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //                }
            //            }
            //        }
            //    }
            //}
            //if (SQL_Other_Language_DataSet == null)
            //{
            //    SQL_Other_Language_DataSet = BL_Common.MultiLanguage.Search(Session, varSoftwareSubComponentID, varModuleID, varModuleReferenceID, varSoftwareSubComponent_Functions);
            //    return Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_Other_Language_DataSet, DataTable_Common_Error_Msg_Session, varSoftwareComponentID, varSoftwareSubComponentID, varModuleID, varModuleReferenceID, varSoftwareSubComponent_Functions);
            //}

            //if (SQL_Other_Language_DataSet != null)
            //{
            //    BL_Common.MultiLanguage.Set_MultiLanguage_Properties(varSoftwareComponentID, varSoftwareSubComponentID, true, varSoftwareSubComponent_Functions);
            //    if (BL_Common.MultiLanguage.UniqueColumnName != null)
            //    {
            //        DataRow[] dr1;
            //        dr1 = SQL_Other_Language_DataSet.Tables[0].Select("LanguageID <> " + objLogin_Information.OrganizationLanguageID);
            //        if (dr1.Length > 0)
            //        {
            //            bool varRetrunVal = false;
            //            int varRowNo = 0;

            //            string[] varUniqueColumnName = BL_Common.MultiLanguage.UniqueColumnName.Split(',');

            //            for (int i = 0; i < dr1.Length; i++)
            //            {
            //                for (int j = 0; j < varUniqueColumnName.Length; j++)
            //                {
            //                    if (dr1[i][varUniqueColumnName[j]].ToString() != "")
            //                    {
            //                        SqlCommand SQL_MyCommand = new SqlCommand();
            //                        SQL_MyCommand.CommandType = CommandType.Text;
            //                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
            //                        SQL_MyCommand.Connection = new System.Data.SqlClient.SqlConnection(BL_Common.Login_Information.varConnectionString);

            //                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
            //                        {
            //                            SQL_MyCommand.Connection.Open();
            //                        }

            //                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
            //                        SQL_MyCommand.Parameters.AddWithValue("@SituationID", varSoftwareSubComponent_Functions);
            //                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
            //                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
            //                        SQL_MyCommand.Parameters.AddWithValue("@LanguageID", dr1[i]["LanguageID"].ToString());
            //                        SQL_MyCommand.Parameters.AddWithValue("@Description", dr1[i][varUniqueColumnName[j]].ToString());

            //                        SQL_MyCommand.CommandText = "Select" + BL_Common.Common.Const_Database_User + ".[fn_check_Common_I18N_fieldvalue_Description_Exists](@SoftwareSubComponentID, @SituationID, @ModuleID, @ModuleReferenceID, @LanguageID, @Description)";

            //                        varRetrunVal = Convert.ToBoolean(SQL_MyCommand.ExecuteScalar());
            //                        if (varRetrunVal == true)
            //                        {
            //                            varRowNo = j;
            //                        }
            //                    }
            //                }
            //            }
            //            if (varRetrunVal == true)
            //            {
            //                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey_OtherLanguage]["Description"].ToString() + " " + varUniqueColumnName[varRowNo].ToString());
            //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //            }
            //        }
            //    }
            //}

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Grid_Column_Required_Properties

        public static void Set_Grid_Column_Required_Properties(RadGrid rdGrid, short varSoftwareSubComponent, bool varForHeader)
        {
            BL_Common.MultiLanguage.Set_MultiLanguage_Properties(varSoftwareSubComponent, varForHeader);
            string[] varColumn_Unique_Name = BL_Common.MultiLanguage.AvailableColumn.Split(',');
            string[] varCompulsary_Column = null;
            if (BL_Common.MultiLanguage.CompulsaryColumnName != null)
            {
                varCompulsary_Column = BL_Common.MultiLanguage.CompulsaryColumnName.Split(',');
            }
            foreach (GridColumn column in rdGrid.Columns)
            {
                //setting column visible or not.
                for (int i = 0; i < varColumn_Unique_Name.Length; i++)
                {
                    if (column.UniqueName == varColumn_Unique_Name[i])
                    {
                        column.Visible = true;
                    }
                }
                //setting compulsary column header text as bold

                if (varCompulsary_Column != null)
                {
                    for (int i = 0; i < varCompulsary_Column.Length; i++)
                    {
                        if (column.UniqueName == varCompulsary_Column[i])
                        {
                            column.HeaderStyle.Font.Bold = true;
                        }
                    }
                }
            }
        }

        #endregion

        #region Interchange_Data_Languagewise

        public static ArrayList Interchange_Data_Languagewise(System.Web.SessionState.HttpSessionState Session, DataSet SQL_MyDataSet_LanguageSetting_Information, short varSoftwareSubcomponentID, int varModuleID, int varModuleReferenceID, params object[] arrArgument)
        {
            ArrayList arr = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                DataRow[] dr = null;
                dr = SQL_MyDataSet_LanguageSetting_Information.Tables[0].Select("LanguageID = " + objLogin_Information.OrganizationLanguageID);

                if (arrArgument.GetUpperBound(0) != -1)
                {
                    for (int j = 0; j < arrArgument.Length; j++)
                    {
                        if (arrArgument[j] != null)
                        {
                            arr.Add(SQL_MyDataSet_LanguageSetting_Information.Tables[0].Rows[0][j + 1]);
                            dr[0][j + 1] = arrArgument[j];
                        }
                    }
                    dr[0][0] = Convert.ToByte(objLogin_Information.LoginLanguageID);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return arr;
        }

        #endregion

        #region Header_MultiLanguage_Save_Search

        public static int Save_Other_Language_Information
            (short varSoftwareSubComponentID,
                int varModuleID,
                int varModuleReferenceID,
                bool varFromAmendment,
                DataTable SQL_MyDataTable,
                SqlTransaction SQL_MyTran)
        {
            SqlCommand SQL_MyCommand;
            int returnVal = 0;

            try
            {
                for (int i = 0; i < SQL_MyDataTable.Rows.Count; i++)
                {
                    //insert
                    if (
                        ((Convert.ToInt32(SQL_MyDataTable.Rows[i]["ModuleID"]) == 0) || (varFromAmendment == true))
                        && (
                                (SQL_MyDataTable.Rows[i]["Description"].ToString() != "" && SQL_MyDataTable.Rows[i]["Description_Old"].ToString() == "")
                            || (SQL_MyDataTable.Rows[i]["Remark"].ToString() != "" && SQL_MyDataTable.Rows[i]["Remark_Old"].ToString() == "")
                            || (SQL_MyDataTable.Rows[i]["ReferenceEntryNumber"].ToString() != "" && SQL_MyDataTable.Rows[i]["ReferenceEntryNumber_Old"].ToString() == "")
                            || (SQL_MyDataTable.Rows[i]["ContactPerson"].ToString() != "" && SQL_MyDataTable.Rows[i]["ContactPerson_Old"].ToString() == "")
                            || (SQL_MyDataTable.Rows[i]["CustomerDocumentNumber"].ToString() != "" && SQL_MyDataTable.Rows[i]["CustomerDocumentNumber_Old"].ToString() == "")
                            || (SQL_MyDataTable.Rows[i]["Branch"].ToString() != "" && SQL_MyDataTable.Rows[i]["Branch_Old"].ToString() == "")
                            )
                        )
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_Common_I18N_fieldvalue";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(SQL_MyDataTable.Rows[i]["LanguageID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@Description", SQL_MyDataTable.Rows[i]["Description"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataTable.Rows[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", SQL_MyDataTable.Rows[i]["ReferenceEntryNumber"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", SQL_MyDataTable.Rows[i]["ContactPerson"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CustomerDocumentNumber", SQL_MyDataTable.Rows[i]["CustomerDocumentNumber"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@Branch", SQL_MyDataTable.Rows[i]["Branch"].ToString());

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    else
                    {
                        //update
                        if (
                            (SQL_MyDataTable.Rows[i]["Description"].ToString() != "" && (SQL_MyDataTable.Rows[i]["Description"].ToString() != SQL_MyDataTable.Rows[i]["Description_Old"].ToString()))
                        || (SQL_MyDataTable.Rows[i]["Remark"].ToString() != "" && (SQL_MyDataTable.Rows[i]["Remark"].ToString() != SQL_MyDataTable.Rows[i]["Remark_Old"].ToString()))
                        || (SQL_MyDataTable.Rows[i]["ReferenceEntryNumber"].ToString() != "" && (SQL_MyDataTable.Rows[i]["ReferenceEntryNumber"].ToString() != SQL_MyDataTable.Rows[i]["ReferenceEntryNumber_Old"].ToString()))
                        || (SQL_MyDataTable.Rows[i]["ContactPerson"].ToString() != "" && (SQL_MyDataTable.Rows[i]["ContactPerson"].ToString() != SQL_MyDataTable.Rows[i]["ContactPerson_Old"].ToString()))
                        || (SQL_MyDataTable.Rows[i]["CustomerDocumentNumber"].ToString() != "" && (SQL_MyDataTable.Rows[i]["CustomerDocumentNumber"].ToString() != SQL_MyDataTable.Rows[i]["CustomerDocumentNumber_Old"].ToString()))
                        || (SQL_MyDataTable.Rows[i]["Branch"].ToString() != "" && (SQL_MyDataTable.Rows[i]["Branch"].ToString() != SQL_MyDataTable.Rows[i]["Branch_Old"].ToString()))

                        )
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_update_Common_I18N_fieldvalue";
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                            SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(SQL_MyDataTable.Rows[i]["LanguageID"].ToString()));
                            SQL_MyCommand.Parameters.AddWithValue("@Description", SQL_MyDataTable.Rows[i]["Description"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@Remark", SQL_MyDataTable.Rows[i]["Remark"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@ReferenceEntryNumber", SQL_MyDataTable.Rows[i]["ReferenceEntryNumber"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@ContactPerson", SQL_MyDataTable.Rows[i]["ContactPerson"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@CustomerDocumentNumber", SQL_MyDataTable.Rows[i]["CustomerDocumentNumber"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@Branch", SQL_MyDataTable.Rows[i]["Branch"].ToString());

                            //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        //delete
                        if (
                            (SQL_MyDataTable.Rows[i]["Description"].ToString() == "" && SQL_MyDataTable.Rows[i]["Description_Old"].ToString() != "")
                        || (SQL_MyDataTable.Rows[i]["Remark"].ToString() == "" && SQL_MyDataTable.Rows[i]["Remark_Old"].ToString() != "")
                        || (SQL_MyDataTable.Rows[i]["ReferenceEntryNumber"].ToString() == "" && SQL_MyDataTable.Rows[i]["ReferenceEntryNumber_Old"].ToString() != "")
                        )
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_delete_Common_I18N_fieldvalue";
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                            SQL_MyCommand.Parameters.AddWithValue("@LanguageID", Convert.ToByte(SQL_MyDataTable.Rows[i]["LanguageID"].ToString()));

                            //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            SQL_MyCommand.Connection = SQL_MyTran.Connection;
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public static DataSet Search
            (short varSoftwareSubcomponentID,
                byte varOrganizationLanguageID,
                byte varLoginLanguageID,
                int varModuleID,
                int varModuleReferenceID)
        {
            SqlDataAdapter SQL_MyDataAdapter;
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Common_I18N_fieldvalue";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                SQL_MyDataAdapter = null;
            }
            return returnDataSet;
        }


        public static DataSet SearchDetail
                (short varSoftwareSubcomponentID,
                    byte varOrganizationLanguageID,
                    byte varLoginLanguageID,
                    int varModuleDetailID,
                    int varModuleReferenceID,
                    params SqlTransaction[] sqlTransaction)
        {
            SqlDataAdapter SQL_MyDataAdapter;
            DataSet returnDataSet = new DataSet();
            SqlTransaction SQL_MyTran;
            int returnval = 0;
            SQL_MyDataAdapter = new SqlDataAdapter();
            SQL_MyDataAdapter.SelectCommand = new SqlCommand();
            try
            {

                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Common_I18N_fieldvaluedetail";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Closed)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Open();
                }
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationLanguageID", varOrganizationLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleDetailID", varModuleDetailID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);

                if (sqlTransaction.GetUpperBound(0) == 0)
                {
                    SQL_MyDataAdapter.SelectCommand.Transaction = sqlTransaction[0];
                    SQL_MyDataAdapter.Fill(returnDataSet);
                }
                else
                {

                    //New Added Code//
                    SQL_MyTran = SQL_MyDataAdapter.SelectCommand.Connection.BeginTransaction();
                    SQL_MyDataAdapter.SelectCommand.Transaction = SQL_MyTran;
                    SQL_MyDataAdapter.Fill(returnDataSet);
                }
                if (sqlTransaction.GetUpperBound(0) == 0)
                {
                    // we can't commit/rollback trannsaction here..........
                }
                else
                {
                    if (returnval == 0)
                    {
                        SQL_MyDataAdapter.SelectCommand.Transaction.Commit();
                    }
                    else
                    {
                        SQL_MyDataAdapter.SelectCommand.Transaction.Rollback();
                    }
                }


            }
            catch (Exception ex)
            {
                returnDataSet = null;
                SQL_MyDataAdapter.SelectCommand.Transaction.Rollback();
                throw ex;
            }
            finally
            {
                if (sqlTransaction.GetUpperBound(0) == 0)
                {

                }
                else
                {
                    if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                    {
                        SQL_MyDataAdapter.SelectCommand.Connection.Dispose();
                    }
                }
                SQL_MyDataAdapter = null;


            }
            return returnDataSet;
        }




        #endregion

        #region Address_Contact_MultiLanguage_Save_Search

        public static int Save_Other_Language_Information_AddressContact
            (
                System.Web.SessionState.HttpSessionState Session,
                short varSoftwareSubComponentID,
                int varModuleID,
                int varModuleReferenceID,
                int varCreatedByID,
                int varModifyByID,
                DataTable SQL_MyDataTable,
                SqlTransaction SQL_MyTran)
        {
            SqlCommand SQL_MyCommand;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            int returnVal = 0;
            try
            {
                for (int i = 0; i < SQL_MyDataTable.Rows.Count; i++)
                {
                    //if ((Convert.ToInt32(SQL_MyDataTable.Rows[i]["ClassDetailInformationID"].ToString()) == 0) && SQL_MyDataTable.Rows[i]["Charvalue"].ToString() != "")
                    if (SQL_MyDataTable.Rows[i]["Charvalue"].ToString() != "" && SQL_MyDataTable.Rows[i]["Charvalue_Old"].ToString() == "")
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_Admin_mclassdetailInformation_I18N";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@InfoTypeID", SQL_MyDataTable.Rows[i]["InfoTypeID"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@LanguageID", objLogin_Information.LoginLanguageID);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@LanguageID", Convert.ToByte(SQL_MyDataTable.Rows[i]["LanguageID"].ToString()));
                        }
                        SQL_MyCommand.Parameters.AddWithValue("@ClassAttributeID", SQL_MyDataTable.Rows[i]["ClassAttributeID"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ClassManagementID", SQL_MyDataTable.Rows[i]["ClassManagementID"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CharValue", SQL_MyDataTable.Rows[i]["CharValue"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@CreatedbyID", varCreatedByID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);

                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    //else if (Convert.ToInt32(SQL_MyDataTable.Rows[i]["ClassDetailInformationID"].ToString()) != 0 && SQL_MyDataTable.Rows[i]["CharValue"].ToString() != SQL_MyDataTable.Rows[i]["CharValue_Old"].ToString())
                    else if ((SQL_MyDataTable.Rows[i]["CharValue"].ToString() != SQL_MyDataTable.Rows[i]["CharValue_Old"].ToString()) && (SQL_MyDataTable.Rows[i]["CharValue"].ToString() != "" && SQL_MyDataTable.Rows[i]["CharValue_Old"].ToString() != ""))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_update_Admin_mclassdetailInformation_I18N";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(SQL_MyDataTable.Rows[i]["LanguageID"].ToString()));
                        }
                        SQL_MyCommand.Parameters.AddWithValue("@CharValue", SQL_MyDataTable.Rows[i]["CharValue"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@ModifyByID", varModifyByID);
                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    //else if (Convert.ToInt32(SQL_MyDataTable.Rows[i]["ClassDetailInformationID"].ToString()) != 0 && SQL_MyDataTable.Rows[i]["CharValue"].ToString() == "")
                    else if ((SQL_MyDataTable.Rows[i]["CharValue"].ToString() != SQL_MyDataTable.Rows[i]["CharValue_Old"].ToString()) && (SQL_MyDataTable.Rows[i]["CharValue"].ToString() == "" && SQL_MyDataTable.Rows[i]["CharValue_Old"].ToString() != ""))
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_delete_Admin_mclassdetailInformation_I18N";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleID", varModuleID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", objLogin_Information.LoginLanguageID);
                        }
                        else
                        {
                            SQL_MyCommand.Parameters.AddWithValue("@LoginLanguageID", Convert.ToByte(SQL_MyDataTable.Rows[i]["LanguageID"].ToString()));
                        }
                        //SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        SQL_MyCommand.Connection = SQL_MyTran.Connection;
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }

        public static DataSet Search_Other_Language_Information_AddressContact
        (
            byte varOrganizationlanguageID,
            byte varLoginLanguageID,
            int varLoginUserID,
            short varSoftwareSubcomponentID,
            int varModuleID,
            int varModuleReferenceID)
        {
            SqlDataAdapter SQL_MyDataAdapter;
            DataSet returnDataSet = new DataSet();

            try
            {
                SQL_MyDataAdapter = new SqlDataAdapter();
                SQL_MyDataAdapter.SelectCommand = new SqlCommand();
                SQL_MyDataAdapter.SelectCommand.CommandText = "usp_select_Admin_mclassdetailInformation_I18N";
                SQL_MyDataAdapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                SQL_MyDataAdapter.SelectCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                SQL_MyDataAdapter.SelectCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);

                if (SQL_MyDataAdapter.SelectCommand.Connection.State == ConnectionState.Open)
                {
                    SQL_MyDataAdapter.SelectCommand.Connection.Close();
                }
                SQL_MyDataAdapter.SelectCommand.Connection.Open();

                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@OrganizationlanguageID", varOrganizationlanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginLanguageID", varLoginLanguageID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@LoginUserID", varLoginUserID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubcomponentID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                SQL_MyDataAdapter.SelectCommand.Parameters.AddWithValue("@ModuleID", varModuleID);

                SQL_MyDataAdapter.Fill(returnDataSet);
            }
            catch (Exception ex)
            {
                returnDataSet = null;
                throw ex;
            }
            finally
            {
                SQL_MyDataAdapter = null;
            }
            return returnDataSet;
        }

        #endregion

        #region Save_Other_Language_Information_Detail

        public static int Save_Other_Language_Information_Detail
                (short varSoftwareSubComponentID,
                    int varModuleDetailID,
                    int varModuleReferenceID,
                    short varSerialNo,
                    bool varInsertMode,
                    DataTable SQL_MyDataTable,
                    SqlTransaction SQL_MyTran)
        {
            SqlCommand SQL_MyCommand;
            int returnVal = 0;
            DataRow[] My_DataRow;
            if (varInsertMode == true)
            {
                My_DataRow = SQL_MyDataTable.Select("ModuleDetailID_Old= 0 and ModuleSerialNo = " + varSerialNo);
            }
            else
            {
                My_DataRow = SQL_MyDataTable.Select("ModuleDetailID_Old=" + varModuleDetailID);
            }
            try
            {
                for (int i = 0; i < My_DataRow.Length; i++)
                {
                    //insert
                    if (
                        ((Convert.ToInt32(My_DataRow[i]["ModuleDetailID_Old"]) == 0))
                        && (
                                (My_DataRow[i]["Description"].ToString() != "" && My_DataRow[i]["Description_Old"].ToString() == "")
                            || (My_DataRow[i]["Remark"].ToString() != "" && My_DataRow[i]["Remark_Old"].ToString() == "")
                            || (My_DataRow[i]["SupplierItemNumber"].ToString() != "" && My_DataRow[i]["SupplierItemNumber_Old"].ToString() == "")
                            || (My_DataRow[i]["SupplierItemName"].ToString() != "" && My_DataRow[i]["SupplierItemName_Old"].ToString() == "")
                            || (My_DataRow[i]["SupplierGroup"].ToString() != "" && My_DataRow[i]["SupplierGroup_Old"].ToString() == "")
                            || (My_DataRow[i]["SupplierSubRange"].ToString() != "" && My_DataRow[i]["SupplierSubRange_Old"].ToString() == "")
                             )
                        )
                    {
                        SQL_MyCommand = new SqlCommand();
                        SQL_MyCommand.CommandText = "usp_insert_Common_I18N_fieldvaluedetail";
                        SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                        SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                        SQL_MyCommand.Transaction = SQL_MyTran;

                        SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleDetailID", varModuleDetailID);
                        SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                        SQL_MyCommand.Parameters.AddWithValue("@LanguageID", Convert.ToByte(My_DataRow[i]["LanguageID"].ToString()));
                        SQL_MyCommand.Parameters.AddWithValue("@Description", My_DataRow[i]["Description"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@Remark", My_DataRow[i]["Remark"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierItemNumber", My_DataRow[i]["SupplierItemNumber"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierItemName", My_DataRow[i]["SupplierItemName"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierGroup", My_DataRow[i]["SupplierGroup"].ToString());
                        SQL_MyCommand.Parameters.AddWithValue("@SupplierSubRange", My_DataRow[i]["SupplierSubRange"].ToString());

                        SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                        if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                        {
                            SQL_MyCommand.Connection.Open();
                        }

                        SQL_MyCommand.ExecuteNonQuery();
                    }
                    else
                    {
                        //update
                        if (((My_DataRow[i]["Description"].ToString() != "" && (My_DataRow[i]["Description"].ToString() != My_DataRow[i]["Description_Old"].ToString()))
                        || (My_DataRow[i]["Remark"].ToString() != "" && (My_DataRow[i]["Remark"].ToString() != My_DataRow[i]["Remark_Old"].ToString()))
                        || (My_DataRow[i]["SupplierItemNumber"].ToString() != "" && (My_DataRow[i]["SupplierItemNumber"].ToString() != My_DataRow[i]["SupplierItemNumber_Old"].ToString()))
                        || (My_DataRow[i]["SupplierItemName"].ToString() != "" && (My_DataRow[i]["SupplierItemName"].ToString() != My_DataRow[i]["SupplierItemName_Old"].ToString()))
                        || (My_DataRow[i]["SupplierGroup"].ToString() != "" && (My_DataRow[i]["SupplierGroup"].ToString() != My_DataRow[i]["SupplierGroup_Old"].ToString()))
                        || (My_DataRow[i]["SupplierSubRange"].ToString() != "" && (My_DataRow[i]["SupplierSubRange"].ToString() != My_DataRow[i]["SupplierSubRange_Old"].ToString()))
                        ) && (Convert.ToInt32(My_DataRow[i]["ModuleDetailID_Old"]) != 0))
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_update_Common_I18N_fieldvaluedetail";
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModuleDetailID", varModuleDetailID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                            SQL_MyCommand.Parameters.AddWithValue("@Description", My_DataRow[i]["Description"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@Remark", My_DataRow[i]["Remark"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@SupplierItemNumber", My_DataRow[i]["SupplierItemNumber"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@SupplierItemName", My_DataRow[i]["SupplierItemName"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@SupplierGroup", My_DataRow[i]["SupplierGroup"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@SupplierSubRange", My_DataRow[i]["SupplierSubRange"].ToString());
                            SQL_MyCommand.Parameters.AddWithValue("@LanguageID", My_DataRow[i]["LanguageID"].ToString());

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                        //delete
                        if (
                            (My_DataRow[i]["Description"].ToString() == "" && My_DataRow[i]["Description_Old"].ToString() != "")
                        || (My_DataRow[i]["Remark"].ToString() == "" && My_DataRow[i]["Remark_Old"].ToString() != "")
                        )
                        {
                            SQL_MyCommand = new SqlCommand();
                            SQL_MyCommand.CommandText = "usp_delete_Common_I18N_fieldvaluedetail";
                            SQL_MyCommand.CommandType = CommandType.StoredProcedure;
                            SQL_MyCommand.CommandTimeout = BL_Common.Common.Const_SQLCommand_CommandTimeout;
                            SQL_MyCommand.Transaction = SQL_MyTran;

                            SQL_MyCommand.Parameters.AddWithValue("@SoftwareSubComponentID", varSoftwareSubComponentID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModuleDetailID", varModuleDetailID);
                            SQL_MyCommand.Parameters.AddWithValue("@ModuleReferenceID", varModuleReferenceID);
                            SQL_MyCommand.Parameters.AddWithValue("@LanguageID", Convert.ToByte(My_DataRow[i]["LanguageID"].ToString()));

                            SQL_MyCommand.Connection = new SqlConnection(BL_Common.Login_Information.varConnectionString);
                            if (SQL_MyCommand.Connection.State == ConnectionState.Closed)
                            {
                                SQL_MyCommand.Connection.Open();
                            }

                            SQL_MyCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                returnVal = ex.Number;
            }
            catch
            {
                returnVal = -1;
            }
            return returnVal;
        }
        #endregion

        #region Interchange_Data_Languagewise_Detail

        public static DataSet Interchange_Data_Languagewise_Detail(System.Web.SessionState.HttpSessionState Session, short varSoftwareSubcomponentID, int varModuleDetailID, int varModuleReferenceID, short varSerialNo, SqlTransaction SQL_MyTran, params object[] arrArgument)
        {
            DataRow[] dr = null;
            DataRow dr_NewRow;
            DataSet SQL_MyDataSet_LanguageSetting_Information_Detail = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                SQL_MyDataSet_LanguageSetting_Information_Detail = BL_Common.MultiLanguage.SearchDetail(varSoftwareSubcomponentID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varModuleDetailID, varModuleReferenceID, SQL_MyTran);

                dr = SQL_MyDataSet_LanguageSetting_Information_Detail.Tables[0].Select("LanguageID = " + objLogin_Information.OrganizationLanguageID);
                if (dr.Length > 0)
                {
                    if (arrArgument.GetUpperBound(0) != -1)
                    {
                        for (int j = 0; j < arrArgument.Length; j++)
                        {
                            if (arrArgument[j] != null)
                            {
                                dr[0][j + 1] = arrArgument[j];
                            }
                        }
                        dr[0][0] = Convert.ToByte(objLogin_Information.LoginLanguageID);

                    }
                }
                else
                {
                    dr_NewRow = SQL_MyDataSet_LanguageSetting_Information_Detail.Tables[0].NewRow();
                    for (int j = 0; j < arrArgument.Length; j++)
                    {
                        if (arrArgument[j] != null)
                        {
                            dr_NewRow[j + 1] = arrArgument[j];
                        }
                    }
                    dr_NewRow[0] = Convert.ToByte(objLogin_Information.LoginLanguageID);
                    dr_NewRow[ColName_ModuleSerialNo] = varSerialNo;
                    dr_NewRow[ColName_ModuleDetailID] = varModuleDetailID;
                    SQL_MyDataSet_LanguageSetting_Information_Detail.Tables[0].Rows.Add(dr_NewRow);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return SQL_MyDataSet_LanguageSetting_Information_Detail;
        }

        #endregion

        #region Other_Language_Saving_Validation_Detail

        public static BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Other_Language_Saving_ValidationDetail(System.Web.SessionState.HttpSessionState Session, RadAjaxManager ajxmngr, DataSet SQL_Other_Language_DataSet, DataTable DataTable_Common_Error_Msg_Session, short varSoftwareSubComponentID, int varModuleDetailID, int varModuleReferenceID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
            {
                if (SQL_Other_Language_DataSet == null)
                {
                    SQL_Other_Language_DataSet = BL_Common.MultiLanguage.SearchDetail(varSoftwareSubComponentID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, varModuleDetailID, varModuleReferenceID);
                    return Other_Language_Saving_ValidationDetail(Session, ajxmngr, SQL_Other_Language_DataSet, DataTable_Common_Error_Msg_Session, varSoftwareSubComponentID, varModuleDetailID, varModuleReferenceID);
                }
                else
                {
                    DataRow[] dr;
                    dr = SQL_Other_Language_DataSet.Tables[0].Select("LanguageID = " + objLogin_Information.OrganizationLanguageID);

                    BL_Common.MultiLanguage.Set_MultiLanguage_Properties(varSoftwareSubComponentID, false);
                    string[] varCompulsaryColumn = BL_Common.MultiLanguage.CompulsaryColumnName.Split(',');

                    for (int i = 0; i < varCompulsaryColumn.Length; i++)
                    {
                        if (dr[0][varCompulsaryColumn[i]].ToString() == "")
                        {
                            if (varCompulsaryColumn[i].ToString() == ColName_Description)
                            {
                                ajxmngr.Alert(DataTable_Common_Error_Msg_Session.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DescriptionInOrganizationLanguageCompulsary]["Description"].ToString());
                            }
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion
    }
}
