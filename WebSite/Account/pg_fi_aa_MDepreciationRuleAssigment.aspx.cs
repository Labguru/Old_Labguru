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
using AjaxControlToolkit;


namespace DentaSoft.Account
{
    public partial class pg_fi_aa_MDepreciationRuleAssigment : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdDepreciationRuleAssignmentDetail_Edit = "Edit";
        const string pconst_grdDepreciationRuleAssignmentDetail_Delete = "Delete";//
        const string pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID = "DepreciationRulesID#";
        const string pconst_grdDepreciationRuleAssignmentDetail_LanguageID = "LanguageID";
        const string pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode = "DepreciationRulesCode@";
        const string pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule = "DepreciationRules$";
        const string pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate = "EffectiveDate#";
        const string pconst_grdDepreciationRuleAssignmentDetail_ExpiryDate = "ExpiryDate";
        const string pconst_grdDepreciationRuleAssignmentDetail_Remark = "Remark";
        const string pconst_grdDepreciationRuleAssignmentDetail_Remark1 = "Remark1";
        const string pconst_grdDepreciationRuleAssignmentDetail_Language = "Language";
        const string pconst_grdDepreciationRuleAssignmentDetail_CreatedBy = "CreatedBy";
        const string pconst_grdDepreciationRuleAssignmentDetail_CreationDate = "CreationDate";
        const string pconst_grdDepreciationRuleAssignmentDetail_ModifyBy = "ModifyBy";
        const string pconst_grdDepreciationRuleAssignmentDetail_ModificationDate = "ModificationDate";
        const string pconst_grdDepreciationRuleAssignmentDetail_AssetRuleAssignmentID = "AssetRuleAssignmentID";

        const string pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate_TextBoxID = "txtEffectiveDate";
        const string pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate_CalenderID = "calEffectiveDate";



