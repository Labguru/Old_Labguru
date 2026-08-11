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
using CrystalDecisions.CrystalReports.Engine;
using AjaxControlToolkit;

namespace DentaSoft.Account
{
    public partial class pg_fi_aa_TAssetAssignment : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_fi_aa_tassetassignment = 0;
        const byte pconstDataSet_Table_fi_aa_tassetassignmentdetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;

        int pvarDataSet_RowCounter;

        const string pconst_grdAssetTagDetail_Select = "Select";
        const string pconst_grdAssetTagDetail_AssetInformationID = "AssetInformationID";
        const string pconst_grdAssetTagDetail_AmendmentNo = "AmendmentNo";
        const string pconst_grdAssetTagDetail_AssetInformationTagDetailID = "AssetInformationTagDetailID";
        const string pconst_grdAssetTagDetail_AssetTagCode = "AssetTagCode";
        const string pconst_grdAssetTagDetail_AssetTagDescription = "AssetTagDescription";
        const string pconst_grdAssetTagDetail_AssetTagDescription1 = "AssetTagDescription1";
        const string pconst_grdAssetTagDetail_AssetLocationID = "AssetLocationID#";
        const string pconst_grdAssetTagDetail_AssetLocationCode = "AssetLocationCode@";
        const string pconst_grdAssetTagDetail_AssetLocation = "AssetLocation$";
        const string pconst_grdAssetTagDetail_PresentCompanyID = "PresentCompanyID";
        const string pconst_grdAssetTagDetail_PresentCompanyCode = "PresentCompanyCode@";
        const string pconst_grdAssetTagDetail_PresentCompany = "PresentCompany";
        const string pconst_grdAssetTagDetail_Createdby = "Createdby";
        const string pconst_grdAssetTagDetail_CreationDate = "CreationDate";
        const string pconst_grdAssetTagDetail_ModifyBy = "ModifyBy";
        const string pconst_grdAssetTagDetail_ModificationDate = "ModificationDate";
        const string pconst_grdAssetTagDetail_PresentCalendarID = "PresentCalendarID";
        const string pconst_grdAssetTagDetail_PresentCompanyCurrencyID = "PresentCompanyCurrencyID";
        const string pconst_grdAssetTagDetail_Select_Old = "Select_Old";
        const string pconst_grdAssetTagDetail_AssetLocationID_Old = "AssetLocationID_Old";


        const int pconst_grdAssetTagDetail_ColIndex_Select = 0;
        const int pconst_grdAssetTagDetail_ColIndex_AssetInformationID = 1;
        const int pconst_grdAssetTagDetail_ColIndex_AmendmentNo = 2;
        const int pconst_grdAssetTagDetail_ColIndex_AssetInformationTagDetailID = 3;
        const int pconst_grdAssetTagDetail_ColIndex_AssetTagCode = 4;
        const int pconst_grdAssetTagDetail_ColIndex_AssetTagDescription = 5;
        const int pconst_grdAssetTagDetail_ColIndex_AssetTagDescription1 = 6;
        const int pconst_grdAssetTagDetail_ColIndex_AssetLocationID = 7;
        const int pconst_grdAssetTagDetail_ColIndex_AssetLocationCode = 8;
        const int pconst_grdAssetTagDetail_ColIndex_AssetLocation = 9;
        const int pconst_grdAssetTagDetail_ColIndex_PresentCompanyID = 10;
        const int pconst_grdAssetTagDetail_ColIndex_PresentCompanyCode = 11;
        const int pconst_grdAssetTagDetail_ColIndex_PresentCompany = 12;
        const int pconst_grdAssetTagDetail_ColIndex_Createdby = 13;
        const int pconst_grdAssetTagDetail_ColIndex_CreationDate = 14;
        const int pconst_grdAssetTagDetail_ColIndex_ModifyBy = 13;
        const int pconst_grdAssetTagDetail_ColIndex_ModificationDate = 14;
        #endregion


        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                // Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        //#region Set_Navigate_Button 

