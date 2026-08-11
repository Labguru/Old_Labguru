using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.CallCenter
{
    public partial class pg_cc_MRequiredClientConfirmation : System.Web.UI.Page
    {

        #region Varibles_Declaration
        const byte pconstDataSet_Table_MCallCenter = 0;
        const byte pconstDataSet_Table_PP_MRequiredCustomerConfirmation = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_CallCenter objWS_CallCenter;
        int pvarDataSet_RowCounter;

        const string pconst_grdCustomerConfirmation_Edit = "Edit";
        const string pconst_grdCustomerConfirmation_Delete = "Delete";
        const string pconst_grdCustomerConfirmation_CustomerConfirmationID = "CustomerConfirmationID";
        const string pconst_grdCustomerConfirmation_ReferenceID = "ReferenceID";
        const string pconst_grdCustomerConfirmation_JobEntryID = "JobEntryID#";
        const string pconst_grdCustomerConfirmation_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdCustomerConfirmation_JobEntryNo = "JobEntryNo#";
        const string pconst_grdCustomerConfirmation_CustomerCode = "CustomerCode@";
        const string pconst_grdCustomerConfirmation_Customer = "Customer";

        const string pconst_grdCustomerConfirmation_RequiredConfirmation = "RequiredConfirmation#";

        const string pconst_grdCustomerConfirmation_CustomerSuggestion = "CustomerSuggestion#";

        const string pconst_grdCustomerConfirmation_RequestedEmployeeID = "RequestedEmployeeID#";
        const string pconst_grdCustomerConfirmation_RequestedEmployeeCode = "RequestedEmployeeCode@";
        const string pconst_grdCustomerConfirmation_RequestedEmployee = "RequestedEmployee$";
        const string pconst_grdCustomerConfirmation_RequestDateTime = "RequestDateTime#";

        const string pconst_grdCustomerConfirmation_AssignToEmployeeID = "AssignToEmployeeID#";
        const string pconst_grdCustomerConfirmation_AssignToEmployeeCode = "AssignToEmployeeCode@";
        const string pconst_grdCustomerConfirmation_AssignToEmployee = "AssignToEmployee$";
        const string pconst_grdCustomerConfirmation_AssignDateTime = "AssignDateTime#";

        const string pconst_grdCustomerConfirmation_ContactEmployeeID = "ContactedEmployeeID#";
        const string pconst_grdCustomerConfirmation_ContactEmployeeCode = "ContactedEmployeeCode@";
        const string pconst_grdCustomerConfirmation_ContactEmployeeDescription = "ContactedEmployee$";
        const string pconst_grdCustomerConfirmation_ContactedDateTime = "ContactedDateTime#";

        const string pconst_grdCustomerConfirmation_ConfirmationReceived = "ConfirmationReceived";

        const string pconst_grdCustomerConfirmation_Viewed = "Viewed";
        const string pconst_grdCustomerConfirmation_ProductID = "ProductID";
        const string pconst_grdCustomerConfirmation_ProductCode = "ProductCode";
        const string pconst_grdCustomerConfirmation_Product = "Product";
        const string pconst_grdCustomerConfirmation_JobDesignID = "JobDesignID";
        const string pconst_grdCustomerConfirmation_JobDesignCode = "JobDesignCode@";
        const string pconst_grdCustomerConfirmation_JobDesign = "JobDesign";



        ////*** Changes required grid column index constants
        const int pconst_grdCustomerConfirmation_ColIndex_Edit = 0;
        const int pconst_grdCustomerConfirmation_ColIndex_Delete = 1;
        const int pconst_grdCustomerConfirmation_ColIndex_CustomerConfirmationID = 2;
        const int pconst_grdCustomerConfirmation_ColIndex_ReferenceID = 3;
        const int pconst_grdCustomerConfirmation_ColIndex_JobEntryID = 4;
        const int pconst_grdCustomerConfirmation_ColIndex_JobEntryReferenceID = 5;
        const int pconst_grdCustomerConfirmation_ColIndex_JobEntryNo = 6;
        const int pconst_grdCustomerConfirmation_ColIndex_CustomerCode = 7;
        const int pconst_grdCustomerConfirmation_ColIndex_Customer = 8;

        const int pconst_grdCustomerConfirmation_ColIndex_RequiredConfirmation = 9;

        const int pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion = 10;

        const int pconst_grdCustomerConfirmation_ColIndex_RequestedEmployeeID = 11;
        const int pconst_grdCustomerConfirmation_ColIndex_RequestedEmployeeCode = 12;
        const int pconst_grdCustomerConfirmation_ColIndex_RequestedEmployee = 13;
        const int pconst_grdCustomerConfirmation_ColIndex_RequestDateTime = 14;

        const int pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeID = 15;
        const int pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeCode = 16;
        const int pconst_grdCustomerConfirmation_ColIndex_AssignToEmployee = 17;
        const int pconst_grdCustomerConfirmation_ColIndex_AssignDateTime = 18;

        const int pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID = 19;
        const int pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeCode = 20;
        const int pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeDescription = 21;
        const int pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime = 22;

        const int pconst_grdCustomerConfirmation_ColIndex_ConfirmationReceived = 23;

        const int pconst_grdCustomerConfirmation_ColIndex_Viewed = 24;
        const int pconst_grdCustomerConfirmation_ColIndex_ProductID = 25;
        const int pconst_grdCustomerConfirmation_ColIndex_ProductCode = 26;
        const int pconst_grdCustomerConfirmation_ColIndex_Product = 27;
        const int pconst_grdCustomerConfirmation_ColIndex_JobDesignID = 28;
        const int pconst_grdCustomerConfirmation_ColIndex_JobDesignCode = 29;
        const int pconst_grdCustomerConfirmation_ColIndex_JobDesign = 30;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvOrganizationUnit.ErrorMessage = (Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();

                rqfvOUCodeGetDetail.ErrorMessage = (Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();

                cvEffectiveFromToDate.ErrorMessage = (Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();

                rqfvAssignedToEmployee.ErrorMessage = (Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();

                rqfvAssignedDate.ErrorMessage = (Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCountry, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Country, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Call_Center, BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, byte varOrganizationLanguageID, byte varLoginLanguageid, byte varLoginRoleTypeID, int varLoginOrganizationUnitID, int varLoginUserid, int varCustomerConfirmationID, int varReferenceID, int varRequestedEmployeeID, int varAssignToEmployeeID, DateTime varAssignedDate, int varJobEntryID, int varJobEntryReferenceID, int varCountryID, int varCustomerID, int varBranchID, string varReferenceEntryNo, DateTime varFromDate, DateTime varToDatetime)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter sql_My_DataAdapter = new SqlDataAdapter();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            try
            {
                if (varFromPageLoad == true)
                {
                    Sql_MyDataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerConfirmation);
                    Session["CC_MRequiredCustomerConfirmation"] = Sql_MyDataSet;
                    Session["CC_MRequiredCustomerConfirmation_Original"] = Sql_MyDataSet.Copy();

                }
                else
                {
                    sql_My_DataAdapter = new SqlDataAdapter();
                    objWS_CallCenter = new WS_DentaSoft.WS_CallCenter();
                    Sql_MyDataSet = objWS_CallCenter.CC_MRequired_Customer_Confirmation_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID,
                                                                                                                                    varLoginOrganizationUnitID, varLoginUserid, varCustomerConfirmationID, varReferenceID, varRequestedEmployeeID, varAssignToEmployeeID,
                                                                                                                                    varAssignedDate, varJobEntryID, varJobEntryReferenceID, varCountryID, varCustomerID, varBranchID, varReferenceEntryNo, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                                                                                                                                    (DateTime)varFromDate, (DateTime)varToDatetime, out sql_My_DataAdapter);

                    //$$$ If in search system found records

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["CC_MRequiredCustomerConfirmation"] = Sql_MyDataSet;
                        Session["CC_MRequiredCustomerConfirmation_Original"] = Sql_MyDataSet.Copy();
                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        Set_Operation_Button();
                    }
                    else
                    {
                        (Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[pconstDataSet_Table_MCallCenter].Rows.Clear();
                        grdCustomerConfirmation.Rebind();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }


                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, byte varOrganizationLanguageID, byte varLoginLanguageid, byte varLoginRoleTypeID, int varLoginOrganizationUnitID,
                                                int varLoginUserid, int varCustomerConfirmationID, int varReferenceID, int varRequestedEmployeeID, int varAssignToEmployeeID, DateTime varAssignedDate, int varJobEntryID, int varJobEntryReferenceID, int varCountryID, int varCustomerID,
                                                int varBranchID, string varReferenceEntryNo, DateTime varFromDate, DateTime varToDatetime)
        {
            try
            {
                if (Search_Detail_Information(varFromPageLoad, varOrganizationLanguageID, varLoginLanguageid, varLoginRoleTypeID, varLoginOrganizationUnitID, varLoginUserid, varCustomerConfirmationID, varReferenceID, varRequestedEmployeeID, varAssignToEmployeeID, varAssignedDate, varJobEntryID, varJobEntryReferenceID, varCountryID, varCustomerID, varBranchID, varReferenceEntryNo, varFromDate, varToDatetime) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MAssignRequestToEmployee == Convert.ToInt16(Request.QueryString["SSCID"]))
                    {
                        DataSet Sql_MyDataSet = (Session["CC_MRequiredCustomerConfirmation"] as DataSet);
                        if (Sql_MyDataSet.Tables[pconstDataSet_Table_MCallCenter].Rows.Count > 0)
                        {
                            DataRow[] dr = Sql_MyDataSet.Tables[pconstDataSet_Table_MCallCenter].Select("ConfirmationReceived = true");
                            if (dr.Length > 0)
                            {
                                for (int i = 0; i < dr.Length; i++)
                                {
                                    dr[i].Delete();
                                }
                            }
                            Sql_MyDataSet.AcceptChanges();
                        }

                        Session["CC_MRequiredCustomerConfirmation"] = Sql_MyDataSet;
                        Session["CC_MRequiredCustomerConfirmation_Original"] = Sql_MyDataSet.Copy();
                        grdCustomerConfirmation.DataSource = (Session["CC_MRequiredCustomerConfirmation"] as DataSet);
                        grdCustomerConfirmation.VirtualItemCount = (Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows.Count;

                        grdCustomerConfirmation.DataBind();
                    }
                    else
                    {
                        grdCustomerConfirmation.DataSource = (DataSet)Session["CC_MRequiredCustomerConfirmation"];
                        grdCustomerConfirmation.VirtualItemCount = (Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows.Count;

                        grdCustomerConfirmation.DataBind();
                    }
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Operation_Button();
                }
            }
            catch
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if ((grdCustomerConfirmation.EditItems.Count != 0) || (grdCustomerConfirmation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerConfirmation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0], pconst_grdCustomerConfirmation_JobEntryNo, pconst_grdCustomerConfirmation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerConfirmation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdCustomerConfirmation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0], pconst_grdCustomerConfirmation_ColIndex_CustomerConfirmationID, pconst_grdCustomerConfirmation_ColIndex_Delete, false, pconst_grdCustomerConfirmation_ColIndex_JobEntryNo, pconst_grdCustomerConfirmation_ColIndex_RequestDateTime) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerConfirmation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                DataSet MyDataSet = (Session["CC_MRequiredCustomerConfirmation"] as DataSet);
                if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
                {
                    if ((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < (Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            if (((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_RequestDateTime].ToString() != "") && ((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].ToString() != "") && (Convert.ToBoolean((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_Delete]) == false))
                            {
                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_RequestDateTime]) > objLogin_Information.ServerDate)
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_RequestDateTime);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }

                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_RequestDateTime]) < Convert.ToDateTime(hdfOUCalendarStartingDate.Value))
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_RequestDateTime);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }

                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_AssignDateTime]) > objLogin_Information.ServerDate)
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_AssignDateTime.Remove(pconst_grdCustomerConfirmation_AssignDateTime.IndexOf("#")));

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }

                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_AssignDateTime]) < Convert.ToDateTime(hdfOUCalendarStartingDate.Value))
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_AssignDateTime.Remove(pconst_grdCustomerConfirmation_AssignDateTime.IndexOf("#")));

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }

                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_RequestDateTime]) > Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_AssignDateTime]))
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_RequestDateTime);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                }
                else if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MAssignRequestToEmployee == Convert.ToInt16(Request.QueryString["SSCID"]))
                {
                    if ((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < (Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            if (((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_RequestDateTime].ToString() != "") && ((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].ToString() != "") && (Convert.ToBoolean((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_Delete]) == false))
                            {
                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_AssignDateTime]) > objLogin_Information.ServerDate)
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_AssignDateTime);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_AssignDateTime]) < Convert.ToDateTime(hdfOUCalendarStartingDate.Value))
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_AssignDateTime);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }

                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_RequestDateTime]) > Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_AssignDateTime]))
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_AssignDateTime);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if ((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < (Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows.Count; i++)
                        {
                            if (((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_RequestDateTime].ToString() != "") && ((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].ToString() != "") && (Convert.ToBoolean((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_Delete]) == false))
                            {
                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_RequestDateTime]) > Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime]))
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_ContactedDateTime);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime]) > objLogin_Information.ServerDate)
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_ContactedDateTime);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }

                                if (Convert.ToDateTime((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime]) < Convert.ToDateTime(hdfOUCalendarStartingDate.Value))
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_ContactedDateTime);

                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                                }
                                if ((Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[0].Rows[i][pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].ToString() == "")
                                {
                                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, i, pconst_grdCustomerConfirmation_CustomerSuggestion);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                txtAssignedToEmployeeCode.Text = "";
                txtAssignedToEmployee.Text = "";
                hdfAssignedToEmployee.Value = "";
                //txtAlternateJobNo.Text = "";
                txtBranchCode.Text = "";
                txtBranchDescription.Text = "";
                hdfBranchID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                hdfCustomerID.Value = "";
                txtImpressionNo.Text = "";
                hdfImpressionNoID.Value = "";
                hdfOrganizationUnitID.Value = "";
                hdfJobEntryReferenceID.Value = "";
                txtRequestedByCode.Text = "";
                txtRequestedByDescription.Text = "";
                hdfRequestedByID.Value = "";
                cmbCountry.SelectedIndex = -1;
                cmbStatus.SelectedIndex = -1;
                dtpAssignedDate.SelectedDate = null;
                dtpFromDate.SelectedDate = null;
                dtpToDate.SelectedDate = null;

                txtEmployee.Text = "";
                txtEmployeeCode.Text = "";
                hdfEmployeeID.Value = "";
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOUCalendarStartingDate.Value = "";

                    txtOrganizationUnitCode.ReadOnly = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    imgbtnOrganizationUnit.Enabled = true;
                }
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }

                Set_Grid_Value_From_DataSet(true, 0, 0, 0, 0, 0, 0, 0, 0, 0, objLogin_Information.NullDate, 0, 0, 0, 0, 0, "", objLogin_Information.NullDate, objLogin_Information.NullDate);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                hdfSearchComponent.Value = "";
                ViewState["ScreenInEditMode"] = false;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion


        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter sql_My_DataAdapter = new SqlDataAdapter();

            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {

                    Sql_MyDataSet = (DataSet)Session["CC_MRequiredCustomerConfirmation"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation].NewRow();

                    }
                    else
                    {
                        DataSet_Row = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation].Rows[e.Item.ItemIndex];

                    }
                    //if (DataSet_Row[pconst_grdCustomerConfirmation_AssignToEmployeeCode.Remove(pconst_grdCustomerConfirmation_AssignToEmployeeCode.IndexOf("@"))].ToString() != "")
                    //{
                    //    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName = pconst_grdCustomerConfirmation_AssignDateTime;
                    //}
                    //if (DataSet_Row[pconst_grdCustomerConfirmation_RequestedEmployeeCode.Remove(pconst_grdCustomerConfirmation_RequestedEmployeeCode.IndexOf("@"))].ToString() != "")
                    //{
                    //    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestDateTime].UniqueName = pconst_grdCustomerConfirmation_RequestDateTime;
                    //}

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
                                if (e.Item.OwnerGridID == grdCustomerConfirmation.ID)
                                {
                                    if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MClientResponse == Convert.ToInt16(Request.QueryString["SSCID"]))
                                    {
                                        DataSet_Row[pconst_grdCustomerConfirmation_ConfirmationReceived] = true;
                                    }
                                    DataSet_Row[pconst_grdCustomerConfirmation_Delete] = false;
                                    DataSet_Row[pconst_grdCustomerConfirmation_CustomerConfirmationID] = 0;

                                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation].Rows.Add(DataSet_Row);
                                }
                                Session["CC_MRequiredCustomerConfirmation"] = Sql_MyDataSet;
                                grdCustomerConfirmation.VirtualItemCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation].Rows.Count;
                            }
                            else
                            {
                                if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MClientResponse == Convert.ToInt16(Request.QueryString["SSCID"]))
                                {
                                    DataSet_Row[pconst_grdCustomerConfirmation_ConfirmationReceived] = true;
                                }
                                if (e.Item.OwnerGridID == grdCustomerConfirmation.ID)
                                {
                                    DataSet_Row[pconst_grdCustomerConfirmation_Edit] = true;
                                }
                                Session["CC_MRequiredCustomerConfirmation"] = Sql_MyDataSet;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCustomerConfirmation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    Sql_MyDataSet = (DataSet)Session["CC_MRequiredCustomerConfirmation"];
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation].Rows[e.Item.ItemIndex][pconst_grdCustomerConfirmation_Delete] = !Convert.ToBoolean((Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation].Rows[e.Item.ItemIndex][pconst_grdCustomerConfirmation_Delete].ToString() == "") ? false : Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation].Rows[e.Item.ItemIndex][pconst_grdCustomerConfirmation_Delete].ToString()));
                    Session["CC_MRequiredCustomerConfirmation"] = Sql_MyDataSet;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerConfirmation);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdCustomerConfirmation_JobEntryID)
                {
                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_JobEntryNo);
                }
                if (varColumnUniqueName == pconst_grdCustomerConfirmation_RequestedEmployeeID)
                {
                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_RequestedEmployeeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_RequestedEmployee);
                    }

                }
                if (varColumnUniqueName == pconst_grdCustomerConfirmation_RequestDateTime)
                {
                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_RequestDateTime);
                }

                if (varColumnUniqueName == pconst_grdCustomerConfirmation_AssignToEmployeeID)
                {
                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_AssignToEmployeeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_AssignToEmployee);
                    }
                }

                if (varColumnUniqueName == pconst_grdCustomerConfirmation_AssignDateTime)
                {
                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_AssignDateTime);
                }

                if (varColumnUniqueName == pconst_grdCustomerConfirmation_ContactEmployeeID)
                {
                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_ContactEmployeeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_ContactEmployeeDescription);
                    }
                }

                if (varColumnUniqueName == pconst_grdCustomerConfirmation_ContactedDateTime)
                {
                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_ContactedDateTime);
                }

                if (varColumnUniqueName == pconst_grdCustomerConfirmation_CustomerSuggestion)
                {
                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_CustomerSuggestion);
                }
                if (varColumnUniqueName == pconst_grdCustomerConfirmation_RequiredConfirmation)
                {
                    ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCustomerConfirmation, varItemIndex, pconst_grdCustomerConfirmation_RequiredConfirmation);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnitCode.ReadOnly = true;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = Convert.ToString(objLogin_Information.LoginOrganizationUnitID);
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();
                imgbtnOrganizationUnit.Enabled = false;
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
            }
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtAssignedToEmployeeCode, txtAssignedToEmployeeCode.ID, imgbtnAssignedToEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtRequestedByCode, txtRequestedByCode.ID, imgbtnRequestedByCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtBranchCode, txtBranchCode.ID, imgbtnBranchCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtImpressionNo, txtImpressionNo.ID, imgbtnImpressionNo.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, hlnkHelp);
        }

        #endregion

        private void Set_Controll_SSCWise()
        {
            if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
            {
                lblEmployee.Visible = false;
                txtEmployeeCode.Visible = false;
                txtEmployee.Visible = false;
                imgbtnEmployee.Visible = false;


                lblScreenInformationCustomerConfirmation.Visible = true;
                lblScreenInformationAssignToEmployee.Visible = false;
                lblScreenInformationClientRespose.Visible = false;

                trAssigned.Visible = false;
                btnAssign.Visible = false;


                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Delete].Visible = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Viewed].Visible = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ConfirmationReceived].Visible = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].Visible = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeCode].Visible = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeDescription].Visible = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].Visible = false;

            }
            else if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MAssignRequestToEmployee == Convert.ToInt16(Request.QueryString["SSCID"]))
            {
                lblEmployee.Visible = false;
                txtEmployeeCode.Visible = false;
                txtEmployee.Visible = false;
                imgbtnEmployee.Visible = false;


                lblScreenInformationAssignToEmployee.Visible = true;
                lblScreenInformationCustomerConfirmation.Visible = false;
                lblScreenInformationClientRespose.Visible = false;

                trAssigned.Visible = true;
                btnAssign.Visible = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Delete].Visible = false;

                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Viewed].Visible = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ConfirmationReceived].Visible = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].Visible = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeCode].Visible = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeDescription].Visible = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].Visible = false;

            }
            else
            {
                lblEmployee.Visible = true;
                txtEmployeeCode.Visible = true;
                txtEmployee.Visible = true;
                imgbtnEmployee.Visible = true;


                lblScreenInformationClientRespose.Visible = true;
                lblScreenInformationCustomerConfirmation.Visible = false;
                lblScreenInformationAssignToEmployee.Visible = false;

                trAssigned.Visible = false;
                btnAssign.Visible = false;

                //grdCustomerConfirmation.MasterTableView.CommandItemDisplay = GridCommandItemDisplay.Top;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Delete].Visible = false;

                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Viewed].Visible = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ConfirmationReceived].Visible = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].Visible = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeCode].Visible = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeDescription].Visible = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].Visible = true;

            }
        }

        private void gridcoloumnchange()
        {
            if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
            {

                if (grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeID].UniqueName.Contains("#"))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeID].UniqueName = grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeID].UniqueName.Remove(grdCustomerConfirmation.MasterTableView.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeID].UniqueName.IndexOf("#"));
                }

                if (grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName.Contains("#"))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName = grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName.Remove(grdCustomerConfirmation.MasterTableView.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName.IndexOf("#"));
                }

                if (grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID].UniqueName.Contains("#"))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID].UniqueName = grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID].UniqueName.Remove(grdCustomerConfirmation.MasterTableView.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID].UniqueName.IndexOf("#"));
                }

                if (grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].UniqueName.Contains("#"))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].UniqueName = grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].UniqueName.Remove(grdCustomerConfirmation.MasterTableView.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].UniqueName.IndexOf("#"));
                }

                if (grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].UniqueName.Contains("#"))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].UniqueName = grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].UniqueName.Remove(grdCustomerConfirmation.MasterTableView.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].UniqueName.IndexOf("#"));
                }
            }

            else if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MAssignRequestToEmployee == Convert.ToInt16(Request.QueryString["SSCID"]))
            {
                if (!(grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeID].UniqueName.Contains("#")))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeID].UniqueName = pconst_grdCustomerConfirmation_AssignToEmployeeID;
                }

                if (!(grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName.Contains("#")))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName = pconst_grdCustomerConfirmation_AssignDateTime;
                }

                if (grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID].UniqueName.Contains("#"))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID].UniqueName = grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID].UniqueName.Remove(grdCustomerConfirmation.MasterTableView.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID].UniqueName.IndexOf("#"));
                }

                if (grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].UniqueName.Contains("#"))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].UniqueName = grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].UniqueName.Remove(grdCustomerConfirmation.MasterTableView.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].UniqueName.IndexOf("#"));
                }

                if (grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].UniqueName.Contains("#"))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].UniqueName = grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].UniqueName.Remove(grdCustomerConfirmation.MasterTableView.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].UniqueName.IndexOf("#"));
                }
            }
            else
            {
                if (!(grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID].UniqueName.Contains("#")))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeID].UniqueName = pconst_grdCustomerConfirmation_ContactEmployeeID;
                }

                if (!(grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].UniqueName.Contains("#")))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].UniqueName = pconst_grdCustomerConfirmation_ContactedDateTime;
                }

                //if (!(grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].UniqueName.Contains("#")))
                //{
                //    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].UniqueName = pconst_grdCustomerConfirmation_CustomerSuggestion;
                //}
            }
        }

        private void gridFont()
        {
            if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
            {
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployee].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployee].HeaderStyle.Font.Italic = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].HeaderStyle.Font.Bold = false;

                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeDescription].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeDescription].HeaderStyle.Font.Italic = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].HeaderStyle.Font.Bold = false;
            }
            else if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MAssignRequestToEmployee == Convert.ToInt16(Request.QueryString["SSCID"]))
            {
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobEntryNo].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Customer].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequiredConfirmation].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestedEmployeeCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestedEmployee].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestDateTime].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeDescription].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ConfirmationReceived].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Viewed].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ProductCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Product].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobDesignCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobDesign].HeaderStyle.Font.Bold = false;

                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobEntryNo].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerCode].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Customer].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequiredConfirmation].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestedEmployeeCode].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestedEmployee].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestDateTime].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeCode].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeDescription].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ConfirmationReceived].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Viewed].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ProductCode].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Product].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobDesignCode].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobDesign].HeaderStyle.Font.Italic = true;


            }
            else
            {
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobEntryNo].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Customer].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequiredConfirmation].HeaderStyle.Font.Bold = false;
                //grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestedEmployeeCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestedEmployee].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestDateTime].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployee].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ConfirmationReceived].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Viewed].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ProductCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Product].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobDesignCode].HeaderStyle.Font.Bold = false;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobDesign].HeaderStyle.Font.Bold = false;

                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobEntryNo].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerCode].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Customer].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequiredConfirmation].HeaderStyle.Font.Italic = true;
                //grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestedEmployeeCode].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestedEmployee].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_RequestDateTime].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeCode].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignToEmployee].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ConfirmationReceived].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Viewed].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ProductCode].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Product].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobDesignCode].HeaderStyle.Font.Italic = true;
                grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_JobDesign].HeaderStyle.Font.Italic = true;


            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                objWS_CallCenter = new WS_DentaSoft.WS_CallCenter();
                try
                {
                    Set_Controll_SSCWise();
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_CallCenter.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["ScreenInEditMode"] = false;


                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(true, 0, 0, 0, 0, 0, 0, 0, 0, 0, objLogin_Information.NullDate, 0, 0, 0, 0, 0, "", objLogin_Information.NullDate, objLogin_Information.NullDate);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    Fill_Combo();


                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                }
                finally
                {
                    objWS_CallCenter = null;
                }

            }
        }

        //Grid New Code
        protected void grdCustomerConfirmation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerConfirmation.DataSource = (Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation];
            }
        }

        protected void grdCustomerConfirmation_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCustomerConfirmation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCustomerConfirmation, (Session["CC_MRequiredCustomerConfirmation"] as DataSet).Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation], pconst_grdCustomerConfirmation_Edit, pconst_grdCustomerConfirmation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdCustomerConfirmation_ItemCommand(object source, GridCommandEventArgs e)
        {


            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
                ViewState["Set_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["CC_MRequiredCustomerConfirmation"] = null;
                Session["CC_MRequiredCustomerConfirmation"] = (Session["CC_MRequiredCustomerConfirmation_Original"] as DataSet).Copy();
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

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (txtOrganizationUnitCode.Text == "")
                    {
                        ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                    }
                    else
                    {
                        if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
                        {
                            if ((grdCustomerConfirmation.EditItems.Count != 0) || (grdCustomerConfirmation.MasterTableView.IsItemInserted == true))
                            {
                                e.Canceled = true;
                            }
                        }
                        else
                        {
                            e.Canceled = true;
                        }
                    }

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["CC_MRequiredCustomerConfirmation"];
                }
            }

        }

        protected void grdCustomerConfirmation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCustomerConfirmation, e, BL_Common.Common.Enum_SoftwareComponent.Call_Center);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCustomerConfirmation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdCustomerConfirmation);
            gridcoloumnchange();
            gridFont();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    (item[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).ReadOnly = false;

                    //BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerConfirmation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox));
                }
                else
                {
                    (item[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCustomerConfirmation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox));
                }

                if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MAssignRequestToEmployee == Convert.ToInt16(Request.QueryString["SSCID"]))
                {
                    if (txtAssignedToEmployeeCode.Text != "")
                    {
                        ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeID].Controls[0] as RadNumericTextBox).Text = Convert.ToString(Convert.ToInt32(hdfAssignedToEmployee.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssignedToEmployee.Value));
                        ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).Text = txtAssignedToEmployeeCode.Text;
                        ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox).Text = txtAssignedToEmployee.Text;

                    }

                    if (dtpAssignedDate.SelectedDate != null)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignDateTime].Controls[0] as RadDatePicker).SelectedDate = Convert.ToDateTime(dtpAssignedDate.SelectedDate);
                    }

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Customer].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequiredConfirmation].Controls[0] as TextBox).ReadOnly = true;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_CustomerSuggestion].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker).Enabled = false;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox).ReadOnly = true;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactedDateTime].Controls[0] as RadDatePicker).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ConfirmationReceived].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Viewed].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).ReadOnly = true;

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Customer].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequiredConfirmation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_CustomerSuggestion].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker).Enabled = false;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactedDateTime].Controls[0] as RadDatePicker).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ConfirmationReceived].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Viewed].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    if (((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignDateTime].Controls[0] as RadDatePicker).SelectedDate == objLogin_Information.NullDate || ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignDateTime].Controls[0] as RadDatePicker).SelectedDate == null)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignDateTime].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate;
                    }


                }
                else if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MClientResponse == Convert.ToInt16(Request.QueryString["SSCID"]))
                {

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Customer].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequiredConfirmation].Controls[0] as TextBox).ReadOnly = true;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_CustomerSuggestion].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignDateTime].Controls[0] as RadDatePicker).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ConfirmationReceived].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Viewed].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).ReadOnly = true;

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Customer].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequiredConfirmation].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_CustomerSuggestion].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignDateTime].Controls[0] as RadDatePicker).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ConfirmationReceived].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Viewed].Controls[0] as CheckBox).Enabled = false;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    if (((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactedDateTime].Controls[0] as RadDatePicker).SelectedDate == objLogin_Information.NullDate || ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactedDateTime].Controls[0] as RadDatePicker).SelectedDate == null)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactedDateTime].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate;
                    }
                }
                else
                {
                    if (((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker).SelectedDate == objLogin_Information.NullDate || ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker).SelectedDate == null)
                    {
                        ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate;
                    }
                }

                //if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                //{
                //    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeCode].Visible = true;
                //    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactEmployeeDescription].Visible = true;
                //    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ContactedDateTime].Visible = true;
                //    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_Viewed].Visible = true;
                //    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_ConfirmationReceived].Visible = true;
                //    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_CustomerSuggestion].Visible = true;
                //    if (((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactedDateTime].Controls[0] as RadDatePicker).SelectedDate == objLogin_Information.NullDate || ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactedDateTime].Controls[0] as RadDatePicker).SelectedDate == null)
                //    {
                //        ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactedDateTime].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate;
                //    }
                //}
            }
            if (e.Item is GridCommandItem)
            {
                if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation != Convert.ToInt16(Request.QueryString["SSCID"]))
                {
                    (e.Item as GridCommandItem).FindControl("lnkbtnAddRecord").Visible = false;
                    (e.Item as GridCommandItem).FindControl("imgAddRecord").Visible = false;
                }
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfItemCommandLabelName.Value = pconst_grdCustomerConfirmation_JobEntryNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }

        }

        protected void grdCustomerConfirmation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCustomerConfirmation_Row"] = e;

                ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);

                ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);

                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesign_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtRequestedEmployeeCode_TextChange);
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_RequestedEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssignToEmployeeCode_TextChange);
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_AssignToEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtContactEmployee_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_ContactEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);
                }
                else
                {
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                    //((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesign_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtRequestedEmployeeCode_TextChange);
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_RequestedEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssignToEmployeeCode_TextChange);
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_AssignToEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox).TextChanged += new EventHandler(txtContactEmployee_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdCustomerConfirmation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_ContactEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCustomerConfirmation.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                ((e.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Customer].Controls[0] as TextBox).ReadOnly = true;

            }
        }

        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow; DataSet My_DataSet = new DataSet();
                System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, 0, 0, (sender as TextBox).Text, (sender as TextBox).Text, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), false, false);//added by me
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, 0, 0, (sender as TextBox).Text, "");
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryID"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryReferenceID"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["JobEntryNo"].ToString();

                (varGridEditableItem[pconst_grdCustomerConfirmation_CustomerCode].Controls[0] as TextBox).Text = My_DataRow["CustomerCode"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_Customer].Controls[0] as TextBox).Text = My_DataRow["Customer"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();
                if ((varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    (varGridEditableItem[pconst_grdCustomerConfirmation_CustomerCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerConfirmation_Customer].Controls[0] as TextBox).Text = "";

                    (varGridEditableItem[pconst_grdCustomerConfirmation_ProductID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).Text = "";
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

            if ((varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_RequiredConfirmation].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox));
            }
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            if (Convert.ToInt32((varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_ProductCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32((varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryID].Controls[0] as RadNumericTextBox).Text), Convert.ToInt32((varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text), 0, 0, 0, (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).Text, (sender as TextBox).Text, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), false, false);//added by me
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_ProductCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryID].Controls[0] as RadNumericTextBox).Text, (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text, 0, 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, "", (sender as TextBox).Text);
                (varGridEditableItem[pconst_grdCustomerConfirmation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();

                if ((varGridEditableItem[pconst_grdCustomerConfirmation_ProductID].Controls[0] as RadNumericTextBox).Text == "")
                {
                    (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).Text = "";
                }
                ViewState["ImageButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox));
            }

            if (objLogin_Information.MultiLanguageSupported == true)
            {
                if ((varGridEditableItem[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox));
                }
            }
            else
            {
                if ((varGridEditableItem[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox));
                }
            }
        }

        protected void txtJobDesign_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            if (Convert.ToInt32((varGridEditableItem[pconst_grdCustomerConfirmation_ProductID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryID].Controls[0] as RadNumericTextBox).Text) != 0)
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_JobDesignCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryID].Controls[0] as RadNumericTextBox).Text, (varGridEditableItem[pconst_grdCustomerConfirmation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text, (varGridEditableItem[pconst_grdCustomerConfirmation_ProductID].Controls[0] as RadNumericTextBox).Text, 0, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, "", (sender as TextBox).Text, 0, false, false);
                
                //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdJobDelivery_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDelivery, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, 0, 0, (sender as TextBox).Text, "", Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), false, false);
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();

                ViewState["ImageButtonClicked"] = false;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox));
                }
            }
            else
            {
                ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox));
                }
            }
        }


        protected void txtRequestedEmployeeCode_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_RequestedEmployeeCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdCustomerConfirmation_RequestedEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox));
                }
            }
        }

        protected void txtAssignToEmployeeCode_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_AssignToEmployeeCode.ToString()), out My_DataRow);
                (varGridEditableItem[pconst_grdCustomerConfirmation_AssignToEmployeeID.Remove(pconst_grdCustomerConfirmation_AssignToEmployeeID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                (varGridEditableItem[pconst_grdCustomerConfirmation_ContactEmployeeID.Remove(pconst_grdCustomerConfirmation_ContactEmployeeID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdCustomerConfirmation_AssignToEmployeeID.Remove(pconst_grdCustomerConfirmation_AssignToEmployeeID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text != "")//.Remove(pconst_grdCustomerConfirmation_AssignToEmployeeID.IndexOf("#"))
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName = pconst_grdCustomerConfirmation_AssignDateTime;
                }
                else
                {
                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName = pconst_grdCustomerConfirmation_AssignDateTime.Remove(pconst_grdCustomerConfirmation_AssignDateTime.IndexOf("#"));
                }
            }
            else
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_AssignToEmployeeCode.ToString()), out My_DataRow);
                (varGridEditableItem[pconst_grdCustomerConfirmation_AssignToEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            }

            if ((varGridEditableItem[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_AssignDateTime].Controls[0] as RadDatePicker));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox));
                }
            }

            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtContactEmployee_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_ContactEmployeeCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdCustomerConfirmation_ContactEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox));
                }
            }
        }


        #region imgbtnOrganizationUnit_Click & txtOrganizationUnitCode_TextChanged

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void imgbtnEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }

        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtEmployeeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow);
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            //else
            //{
            //    if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRequestedByCode);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssignedToEmployeeCode);
            //    }
            //}

        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            txtImpressionNo.Text = "";
            hdfImpressionNoID.Value = "";
            txtCustomerCode.Text = "";
            txtCustomerDescription.Text = "";
            hdfCustomerID.Value = "";

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRequestedByCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssignedToEmployeeCode);
                }
            }

        }
        #endregion

        #region imgbtnRequestedByCode_Click & txtRequestedByCode_TextChange

        protected void imgbtnRequestedByCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRequestedByCode_TextChange(sender, e);
        }

        protected void txtRequestedByCode_TextChange(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtRequestedByCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRequestedByCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfRequestedByID.Value = My_DataRow["ID"].ToString();
            txtRequestedByCode.Text = My_DataRow["Code"].ToString();
            txtRequestedByDescription.Text = My_DataRow["Description"].ToString();

            if (hdfAssignedToEmployee.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRequestedByCode);
            }

        }
        #endregion


        #region imgbtnAssignedToEmployee_Click & txtAssignedToEmployeeCode_TextChanged

        protected void imgbtnAssignedToEmployee_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssignedToEmployeeCode_TextChanged(sender, e);
        }


        protected void txtAssignedToEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtAssignedToEmployeeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssignedToEmployeeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfAssignedToEmployee.Value = My_DataRow["ID"].ToString();
            txtAssignedToEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtAssignedToEmployee.Text = My_DataRow["Description"].ToString();

            if (hdfAssignedToEmployee.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssignedToEmployeeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpAssignedDate);
            }

        }
        #endregion


        #region imgbtnCustomerCode_Click & txtCustomerCode_TextChange

        protected void imgbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChange(sender, e);
        }

        protected void txtCustomerCode_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.ToString(), false, false, false, 0, 0);
                ViewState["ImageButtonClicked"] = false;
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();

                if (hdfCustomerID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
            }

            else
            {
                ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }
        #endregion

        #region imgbtnBranchCode_Click & txtBranchCode_TextChange

        protected void imgbtnBranchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBranchCode_TextChange(sender, e);
        }

        protected void txtBranchCode_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (txtCustomerCode.Text != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, txtBranchCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBranchCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, txtBranchCode.Text.Trim(), "", 0, false, 0, true);
                ViewState["ImageButtonClicked"] = false;
                hdfBranchID.Value = My_DataRow["ID"].ToString();
                txtBranchCode.Text = My_DataRow["Code"].ToString();
                txtBranchDescription.Text = My_DataRow["Description"].ToString();

                if (hdfBranchID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBranchCode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
        }
        #endregion

        #region imgbtnImpressionNo_Click & txtImpressionNo_TextChange

        protected void imgbtnImpressionNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtImpressionNo_TextChange(sender, e);
        }

        protected void txtImpressionNo_TextChange(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {

                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch, txtImpressionNo.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtImpressionNo.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, txtImpressionNo.Text, "", 0, 0, 0, 1);
                ViewState["ImageButtonClicked"] = false;
                hdfImpressionNoID.Value = My_DataRow["ID"].ToString();
                hdfJobEntryReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtImpressionNo.Text = My_DataRow["TransactionNumber"].ToString();

                if (hdfImpressionNoID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtImpressionNo);
                }

            }
            else
            {
                ajxmngr.Alert((Session["cc_MRequiredClientConfirmation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        #endregion


        //protected void btnSearch_Click(object sender, EventArgs e)
        //{
        //    DataSet Sql_MyDataSet = new DataSet();
        //    if (Page.IsValid)
        //    {
        //        try
        //        {
        //            Set_Grid_Value_From_DataSet(false, Convert.ToByte(objLogin_Information.OrganizationLanguageID), Convert.ToByte(objLogin_Information.LoginLanguageID),
        //                                        Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
        //                                        0, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfRequestedByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRequestedByID.Value),
        //                                        Convert.ToInt32(hdfAssignedToEmployee.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssignedToEmployee.Value),
        //                                        Convert.ToDateTime(dtpAssignedDate.SelectedDate == null ? objLogin_Information.NullDate : dtpAssignedDate.SelectedDate),
        //                                        Convert.ToInt32(hdfImpressionNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNoID.Value),
        //                                        Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value), Convert.ToInt32(cmbCountry.SelectedValue.ToString()),
        //                                        Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
        //                                        txtAlternateJobNo.Text,
        //                                        Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate));
        //            Sql_MyDataSet = (Session["CC_MRequiredCustomerConfirmation"] as DataSet);

        //            if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MRequiredCustomerConfirmation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
        //            {

        //                ViewState["ScreenInEditMode"] = true;
        //                Set_Operation_Button();
        //            }
        //            //$$$ If in search system not found record
        //            else
        //            {
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //        }
        //        finally
        //        {
        //            Sql_MyDataSet = null;
        //        }
        //    }
        //}

        protected void btnAssign_Click(object sender, EventArgs e)
        {

            DataSet MyDataSet = (Session["CC_MRequiredCustomerConfirmation"] as DataSet);
            if ((hdfAssignedToEmployee.Value != "") && (grdCustomerConfirmation.Items.Count > 0))
            {
                DataRow[] dr = MyDataSet.Tables[pconstDataSet_Table_MCallCenter].Select("ConfirmationReceived = 0");
                for (int i = 0; i < dr.Length; i++)
                {
                    if (chkAssign.Checked == true)
                    {
                        dr[i][pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeID] = hdfAssignedToEmployee.Value;
                        dr[i][pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeCode] = txtAssignedToEmployeeCode.Text;
                        dr[i][pconst_grdCustomerConfirmation_ColIndex_AssignToEmployee] = txtAssignedToEmployee.Text;
                        if ((dtpAssignedDate.SelectedDate != null))
                        {
                            dr[i][pconst_grdCustomerConfirmation_ColIndex_AssignDateTime] = Convert.ToDateTime(dtpAssignedDate.SelectedDate);
                        }
                    }
                    else
                    {
                        if (dr[i][pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeCode].ToString() == "")
                        {
                            dr[i][pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeID] = hdfAssignedToEmployee.Value;
                            dr[i][pconst_grdCustomerConfirmation_ColIndex_AssignToEmployeeCode] = txtAssignedToEmployeeCode.Text;
                            dr[i][pconst_grdCustomerConfirmation_ColIndex_AssignToEmployee] = txtAssignedToEmployee.Text;
                        }
                    }
                }
                MyDataSet.AcceptChanges();
                Session["CC_MRequiredCustomerConfirmation"] = MyDataSet;
            }
            grdCustomerConfirmation.Rebind();
        }

        //btnGetDetails_Click
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter sql_My_DataAdapter = new SqlDataAdapter();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MClientResponse == Convert.ToInt16(Request.QueryString["SSCID"]))
                    {
                        hdfAssignedToEmployee.Value = hdfEmployeeID.Value;
                    }
                    Set_Grid_Value_From_DataSet(false, Convert.ToByte(objLogin_Information.OrganizationLanguageID), Convert.ToByte(objLogin_Information.LoginLanguageID),
                                                Convert.ToByte(objLogin_Information.LoginRoleTypeID), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID,
                                                0, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfRequestedByID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRequestedByID.Value),
                                                Convert.ToInt32(hdfAssignedToEmployee.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssignedToEmployee.Value),
                                                Convert.ToDateTime(dtpAssignedDate.SelectedDate == null ? objLogin_Information.NullDate : dtpAssignedDate.SelectedDate),
                                                Convert.ToInt32(hdfImpressionNoID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfImpressionNoID.Value),
                                                Convert.ToInt32(hdfJobEntryReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobEntryReferenceID.Value),
                                                Convert.ToInt32(cmbCountry.SelectedValue.ToString()),
                                                Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(hdfBranchID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBranchID.Value),
                                                "",
                                                Convert.ToDateTime(dtpFromDate.SelectedDate == null ? objLogin_Information.NullDate : dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate == null ? objLogin_Information.NullDate : dtpToDate.SelectedDate));


                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    Sql_MyDataSet = null;
                    sql_My_DataAdapter = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_CallCenter = new WS_DentaSoft.WS_CallCenter();
            int varError_Number = 0;

            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //*** Screen wise changes for parameters
                        if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
                        {
                            varError_Number = objWS_CallCenter.CC_MRequiredCutomerConfirmation_Save(BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (DataSet)Session["CC_MRequiredCustomerConfirmation"]);
                        }
                        else if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MAssignRequestToEmployee == Convert.ToInt16(Request.QueryString["SSCID"]))
                        {
                            varError_Number = objWS_CallCenter.CC_MRequiredCutomerConfirmation_Save_AssignedToEmployee(BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (DataSet)Session["CC_MRequiredCustomerConfirmation"]);
                        }
                        else
                        {
                            varError_Number = objWS_CallCenter.CC_MRequiredCutomerConfirmation_Save_AssignedToEmployee(BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation, objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID, Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (DataSet)Session["CC_MRequiredCustomerConfirmation"]);
                        }

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == true)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            else
                            {
                                Clear_Page_Control();
                                if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                }
                            }


                        }
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                    finally
                    {
                        objWS_CallCenter = null;
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdCustomerConfirmation);
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation);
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

                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {

                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        }
                                        if (varSearchComponent[2].ToString() == txtAssignedToEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAssignedToEmployee);
                                            varControlArrayList.Add(txtAssignedToEmployeeCode);
                                            varControlArrayList.Add(txtAssignedToEmployee);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        }

                                        if (varSearchComponent[2].ToString() == txtRequestedByCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRequestedByID);
                                            varControlArrayList.Add(txtRequestedByCode);
                                            varControlArrayList.Add(txtRequestedByDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        }

                                        if (hdfSearchComponent.Value != "")
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerConfirmation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdCustomerConfirmation_RequestedEmployeeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                Session["grdCustomerConfirmation_Row"] = null;
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox));
                                                    }
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == pconst_grdCustomerConfirmation_AssignToEmployeeCode)
                                            {
                                                if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeID.Remove(pconst_grdCustomerConfirmation_AssignToEmployeeID.IndexOf("#"))].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox);
                                                }
                                                else
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox);
                                                }
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if ((short)BL_Common.Common.Enum_SoftwareSubComponent.CC_MRequiredCustomerConfirmation == Convert.ToInt16(Request.QueryString["SSCID"]))
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeID.Remove(pconst_grdCustomerConfirmation_ContactEmployeeID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text = ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeID.Remove(pconst_grdCustomerConfirmation_AssignToEmployeeID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text;
                                                }
                                                else
                                                {
                                                    ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeID.Remove(pconst_grdCustomerConfirmation_ContactEmployeeID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text = ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeID].Controls[0] as RadNumericTextBox).Text;
                                                }
                                                ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox).Text = ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).Text;
                                                ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox).Text = ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox).Text;

                                                //assign date will be compulsory 
                                                if (((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeID.Remove(pconst_grdCustomerConfirmation_AssignToEmployeeID.IndexOf("#"))].Controls[0] as RadNumericTextBox).Text != "")//.Remove(pconst_grdCustomerConfirmation_AssignToEmployeeID.IndexOf("#"))
                                                {
                                                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName = pconst_grdCustomerConfirmation_AssignDateTime;
                                                }
                                                else
                                                {
                                                    grdCustomerConfirmation.Columns[pconst_grdCustomerConfirmation_ColIndex_AssignDateTime].UniqueName = pconst_grdCustomerConfirmation_AssignDateTime.Remove(pconst_grdCustomerConfirmation_AssignDateTime.IndexOf("#"));
                                                }

                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignDateTime].Controls[0] as RadDatePicker));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox));
                                                    }
                                                }
                                            }

                                            if (varSearchComponent[2].ToString() == pconst_grdCustomerConfirmation_ContactEmployeeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                Session["grdCustomerConfirmation_Row"] = null;
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestDateTime].Controls[0] as RadDatePicker));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdCustomerConfirmation_Row"] = null;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {

                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (varSearchComponent[2].ToString() == txtBranchCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfBranchID);
                                            varControlArrayList.Add(txtBranchCode);
                                            varControlArrayList.Add(txtBranchDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Reference_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNoID);
                                            varControlArrayList.Add(hdfJobEntryReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);
                                            //varControlArrayList.Add(txt);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise:
                                    {

                                        if (varSearchComponent[2].ToString() == txtImpressionNo.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfImpressionNoID);
                                            varControlArrayList.Add(hdfJobEntryReferenceID);
                                            varControlArrayList.Add(txtImpressionNo);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                        }

                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdCustomerConfirmation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerConfirmation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdCustomerConfirmation_JobEntryNo)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_CustomerCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Customer].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequiredConfirmation].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox));
                                                    }
                                                }

                                                if (varSearchComponent[2].ToString() == pconst_grdCustomerConfirmation_ProductCode)
                                                {
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }

                                                if (varSearchComponent[2].ToString() == pconst_grdCustomerConfirmation_JobDesignCode)
                                                {
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox));
                                                    }

                                                }
                                                Session["grdCustomerConfirmation_Row"] = null;
                                                hdfSearchComponent.Value = "";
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCustomerConfirmation_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdCustomerConfirmation_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                {
                    txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobEntryNo].Controls[0] as TextBox), e);

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ProductCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_Product].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobDesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesignCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobDesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_JobDesign].Controls[0] as TextBox), e);
                    }
                }


                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_RequestedEmployeeCode.ToString()))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtRequestedEmployeeCode_TextChange(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployeeCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtRequestedEmployeeCode_TextChange(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_RequestedEmployee].Controls[0] as TextBox), e);
                        }
                    }

                    if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_AssignToEmployeeCode.ToString()))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtAssignToEmployeeCode_TextChange(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployeeCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtAssignToEmployeeCode_TextChange(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_AssignToEmployee].Controls[0] as TextBox), e);
                        }
                    }

                    if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdCustomerConfirmation_ContactEmployeeCode.ToString()))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtContactEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtContactEmployee_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCustomerConfirmation_ContactEmployeeDescription].Controls[0] as TextBox), e);
                        }
                    }


                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}