        //*** Changes required grid column index constants
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Edit = 0;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Delete = 1;

        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_DepreciationRuleID = 2;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_DepreciationRuleCode = 3;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_DepreciationRule = 4;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate = 5;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_ExpiryDate = 6;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Remark = 7;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Remark1 = 8;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Language = 9;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_CreatedBy = 10;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_CreationDate = 11;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_ModifyBy = 12;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_ModificationDate = 13;
        const int pconst_grdDepreciationRuleAssignmentDetail_ColIndex_AssetRuleAssignmentID = 14;
        //Grid New Code


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvDepreciationCategoryCode.ErrorMessage = (Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_old = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MDepreciationRuleAssigment_Detail"];

            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdDepreciationRuleAssignmentDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Tables[0], pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode, pconst_grdDepreciationRuleAssignmentDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepreciationRuleAssignmentDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID.Remove(pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID.Length - 1)]) != Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepreciationRulesID_Old"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["DepreciationRulesID_Old"].ToString()))
                    {
                        if (objWS_Account.Check_DepreciationCategory_DepreciationRule_AssetClass_Valid(Convert.ToInt32(hdfDepreciationCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepreciationCategoryID.Value), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID.Remove(pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID.Length - 1)])) == false)
                        {
                            ajxmngr.Alert((Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDepreciationRuleAssignmentDetail, i, pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdDepreciationRuleAssignmentDetail, (Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdDepreciationRuleAssignmentDetail_ColIndex_DepreciationRuleID, pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepreciationRuleAssignmentDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataSet Sql_MyDataSet = (Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet);

                for (int OuterRowIndex = 0; OuterRowIndex < Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows.Count; OuterRowIndex++)
                {
                    if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[OuterRowIndex][pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Delete]) == false)
                    {
                        if (Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[OuterRowIndex][pconst_grdDepreciationRuleAssignmentDetail_ColIndex_ExpiryDate] != DBNull.Value)
                        {
                            if (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[OuterRowIndex][pconst_grdDepreciationRuleAssignmentDetail_ColIndex_ExpiryDate]) < Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[OuterRowIndex][pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate]))
                            {
                                ajxmngr.Alert((Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdDepreciationRuleAssignmentDetail, OuterRowIndex, pconst_grdDepreciationRuleAssignmentDetail_ExpiryDate, true);
                                BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdDepreciationRuleAssignmentDetail, OuterRowIndex, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate, "txtEffectiveDate", true);
                                ViewState["Set_Edit_Delete_Column"] = true;
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows.Count > 1)
                        {
                            for (int InnerRowIndex = OuterRowIndex + 1; InnerRowIndex < Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows.Count; InnerRowIndex++)
                            {
                                if (Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[InnerRowIndex][pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Delete]) == false)
                                {
                                    if (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[InnerRowIndex][pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate]) <= Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[OuterRowIndex][pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate]))
                                    {
                                        ajxmngr.Alert((Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                                        //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdDepreciationRuleAssignmentDetail, InnerRowIndex, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate, true);
                                        BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdDepreciationRuleAssignmentDetail, InnerRowIndex, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate, "txtEffectiveDate", true);
                                        ViewState["Set_Edit_Delete_Column"] = true;
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }

                                    if (Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[OuterRowIndex][pconst_grdDepreciationRuleAssignmentDetail_ColIndex_ExpiryDate] != DBNull.Value)
                                    {
                                        if (Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[InnerRowIndex][pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate]) <= Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[OuterRowIndex][pconst_grdDepreciationRuleAssignmentDetail_ColIndex_ExpiryDate]))
                                        {
                                            ajxmngr.Alert((Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                            //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdDepreciationRuleAssignmentDetail, InnerRowIndex, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate, true);
                                            BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdDepreciationRuleAssignmentDetail, InnerRowIndex, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate, "txtEffectiveDate", true);
                                            ViewState["Set_Edit_Delete_Column"] = true;
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }


        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varDepreciationCategoryID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdDepreciationRuleAssignmentDetail);
                if (varDepreciationCategoryID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDepreciationRuleAssignmentDetail);
                    Session["FI_AA_MDepreciationRuleAssigment_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["FI_AA_MDepreciationRuleAssigment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varDepreciationCategoryID == 0 && varFromPageLoad == false)
                {
                    (Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_AA_MDepreciationRuleAssigment_Detail_Original"] = (Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_AA_MDepreciationRuleAssigment_Search_Detail_Information(varDepreciationCategoryID);

                    Session["FI_AA_MDepreciationRuleAssigment_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_AA_MDepreciationRuleAssigment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                if ((SQL_MyDataSet_Detail_Information != null) && (SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows.Count != 0) && (SQL_MyDataSet_Detail_Information.IsInitialized != false))
                {
                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];


                    lblCreatedBy.Text = (Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                    lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                    lblModifyBy.Text = (Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                    lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                    //lblCreationDate.Text = Convert.ToDateTime((Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[pvarDataSet_RowCounter]["CreationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                    //lblModificationDate.Text = Convert.ToDateTime((Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[pvarDataSet_RowCounter]["ModificationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");

                }

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

        private void Set_Grid_Value_From_DataSet(int varDepreciationCategoryID, bool varFromPageLoad)
        {
            try
            {

                if (Search_Detail_Information(varDepreciationCategoryID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdDepreciationRuleAssignmentDetail.DataSource = (DataSet)Session["FI_AA_MDepreciationRuleAssigment_Detail"];
                    grdDepreciationRuleAssignmentDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepreciationRuleAssignmentDetail);
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, txtDepreciationCategoryCode, txtDepreciationCategoryCode.ID, imgbtnDepreciationCategoryCode.ID, "", 0, "");
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            ViewState["DepreciationCategoryID"] = 0;
            ViewState["AssetRuleAssignmentID"] = 0;

            txtDepreciationCategoryCode.Text = "";
            txtDepreciationCategoryDescription.Text = "";
            hdfDepreciationCategoryID.Value = "";

            hdfAssetClassDefinationID.Value = "";

            ViewState["ScreenInEditMode"] = false;

            lblCreatedBy.Text = "";
            lblCreationDate.Text = "";
            lblModificationDate.Text = "";
            lblModifyBy.Text = "";

            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            //Grid New Code

            ViewState["Set_Edit_Delete_Column"] = true;
            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DepreciationCategoryID"]), true);

            ViewState["grdDepreciationRuleAssignmentDetail_ItemsCount"] = 0;
            Session["FI_AA_MDepreciationRuleAssigment_Detail"] = null;

            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
            //Grid New Code
        }

        #endregion

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                objWS_Account = new WS_DentaSoft.WS_Account();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMDepreciationRuleAssignment);

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    //Grid New Code
                    ViewState["AssetRuleAssignmentID"] = 0;
                    ViewState["DepreciationCategoryID"] = 0;

                    ViewState["grdDepreciationRuleAssignmentDetail_ItemsCount"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DepreciationCategoryID"]), true);
                    //Grid New Code
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDepreciationRuleAssignmentDetail, null);

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Remark1].Visible = true;
                        grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Language].Visible = false;
                    }
                    else
                    {
                        grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Remark1].Visible = false;
                        grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_Language].Visible = true;
                    }

                    Set_Operation_Button();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
                }
                finally
                {
                    objWS_Account = null;

                }
            }
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;

                try
                {
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_Account.FI_AA_MDepreciationRuleAssigment_Save_Detail_Information(Convert.ToInt32(hdfDepreciationCategoryID.Value), (Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)));

                    //$$$ If insert into database is sucessful
                    if (varError_Number == 0)
                    {
                        //Clear_Page_Control();
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DepreciationCategoryID"]), false);
                        Set_Operation_Button();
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_Account = null;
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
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
                objWS_Account = new WS_DentaSoft.WS_Account();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                try
                {

                    Sql_MyDataSet = (DataSet)Session["FI_AA_MDepreciationRuleAssigment_Detail"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows.Count;

                    int varDepreciationCategoryID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[(int)pvarDataSet_RowCounter]["DepreciationCategoryID"].ToString());
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet) == true)
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.FI_AA_MDepreciationRuleAssigment_Delete(0, varDepreciationCategoryID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["FI_AA_MDepreciationRuleAssigment_Detail"] = Sql_MyDataSet;

                            Clear_Page_Control();
                            Set_Operation_Button();

                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                }

                catch (Exception ex)
                {

                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);

                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void txtDepreciationCategoryCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, txtDepreciationCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepreciationCategoryCode.ID, out My_DataRow);
            // Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() != "")
            {
                hdfDepreciationCategoryID.Value = My_DataRow["ID"].ToString();
                txtDepreciationCategoryCode.Text = My_DataRow["Code"].ToString();
                txtDepreciationCategoryDescription.Text = My_DataRow["Description"].ToString();
                hdfAssetClassDefinationID.Value = My_DataRow["AssetClassDefinationID"].ToString();
                ViewState["DepreciationCategoryID"] = hdfDepreciationCategoryID.Value;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DepreciationCategoryID"]), false);
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Operation_Button();
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
                txtDepreciationCategoryDescription.Text = "";
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDepreciationRuleAssignmentDetail);
                grdDepreciationRuleAssignmentDetail.DataSource = SQL_MyDataSet_Detail_Information;
                grdDepreciationRuleAssignmentDetail.Rebind();
            }
        }

        protected void imgbtnDepreciationCategoryCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepreciationCategoryCode_TextChanged(sender, e);
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdDepreciationRuleAssignmentDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MDepreciationRuleAssigment_Detail"];
                for (int i = 0; i < grdDepreciationRuleAssignmentDetail.Items.Count; i++)
                {

                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDepreciationRuleAssignmentDetail, (Session["FI_AA_MDepreciationRuleAssigment_Detail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment], pconst_grdDepreciationRuleAssignmentDetail_Edit, pconst_grdDepreciationRuleAssignmentDetail_Delete, i);
                    //for (int j = 0; j < (grdDepreciationRuleAssignmentDetail.Items[i][grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdDepreciationRuleAssignmentDetail.Items[i][grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdDepreciationRuleAssignmentDetail.Items[i][grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdDepreciationRuleAssignmentDetail.Items[i][grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdDepreciationRuleAssignmentDetail.Items[i][grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_EffectiveDate].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdDepreciationRuleAssignmentDetail, pconst_grdDepreciationRuleAssignmentDetail_ExpiryDate, pconst_grdDepreciationRuleAssignmentDetail_CreationDate, pconst_grdDepreciationRuleAssignmentDetail_ModificationDate);
        }

        protected void grdDepreciationRuleAssignmentDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDepreciationRuleAssignmentDetail.DataSource = (DataSet)Session["FI_AA_MDepreciationRuleAssigment_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdDepreciationRuleAssignmentDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDepreciationRuleAssignmentDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDepreciationRuleAssignmentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                varModuleDetailID = Convert.ToInt32((item[pconst_grdDepreciationRuleAssignmentDetail_AssetRuleAssignmentID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdDepreciationRuleAssignmentDetail_AssetRuleAssignmentID].Controls[0] as RadNumericTextBox).Text);
                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdDepreciationRuleAssignmentDetail_Language].FindControl("imgbtnLanguage");
                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdDepreciationRuleAssignmentDetail_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                }
                else
                {
                    ViewState["grdDepreciationRuleAssignmentDetail_ItemsCount"] = grdDepreciationRuleAssignmentDetail.Items.Count;
                }
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdDepreciationRuleAssignmentDetail_ItemsCount"].ToString() + ", false,0)");

                //(item[pconst_grdDepreciationRuleAssignmentDetail_ExpiryDate].Controls[0] as TextBox).Enabled = false;
                //(item[pconst_grdDepreciationRuleAssignmentDetail_ExpiryDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                //(item[pconst_grdDepreciationRuleAssignmentDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdDepreciationRuleAssignmentDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdDepreciationRuleAssignmentDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdDepreciationRuleAssignmentDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //if ((item[pconst_grdDepreciationRuleAssignmentDetail_ExpiryDate].Controls[0] as TextBox).Text != "")
                //{
                //    (item[pconst_grdDepreciationRuleAssignmentDetail_ExpiryDate].Controls[0] as TextBox).Text = Convert.ToDateTime((item[pconst_grdDepreciationRuleAssignmentDetail_ExpiryDate].Controls[0] as TextBox).Text).ToShortDateString();
                //}


                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdDepreciationRuleAssignmentDetail, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate_TextBoxID, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdDepreciationRuleAssignmentDetail, pconst_grdDepreciationRuleAssignmentDetail_ExpiryDate, pconst_grdDepreciationRuleAssignmentDetail_CreationDate, pconst_grdDepreciationRuleAssignmentDetail_ModificationDate);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDepreciationRuleAssignmentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox), (item[pconst_grdDepreciationRuleAssignmentDetail_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDepreciationRuleAssignmentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox), (item[pconst_grdDepreciationRuleAssignmentDetail_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDepreciationRuleAssignmentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance, (item[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox), (item[pconst_grdDepreciationRuleAssignmentDetail_Remark].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    hdfFixedColumnText1.Value = pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}
                //else
                //{
                //    hdfFixedColumnText1.Value = pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //}

                hdfFixedColumnText1.Value = pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode + "," + pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                //BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }

        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdDepreciationRuleAssignmentDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdDepreciationRuleAssignmentDetail_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDepreciationRule_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_DepreciationRule].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, ((e.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDepreciationRuleAssignmentDetail.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox).TextChanged += new EventHandler(txtDepreciationRule_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdDepreciationRuleAssignmentDetail.Columns[pconst_grdDepreciationRuleAssignmentDetail_ColIndex_DepreciationRule].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, ((e.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDepreciationRuleAssignmentDetail.ID);
                }
            }
        }

        protected void txtDepreciationRule_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode.ToString()), out My_DataRow, (sender as TextBox).Text.ToString(), hdfAssetClassDefinationID.Value, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox));
                }

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate].FindControl("txtEffectiveDate")));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdDepreciationRuleAssignmentDetail, (varGridEditableItem[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox).Text);

            }

        }

        //Grid New Code
        protected void grdDepreciationRuleAssignmentDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["FI_AA_MDepreciationRuleAssigment_Detail"] = null;
                Session["FI_AA_MDepreciationRuleAssigment_Detail"] = (Session["FI_AA_MDepreciationRuleAssigment_Detail_Original"] as DataSet).Copy();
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
                    //ViewState["DepreciationRuleID"] = (grdDepreciationRuleAssignmentDetail.Items[e.Item.ItemIndex][pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID]).Text;
                    ViewState["DepreciationCategoryID"] = hdfDepreciationCategoryID.Value;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MDepreciationRuleAssigment_Detail"];

                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdDepreciationRuleAssignmentDetail, true) == false)
                    {
                        e.Canceled = true;
                    }

                    if (txtDepreciationCategoryCode.Text == "")
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
                    }
                }
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID)
                {
                    ajxmngr.Alert((Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDepreciationRuleAssignmentDetail, varItemIndex, pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDepreciationRuleAssignmentDetail, varItemIndex, pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule, false);
                    }

                }
                if (varColumnUniqueName == pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate)
                {
                    ajxmngr.Alert((Session["FI_AA_MDepreciationRuleAssigment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    // BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdDepreciationRuleAssignmentDetail, varItemIndex, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate, "txtEffectiveDate", false);
                    // BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdDepreciationRuleAssignmentDetail, varItemIndex, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate, false);
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdDepreciationRuleAssignmentDetail, varItemIndex, pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MDepreciationRuleAssigment_Detail"];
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
                                DataSet_Row[pconst_grdDepreciationRuleAssignmentDetail_Delete] = false;
                                DataSet_Row[pconst_grdDepreciationRuleAssignmentDetail_AssetRuleAssignmentID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["FI_AA_MDepreciationRuleAssigment_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdDepreciationRuleAssignmentDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdDepreciationRuleAssignmentDetail_Edit] = true;
                                Session["FI_AA_MDepreciationRuleAssigment_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdDepreciationRuleAssignmentDetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_MDepreciationRuleAssigment_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[e.Item.ItemIndex][pconst_grdDepreciationRuleAssignmentDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[e.Item.ItemIndex][pconst_grdDepreciationRuleAssignmentDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_fi_aa_MDepreciationRuleAssigment].Rows[e.Item.ItemIndex][pconst_grdDepreciationRuleAssignmentDetail_Delete].ToString()));
                    Session["FI_AA_MDepreciationRuleAssigment_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepreciationRuleAssignmentDetail);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDepreciationRuleAssignmentDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtDepreciationRule_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtDepreciationRule_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox), e);
                    }
                }


            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleAssigment);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDepreciationCategoryCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfDepreciationCategoryID);
                                            varControlArrayList.Add(txtDepreciationCategoryCode);
                                            varControlArrayList.Add(txtDepreciationCategoryDescription);
                                            varControlArrayList.Add(hdfAssetClassDefinationID);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_12, varSearchComponent.Length);
                                            ViewState["DepreciationCategoryID"] = hdfDepreciationCategoryID.Value;
                                            if (hdfDepreciationCategoryID.Value != "")
                                            {
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DepreciationCategoryID"]), false);
                                                ViewState["Set_Edit_Delete_Column"] = true;
                                                Set_Operation_Button();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepreciationCategoryCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationRuleSetUp:
                                    {

                                        string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                                        if (varSearchComponent_Grid[2] == grdDepreciationRuleAssignmentDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdDepreciationRuleAssignmentDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate].FindControl("txtEffectiveDate")));
                                                    BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session, grdDepreciationRuleAssignmentDetail, ((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox).Text);
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRuleCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDepreciationRuleAssignmentDetail_DepreciationRule].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdDepreciationRuleAssignmentDetail_Row"] = null;
                                        }
                                    }
                                    break;

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
        //protected void calEffectiveDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceEffectiveDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceEffectiveDate");
        //    pceEffectiveDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdDepreciationRuleAssignmentDetail_Remark].Controls[0] as TextBox));

        //}
        //protected void txtEffectiveDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";

        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdDepreciationRuleAssignmentDetail_Remark].Controls[0] as TextBox));
        //        }
        //        (itm[pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate].FindControl("calEffectiveDate") as Calendar).SelectedDate = varSelectedDate;
        //        (itm[pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate].FindControl("calEffectiveDate") as Calendar).VisibleDate = varSelectedDate;

        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}
        //protected void calEffectiveDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdDepreciationRuleAssignmentDetail_EffectiveDate].FindControl("txtEffectiveDate") as TextBox));
        //}

    }
}
