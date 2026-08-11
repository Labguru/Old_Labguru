using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_TBankDetails : System.Web.UI.Page
    {
        //*** Replace fn_FI_acc_mbankdetail With the your table name
        //*** Replace WS_Account With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_FI_acc_mbankdetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;

        const string pconst_grdMBankDetail_Edit = "Edit";
        const string pconst_grdMBankDetail_Delete = "Delete";
        const string pconst_grdMBankDetail_BankDetailID = "BankDetailID";
        const string pconst_grdMBankDetail_BankID = "BankID#";
        const string pconst_grdMBankDetail_Code = "Code#";
        const string pconst_grdMBankDetail_Code_NC = "Code";
        const string pconst_grdMBankDetail_Description = "Description#";
        const string pconst_grdMBankDetail_Description1 = "Description1";
        const string pconst_grdMBankDetail_Language = "Language";
        const string pconst_grdMBankDetail_Deactivate = "Deactivate";
        const string pconst_grdMBankDetail_BankAccountNumber = "BankAccountNumber#";
        const string pconst_grdMBankDetail_BankAccountName = "BankAccountName";
        const string pconst_grdMBankDetail_CurrencyID = "CurrencyID#";
        const string pconst_grdMBankDetail_Currency = "Currency";
        const string pconst_grdMBankDetail_CreditLimit = "CreditLimit";
        const string pconst_grdMBankDetail_DrawableLimit = "DrawableLimit";
        const string pconst_grdMBankDetail_OverdraftAmount = "OverdraftAmount";
        const string pconst_grdMBankDetail_EffectiveDateForInterestRate = "EffectiveDateForInterestRate";
        const string pconst_grdMBankDetail_InterestRateForOverdraftBalance = "InterestRateForOverdraftBalance";
        const string pconst_grdMBankDetail_InterestRateForCRBalance = "InterestRateForCRBalance";
        const string pconst_grdMBankDetail_InterestRateForDRBalance = "InterestRateForDRBalance";
        const string pconst_grdMBankDetail_IFSCCode = "IFSCCode";
        const string pconst_grdMBankDetail_MICRCode = "MICRCode";
        const string pconst_grdMBankDetail_IBAN = "IBAN";
        const string pconst_grdMBankDetail_SwiftCode = "SwiftCode";
        const string pconst_grdMBankDetail_AccountBalance = "AccountBalance";
        const string pconst_grdMBankDetail_CreditDebitID = "CreditDebitID#";
        const string pconst_grdMBankDetail_OpeningReconciliationDifference = "OpeningReconciliationDifference";
        const string pconst_grdMBankDetail_Createdby = "Createdby";
        const string pconst_grdMBankDetail_CreationDate = "CreationDate";
        const string pconst_grdMBankDetail_ModifyBy = "ModifyBy";
        const string pconst_grdMBankDetail_ModificationDate = "ModificationDate";

        const int pconst_grdMBankDetail_ColIndex_Edit = 0;
        const int pconst_grdMBankDetail_ColIndex_Delete = 1;
        const int pconst_grdMBankDetail_ColIndex_BankDetailID = 2;
        const int pconst_grdMBankDetail_ColIndex_BankID = 3;
        const int pconst_grdMBankDetail_ColIndex_Code = 4;
        const int pconst_grdMBankDetail_ColIndex_Description = 5;
        const int pconst_grdMBankDetail_ColIndex_Description1 = 6;
        const int pconst_grdMBankDetail_ColIndex_Language = 7;
        const int pconst_grdMBankDetail_ColIndex_Deactivate = 8;
        const int pconst_grdMBankDetail_ColIndex_BankAccountNumber = 9;
        const int pconst_grdMBankDetail_ColIndex_BankAccountName = 10;
        const int pconst_grdMBankDetail_ColIndex_CurrencyID = 11;
        const int pconst_grdMBankDetail_ColIndex_CreditLimit = 12;
        const int pconst_grdMBankDetail_ColIndex_DrawableLimit = 12;
        const int pconst_grdMBankDetail_ColIndex_OverdraftAmount = 14;
        const int pconst_grdMBankDetail_ColIndex_EffectiveDateForInterestRate = 15;
        const int pconst_grdMBankDetail_ColIndex_InterestRateForOverdraftBalance = 16;
        const int pconst_grdMBankDetail_ColIndex_InterestRateForCRBalance = 17;
        const int pconst_grdMBankDetail_ColIndex_InterestRateForDRBalance = 18;
        const int pconst_grdMBankDetail_ColIndex_IFSCCode = 19;
        const int pconst_grdMBankDetail_ColIndex_MICRCode = 20;
        const int pconst_grdMBankDetail_ColIndex_IBAN = 21;
        const int pconst_grdMBankDetail_ColIndex_SwiftCode = 22;
        const int pconst_grdMBankDetail_ColIndex_AccountBalance = 23;
        const int pconst_grdMBankDetail_ColIndex_CreditDebitID = 24;
        const int pconst_grdMBankDetail_ColIndex_OpeningReconciliationDifference = 25;
        const int pconst_grdMBankDetail_ColIndex_Createdby = 26;
        const int pconst_grdMBankDetail_ColIndex_CreationDate = 27;
        const int pconst_grdMBankDetail_ColIndex_ModifyBy = 28;
        const int pconst_grdMBankDetail_ColIndex_ModificationDate = 29;

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["FI_Acc_MBankDetails_DataSet"] as DataSet) == null ? null : (Session["FI_Acc_MBankDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_mbankdetail]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvBankName.ErrorMessage = (Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvBankReferenceId.ErrorMessage = (Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                DataTable Sql_MYDatatable = new DataTable();
                //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_ACC_MBank_Detail"] as DataSet).Tables[0], pconst_grdMBankDetail_Code, pconst_grdMBankDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                Sql_MYDatatable = (Session["FI_ACC_MBank_Detail"] as DataSet).Tables[0];

                //for (int i = 0; i < Sql_MYDatatable.Rows.Count; i++)
                //{
                //    for (int j = i + 1; j < Sql_MYDatatable.Rows.Count; j++)
                //    {
                //        if ((Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_IFSCCode]) != "") && (Convert.ToString(Sql_MYDatatable.Rows[j][pconst_grdMBankDetail_IFSCCode]) != ""))
                //        {
                //            if ((Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_IFSCCode]) == (Convert.ToString(Sql_MYDatatable.Rows[j][pconst_grdMBankDetail_IFSCCode]))))
                //            {
                //                ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //        if ((Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_IBAN]) != "") && (Convert.ToString(Sql_MYDatatable.Rows[j][pconst_grdMBankDetail_IBAN]) != ""))
                //        {
                //            if ((Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_IBAN]) == (Convert.ToString(Sql_MYDatatable.Rows[j][pconst_grdMBankDetail_IBAN]))))
                //            {
                //                ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //        if ((Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_MICRCode]) != "") && (Convert.ToString(Sql_MYDatatable.Rows[j][pconst_grdMBankDetail_MICRCode]) != ""))
                //        {
                //            if ((Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_MICRCode]) == (Convert.ToString(Sql_MYDatatable.Rows[j][pconst_grdMBankDetail_MICRCode]))))
                //            {
                //                ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //        if ((Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_SwiftCode]) != "") && (Convert.ToString(Sql_MYDatatable.Rows[j][pconst_grdMBankDetail_SwiftCode]) != ""))
                //        {
                //            if ((Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_SwiftCode]) == (Convert.ToString(Sql_MYDatatable.Rows[j][pconst_grdMBankDetail_SwiftCode]))))
                //            {
                //                ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //    }
                //}


                //bool varIFSCExist = false;
                //bool varSWIFTExists = false;
                //bool varMICRExisTs = false;
                //bool varIBANExist = false;

                //for (int i = 0; i < Sql_MYDatatable.Rows.Count; i++)
                //{
                //    if (Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_IBAN]) != "")
                //    {
                //        SearchResult = objWS_Account.Check_Bank_Detail_Exist(Convert.ToInt32(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_BankDetailID].ToString()), Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_IFSCCode]), Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_SwiftCode]), Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_MICRCode]), Convert.ToString(Sql_MYDatatable.Rows[i][pconst_grdMBankDetail_IBAN]), out varIFSCExist, out varSWIFTExists, out varMICRExisTs, out varIBANExist);

                //        if (varIFSCExist == true)
                //        {
                //            ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //        if (varIBANExist == true)
                //        {
                //            ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //        if (varMICRExisTs == true)
                //        {
                //            ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //        if (varSWIFTExists == true)
                //        {
                //            ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}

                //$$ Grid Validation
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdBankDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //$$ Grid Validation

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankDetail, (Session["FI_ACC_MBank_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdMBankDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdMBankDetail_ColIndex_Code, pconst_grdMBankDetail_ColIndex_Description,  pconst_grdMBankDetail_ColIndex_BankAccountNumber, pconst_grdMBankDetail_ColIndex_BankAccountName, pconst_grdMBankDetail_ColIndex_CurrencyID, pconst_grdMBankDetail_ColIndex_CreditDebitID) == false)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankDetail, (Session["FI_ACC_MBank_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdMBankDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdMBankDetail_ColIndex_Description) == false)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdBankDetail, (Session["FI_ACC_MBank_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdMBankDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdMBankDetail_ColIndex_Description) == false)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBankDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails), Convert.ToInt32(ViewState["BankID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)] = SQL_MyDataSet_MultiLanguage_Information;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
               int varBankID,
               bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varBankID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdBankDetail.DataSource = (DataSet)Session["FI_ACC_MBank_Detail"];
                    grdBankDetail.VirtualItemCount = (Session["FI_ACC_MBank_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdBankDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varBankID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdBankDetail);
                if (varBankID == 0 && varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdBankDetail);
                    Session["FI_ACC_MBank_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["FI_ACC_MBank_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varBankID == 0 && varFromClearScreen == false)
                {
                    (Session["FI_ACC_MBank_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_MBank_Detail_Original"] = (Session["FI_ACC_MBank_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MBankDetails_Search_Detail_Information(0, varBankID);

                    Session["FI_ACC_MBank_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_MBank_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Update_Into_DataSet
        protected bool Update_Into_DataSet()
        {
            bool vvarControlArrayListeturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_Acc_MBankDetails_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["BankReference"] = txtBankReferenceId.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["BankName"] = txtBankName.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["BankCleringNo"] = txtBankClearingNo.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["Address"] = txtAddress.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["FI_Acc_MBankDetails_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                vvarControlArrayListeturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
            return vvarControlArrayListeturnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varControlArrayListeturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varControlArrayListeturnVal = false;
            }
            return varControlArrayListeturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                txtBankReferenceId.Text = "";
                txtBankName.Text = "";
                txtBankClearingNo.Text = "";
                txtAddress.Text = "";
                txtRemark.Text = "";

                ViewState["BankID"] = 0;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["FI_Acc_MBankDetails_DataAdapter"] = null;
                Session["FI_Acc_MBankDetails_DataSet"] = null;
                ViewState["Detail_Info_Changed"] = false;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BankID"]), false);

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)] = null;


                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)] = null;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankReferenceId);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            DataSet Sql_MyDataSet_Detail = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_Acc_MBankDetails_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["BankID"] = (Session["FI_Acc_MBankDetails_DataSet"] as DataSet).Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["BankID"].ToString();

                txtBankReferenceId.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["BankReference"].ToString();
                txtBankName.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["BankName"].ToString();

                txtBankClearingNo.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["BankCleringNo"].ToString();
                txtAddress.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["Address"].ToString();
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["Remark"].ToString();

                //*** Screen wise changes

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                //lblCreationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["CreationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
               // lblModificationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["ModificationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");


                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BankID"]), false);
                Sql_MyDataSet_Detail = (DataSet)Session["FI_ACC_MBank_Detail"];

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)] = null;


                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows.Count.ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankReferenceId);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MBank_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mbankdetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[e.Item.ItemIndex];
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
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdMBankDetail_Delete] = false;
                                DataSet_Row[pconst_grdMBankDetail_BankDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows.Add(DataSet_Row);

                                Session["FI_ACC_MBank_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdBankDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdMBankDetail_Edit] = true;
                                Session["FI_ACC_MBank_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdBankDetail.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MBank_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdMBankDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdMBankDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdMBankDetail_Delete].ToString()));
                    Session["FI_ACC_MBank_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdMBankDetail_Code)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankDetail, varItemIndex, pconst_grdMBankDetail_Code, false);
                }
                if (varColumnUniqueName == pconst_grdMBankDetail_Description)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankDetail, varItemIndex, pconst_grdMBankDetail_Description, false);
                }
                if (varColumnUniqueName == pconst_grdMBankDetail_BankAccountNumber)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankDetail, varItemIndex, pconst_grdMBankDetail_BankAccountNumber, false);
                }
                if (varColumnUniqueName == pconst_grdMBankDetail_BankAccountName)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankDetail, varItemIndex, pconst_grdMBankDetail_BankAccountName, false);
                }
                if (varColumnUniqueName == pconst_grdMBankDetail_CurrencyID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankDetail, varItemIndex, pconst_grdMBankDetail_CurrencyID, false);
                }
                if (varColumnUniqueName == pconst_grdMBankDetail_CreditDebitID)
                {
                    ajxmngr.Alert((Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdBankDetail, varItemIndex, pconst_grdMBankDetail_CreditDebitID, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, true);
        }

        protected void dsCreditDebitID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebitID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit, objLogin_Information.LoginLanguageID, true);
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails) + ",'" + ViewState["BankID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails) + ",'" + ViewState["BankID"].ToString() + "',0,0,true,0)", true);
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankReferenceId, txtBankReferenceId.ID, imgbtnBankReferenceId.ID, "", 0, "");
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, hlnkHelp);

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMBankDetail);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmMBankDetail, 12098, 2, "A", "Metacube", "Common_i18N");
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }

                    if ((objLogin_Information.MultiLanguageSupported == false) || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdBankDetail.Columns[pconst_grdMBankDetail_ColIndex_Description1].Visible = false;
                        grdBankDetail.Columns[pconst_grdMBankDetail_ColIndex_Language].Visible = false;
                    }

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdBankDetail.Columns[pconst_grdMBankDetail_ColIndex_Description1].Visible = true;
                        grdBankDetail.Columns[pconst_grdMBankDetail_ColIndex_Language].Visible = false;
                    }
                    else
                    {
                        grdBankDetail.Columns[pconst_grdMBankDetail_ColIndex_Description1].Visible = false;
                        grdBankDetail.Columns[pconst_grdMBankDetail_ColIndex_Language].Visible = false;
                    }

                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["BankID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["grdBankDetail_ItemsCount"] = 0;
                    ViewState["Detail_Info_Changed"] = false;
                    ViewState["BankType_Old"] = 0;
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();

                    Set_Operation_Button();

                    //Grid New Code
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["BankID"]), true);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankReferenceId);
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        #region Operation_Button

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    int varError_Number = 0;

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["FI_Acc_MBankDetails_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_ACC_MBankDetails_Update(Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["BankID"]),
                                                                                                    txtBankReferenceId.Text.Trim(), txtBankName.Text.Trim(), txtBankClearingNo.Text.Trim(), txtRemark.Text.Trim(), txtAddress.Text.Trim(),
                                                                                                    Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]), (Session["FI_ACC_MBank_Detail"] as DataSet),
                                                                                                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)] as DataSet).Copy()),
                                                                                                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)));

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankReferenceId);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.FI_ACC_MBankDetails_Insert(txtBankReferenceId.Text.Trim(), txtBankName.Text.Trim(), txtBankClearingNo.Text.Trim(), txtRemark.Text.Trim(), txtAddress.Text.Trim(), Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]),
                                                                                                    (Session["FI_ACC_MBank_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails)] as DataSet).Copy()),
                                                                                                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)));

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankReferenceId);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        
                        
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_Account = null;
                    }
                }
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.FI_ACC_MBankDetails_Search(0, txtBankReferenceId.Text.Trim(), txtBankName.Text.Trim(), "", "","", out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    //*** Screen wise changes for parameter 
                    SearchResult = objWS_Account.FI_ACC_MBankDetails_Search(0, txtBankReferenceId.Text.Trim(), txtBankName.Text.Trim(), txtBankClearingNo.Text.Trim(), txtRemark.Text.Trim(),txtAddress.Text.Trim(),
                                                                                                out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_Acc_MBankDetails_DataSet"] = Sql_MyDataSet;
                    Session["FI_Acc_MBankDetails_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        //protected void btnDelete_Click(object sender, EventArgs e)
        //{
        //    objWS_Account = new WS_MetaCube.WS_Account();

        //    int varError_Number = 0;

        //    DataSet Sql_MyDataSet = new DataSet();

        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["FI_Acc_MBankDetails_DataSet"];

        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows.Count;

        //        int varDeletedBankID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows[pvarDataSet_RowCounter]["BankID"]);
        //        //$$$ If delete from dataset is successful
        //        if (Delete_From_DataSet(Sql_MyDataSet))
        //        {
        //            //*** Screen wise changes for parameter
        //            varError_Number = objWS_Account.FI_ACC_MBankDetails_Delete(varDeletedBankID);

        //            //$$$ If delete from database is successful
        //            if (varError_Number == 0)
        //            {
        //                Sql_MyDataSet.AcceptChanges();
        //                Session["FI_Acc_MBankDetails_DataSet"] = Sql_MyDataSet;

        //                //$$$ If only one record was present and that was deleted suceessfully.
        //                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
        //                {
        //                    Clear_Page_Control();
        //                    Set_Operation_Button();
        //                }
        //                else
        //                {
        //                    //$$$ If last record was deleted and that was deleted suceessfully.
        //                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
        //                    {
        //                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
        //                    }
        //                    Set_Control_Value_From_DataSet();
        //                    Set_Navigate_Button();
        //                }
        //                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
        //            }
        //            //$$$ If delete from database is not successful
        //            else
        //            {
        //                if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
        //                {
        //                    Sql_MyDataSet.RejectChanges();
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
        //                }
        //                else
        //                {
        //                    Sql_MyDataSet.RejectChanges();
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //                }
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankReferenceId);
        //            }
        //        }
        //        //$$$ If delete from dataset is not successful
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankReferenceId);
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
        //    }
        //    finally
        //    {
        //        objWS_Account = null;
        //        Sql_MyDataSet = null;
        //    }
        //}

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_Acc_MBankDetails_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_Acc_MBankDetails_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;

                SQL_MyDataAdapter = null;
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        #endregion

        #region Nevigation Button

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_Acc_MBankDetails_DataSet"];


                varMoveToRecordCounter = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_FI_acc_mbankdetail].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt16(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Search Component

        protected void imgbtnBankReferenceId_Click(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, txtJournalVoucherno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJournalVoucherno.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_TJournalVouchers, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt16(hdfOrganizationunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationunitID.Value), objLogin_Information.RoleTypeID, objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), txtJournalVoucherno.Text.Trim(), 0, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Self);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankReferenceId.Text.Trim(), true, true, txtBankReferenceId.ID, out My_DataRow);

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfBankId.Value = My_DataRow["ID"].ToString();
                txtBankReferenceId.Text = My_DataRow["Code"].ToString();
                txtBankName.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankReferenceId);
            }
        }

        #endregion

        #region  grid information

        protected void grdBankDetail_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBankDetail.DataSource = (DataSet)Session["FI_ACC_MBank_Detail"];
            }
        }

        protected void grdBankDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Enable_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["FI_ACC_MBank_Detail"] = null;
                Session["FI_ACC_MBank_Detail"] = (Session["FI_ACC_MBank_Detail_Original"] as DataSet).Copy();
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
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }

                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    DataTable Sql_MYDatatable = new DataTable();
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    Sql_MYDatatable = (Session["FI_ACC_MBank_Detail"] as DataSet).Tables[0];
                    //for (int i = 0; i < (Session["FI_ACC_MBank_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if ((Convert.ToInt32(Sql_MYDatatable.Rows[e.Item.ItemIndex]["BankDetailID"]).ToString()) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                        {
                            if (objWS_Account.Check_FI_acc_mbankdetail_mapped(Convert.ToInt32(Sql_MYDatatable.Rows[e.Item.ItemIndex]["BankDetailID"].ToString())) == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                                e.Canceled = true;
                            }
                        }
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdBankDetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                }

                if (
                    (e.CommandName == RadGrid.CancelCommandName)
                    )
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MBank_Detail"];
                    Session["FI_ACC_MBank_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
        }

        protected void grdBankDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdBankDetail_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdMBankDetail_OverdraftAmount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdMBankDetail_OverdraftAmount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(txtOverdraftAmount_TextChanged);
            }
        }

        protected void txtOverdraftAmount_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            RadNumericTextBox txtOverdraftAmount = varGridEditableItem[pconst_grdMBankDetail_OverdraftAmount].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtInterestRateForOverdraftAmount = varGridEditableItem[pconst_grdMBankDetail_InterestRateForOverdraftBalance].Controls[0] as RadNumericTextBox;

            if ((Convert.ToString(txtOverdraftAmount.Text) != "") || (txtOverdraftAmount.Text == BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                grdBankDetail.Columns[pconst_grdMBankDetail_ColIndex_InterestRateForOverdraftBalance].UniqueName = pconst_grdMBankDetail_InterestRateForOverdraftBalance;
            }
            else
            {
                grdBankDetail.Columns[pconst_grdMBankDetail_ColIndex_InterestRateForOverdraftBalance].UniqueName = pconst_grdMBankDetail_InterestRateForOverdraftBalance.Remove(pconst_grdMBankDetail_InterestRateForOverdraftBalance.Length - 1);
            }
        }

        protected void grdBankDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdBankDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                if (grdBankDetail.MasterTableView.IsItemInserted == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdMBankDetail_CurrencyID].Controls[0] as RadComboBox).SelectedValue = Convert.ToString(objLogin_Information.LocalCurrencyID);
                }

                varModuleDetailID = Convert.ToInt32((item[pconst_grdMBankDetail_BankDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdMBankDetail_BankDetailID].Controls[0] as RadNumericTextBox).Text);

                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdMBankDetail_Language].FindControl("imgbtnLanguage");
                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdBankDetail_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                else
                {
                    ViewState["grdBankDetail_ItemsCount"] = grdBankDetail.Items.Count + 1;
                }
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdBankDetail_ItemsCount"].ToString() + ", false,0)");

                (item[pconst_grdMBankDetail_CreditLimit].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdMBankDetail_CreditLimit].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdMBankDetail_CreditLimit].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdMBankDetail_CreditLimit].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdMBankDetail_DrawableLimit].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdMBankDetail_DrawableLimit].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdMBankDetail_DrawableLimit].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdMBankDetail_DrawableLimit].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdMBankDetail_InterestRateForOverdraftBalance].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdMBankDetail_InterestRateForOverdraftBalance].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdMBankDetail_InterestRateForOverdraftBalance].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdMBankDetail_InterestRateForOverdraftBalance].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdMBankDetail_InterestRateForCRBalance].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdMBankDetail_InterestRateForCRBalance].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdMBankDetail_InterestRateForCRBalance].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdMBankDetail_InterestRateForCRBalance].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdMBankDetail_InterestRateForDRBalance].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdMBankDetail_InterestRateForDRBalance].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdMBankDetail_InterestRateForDRBalance].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdMBankDetail_InterestRateForDRBalance].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdMBankDetail_OverdraftAmount].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdMBankDetail_OverdraftAmount].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdMBankDetail_OverdraftAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdMBankDetail_OverdraftAmount].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdMBankDetail_OpeningReconciliationDifference].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdMBankDetail_OpeningReconciliationDifference].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdMBankDetail_OpeningReconciliationDifference].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdMBankDetail_OpeningReconciliationDifference].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                {
                    grdBankDetail.Columns[pconst_grdMBankDetail_ColIndex_Code].UniqueName = pconst_grdMBankDetail_Code_NC;

                    (item[pconst_grdMBankDetail_Code_NC].Controls[0] as TextBox).ReadOnly = true;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBankDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdMBankDetail_Code_NC].Controls[0] as TextBox), (item[pconst_grdMBankDetail_CreditDebitID].Controls[0] as RadComboBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBankDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdMBankDetail_Code_NC].Controls[0] as TextBox), (item[pconst_grdMBankDetail_CreditDebitID].Controls[0] as RadComboBox));
                    }
                }
                else
                {
                    grdBankDetail.Columns[pconst_grdMBankDetail_ColIndex_Code].UniqueName = pconst_grdMBankDetail_Code;
                    (item[pconst_grdMBankDetail_Code].Controls[0] as TextBox).ReadOnly = false;


                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBankDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdMBankDetail_Code].Controls[0] as TextBox), (item[pconst_grdMBankDetail_CreditDebitID].Controls[0] as RadComboBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdBankDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdMBankDetail_Code].Controls[0] as TextBox), (item[pconst_grdMBankDetail_CreditDebitID].Controls[0] as RadComboBox));
                    }
                }
            }

            if (e.Item is GridCommandItem)
            {
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_ACC_MBankDetails_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");

                hdfFixedColumnText1.Value = pconst_grdMBankDetail_Code + "," + pconst_grdMBankDetail_Description + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
                //    {
                //        hdfFixedColumnText1.Value = pconst_grdMBankDetail_Code_NC + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //    }
                //    else
                //    {
                //        hdfFixedColumnText1.Value = pconst_grdMBankDetail_Code + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //    }
                //}
                //else
                //{
                //    hdfFixedColumnText1.Value = pconst_grdMBankDetail_Description + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
            }
        }

        protected void grdBankDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdBankDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdBankDetail, (Session["FI_ACC_MBank_Detail"] as DataSet).Tables[pconstDataSet_Table_FI_acc_mbankdetail], pconst_grdMBankDetail_Edit, pconst_grdMBankDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        #endregion

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {
                if (varSearchComponent.Length > 1)
                {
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
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails);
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
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                            {
                                                if (varSearchComponent[2].ToString() == txtBankReferenceId.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfBankId);
                                                    varControlArrayList.Add(txtBankReferenceId);
                                                    varControlArrayList.Add(txtBankName);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    if (hdfBankId.Value != "")
                                                    {
                                                        ViewState["Search_From_TextChange"] = true;
                                                        btnSearch_Click(sender, e);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankReferenceId);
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
            }

        }
    }
}
