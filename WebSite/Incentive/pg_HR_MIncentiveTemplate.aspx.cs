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

namespace DentaSoft.HR1
{
    public partial class pg_HR_MIncentiveTemplate : System.Web.UI.Page
    {
        //*** Replace HR_MIncentive_Template With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name 
        //*** Add Form related Message In Table. 

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MIncentive = 0;
        const byte pconstDataSet_Table_IncentiveDetail = 0;


        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_MetaCube.WS_HR objWS_HR;
        int pvarDataSet_RowCounter;
        const string pconst_grdBlankSpace = "&nbsp;";
        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_IncentiveTemplateDetailID = "IncentiveTemplateDetailID";
        const string pconst_grdItemInformation_IncentiveTemplateID = "IncentiveTemplateID";
        const string pconst_grdItemInformation_FromSlab = "FromSlab";
        const string pconst_grdItemInformation_ToSlab = "ToSlab#";
        const string pconst_grdItemInformation_Incentive = "Incentive#";
        const string pconst_grdItemInformation_IncentivePercentage = "IncentivePercentage";
        const string pconst_grdItemInformation_Remark = "Remark";
        const string pconst_grdItemInformation_CreatedBy = "CreatedBy";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_IncentiveTemplateDetailID = 2;
        const int pconst_grdItemInformation_ColIndex_IncentiveTemplateID = 3;
        const int pconst_grdItemInformation_ColIndex_FromSlab = 4;
        const int pconst_grdItemInformation_ColIndex_ToSlab = 5;
        const int pconst_grdItemInformation_ColIndex_Incentive = 6;
        const int pconst_grdItemInformation_ColIndex_IncentivePercentage = 7;
        const int pconst_grdItemInformation_ColIndex_Remark = 8;
        const int pconst_grdItemInformation_ColIndex_CreatedBy = 9;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 10;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 11;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 12;

        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvIncentiveType.ErrorMessage = ("Please Select Incentive Type");
                rqfvStatusID.ErrorMessage = ("Please Select Status");
                rqfvIncentiveCode.ErrorMessage = ("Please Provide Code");
                rqfvDescription.ErrorMessage = ("Please Provide Description");
                rqfvEffectiveFrom.ErrorMessage = ("Please Select Effective From");
                rqfvIncentiveType_GetDetail.ErrorMessage = ("Please Select Incentive Type");
                ////$$$ If code generation setting is automatic.
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["HR_MIncentive_Template"] == null ? null : (ViewState["HR_MIncentive_Template"] as DataSet).Tables[pconstDataSet_Table_PP_MIncentive]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_New_Operation_Button

