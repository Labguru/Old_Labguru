using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MSupplier_BankInformation : System.Web.UI.Page
    {
        //*** Replace MM_MSupplier_BankDetail  With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_Supplier_BankDetail = 0;

        const string pconst_grdBankInformation_Edit = "Edit";
        const string pconst_grdBankInformation_Delete = "Delete";
        const string pconst_grdBankInformation_SupplierBankDetailID = "SupplierBankDetailID";
        const string pconst_grdBankInformation_BankName = "BankName#";
        const string pconst_grdBankInformation_BankName1 = "BankName1#";
        const string pconst_grdBankInformation_BranchCode = "BranchCode#";
        const string pconst_grdBankInformation_BranchDescription = "BranchDescription#";
        const string pconst_grdBankInformation_BranchDescription1 = "BranchDescription1#";
        const string pconst_grdBankInformation_CountryID = "CountryID#";
        const string pconst_grdBankInformation_BankAccount = "BankAccount";
        const string pconst_grdBankInformation_AccountName = "AccountName";
        const string pconst_grdBankInformation_AccountName1 = "AccountName1";
        const string pconst_grdBankInformation_AccountTypeID = "AccountTypeID";
        const string pconst_grdBankInformation_MICRCode = "MICRCode";
        const string pconst_grdBankInformation_IFSCCode = "IFSCCode";
        const string pconst_grdBankInformation_IBAN = "IBAN";
        const string pconst_grdBankInformation_SWIFTCode = "SWIFTCode";
        const string pconst_grdBankInformation_Remark = "Remark";
        const string pconst_grdBankInformation_RemarkOrg = "Remark1";
        const string pconst_grdBankInformation_Language = "Language";
        const string pconst_grdBankInformation_Default = "Default";
        const string pconst_grdBankInformation_Deactivate = "Deactivate";
        const string pconst_grdBankInformation_Createdby = "Createdby";
        const string pconst_grdBankInformation_CreationDate = "CreationDate";
        const string pconst_grdBankInformation_ModifyBy = "ModifyBy";
        const string pconst_grdBankInformation_ModificationDate = "ModificationDate";

        const int pconst_grdBankInformation_ColIndex_Edit = 0;
        const int pconst_grdBankInformation_ColIndex_Delete = 1;
        const int pconst_grdBankInformation_ColIndex_SupplierBankDetailID = 2;
        const int pconst_grdBankInformation_ColIndex_BankName = 3;
        const int pconst_grdBankInformation_ColIndex_BankName1 = 4;
        const int pconst_grdBankInformation_ColIndex_BranchCode = 5;
        const int pconst_grdBankInformation_ColIndex_BranchDescription = 6;
        const int pconst_grdBankInformation_ColIndex_BranchDescription1 = 7;
        const int pconst_grdBankInformation_ColIndex_CountryID = 8;
        const int pconst_grdBankInformation_ColIndex_Country = 9;
        const int pconst_grdBankInformation_ColIndex_BankAccount = 10;
        const int pconst_grdBankInformation_ColIndex_AccountName = 11;
        const int pconst_grdBankInformation_ColIndex_AccountName1 = 12;
        const int pconst_grdBankInformation_ColIndex_AccountTypeID = 13;
        const int pconst_grdBankInformation_ColIndex_AccountType = 14;
        const int pconst_grdBankInformation_ColIndex_MICRCode = 15;
        const int pconst_grdBankInformation_ColIndex_IFSCCode = 16;
        const int pconst_grdBankInformation_ColIndex_IBAN = 17;
        const int pconst_grdBankInformation_ColIndex_SWIFTCode = 18;
        const int pconst_grdBankInformation_ColIndex_Remark = 19;
        const int pconst_grdBankInformation_ColIndex_Remark1 = 20;
        const int pconst_grdBankInformation_ColIndex_Language = 21;
        const int pconst_grdBankInformation_ColIndex_Default = 22;
        const int pconst_grdBankInformation_ColIndex_Deactivate = 23;
        const int pconst_grdBankInformation_ColIndex_Createdby = 24;
        const int pconst_grdBankInformation_ColIndex_CreationDate = 25;
        const int pconst_grdBankInformation_ColIndex_ModifyBy = 26;
        const int pconst_grdBankInformation_ColIndex_ModificationDate = 27;

        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        //int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                rqfvCode.ErrorMessage = (Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            DataSet Sql_MYDatatable = new DataSet();
            WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdBankInformation, false) == false)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["MM_MSupplierBank_Detail"] as DataSet).Tables[0], pconst_grdBankInformation_AccountName, pconst_grdBankInformation_Delete, false) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankInformation, (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[pconstDataSet_Table_Supplier_BankDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdBankInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBankInformation_ColIndex_BranchCode) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankInformation, (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[pconstDataSet_Table_Supplier_BankDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdBankInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBankInformation_ColIndex_BranchDescription) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankInformation, (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[pconstDataSet_Table_Supplier_BankDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdBankInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBankInformation_ColIndex_BranchDescription1) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankInformation, (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[pconstDataSet_Table_Supplier_BankDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdBankInformation_ColIndex_Delete, false, true, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBankInformation_ColIndex_BankAccount) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankInformation, (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[pconstDataSet_Table_Supplier_BankDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdBankInformation_ColIndex_Delete, false, true, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBankInformation_ColIndex_MICRCode) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankInformation, (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[pconstDataSet_Table_Supplier_BankDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdBankInformation_ColIndex_Delete, false, true, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBankInformation_ColIndex_IFSCCode) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankInformation, (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[pconstDataSet_Table_Supplier_BankDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdBankInformation_ColIndex_Delete, false, true, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBankInformation_ColIndex_IBAN) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankInformation, (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[pconstDataSet_Table_Supplier_BankDetail], BL_Common.Common.Enum_Column_DataType.String, pconst_grdBankInformation_ColIndex_Delete, false, true, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdBankInformation_ColIndex_SWIFTCode) == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            



            Sql_MYDatatable = (Session["MM_MSupplierBank_Detail"] as DataSet);
            bool varBankAccount_Exists = false;
            bool varIFSCExist = false;
            bool varSWIFTExists = false;
            bool varMICRExisTs = false;
            bool varIBANExist = false;

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            for (int i = 0; i < Sql_MYDatatable.Tables[0].Rows.Count; i++)
            {
                if (((Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_BankAccount]).ToString() != "") || ((Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_IFSCCode]).ToString() != "") || (Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_SWIFTCode].ToString() != "")
                    || ((Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_MICRCode]).ToString() != "") || ((Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_IBAN]).ToString() != ""))
                {
                    if (Convert.ToBoolean(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_Delete]) == false)
                    {
                        SearchResult = objWS_MaterialManagement.Check_Bank_Detail_Exist(Convert.ToInt32(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_SupplierBankDetailID].ToString()), Convert.ToString(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_BankAccount]), Convert.ToString(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_IFSCCode]), Convert.ToString(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_SWIFTCode]), Convert.ToString(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_MICRCode]), Convert.ToString(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdBankInformation_IBAN]), out varBankAccount_Exists, out varIFSCExist, out varSWIFTExists, out varMICRExisTs, out varIBANExist);
                    }
                }

                if (varBankAccount_Exists == true)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (varIFSCExist == true)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (varIBANExist == true)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (varMICRExisTs == true)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (varSWIFTExists == true)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }


            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["MM_MSupplierBank_Detail"] as DataSet);
            int VarCount = 0;
            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdBankInformation_Default]) == true)
                {
                    VarCount++;
                }
            }
            if (VarCount > 1)
            {
                ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            //deactivated udt user cannot delete (validation)
            DataRow[] MyFilteredRow = (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[0].Select(" " + pconst_grdBankInformation_Deactivate + " = 'true' and " + pconst_grdBankInformation_Delete + "='true' and " + pconst_grdBankInformation_SupplierBankDetailID + " <> 0 ");
            if (MyFilteredRow.Length > 0)
            {
                ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSupplierID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {

                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdBankInformation);
                    (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["MM_MSupplierBank_Detail_Original"] = (Session["MM_MSupplierBank_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MSupplier_BankDetail_Search_Detail_Information(varSupplierID);

                    Session["MM_MSupplierBank_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_MSupplierBank_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varSupplierID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varSupplierID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdBankInformation);
                    grdBankInformation.DataSource = (DataSet)Session["MM_MSupplierBank_Detail"];
                    grdBankInformation.DataBind();

                }
                if ((Session["MM_MSupplierBank_Detail"] as DataSet).Tables[0].Rows.Count != 0)
                {
                    ViewState["ScreenInEditMode"] = true;
                    Set_Operation_Button();
                }
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                    Set_Operation_Button();
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                txtSupplierCode.Text = "";
                txtSupplierDescription.Text = "";
                ViewState["DataSet_RowCounter"] = -1;
                //Grid New Code
                ViewState["SupplierID"] = 0;
                ViewState["ScreenInEditMode"] = false;
                Set_Grid_Value_From_DataSet((int)ViewState["SupplierID"], true);
                //Grid New Code
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }

        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnCode.ID, "", 0, "");
        }

        #endregion

        #region FillCombo
        protected void dtsAccountType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsAccountType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_acc_bankaccounttype);
        }

        protected void dtsCountry_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dtsCountry, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Country);
        }
        #endregion

        #region  GrdBankInformation
        protected void grdBankInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn"] == true)
            {
                for (int i = 0; i < grdBankInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdBankInformation, (Session["MM_MSupplierBank_Detail"] as DataSet).Tables[pconstDataSet_Table_Supplier_BankDetail], pconst_grdBankInformation_Edit, pconst_grdBankInformation_Delete, i);
                }
                ViewState["SetReadOnlyColumn"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdBankInformation, pconst_grdBankInformation_CreationDate, pconst_grdBankInformation_ModificationDate);
        }

        protected void grdBankInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBankInformation.DataSource = (DataSet)Session["MM_MSupplierBank_Detail"];
            }
        }


        protected void grdBankInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBankInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdBankInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                varModuleDetailID = Convert.ToInt32((item[pconst_grdBankInformation_SupplierBankDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdBankInformation_SupplierBankDetailID].Controls[0] as RadNumericTextBox).Text);

                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdBankInformation_Language].FindControl("imgbtnLanguage");

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e.Item as GridEditableItem)[pconst_grdBankInformation_BankName].Controls[0] as TextBox);

                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdBankInformation_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                else
                {
                    ViewState["grdBankInformation_ItemsCount"] = grdBankInformation.Items.Count + 1;
                }
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdBankInformation_ItemsCount"].ToString() + ", false,0)");


                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBankInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdBankInformation_BankName].Controls[0] as TextBox), (item[pconst_grdBankInformation_Deactivate].Controls[0] as CheckBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBankInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdBankInformation_BankName].Controls[0] as TextBox), (item[pconst_grdBankInformation_Deactivate].Controls[0] as CheckBox));
                }

                //(item[pconst_grdBankInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdBankInformation_CreationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdBankInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdBankInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdBankInformation_ModificationDate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdBankInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdBankInformation, pconst_grdBankInformation_CreationDate, pconst_grdBankInformation_ModificationDate);
            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdBankInformation_BranchCode + "," + pconst_grdBankInformation_BranchDescription + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }


        protected void grdBankInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdBankInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;
            }
        }

        //Grid New Code
        protected void grdBankInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["SetReadOnlyColumn"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdBankInformation.EditItems.Count != 0 || (grdBankInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
            if (
             (e.CommandName == RadGrid.CancelCommandName)
            )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (Session["MM_MSupplierBank_Detail"] as DataSet);
                Session["MM_MSupplierBank_Detail"] = SQL_MyDataSet_Detail_Information;
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail);
                    Session["MM_MSupplier_BankDetail_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail, hlnkHelp);
                    ViewState["SupplierID"] = Request.QueryString["ModuleID"].ToString();
                    txtSupplierCode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                    txtSupplierDescription.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = true;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ImageButtonClicked"] = false;
                    ViewState["SetReadOnlyColumn"] = true;

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmSuppBankInformation, 5069, 2, "A", "Metacube", "Common_i18N", 0);
                    
                    {
                    //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmSuppBankInformation);
                    }
                    //multilanguage
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BankName1].Visible = true;
                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BranchDescription1].Visible = true;
                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_AccountName1].Visible = true;
                            
                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_Language].Visible = false;

                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BankName1].UniqueName = pconst_grdBankInformation_BankName1;
                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BranchDescription1].UniqueName = pconst_grdBankInformation_BranchDescription1;
                        }
                        else
                        {
                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BankName1].Visible = false;
                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BranchDescription1].Visible = false;
                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_AccountName1].Visible = false;
                            //grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_Remark1].Visible = false;
                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_Language].Visible = true;

                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BankName1].UniqueName = pconst_grdBankInformation_BankName1.Remove(pconst_grdBankInformation_BankName1.Length - 1);
                            grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BranchDescription1].UniqueName = pconst_grdBankInformation_BranchDescription1.Remove(pconst_grdBankInformation_BranchDescription1.Length - 1);
                        }
                    }
                    else
                    {
                        grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BankName1].Visible = false;
                        grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BranchDescription1].Visible = false;
                        grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_AccountName1].Visible = false;
                        //grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_Remark1].Visible = false;
                        grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_Language].Visible = false;

                        grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BankName1].UniqueName = pconst_grdBankInformation_BankName1.Remove(pconst_grdBankInformation_BankName1.Length - 1);
                        grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_BranchDescription1].UniqueName = pconst_grdBankInformation_BranchDescription1.Remove(pconst_grdBankInformation_BranchDescription1.Length - 1);
                    }
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdBankInformation.Columns[pconst_grdBankInformation_ColIndex_Remark1].Visible = false;
                    }
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdBankInformation, null);

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierID"]), false);

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varError_Number = 0;

                    try
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_MaterialManagement.MM_MSupplier_BankDetail_Save_Detail_Information(Convert.ToInt32(ViewState["SupplierID"]), (Session["MM_MSupplierBank_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierID"]), false);
                            Set_Operation_Button();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString() + " ";
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;
                    }
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {


                    int varDeletedSupplierID = Convert.ToInt32(ViewState["SupplierID"]);// (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Supplier_BankDetail].Rows[pvarDataSet_RowCounter]["SupplierID"];
                    int varSupplierDetailID = 0;
                    //$$$ If delete from dataset is successful
                    //*** Screen wise changes for parameter
                    varError_Number = objWS_MaterialManagement.MM_MSupplier_BankDetail_Delete(varDeletedSupplierID, varSupplierDetailID);
                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();

                        Set_Grid_Value_From_DataSet(varDeletedSupplierID, false);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                }
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplierDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtSupplierCode.Text != "")
                                            {
                                                ViewState["SupplierID"] = hdfSupplierID.Value;
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierID"]), false);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }

        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode

            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierID"]), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_textChanged(sender, e);
        }

        protected void txtSupplierCode_textChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtSupplierCode.Text.Trim(), true, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None); 

            ViewState["ImageButtonClicked"] = false;

            ViewState["SupplierID"] = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();

            txtSupplierDescription.Text = My_DataRow["Description"].ToString();
            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier_BankDetail) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SupplierID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["SupplierID"]), false);
            if (txtSupplierCode.Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankInformation);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["MM_MSupplier_BankDetail_Initial_Information_Session"];

                if (varColumnUniqueName == pconst_grdBankInformation_BankName)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankInformation, varItemIndex, pconst_grdBankInformation_BankName, false);
                }
                if (varColumnUniqueName == pconst_grdBankInformation_BankName1)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankInformation, varItemIndex, pconst_grdBankInformation_BankName1, false);
                }
                if (varColumnUniqueName == pconst_grdBankInformation_BranchCode)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankInformation, varItemIndex, pconst_grdBankInformation_BranchCode, false);
                }
                if (varColumnUniqueName == pconst_grdBankInformation_CountryID)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankInformation, varItemIndex, pconst_grdBankInformation_CountryID, false);
                }
                if (varColumnUniqueName == pconst_grdBankInformation_BranchDescription)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankInformation, varItemIndex, pconst_grdBankInformation_BranchDescription, false);
                }
                if (varColumnUniqueName == pconst_grdBankInformation_BranchDescription1)
                {
                    ajxmngr.Alert((Session["MM_MSupplier_BankDetail_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankInformation, varItemIndex, pconst_grdBankInformation_BranchDescription1, false);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_MSupplierBank_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdBankInformation_Delete] = false;
                                DataSet_Row[pconst_grdBankInformation_SupplierBankDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["MM_MSupplierBank_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdBankInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdBankInformation_Edit] = true;
                                Session["MM_MSupplierBank_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdBankInformation.Items.Count + " );", true);
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_MSupplierBank_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdBankInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdBankInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdBankInformation_Delete].ToString()));
                    Session["MM_MSupplierBank_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}