        //protected void Set_Navigate_Button()
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Navigate_Button((Session["FI_AA_TAssetAssignment_DataSet"] == null ? null : (Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        //#endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetAssignment), objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfcmbStatus.ErrorMessage = (Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCompany.ErrorMessage = (Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvAssetCode.ErrorMessage = (Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();

            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_Account = new WS_DentaSoft.WS_Account();
            objWS_Common = new WS_DentaSoft.WS_Common();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_TAssetAssignment_Detail"];

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[0], pconst_grdAssetTagDetail_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetTagDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                /*Autorize  Validation for Grid */
                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varReturnValue = 0;
                    varReturnValue = objWS_Account.FI_AA_TAssetAssignment_SavingValidations(Convert.ToInt32(hdfAssetID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetID.Value), objLogin_Information.LoginReferenceID, Convert.ToByte(objLogin_Information.LocalCurrencyID), Convert.ToDateTime(dtpAssignmentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAssignmentDate.SelectedDate.ToString()))),
                       0
);

                    switch (varReturnValue)
                    {

                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four:
                            {
                                ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten:
                            {
                                ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven:
                            {
                                ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }



                    }
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]) == true)
                        {
                            if (Convert.ToByte(hdfLocalCurrencyID.Value) != Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PresentCompanyCurrencyID"]))
                            {
                                ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                            int varOutputRowCounter = 0;
                            decimal varMinimumRate = 0;
                            decimal varMaximumRate = 0;
                            varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.Select, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetAssignment,
                                (Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignmentdetail], true,
                                Convert.ToDateTime(dtpAssignmentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAssignmentDate.SelectedDate.ToString()))), Convert.ToByte(objLogin_Information.LocalCurrencyID),
                                Convert.ToInt32(ViewState["ReferenceID"]), 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                0, 0, 0,
                                0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);


                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetTagDetail, varOutputRowCounter, pconst_grdAssetTagDetail_AssetTagCode, false);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAssignmentDate);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAssignmentDate);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAssignmentDate);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAssignmentDate);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAssignmentDate);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                        }

                    }
                }
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetTagDetail_Select]) == true)
                    {
                        if ((Convert.ToString((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetTagDetail_AssetLocationID.Remove(pconst_grdAssetTagDetail_AssetLocationID.Length - 1)])) == BL_Common.Common.Const_Zero_Value_In_String_DataType) || ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetTagDetail_AssetLocationID.Remove(pconst_grdAssetTagDetail_AssetLocationID.Length - 1)].ToString())) == "")
                        {
                            ajxmngr.Alert((Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetTagDetail, i, pconst_grdAssetTagDetail_AssetLocationCode, false);
                            }
                            else
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssetTagDetail, i, pconst_grdAssetTagDetail_AssetLocation, false);
                            }
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtAssetCode, txtAssetCode.ID, imgbtnAssetCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode, txtAssetLocationCode.ID, imgbtnAssetLocation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetAssignment, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_AA_TAssetAssignment_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTAssetAssignment);
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetAssignment, hlnkHelp);

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Fill_Combo();
                    Set_Default_Values();
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["AssetClassDetail_Edit_Row"] = true;
                    ViewState["StatusID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["RecordWise_Max_Amendno"] = 0;
                    ViewState["AssetID"] = 0;
                    ViewState["AssetSelected"] = false;
                    ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                    Set_Grid_Value_From_DataSet(0, false, true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssetTagDetail, null);

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_AssetTagDescription1].Visible = true;

                    }
                    else
                    {
                        grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_AssetTagDescription1].Visible = false;
                    }

                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();


                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.FI_AA_TAssetassignment_Insert(Convert.ToInt32(hdfAssetID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetID.Value), Convert.ToByte(cmbAssignmentNo.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAssignmentNo.SelectedValue) + 1), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToDateTime(dtpAssignmentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAssignmentDate.SelectedDate.ToString()))), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), (Session["FI_AA_TAssetAssignment_Detail"] as DataSet), varFromAuthorized, varFromAmendment);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }

                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_Account = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }

        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_Account.FI_AA_TAssetassignment_Update(Convert.ToInt32(hdfAssetID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetID.Value), Convert.ToByte(cmbAssignmentNo.SelectedValue == "" ? Convert.ToInt16(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAssignmentNo.SelectedValue)), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToDateTime(dtpAssignmentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAssignmentDate.SelectedDate.ToString()))), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), varFromAuthorized, (Session["FI_AA_TAssetAssignment_Detail"] as DataSet));

                //$$$ If update into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendno"]));
                        Set_Control_Value_From_DataSet((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }

            finally
            {
                objWS_Account = null;
                objLogin_Information = null;
            }
            return varError_Number;
        }

        #endregion

        #region Code_For_Amendment

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (
                    (hdfCompanyID.Value != (Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString()) ||
                    (txtCompanyCode.Text != (Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString()) ||
                    (txtCompanyCode.Text != (Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString()) ||
                    (hdfAssetLocationID.Value != (Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetLocationID"].ToString()) ||
                    (txtAssetLocationCode.Text != (Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetLocationCode"].ToString()) ||
                    (txtAssetLocation.Text != (Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetLocation"].ToString()) ||
                    (Convert.ToDateTime(dtpAssignmentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAssignmentDate.SelectedDate.ToString()))) != Convert.ToDateTime((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssignmentDate"].ToString()))

                    )
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return false;

            }
        }

        #endregion

        #region Check_For_Change

        protected bool Check_For_Change_Detail()
        {
            try
            {
                for (int i = 0; i < grdAssetTagDetail.Items.Count; i++)
                {
                    if (
                    ((bool)(Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdAssetTagDetail_Select_Old] != (bool)(Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdAssetTagDetail_Select] ||
                    (Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdAssetTagDetail_AssetLocationID_Old] != (Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdAssetTagDetail_AssetLocationID]
                    ))
                    {
                        return true;
                    }

                }
                return false;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return false;

            }
        }

        #endregion
        protected int Amend_Record(bool varFromAuthorized)
        {
            //int varAssetID = 0;
            int varError_Number = 0;

            try
            {
                if (Check_For_Change() == true || Check_For_Change_Detail() == true)
                {
                    varError_Number = Insert_Record(true, varFromAuthorized);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["AssetID"] = Convert.ToInt32(hdfAssetID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetID.Value);
                        ViewState["RecordWise_Max_Amendno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Amendno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            //Grid New Code

                            Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendno"]));
                            Set_Control_Value_From_DataSet((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If amend is not sucessful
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
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }

        protected void cmbAssignmentNo_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbAssignmentNo.SelectedValue == ViewState["RecordWise_Max_Amendno"].ToString())
            {
                Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendno"]));
                Set_Control_Value_From_DataSet((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
            }
            else
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    //*** Screen wise changes for parameter
                    SearchResult = objWS_Account.FI_AA_TAssetassignment_Search(Convert.ToInt32(hdfAssetID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetID.Value), Convert.ToByte(cmbAssignmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignmentNo.SelectedValue), true, 0, objLogin_Information.NullDate, 0, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();

                        btnSave.Enabled = false;
                        btnSaveAndAuthorize.Enabled = false;

                        lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAssignmentNo);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAssignmentNo);
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion

        #region Set_Default_Values

        protected void Set_Default_Values()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
            //hdfFromCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
            //txtFromCompanyCode.Text = objLogin_Information.LoginCompanyCode;
            //txtFromCompany.Text = objLogin_Information.LoginCompany;
            //txtFromCompanyCode.ReadOnly = true;
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Amendno)
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                hdfAssetID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetInformationID"].ToString();
                ViewState["AssetID"] = hdfAssetID.Value;
                //txtAssetCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetInformationCode"].ToString();
                //txtAsset.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetInformation"].ToString();
                cmbAssignmentNo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;

                dtpAssignmentDate.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssignmentDate"]);
                //Set_Calendar_Property(dtpAssignmentDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssignmentDate"]));


                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["Company"].ToString();
                hdfLocalCurrencyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();

                // hdfAssetLocationID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetLocationID"].ToString();
                //txtAssetLocationCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetLocationCode"].ToString();
                //txtAssetLocation.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetLocation"].ToString();


                if (varIsRecordWise_Max_Amendno == true)
                {
                    ViewState["RecordWise_Max_Amendno"] = cmbAssignmentNo.SelectedValue;
                }


                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfAssetID.Value), false, false);


                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                 lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());


                //lblCreationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["CreationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblModificationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["ModificationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");
                //lblAuthorizationDate.Text = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AuthorizationDate"]).ToString("dd-MM-yyyy hh:mm:ss tt");

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["FI_AA_TAssetAssignment_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes ReferenceID
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetInformationID"] = Convert.ToInt32(ViewState["AssetID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = Convert.ToByte(ViewState["RecordWise_Max_Amendno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssignmentDate"] = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAssignmentDate.SelectedDate.ToString());
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetLocationID"] = Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetLocationCode"] = txtAssetLocationCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AssetLocation"] = txtAssetLocation.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);

                Sql_MyDataSet.AcceptChanges();
                Session["FI_AA_TAssetAssignment_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
            return varReturnVal;
        }

        #endregion

        private void SearchEmployeeAssignment()
        {
            objWS_Account = new WS_DentaSoft.WS_Account();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            //*** Screen wise changes for parameter
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                if ((bool)ViewState["Search_From_TextChange"] == true)
                {
                    SearchResult = objWS_Account.FI_AA_TAssetassignment_Search(Convert.ToInt32(hdfAssetID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetID.Value), Convert.ToByte(cmbAssignmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignmentNo.SelectedValue), false, 0, Convert.ToDateTime(dtpAssignmentDate.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, dtpAssignmentDate.SelectedDate.ToString()))), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_AA_TAssetAssignment_DataSet"] = Sql_MyDataSet;
                    Session["FI_AA_TAssetAssignment_DataSet_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Amendment_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();
                    //cmbReceiptFrom.Enabled = true;
                }
                //$$$ If in search system not found record
                else
                {
                    cmbAssignmentNo.SelectedValue = "";
                    cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType; //BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                    ViewState["StatusID"] = 0;
                    dtpAssignmentDate.SelectedDate = null;
                    hdfCompanyID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";
                    hdfAssetLocationID.Value = "";
                    txtAssetLocationCode.Text = "";
                    txtAssetLocation.Text = "";

                    lblCreatedBy.Text = "";
                    lblCreationDate.Text = "";
                    lblModifyBy.Text = "";
                    lblModificationDate.Text = "";

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["RecordWise_Max_Amendno"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    Session["FI_AA_TAssetAssignment_DataSet_DataAdapter"] = null;
                    Session["FI_AA_TAssetAssignment_DataSet"] = null;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfAssetID.Value), true, false);


                    //*** Screen wise changes set focus on first control of page.
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);

                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
                objLogin_Information = null;
            }

        }

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                for (int i = 0; i < grdAssetTagDetail.Items.Count; i++)
                {
                    (Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdAssetTagDetail_Select] = (grdAssetTagDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    (Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdAssetTagDetail_AssetLocationID.Remove(pconst_grdAssetTagDetail_AssetLocationID.IndexOf("#"))] = Convert.ToInt32((grdAssetTagDetail.Items[i][pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdAssetTagDetail.Items[i][pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text);
                    (Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdAssetTagDetail_AssetLocationCode.Remove(pconst_grdAssetTagDetail_AssetLocationCode.IndexOf("@"))] = (grdAssetTagDetail.Items[i][pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).Text;
                    (Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdAssetTagDetail_AssetLocation.Remove(pconst_grdAssetTagDetail_AssetLocation.IndexOf("$"))] = (grdAssetTagDetail.Items[i][pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).Text;

                }

                Session["FI_AA_TAssetAssignment_Detail"] = (Session["FI_AA_TAssetAssignment_Detail"] as DataSet);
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


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_MAsset_Assignment.rpt"));
            if (objWS_Report.Asset_Assignment(Session, this, myReportDocument,
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "",
                 objLogin_Information.NullDate,
                true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["FI_AA_TAssetAssignment_Detail"] != null))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //int varEmployeeID = 0;
                        int varError_Number = 0;
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                {
                                    if ((bool)ViewState["ScreenInEditMode"] == true)
                                    {
                                        varError_Number = Update_Record(false);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, false);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                                {
                                    varError_Number = Update_Record(true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                        Set_Operation_Button();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                                {
                                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                    {
                                        Update_Record(false);
                                        if (varError_Number == 0)
                                        {
                                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                        }
                                        else
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        }
                                    }
                                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                    {
                                        Amend_Record(false);
                                    }
                                }
                                break;
                        }
                    }
                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["FI_AA_TAssetAssignment_Detail"] != null))
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        switch (Convert.ToByte(cmbStatus.SelectedValue))
                        {
                            case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                                {
                                    Amend_Record(true);
                                }
                                else
                                {
                                    varError_Number = Update_Record(true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Sucessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Authorized_Fail]["Description"].ToString());
                                    }
                                }
                                break;
                        }
                    }
                }
            }
        }


        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                ViewState["AssetID"] = 0;
                ViewState["StatusID"] = 0;
                ViewState["RecordWise_Max_Amendno"] = 0;
                ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;
                hdfAssetID.Value = "";
                txtAssetCode.Text = "";
                txtAsset.Text = "";
                hdfAssetLocationID.Value = "";
                txtAssetLocationCode.Text = "";
                txtAssetLocation.Text = "";
                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                hdfLocalCurrencyID.Value = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAssignmentNo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbAssignmentNo.Items.Clear();
                dtpAssignmentDate.SelectedDate = null;
                //Set_Calendar_Property(dtpAssignmentDate, objLogin_Information.ServerDate);

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Set_Grid_Value_From_DataSet(0, false, false);
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Values();
                }
                Session["FI_AA_TAssetAssignment_DataSet_DataAdapter"] = null;
                Session["FI_AA_TAssetAssignment_DataSet"] = null;
                hdfSearchComponent.Value = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                //*** Screen wise changes set focus on first control of page.
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());

            }
        }

        #endregion

        #region Set_Amend_Combo

        private void Set_Amendment_Combo(byte varAmendmentno)
        {
            cmbAssignmentNo.Items.Clear();
            for (int i = Convert.ToByte(varAmendmentno); i >= 0; i--)
            {
                if (varAmendmentno == 0)
                {
                    cmbAssignmentNo.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbAssignmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbAssignmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, i.ToString()), "" + i));
                }
            }
            cmbAssignmentNo.SelectedValue = varAmendmentno.ToString();
            ViewState["RecordWise_Max_Amendno"] = cmbAssignmentNo.SelectedValue;
        }

        #endregion

        //protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
        //        //Set_Amendment_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
        //        Set_Amendment_Combo(Convert.ToByte((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
        //        Set_Control_Value_From_DataSet((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
        //        Set_Operation_Button();
        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
        //    }
        //}

        //protected void lnkbtnNext_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
        //        Set_Amendment_Combo(Convert.ToByte((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
        //        Set_Control_Value_From_DataSet((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
        //        Set_Operation_Button();

        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
        //    }
        //}

        //protected void lnkbtnGo_Click(object sender, EventArgs e)
        //{
        //    int varMoveToRecordCounter;
        //    DataSet Sql_MyDataSet = new DataSet();

        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["FI_AA_TAssetAssignment_DataSet"];

        //        varMoveToRecordCounter = Convert.ToInt16(txtRecord.Text) - 1;

        //        //$$$ If provided record count information valid.
        //        if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows.Count) && ((varMoveToRecordCounter) >= 0))
        //        {
        //            ViewState["DataSet_RowCounter"] = Convert.ToInt16(txtRecord.Text) - 1;
        //            Set_Amendment_Combo(Convert.ToByte((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
        //            Set_Control_Value_From_DataSet((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
        //            Set_Operation_Button();

        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
        //        }
        //        //$$$ If provided record count information is not valid.
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
        //    }
        //    finally
        //    {
        //        Sql_MyDataSet = null;
        //    }
        //}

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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_AA_TAssetAssignment_DataSet_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_AA_TAssetAssignment_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet((Session["FI_AA_TAssetAssignment_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Default_Values();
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

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnAssetLocation_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetLocation_TextChanged(sender, e);
        }

        protected void imgbtnAssetCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetCode_TextChanged(sender, e);
        }

        protected void txtAssetCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation, txtAssetCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetCode.ID, out My_DataRow, 0, objLogin_Information.LoginCompanyID, 0, txtAssetCode.Text.Trim(), objLogin_Information.NullDate, BL_Common.Common.Enum_Common_Status.Authorize, true, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;
            hdfAssetID.Value = My_DataRow["ID"].ToString();
            txtAssetCode.Text = My_DataRow["Code"].ToString();
            txtAsset.Text = My_DataRow["Description"].ToString();

            if (hdfAssetID.Value != "")
            {
                ViewState["Search_From_TextChange"] = true;
                SearchEmployeeAssignment();
            }
            else
            {
                Clear_Page_Control();
                //cmbAssignmentNo.Items.Clear();
                //cmbAssignmentNo.SelectedValue ="";
                //cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType; //BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
                //ViewState["StatusID"] = 0;
                //dtpAssignmentDate.SelectedDate = null;
                //hdfCompanyID.Value = "";
                //txtCompanyCode.Text = "";
                //txtCompany.Text = "";
                //hdfAssetLocationID.Value = "";
                //txtAssetLocationCode.Text = "";
                //txtAssetLocation.Text = "";
                //ViewState["RecordWise_Max_Amendno"] = 0;
                //ViewState["Search_From_TextChange"] = false;
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                //Set_Grid_Value_From_DataSet(0, true, false);
            }
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow MyDataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out MyDataRow, 0, objLogin_Information.LoginWarehouseID, txtCompanyCode.Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out MyDataRow);
            hdfCompanyID.Value = MyDataRow["ID"].ToString();
            txtCompanyCode.Text = MyDataRow["Code"].ToString();
            txtCompany.Text = MyDataRow["Description"].ToString();
            hdfLocalCurrencyID.Value = MyDataRow["CurrencyID"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfCompanyID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);

            }
            //Set_Focus_To_Next_Control(sender as Control);

        }

        protected void txtAssetLocation_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetLocationCode.ID, out My_DataRow);
            hdfAssetLocationID.Value = My_DataRow["ID"].ToString();
            txtAssetLocationCode.Text = My_DataRow["Code"].ToString();
            txtAssetLocation.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;



        }

        protected void txtAssetLocatioCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            string[] varItemIndex = hdfSearchComponent.Value.Split(new Char[] { ',' });

            if (hdfSearchComponent.Value != "")
            {

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_AssetLocationCode.ToString()), out My_DataRow);
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_AssetLocationCode.ToString()), out My_DataRow);

                (grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                ViewState["SearchComponentButtonClicked"] = false;
                hdfSearchComponent.Value = "";

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox));
                }
                //if ((grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text != "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdAssetTagDetail_PresentCompanyCode].Controls[0] as TextBox));
                //}
                //else
                //{

                //}
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varAssetID, bool varGetDetail, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                // BL_Common.Grid_Common_Function.Clear_Grid(grdAssetTagDetail);
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAssetTagDetail);
                    Session["FI_AA_TAssetAssignment_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_AA_TAssetAssignment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varAssetID == 0 && varFromClearScreen == false)
                {
                    (Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetassignment].Rows.Clear();
                    Session["FI_AA_TAssetAssignment_Detail_Original"] = (Session["FI_AA_TAssetAssignment_Detail"] as DataSet).Copy();
                    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_AA_TAssetassignment_Search_Detail_Information(Convert.ToInt32(hdfAssetID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetID.Value), Convert.ToByte(cmbAssignmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAssignmentNo.SelectedValue), 0, varGetDetail);

                    Session["FI_AA_TAssetAssignment_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_AA_TAssetAssignment_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varAssetID, bool varGetDetail, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varAssetID, varGetDetail, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdAssetTagDetail.DataSource = (DataSet)Session["FI_AA_TAssetAssignment_Detail"];
                    grdAssetTagDetail.DataBind();
                    ViewState["AssetTagDetail_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Grid Related Events

        protected void grdAssetTagDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssetTagDetail.DataSource = (Session["FI_AA_TAssetAssignment_Detail"] as DataSet);
            }
        }

        protected void grdAssetTagDetail_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["AssetTagDetail_Edit_Row"]) == true)
            {

                for (int i = 0; i < grdAssetTagDetail.Items.Count; i++)
                {
                    grdAssetTagDetail.Items[i].Edit = true;
                }
                grdAssetTagDetail.Rebind();
                SetSelectColumnForAttributes();
                ViewState["AssetTagDetail_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, null, grdAssetTagDetail, pconst_grdAssetTagDetail_CreationDate, pconst_grdAssetTagDetail_ModificationDate);
        }

        private void SetSelectColumnForAttributes()
        {
            //for  Attributes//
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["FI_AA_TAssetAssignment_Detail"] as DataSet;
            for (int i = 0; i < grdAssetTagDetail.Items.Count; i++)
            {
                (grdAssetTagDetail.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdAssetTagDetail_Select]);
            }
            // CheckChanged();
        }

        protected void grdAssetTagDetail_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (grdAssetTagDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
            {
                ViewState["AssetTagDetailID"] = (grdAssetTagDetail.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetTagDetail_AssetInformationTagDetailID].Controls[0] as RadNumericTextBox).Text;
            }
            else
            {
                ViewState["AssetTagDetailID"] = grdAssetTagDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetTagDetail_AssetInformationTagDetailID].Text;
            }
            // CheckChanged();

            if ((sender as CheckBox).Checked == false)
            {
                (grdAssetTagDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text = "0";
                (grdAssetTagDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).Text = "";
                (grdAssetTagDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).Text = "";
            }
            else if (hdfAssetLocationID.Value != "")
            {
                (grdAssetTagDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text = hdfAssetLocationID.Value;
                (grdAssetTagDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).Text = txtAssetLocationCode.Text;
                (grdAssetTagDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).Text = txtAssetLocation.Text;
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAssetTagDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAssetTagDetail.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox));
                }
            }

            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
            ViewState["AssetSelected"] = (sender as CheckBox).Checked;

        }

        protected void grdAssetTagDetail_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdAssetTagDetail.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        if ((dataItem.FindControl("chkSelectAll") as CheckBox).Checked != true)
                        {
                            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                            (grdAssetTagDetail.MasterTableView.Items[dataItem.ItemIndex][pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text = hdfAssetLocationID.Value;
                            (grdAssetTagDetail.MasterTableView.Items[dataItem.ItemIndex][pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).Text = txtAssetLocationCode.Text;
                            (grdAssetTagDetail.MasterTableView.Items[dataItem.ItemIndex][pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).Text = txtAssetLocation.Text;
                        }
                        //dataItem.Selected = true;
                    }
                }

            }
            else
            {
                foreach (GridDataItem dataItem in grdAssetTagDetail.MasterTableView.Items)
                {
                    if ((dataItem.FindControl("chkSelectAll") as CheckBox).Enabled == true)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        (grdAssetTagDetail.MasterTableView.Items[dataItem.ItemIndex][pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text = "";
                        (grdAssetTagDetail.MasterTableView.Items[dataItem.ItemIndex][pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).Text = "";
                        (grdAssetTagDetail.MasterTableView.Items[dataItem.ItemIndex][pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).Text = "";
                    }
                }

            }
        }

        protected void grdAssetTagDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAssetTagDetail_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssetLocatioCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_AssetLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetTagDetail.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssetLocatioCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, ((e.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetTagDetail_AssetLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetTagDetail.ID);
                }
            }
        }

        protected void grdAssetTagDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssetTagDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAssetTagDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (item[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_AssetLocation].HeaderStyle.Font.Italic = true;
                }
                else
                {
                    (item[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                    grdAssetTagDetail.Columns[pconst_grdAssetTagDetail_ColIndex_AssetLocation].HeaderStyle.Font.Italic = false;
                }
                //(item[pconst_grdAssetTagDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAssetTagDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                // (item[pconst_grdAssetTagDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                // (item[pconst_grdAssetTagDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (e.Item as GridEditableItem), grdAssetTagDetail, pconst_grdAssetTagDetail_CreationDate, pconst_grdAssetTagDetail_ModificationDate);


            }
        }
        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetTagDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAssetLocatioCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAssetLocatioCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox), e);
                    }
                }

            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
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
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAssetCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAssetID);
                                            varControlArrayList.Add(txtAssetCode);
                                            varControlArrayList.Add(txtAsset);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAssetID.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                SearchEmployeeAssignment();
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                            }
                                        }


                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompany);
                                            varControlArrayList.Add(hdfLocalCurrencyID);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);

                                            }
                                        }
                                    }
                                    break;



                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAssetLocationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAssetLocationID);
                                            varControlArrayList.Add(txtAssetLocationCode);
                                            varControlArrayList.Add(txtAssetLocation);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if ((hdfAssetLocationID.Value != ""))
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAssignmentDate);
                                            }
                                            else
                                            {

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
                                            }
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdAssetTagDetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetTagDetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAssetTagDetail_AssetLocationCode)
                                                {
                                                    varControlArrayList.Add(grdAssetTagDetail.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdAssetTagDetail.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdAssetTagDetail.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdAssetTagDetail_AssetLocationCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdAssetTagDetail_AssetLocation].Controls[0] as TextBox));
                                                    }
                                                    //if ((grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdAssetTagDetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text != "")
                                                    //{
                                                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdAssetTagDetail.MasterTableView.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdAssetTagDetail_PresentCompanyCode].Controls[0] as TextBox));
                                                    //}
                                                    //else
                                                    //{

                                                    // }

                                                }
                                                Session["grdAssetTagDetail_Row"] = null;
                                            }


                                        }
                                    }
                                    break;


                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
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

        //protected void calAssignmentDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    pceAssignmentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, calAssignmentDate.SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
        //}

        //protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            Set_Calendar_Property(sender, varSelectedDate);
        //            if (sender == dtpAssignmentDate)
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
        //            }
        //        }
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}

        //private void Set_Calendar_Property(object sender, DateTime varDate)
        //{
        //    if ((sender as TextBox).ID == dtpAssignmentDate.ID)
        //    {
        //        calAssignmentDate.VisibleDate = varDate;
        //        calAssignmentDate.SelectedDate = varDate;
        //    }


        //}

    }
}