        private void Set_New_Operation_Button()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if ((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());

                btnSave.Enabled = false;
                btnSaveAndAuthorize.Enabled = false;
                btnSearch.Enabled = false;
                btnLanguage.Enabled = false;
                btnClear.Enabled = false;
                btnRefresh.Enabled = false;
            }
            else
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    btnSearch.Enabled = false;
                    btnSaveAndAuthorize.Enabled = (Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) && Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]));
                    btnSave.Enabled = true;
                    if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Fresh)
                    {
                        foreach (RadComboBoxItem itm in cmbStatus.Items)
                        {
                            if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]);
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]);
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Cancel]["Hasprivilege"]);
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                            {
                                itm.Enabled = false;
                            }
                        }
                    }
                    else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                    {
                        foreach (RadComboBoxItem itm in cmbStatus.Items)
                        {
                            if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Deactivate]["Hasprivilege"]);
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Version]["Hasprivilege"]);
                            }
                        }
                    }
                    else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Canceled)
                    {
                        foreach (RadComboBoxItem itm in cmbStatus.Items)
                        {
                            if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                            {
                                itm.Enabled = false;
                            }
                        }
                    }
                    else if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Deactivated)
                    {
                        foreach (RadComboBoxItem itm in cmbStatus.Items)
                        {
                            if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                            {
                                itm.Enabled = Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]);
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                            {
                                itm.Enabled = false;
                            }
                            else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                            {
                                itm.Enabled = false;
                            }
                        }
                    }
                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        btnLanguage.Visible = false;
                    }
                    else
                    {
                        btnLanguage.Visible = true;
                    }
                }
                else
                {
                    foreach (RadComboBoxItem itm in cmbStatus.Items)
                    {
                        if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString())
                        {
                            itm.Enabled = Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]);
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled).ToString())
                        {
                            itm.Enabled = false;
                        }
                        else if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString())
                        {
                            itm.Enabled = false;
                        }
                    }

                    btnSaveAndAuthorize.Enabled = (Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) && Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Activate]["Hasprivilege"]));
                    btnSave.Enabled = Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]);
                    btnSearch.Enabled = Convert.ToBoolean((ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Search]["Hasprivilege"]);

                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        btnLanguage.Visible = false;
                    }
                    else
                    {
                        btnLanguage.Visible = true;
                    }
                }
            }
            Set_Navigate_Button();
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (cmbIncentiveType.SelectedValue == "0")
                {
                    ajxmngr.Alert("Please Select Incentive Template type");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbIncentiveType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((Convert.ToByte(ViewState["StatusID"].ToString()) == (byte)BL_Common.Common.Enum_Common_Status.Fresh) && (cmbStatus.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString()))
                {
                    if (dtpEffectiveFrom.SelectedDate <= objLogin_Information.LoginFinYearStartingDate || dtpEffectiveFrom.SelectedDate > objLogin_Information.LoginFinYearEndingDate)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if ((Convert.ToByte(ViewState["StatusID"].ToString()) == (byte)BL_Common.Common.Enum_Common_Status.Activated) && (cmbStatus.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Versioned).ToString()))
                {
                    if (Convert.ToDateTime(dtpEffectiveFrom.SelectedDate) < Convert.ToDateTime((ViewState["HR_MIncentive_Template"] as DataSet).Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]))
                    {
                        ajxmngr.Alert("New Effective From Date Must Be Greater Than Previous Effective From Date While Creating A New Version.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (dtpEffectiveTo.SelectedDate != null)
                {
                    if (dtpEffectiveTo.SelectedDate < dtpEffectiveFrom.SelectedDate)
                    {
                        ajxmngr.Alert("Effective To Should Be Less than Effective From");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveTo);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if (dtpEffectiveFrom.SelectedDate < objLogin_Information.ServerDate.Date)
                {
                    ajxmngr.Alert("Effective From Should not less than Server Date.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbIncentiveType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((Convert.ToByte(ViewState["StatusID"].ToString()) == (byte)BL_Common.Common.Enum_Common_Status.Fresh) && (cmbStatus.SelectedValue == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh).ToString()))
                {
                    if (BL_Common.Form_Common_Method.VersionWise_EffectiveFrom_EffectiveTo_Date_Crash(BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, Convert.ToInt32(hdfParentIncentiveTemplatet.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentIncentiveTemplatet.Value), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate), Convert.ToInt32(ViewState["IncentiveTemplateID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["IncentiveTemplateID"].ToString())) == true)
                    {
                        ajxmngr.Alert("Effective From - Effective To Date Slab Must Not Be Repeated While Updating A Particular Record.");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet Sql_MyDataSet = (ViewState["HR_MIncentive_Templatedetail"] as DataSet);
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdItemInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Sql_MyDataSet.Tables[0], pconst_grdItemInformation_ColIndex_IncentiveTemplateDetailID, pconst_grdItemInformation_ColIndex_Delete, false, pconst_grdItemInformation_ColIndex_FromSlab, pconst_grdItemInformation_ColIndex_ToSlab) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["HR_MIncentive_Templatedetail"] as DataSet).Tables[pconstDataSet_Table_IncentiveDetail], pconst_grdItemInformation_FromSlab, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                try
                {
                    int varOldFromSlab = 0;
                    int varFromSlab = 0;

                    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        varOldFromSlab = varFromSlab; //varOldToSlab = varToSlab;
                        varFromSlab = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["FromSlab"].ToString());
                        //varToSlab = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ToSlab"].ToString());

                        if ((Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["FromSlab"]) > Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["ToSlab"])))
                        {
                            ajxmngr.Alert("From Slab should not be greater than To Slab");
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, i, pconst_grdItemInformation_FromSlab);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_Delete].ToString()) == false)
                        {
                            if (i != 0)
                            {
                                if ((Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["FromSlab"]) <= Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i - 1]["ToSlab"])))
                                {
                                    ajxmngr.Alert("Cannot provide FromSlab Less than Previous FromSlab Records.");
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_FromSlab, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }

                        if (Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i]["IncentiveTemplateDetailID"].ToString() == "" ? 0 : Sql_MyDataSet.Tables[0].Rows[i]["IncentiveTemplateDetailID"]) != 0 &&
                        Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_Edit].ToString()) == true
                      )
                        {
                            DataRow[] dr = Sql_MyDataSet.Tables[0].Select("Edit = 'false'  and  ToSlab > '" + varFromSlab + "'");
                            if (dr != null && dr.Length > 0)
                            {
                                ajxmngr.Alert("Cannot provide FromSlab Less than Previous FromSlab Records.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_FromSlab, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (i != 0)
                        {
                            if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdItemInformation_Delete].ToString()) == true && i != (Sql_MyDataSet.Tables[0].Rows.Count - 1))
                            {
                                ajxmngr.Alert("Cannot Delete Previous Record.");
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_FromSlab, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (i != 0 && varFromSlab < varOldFromSlab)
                        {
                            ajxmngr.Alert("FromSlab Sequence in a grid is not proper.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, i, pconst_grdItemInformation_FromSlab, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Version_Combo

        private void Set_Version_Combo(byte varVersionno)
        {
            cmbVersionno.Items.Clear();
            for (int i = Convert.ToByte(varVersionno); i >= 0; i--)
            {
                if (varVersionno == 0)
                {
                    cmbVersionno.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + BL_Common.Common.Const_Zero_Value_In_String_DataType, BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbVersionno.Items.Add(new RadComboBoxItem("" + i, "" + i));
                }
            }
            cmbVersionno.SelectedValue = varVersionno.ToString();
            ViewState["RecordWise_Max_Versionno"] = cmbVersionno.SelectedValue;
        }

        #endregion

        #region Set_Control_Value_From_DataSet
        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_Versionno)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes
                ViewState["IncentiveTemplateID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["IncentiveTemplateID"].ToString();
                txtIncentiveCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                txtRemarks.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                cmbIncentiveType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["IncentiveTypeID"].ToString();
                cmbIncentiveType.Enabled = false;

                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                cmbVersionno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["Versionno"].ToString();

                dtpEffectiveFrom.SelectedDate = (DateTime)(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["EffectiveFrom"]);


                ViewState["GetDetail_SearchCriteria"] = false;

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["EffectiveTo"] == DBNull.Value)
                {
                    dtpEffectiveTo.SelectedDate = null;
                }
                else
                {
                    dtpEffectiveTo.SelectedDate = Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["EffectiveTo"]);
                }

                hdfParentIncentiveTemplatet.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["ParentIncentiveTemplateID"].ToString();

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["IncentiveTemplateID"]), false, false, false, false);
                //Grid New Code

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                if (varIsRecordWise_Max_Versionno == true)
                {
                    ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(cmbVersionno.SelectedValue);
                    txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                    lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows.Count.ToString();
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);

                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region CheckForRepeatedProductContstituent

        private void CheckForRepeatedProductContstituent(DataSet SQL_MyDataSet_New_Detail_Information)
        {
            DataSet SQL_MyDataSet_Old_Detail_Information = new DataSet();
            SQL_MyDataSet_Old_Detail_Information = (ViewState["HR_MIncentive_Templatedetail"] as DataSet);
            try
            {

                if (SQL_MyDataSet_Old_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    //for (int i = 0; i < SQL_MyDataSet_Old_Detail_Information.Tables[0].Rows.Count; i++)
                    //{
                    //    for (int j = 0; j < SQL_MyDataSet_New_Detail_Information.Tables[0].Rows.Count; j++)
                    //    {
                    //        if (SQL_MyDataSet_Old_Detail_Information.Tables[0].Rows[i][(pconst_grdItemInformation_ColIndex_ProductID)].ToString() == SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_ProductID].ToString())
                    //        {
                    //            SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_Delete] = true;
                    //        }
                    //    }
                    //}
                    for (int i = 0; i < SQL_MyDataSet_New_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == true)
                        {
                            SQL_MyDataSet_New_Detail_Information.Tables[0].Rows[i].Delete();
                        }
                    }
                    SQL_MyDataSet_New_Detail_Information.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Old_Detail_Information = null;
            }

        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varIncentiveTypeID, bool varFromClearScreen, bool varReferenceWise, bool varProductWise, bool varGetProductDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (varGetProductDetail == true)
                {
                    SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information(varIncentiveTypeID);
                    ViewState["HR_MIncentive_Template_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    if (varIncentiveTypeID == 0 && varFromClearScreen == true)
                    {
                        SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                        ViewState["HR_MIncentive_Templatedetail"] = SQL_MyDataSet_Detail_Information.Copy();
                        ViewState["HR_MIncentive_Template_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                    else if (varIncentiveTypeID == 0 && varFromClearScreen == false)
                    {
                        (ViewState["HR_MIncentive_Templatedetail"] as DataSet).Tables[0].Rows.Clear();
                        ViewState["HR_MIncentive_Template_Original"] = (ViewState["HR_MIncentive_Templatedetail"] as DataSet).Copy();
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information = objWS_HR.Search_Detail_Information(varIncentiveTypeID);
                        ViewState["HR_MIncentive_Templatedetail"] = SQL_MyDataSet_Detail_Information;
                        ViewState["HR_MIncentive_Template_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                throw ex;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion


        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varIncentiveTypeID, bool varFromPageLoad, bool varReferenceWise, bool varProductWise, bool varGetProductDetail)
        {
            try
            {
                if (Search_Detail_Information(varIncentiveTypeID, varFromPageLoad, varReferenceWise, varProductWise, varGetProductDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)ViewState["HR_MIncentive_Templatedetail"];
                    grdItemInformation.VirtualItemCount = (ViewState["HR_MIncentive_Templatedetail"] as DataSet).Tables[0].Rows.Count;
                    grdItemInformation.CurrentPageIndex = 0;
                    grdItemInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                Sql_MyDataSet = (DataSet)ViewState["HR_MIncentive_Template"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["IncentiveTypeID"] = cmbIncentiveType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["IncentiveTemplateID"] = ViewState["IncentiveTemplateID"];

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["Code"] = txtIncentiveCode.Text;
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["Versionno"] = Convert.ToByte(ViewState["RecordWise_Max_Versionno"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["EffectiveFrom"] = dtpEffectiveFrom.SelectedDate;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemarks.Text;
                if (dtpEffectiveTo.SelectedDate == null)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["EffectiveTo"] = dtpEffectiveTo.SelectedDate;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["ParentIncentiveTemplateID"] = Convert.ToInt32(hdfParentIncentiveTemplatet.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentIncentiveTemplatet.Value);
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["HR_MIncentive_Template"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                cmbIncentiveType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbIncentiveType.Enabled = true;
                txtRemarks.Text = "";
                txtIncentiveCode.Text = "";
                txtDescription.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                cmbVersionno.Items.Clear();
                cmbVersionno.SelectedValue = "";
                dtpEffectiveFrom.SelectedDate = null;
                dtpEffectiveTo.SelectedDate = null;
                hdfParentIncentiveTemplatet.Value = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";
                ViewState["IncentiveTemplateID"] = 0;
                ViewState["StatusID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["GetDetail_SearchCriteria"] = false;
                txtDescription.Enabled = true;
                txtIncentiveCode.Enabled = true;
                imgbtnIncentive.Enabled = true;
                Set_Grid_Value_From_DataSet((int)ViewState["IncentiveTemplateID"], false, false, false, false);
                hdfSearchComponent.Value = "";
                //Grid New Code
                if ((bool)ViewState["AutomaticNumberingType"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                }

                ViewState["Detail_Info_Changed"] = false;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MIncentive_DataAdapter"] = null;
                ViewState["HR_MIncentive_Template"] = null;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbIncentiveType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_HR_IncentiveType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList), objLogin_Information.LoginLanguageID, true);//Neha
        }

        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            dtpEffectiveFrom.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], 0, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, txtIncentiveCode, txtIncentiveCode.ID, imgbtnIncentive.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, hlnkHelp);
        }

        #endregion

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["HR_MIncentive_Template_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    Fill_Combo();
                    cmbIncentiveType.SelectedValue = "1";
                    Set_Validator_Error_Message();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    ViewState["IncentiveTemplateID"] = 0;

                    Set_Screen_Default_Information();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    ViewState["RecordWise_Max_Versionno"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Detail_Info_Changed"] = false;

                    hdfParentIncentiveTemplatet.Value = "";

                    Set_Grid_Value_From_DataSet((int)ViewState["IncentiveTemplateID"], true, false, false, false);

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["GetDetail_SearchCriteria"] = false;

                    //multilanguage
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);

                    Set_New_Operation_Button();
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvIncentiveCode.Enabled = false;
                            ViewState["AutomaticNumberingType"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingType"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                        }
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(out string varIncentiveCode, bool varFromAmendment, bool varFromAuthorized, out int varIncentiveTypeID)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            varIncentiveCode = "";
            varIncentiveTypeID = 0;
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_HR.Incentive_Insert(BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, Convert.ToInt32(hdfParentIncentiveTemplatet.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentIncentiveTemplatet.Value), Convert.ToByte(cmbStatus.SelectedValue),
                    Convert.ToInt16(cmbIncentiveType.SelectedValue), txtIncentiveCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersionno.SelectedValue) + 1),
                     Convert.ToDateTime(dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate),
                     objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, txtRemarks.Text, (ViewState["HR_MIncentive_Templatedetail"] as DataSet),
                     out varIncentiveTypeID, varFromAmendment, varFromAuthorized);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_New_Operation_Button();
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control(true);
                        Set_New_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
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
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_HR.List_Update(
                    BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, Convert.ToInt32(hdfParentIncentiveTemplatet.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentIncentiveTemplatet.Value),
                    Convert.ToInt32(ViewState["IncentiveTemplateID"]),
                    txtIncentiveCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate),
                   Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate),
                   objLogin_Information.LoginUserID, txtRemarks.Text, (bool)ViewState["AutomaticNumberingType"], (ViewState["HR_MIncentive_Templatedetail"] as DataSet), varFromAuthorized,
                   Convert.ToByte(cmbIncentiveType.SelectedValue), Convert.ToByte(cmbVersionno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbVersionno.SelectedValue) + 1));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_New_Operation_Button();
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                        Set_Control_Value_From_DataSet((ViewState["HR_MIncentive_Template"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_New_Operation_Button();
                        //Grid New Code
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control();
                        Set_New_Operation_Button();

                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                }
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, Convert.ToInt32(ViewState["IncentiveTemplateID"]), Convert.ToInt32(hdfParentIncentiveTemplatet.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentIncentiveTemplatet.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), false, null, null) == 0)
            {
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise(pnlOperationButton, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled));
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_New_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        #region Activate_Record

        protected void Activate_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, Convert.ToInt32(ViewState["IncentiveTemplateID"]), Convert.ToInt32(hdfParentIncentiveTemplatet.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentIncentiveTemplatet.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated), false, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activate_Sucessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_New_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
            }
        }

        #endregion

        #region Deactivate_Record

        protected void Deactivate_Record()
        {
            if (BL_Common.Form_Common_Method.Update_Record_Status(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, Convert.ToInt32(ViewState["IncentiveTemplateID"]), Convert.ToInt32(hdfParentIncentiveTemplatet.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentIncentiveTemplatet.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivated), false, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_New_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
            }
        }

        #endregion

        #region Code_For_Amendment

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if
                (
                    txtIncentiveCode.Text != ((ViewState["HR_MIncentive_Template"] as DataSet).Tables[pconstDataSet_Table_PP_MIncentive].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Code"]).ToString() ||
                    txtDescription.Text != ((ViewState["HR_MIncentive_Template"] as DataSet).Tables[pconstDataSet_Table_PP_MIncentive].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["Description"]).ToString()

                )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Amend_Record

        protected int Amend_Record(bool varFromAuthorized)
        {
            int varIncentiveTypeID = 0;
            int varError_Number = 0;
            string varCode;
            try
            {
                if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                {
                    varError_Number = Insert_Record(out varCode, true, varFromAuthorized, out varIncentiveTypeID);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["IncentiveTemplateID"] = varIncentiveTypeID;
                        ViewState["RecordWise_Max_Versionno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                            Set_Control_Value_From_DataSet((ViewState["HR_MIncentive_Template"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_VersionSuccessfull]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_New_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_New_Operation_Button();
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Versionfail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert(ex.Message);
                }
                else
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
            finally
            {

            }
            return varError_Number;

        }

        #endregion

        #region cmbVersionno_SelectedIndexChanged

        protected void cmbVersionno_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbVersionno.SelectedValue == ViewState["RecordWise_Max_Versionno"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["HR_MIncentive_Template"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_New_Operation_Button();
            }
            else
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    SearchResult = objWS_HR.Incentive_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, 0,
                       0, txtIncentiveCode.Text.Trim(), "", Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), objLogin_Information.NullDate, objLogin_Information.NullDate, true, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_New_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndAuthorize.Enabled = false;
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion

        #endregion

        #region btnSave_Click

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varIncentiveTypeID = 0;
                    int varError_Number = 0;
                    string varCode;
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
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(out varCode, false, false, out varIncentiveTypeID);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Activated:
                            {
                                Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activate_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Deactivated:
                            {
                                Deactivate_Record();
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Versioned)
                                {
                                    Update_Record(false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                                {
                                    Amend_Record(false);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                            {
                                Cancel_Record();
                            }
                            break;
                    }
                }
            }
        }

        #endregion

        #region btnSaveAndAuthorize_Click

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varIncentiveTypeID = 0;
                    string varCode = "";
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(out varCode, false, true, out varIncentiveTypeID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertAndActivate_Sucessful]["Description"].ToString() + varCode;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertAndActivate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Versioned:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activated)
                            {
                                Amend_Record(true);
                            }
                            else
                            {
                                varError_Number = Update_Record(true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateAndActivate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                                }
                            }
                            break;
                    }
                }
            }
        }

        #endregion

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_HR.Incentive_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, 0,
                        0, txtIncentiveCode.Text.Trim(), "", 0, objLogin_Information.NullDate, objLogin_Information.NullDate, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);


                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_HR.Incentive_Search(BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, Convert.ToByte(cmbStatus.SelectedValue),
                         Convert.ToByte(cmbIncentiveType.SelectedValue), txtIncentiveCode.Text.Trim(), txtDescription.Text.Trim(),
                         Convert.ToByte(cmbVersionno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbVersionno.SelectedValue), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate),
                         Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate), false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["HR_MIncentive_Template"] = Sql_MyDataSet;
                    Session["PP_MIncentive_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["Versionno"]));
                    cmbIncentiveType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows[pvarDataSet_RowCounter]["IncentiveTypeID"].ToString();

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                    Set_New_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }


        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Version_Combo(Convert.ToByte((ViewState["HR_MIncentive_Template"] as DataSet).Tables[pconstDataSet_Table_PP_MIncentive].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["HR_MIncentive_Template"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                Set_New_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);

                Set_Version_Combo(Convert.ToByte((ViewState["HR_MIncentive_Template"] as DataSet).Tables[pconstDataSet_Table_PP_MIncentive].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                Set_Control_Value_From_DataSet((ViewState["HR_MIncentive_Template"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_New_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["HR_MIncentive_Template"];

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;

                    Set_Version_Combo(Convert.ToByte((ViewState["HR_MIncentive_Template"] as DataSet).Tables[pconstDataSet_Table_PP_MIncentive].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                    Set_Control_Value_From_DataSet((ViewState["HR_MIncentive_Template"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                    Set_New_Operation_Button();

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_New_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MIncentive_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["HR_MIncentive_Template"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Version_Combo(Convert.ToByte((ViewState["HR_MIncentive_Template"] as DataSet).Tables[pconstDataSet_Table_PP_MIncentive].Rows[(int)ViewState["DataSet_RowCounter"]]["Versionno"]));
                        Set_Control_Value_From_DataSet((ViewState["HR_MIncentive_Template"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_New_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MIncentive].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_New_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    cmbIncentiveType.SelectedValue = "1";
                    Set_New_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, (ViewState["HR_MIncentive_Templatedetail"] as DataSet).Tables[pconstDataSet_Table_IncentiveDetail], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }

                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)ViewState["HR_MIncentive_Templatedetail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            // grid js code

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdItemInformation_MinimumQuantity].Controls[0] as RadNumericTextBox).MinValue = 0;
                // (item[pconst_grdItemInformation_MinimumQuantity].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdItemInformation_MinimumQuantity].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdItemInformation_FromSlab].Controls[0] as RadNumericTextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdItemInformation_FromSlab].Controls[0] as RadNumericTextBox), (item[pconst_grdItemInformation_Remark].Controls[0] as TextBox));
                }
            }
            //New code---------
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdItemInformation_FromSlab + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForIncentive(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdItemInformation_UnitRate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_PricingFactor].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdItemInformation_ActualRate].Controls[0] as TextBox));

            }
        }

        //Grid New Code
        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (cmbIncentiveType.SelectedValue == "0")
            {
                ajxmngr.Alert("Please Select Incentive Template type");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbIncentiveType);
                e.Canceled = true;
            }
            if (cmbStatus.SelectedValue == (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activated)).ToString())
            {
                if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName))
                {
                    if ((grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_IncentiveTemplateID].Text != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_IncentiveTemplateID].Text != pconst_grdBlankSpace)
                             && ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)))
                    {
                        e.Canceled = true;
                        ajxmngr.Alert("Edit/Delete Not Allowed.");
                        return;
                    }
                }
            }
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
                ViewState["HR_MIncentive_Templatedetail"] = null;
                ViewState["HR_MIncentive_Templatedetail"] = (ViewState["HR_MIncentive_Template_Original"] as DataSet).Copy();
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
                    if ((bool)ViewState["GetDetail_SearchCriteria"] == true)
                    {
                        e.Canceled = true;
                    }
                    if (grdItemInformation.EditItems.Count != 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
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
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MIncentive_Templatedetail"];
                ViewState["HR_MIncentive_Templatedetail"] = SQL_MyDataSet_Detail_Information;
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_FromSlab)
                {
                    ajxmngr.Alert("Please Provide From Slab.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_FromSlab);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_ToSlab)
                {
                    ajxmngr.Alert("Please Provide To Slab.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_FromSlab);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_Incentive)
                {
                    ajxmngr.Alert("Please Provide Incentive");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdItemInformation, varItemIndex, pconst_grdItemInformation_Incentive);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MIncentive_Templatedetail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex];
                        //DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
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
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_IncentiveTemplateDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["HR_MIncentive_Templatedetail"] = SQL_MyDataSet_Detail_Information;
                                grdItemInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                //if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                //{
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                ViewState["Detail_Info_Changed"] = true;
                                //}
                                //else
                                //{

                                //  DataSet_Row[pconst_grdItemInformation_Edit] = false;
                                //  ViewState["Detail_Info_Changed"] = false;
                                //}
                                ViewState["HR_MIncentive_Templatedetail"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["HR_MIncentive_Templatedetail"];
                    //SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdItemInformation.PageSize * grdItemInformation.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdItemInformation_Delete]);
                    ViewState["HR_MIncentive_Templatedetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void txtIncentiveCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template, txtIncentiveCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtIncentiveCode.ID, out My_DataRow, cmbIncentiveType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbIncentiveType.SelectedValue);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() != "")
            {
                txtIncentiveCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

        protected void cmbStatus_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (e.OldValue == ((byte)BL_Common.Common.Enum_Common_Status.Activated).ToString() && e.Value == ((byte)BL_Common.Common.Enum_Common_Status.Versioned).ToString())
            {
                dtpEffectiveFrom.SelectedDate = null;
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MIncentive_Template:
                                    {
                                        if (varSearchComponent[2].ToString() == txtIncentiveCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtIncentiveCode);
                                            varControlArrayList.Add(txtDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtIncentiveCode.Text != "" && txtDescription.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtIncentiveCode);
                                            }
                                        }
                                    }
                                    break;
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                        hdfSearchComponent.Value = "";
                    }
                    break;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
            }
        }

        protected void imgbtnIncentive_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtIncentiveCode_TextChanged(sender, e);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void grdItemInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdItemInformation.Rebind();
            ViewState["Set_Edit_Delete_Column"] = true;
        }
    }
}
