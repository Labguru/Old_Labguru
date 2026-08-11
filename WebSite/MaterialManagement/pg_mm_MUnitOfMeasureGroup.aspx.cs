using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MUnitOfMeasureGroup : System.Web.UI.Page
    {
        //*** Replace MM_MUOMGroup With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_MUOMGroup = 0;
        const byte pconstDataSet_Table_MM_MUOMGroupDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdUnitOfMeasureInformation_Edit = "Edit";
        const string pconst_grdUnitOfMeasureInformation_Delete = "Delete";
        const string pconst_grdUnitOfMeasureInformation_UOMGroupDetailID = "UOMGroupDetailID";
        const string pconst_grdUnitOfMeasureInformation_UOMGroupID = "UOMGroupID";
        const string pconst_grdUnitOfMeasureInformation_BaseUOMID = "FromUOMID#";
        const string pconst_grdUnitOfMeasureInformation_BaseUOMCode = "FromUOMCode@";
        const string pconst_grdUnitOfMeasureInformation_BaseUOM = "FromUOM$";
        const string pconst_grdUnitOfMeasureInformation_Equals = "Equals";
        const string pconst_grdUnitOfMeasureInformation_ToUOMID = "ToUOMID#";
        const string pconst_grdUnitOfMeasureInformation_ToUOMCode = "ToUOMCode@";
        const string pconst_grdUnitOfMeasureInformation_ToUOM = "ToUOM$";
        const string pconst_grdUnitOfMeasureInformation_ToUOMDecimalAllowed = "ToUOMDecimalAllowed";
        const string pconst_grdUnitOfMeasureInformation_ToUnit = "ToUnit#";
        const string pconst_grdUnitOfMeasureInformation_Createdby = "Createdby";
        const string pconst_grdUnitOfMeasureInformation_CreationDate = "CreationDate";
        const string pconst_grdUnitOfMeasureInformation_ModifyBy = "ModifyBy";
        const string pconst_grdUnitOfMeasureInformation_ModificationDate = "ModificationDate";
        //*** Changes required grid column index constants

        const int pconst_grdUnitOfMeasureInformation_ColIndex_Edit = 0;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_Delete = 1;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_UOMGroupDetailID = 2;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_UOMGroupID = 3;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_BaseUOMID = 4;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_BaseUOMCode = 5;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_BaseUOM = 6;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_Equals = 7;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_ToUOMID = 8;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_ToUOMCode = 9;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_ToUOM = 10;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_ToUOMDecimalAllowed = 11;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_ToUnit = 12;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_Createdby = 13;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_CreationDate = 14;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_ModifyBy = 15;
        const int pconst_grdUnitOfMeasureInformation_ColIndex_ModificationDate = 16;
        //Grid New Code

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvUOMGroupType.ErrorMessage = (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                //$$$ If code generation setting is automatic.
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_MUOMGroup_DataSet"] == null ? null : (ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region cmbAmendno_SelectedIndexChanged

        protected void cmbAmendno_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbAmendno.SelectedValue == ViewState["RecordWise_Max_AmendmentNo"].ToString())
            {
                Set_Amendno_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                Set_Control_Value_From_DataSet((ViewState["MM_MUOMGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
            }
            else
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                try
                {
                    //*** Screen wise changes for parameter
                    //Commentd By Vaibhav,...

                    SearchResult = objWS_MaterialManagement.MM_MUOMGroup_Search(0, Convert.ToInt32(hdfParentUOMGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentUOMGroupID.Value), "", "", Convert.ToByte(cmbAmendno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendno.SelectedValue), 0, true, false,true, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();

                        btnSave.Enabled = false;
                        btnSaveAndActivate.Enabled = false;
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAmendno);
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAmendno);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion

        #region Set_Amendno_Combo

        private void Set_Amendno_Combo(byte varAmendno)
        {
            cmbAmendno.Items.Clear();
            for (int i = Convert.ToByte(varAmendno); i >= 0; i--)
            {
                if (varAmendno == 0)
                {
                    cmbAmendno.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbAmendno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbAmendno.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, i.ToString()), "" + i));
                }
            }
            cmbAmendno.SelectedValue = varAmendno.ToString();
            ViewState["RecordWise_Max_AmendmentNo"] = cmbAmendno.SelectedValue;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {

            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MUnitOfMeasureGroup_Detail"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if (Convert.ToByte(ViewState["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh))
                    {
                        ajxmngr.Alert((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if ((Convert.ToBoolean((ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Deactivate"]) == true))
                    {
                        ajxmngr.Alert((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if (((bool)(ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)((ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Deactivate"]) == false && chkDeactivate.Checked == false))
                        {
                            if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else
                    {
                        if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (Convert.ToByte(cmbUOMGroupType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_uomgrouptype.Item_Independent_UOM_Conversion))
                        {
                            if (objWS_MaterialManagement.MM_MUOMGroup_check_item_independent_uom_conversion_exist() == true)
                            {
                                ajxmngr.Alert((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUOMGroupType);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }


                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if (((bool)(ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Deactivate"] == true && chkDeactivate.Checked == false) || ((bool)((ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Deactivate"]) == false && chkDeactivate.Checked == true))
                        {
                            if (Convert.ToBoolean((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                            {
                                if ((bool)ViewState["Detail_Info_Changed"] == true)
                                {
                                    ajxmngr.Alert((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Privilege_Fail_Update]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdUnitOfMeasureInformation, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["MM_MUnitOfMeasureGroup_Detail"] as DataSet).Tables[0], pconst_grdUnitOfMeasureInformation_ToUnit, pconst_grdUnitOfMeasureInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUnitOfMeasureInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdUnitOfMeasureInformation, (ViewState["MM_MUnitOfMeasureGroup_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.Integer, pconst_grdUnitOfMeasureInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdUnitOfMeasureInformation_ColIndex_BaseUOMID, pconst_grdUnitOfMeasureInformation_ColIndex_ToUOMID) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdUnitOfMeasureInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) && enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                    {
                        for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                        {
                            if (objWS_MaterialManagement.Check_For_MM_MUOM(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdUnitOfMeasureInformation_BaseUOMID.Remove(pconst_grdUnitOfMeasureInformation_BaseUOMID.Length - 1)].ToString()), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                            {
                                ajxmngr.Alert((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUnitOfMeasureInformation, i, objLogin_Information.MultiLanguageSupported == true ? pconst_grdUnitOfMeasureInformation_BaseUOMCode : pconst_grdUnitOfMeasureInformation_BaseUOM, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (objWS_MaterialManagement.Check_For_MM_MUOM(Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdUnitOfMeasureInformation_ToUOMID.Remove(pconst_grdUnitOfMeasureInformation_ToUOMID.Length - 1)].ToString()), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)) == true)
                            {
                                ajxmngr.Alert((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUnitOfMeasureInformation, i, objLogin_Information.MultiLanguageSupported == true ? pconst_grdUnitOfMeasureInformation_ToUOMCode : pconst_grdUnitOfMeasureInformation_ToUOM, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_MUOMGroupDetail].Rows[i][pconst_grdUnitOfMeasureInformation_Delete]) == false)
                            {
                                if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_MUOMGroupDetail].Rows[i][pconst_grdUnitOfMeasureInformation_BaseUOMID.Remove(pconst_grdUnitOfMeasureInformation_BaseUOMID.Length - 1)]) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_MUOMGroupDetail].Rows[i][pconst_grdUnitOfMeasureInformation_ToUOMID.Remove(pconst_grdUnitOfMeasureInformation_ToUOMID.Length - 1)]))
                                {
                                    ajxmngr.Alert((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUnitOfMeasureInformation, i, objLogin_Information.MultiLanguageSupported == true ? pconst_grdUnitOfMeasureInformation_BaseUOMCode : pconst_grdUnitOfMeasureInformation_BaseUOM, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup)] as DataSet);
                   
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup)] = SQL_MyDataSet_MultiLanguage_Information;
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        public static bool Check_For_Grid_Row_Status(RadAjaxManager ajxmngr, DataTable SQL_MyDataTable_Error_Messages, RadGrid grdRadGrid, bool varSuppressMessage)
        {
            if ((grdRadGrid.EditItems.Count != 0) || (grdRadGrid.MasterTableView.IsItemInserted == true))
            {
                if (varSuppressMessage == false)
                {
                    ajxmngr.Alert(SQL_MyDataTable_Error_Messages.Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdRadGrid);
                return false;
            }
            return true;
        }


        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varUOMGroupID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true && varUOMGroupID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdUnitOfMeasureInformation);
                    ViewState["MM_MUnitOfMeasureGroup_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_MUnitOfMeasureGroup_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varUOMGroupID == 0)
                {
                    (ViewState["MM_MUnitOfMeasureGroup_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["MM_MUnitOfMeasureGroup_Detail_Original"] = (ViewState["MM_MUnitOfMeasureGroup_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MUOMGroup_Search_Detail_Information(0, varUOMGroupID);
                    ViewState["MM_MUnitOfMeasureGroup_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["MM_MUnitOfMeasureGroup_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varUOMGroupID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varUOMGroupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdUnitOfMeasureInformation);
                    grdUnitOfMeasureInformation.DataSource = (DataSet)ViewState["MM_MUnitOfMeasureGroup_Detail"];
                    grdUnitOfMeasureInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool varIsRecordWise_Max_AmendmentNo)
        {
            try
            {
                pvarDataSet_RowCounter = varRowCounter;

                //*** Screen wise changes

                ViewState["UOMGroupID"] = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["UOMGroupID"];
                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                cmbUOMGroupType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["UOMGroupTypeID"].ToString();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                cmbAmendno.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Amendmentno"].ToString();
                hdfParentUOMGroupID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["ParentUOMGroupID"].ToString();
                chkDeactivate.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Deactivate"]);
                ChkIncludeItemIndependentUOMGroup.Checked = Convert.ToBoolean(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["IncludeItemIndependentUOMGroup"]);
                //*** Screen wise changes

                //Grid New Code
                ViewState["Detail_Info_Changed"] = false;
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet((int)ViewState["UOMGroupID"], false);

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup)] = null;
                
                Check_IncludeItemIndependentUOMGroup();
                cmbUOMGroupType.Enabled = false;
                //Grid New Code

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                if (varIsRecordWise_Max_AmendmentNo == true)
                {
                    ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(cmbAmendno.SelectedValue);
                    txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,(pvarDataSet_RowCounter + 1).ToString());
                    lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows.Count.ToString());
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void cmbUOMGroupType_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            Check_IncludeItemIndependentUOMGroup();
        }
        #region Check_IncludeItemIndependentUOMGroup

        protected void Check_IncludeItemIndependentUOMGroup()
        {
            if (Convert.ToByte(cmbUOMGroupType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_uomgrouptype.Item_Specific_UOM_Conversion))
            {
                ChkIncludeItemIndependentUOMGroup.Enabled = true;
            }
            else if (Convert.ToByte(cmbUOMGroupType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_uomgrouptype.Item_Independent_UOM_Conversion))
            {
                ChkIncludeItemIndependentUOMGroup.Enabled = false;
                ChkIncludeItemIndependentUOMGroup.Checked = false;
            }
            else
            {
                ChkIncludeItemIndependentUOMGroup.Checked = false;
                ChkIncludeItemIndependentUOMGroup.Enabled = true;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUOMGroupType);
        }

        #endregion


        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["MM_MUOMGroup_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();

                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["UOMGroupID"] = ViewState["UOMGroupID"].ToString();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["ParentUOMGroupID"] = Convert.ToInt32(hdfParentUOMGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentUOMGroupID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["UOMGroupTypeID"] = cmbUOMGroupType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_MUOMGroup_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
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
                txtCode.Text = "";
                txtDescription.Text = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                chkDeactivate.Checked = false;
                ChkIncludeItemIndependentUOMGroup.Checked = false;
                cmbAmendno.Items.Clear();
                cmbAmendno.SelectedValue = "";
                cmbUOMGroupType.SelectedValue = "";
                hdfParentUOMGroupID.Value = "";

                cmbUOMGroupType.Enabled = true;

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Check_IncludeItemIndependentUOMGroup();
                Set_Atribute_For_Search_Component_And_Link_Window();
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["MM_MUOMGroup_DataAdapter"] = null;
                ViewState["MM_MUOMGroup_DataSet"] = null;

                ViewState["UOMGroupID"] = 0;

                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Grid_Value_From_DataSet((int)ViewState["UOMGroupID"], false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup)] = null;
                

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }

                cmbUOMGroupType.Enabled = true;
                //Grid New Code

                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbUOMGroupType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_uomgrouptype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup), objLogin_Information.LoginLanguageID, true);

        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup) + ",'" + Convert.ToInt32(hdfParentUOMGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentUOMGroupID.Value).ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup) + ",'" + Convert.ToInt32(hdfParentUOMGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentUOMGroupID.Value).ToString() + "',0,0,true,0)", true);
        }

        //Search_Component
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup, txtCode, txtCode.ID + "," + (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.Self, imgbtnSearchCode.ID, "", 0, "");
        }
        //Search_Component

        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbUOMGroupType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_uomgrouptype);
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup);
                    ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                   

                    Fill_Combo();
                    Set_Validator_Error_Message();

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    hdfParentUOMGroupID.Value = "";

                    //Grid New Code
                    ViewState["RecordWise_Max_AmendmentNo"] = 0;
                    ViewState["UOMGroupID"] = 0;

                    Set_Screen_Default_Information();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["Detail_Info_Changed"] = false;
                    Set_Grid_Value_From_DataSet((int)ViewState["UOMGroupID"], true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdUnitOfMeasureInformation, null);
                    
                    Check_IncludeItemIndependentUOMGroup();
                    Set_Operation_Button();

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            rqfvCode.Enabled = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varUOMGroupID, out string varUOMGroupCode, object sender)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            varUOMGroupID = 0;
            varUOMGroupCode = "";
            int varError_Number = 0;

            try
            {
                //*** Screen wise changes for parameters
                varError_Number = objWS_MaterialManagement.MM_MUOMGroup_Insert(Convert.ToInt32(hdfParentUOMGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentUOMGroupID.Value), Convert.ToByte(cmbStatus.SelectedValue), txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, Convert.ToByte(cmbAmendno.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(cmbAmendno.SelectedValue) + 1), ChkIncludeItemIndependentUOMGroup.Checked,
                    Convert.ToByte(cmbUOMGroupType.SelectedValue), (bool)ViewState["AutomaticNumberingSystem"], (ViewState["MM_MUnitOfMeasureGroup_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup)] as DataSet)), out varUOMGroupCode, out varUOMGroupID, varFromAmendment, varFromAuthorized);

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control(true);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varUOMGroupCode;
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
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                        }
                    }
                }
                Set_Operation_Button();
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
            return varError_Number;
        }

        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized, object sender)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            int varError_Number = 0;
            try
            {
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)ViewState["MM_MUOMGroup_DataSet"];


                varError_Number = objWS_MaterialManagement.MM_MUOMGroup_Update((int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["UOMGroupID"], Convert.ToInt32(hdfParentUOMGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentUOMGroupID.Value),
                    txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, ChkIncludeItemIndependentUOMGroup.Checked, (bool)ViewState["AutomaticNumberingSystem"], (ViewState["MM_MUnitOfMeasureGroup_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup)] as DataSet).Copy()), varFromAuthorized);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet() == true)
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Amendno_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                        Set_Control_Value_From_DataSet((ViewState["MM_MUOMGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();
                        //Grid New Code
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                Set_Operation_Button();
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_MaterialManagement = null;
            }
            return varError_Number;
        }

        #endregion

        #region Amend_Record

        protected int Amend_Record(bool varFromAuthorized, object sender)
        {
            int varUOMGroupID = 0;
            int varError_Number = 0;
            string varUOMGroupCode = "";
            try
            {
                if ((bool)ViewState["Detail_Info_Changed"] == true)
                {
                    varError_Number = Insert_Record(true, varFromAuthorized, out varUOMGroupID, out varUOMGroupCode, sender);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["UOMGroupID"] = varUOMGroupID;
                        ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Amendno_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                            Set_Control_Value_From_DataSet((ViewState["MM_MUOMGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized == true)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Successful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();

                            Set_Operation_Button();
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                Set_Operation_Button();
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Activate_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {

            }
            return varError_Number;

        }

        #endregion

        #region btnSave_Click

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varUOMGroupID = 0;
                    int varError_Number = 0;
                    string varUOMGroupCode = "";

                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(false, sender);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varUOMGroupID, out varUOMGroupCode, sender);
                                }
                            }
                            break;

                        case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                            {
                                if ((((bool)(ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Deactivate"] == false && chkDeactivate.Checked == false)))
                                {
                                    Update_Record(true, sender);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString());
                                    }
                                }
                                else
                                {
                                    Update_Record(false, sender);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    }
                                }

                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                {
                                    Update_Record(false, sender);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                {
                                    Amend_Record(false, sender);
                                }
                            }
                            break;
                    }
                }
            }
        }

        #endregion

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varUOMGroupID = 0;
                    string varUOMGroupCode = "";
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(true, sender);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndActivate);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varUOMGroupID, out varUOMGroupCode, sender);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertAndActivate_Sucessful]["Description"].ToString() + " " + varUOMGroupCode;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndActivate);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                            {
                                Amend_Record(true, sender);
                            }
                            else
                            {
                                varError_Number = Update_Record(true, sender);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndActivate);
                                }
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                //*** Screen wise changes for parameter
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_MUOMGroup_Search(0, 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, 0, false,false,true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_MUOMGroup_Search(Convert.ToByte(cmbStatus.SelectedValue), 0, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbAmendno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendno.SelectedValue), Convert.ToByte(cmbUOMGroupType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbUOMGroupType.SelectedValue), false,chkDeactivate.Checked,false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_MUOMGroup_DataSet"] = Sql_MyDataSet;
                    Session["MM_MUOMGroup_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Amendno_Combo(Convert.ToByte((ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["Amendmentno"]));
                    Set_Control_Value_From_DataSet((ViewState["MM_MUOMGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);

                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);

            }
            finally
            {
                objWS_MaterialManagement = null;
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_MUOM_Group.rpt"));
            if (objWS_Report.MM_MUOM_Group(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup, Convert.ToInt32(ViewState["UOMGroupID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["UOMGroupID"]), Convert.ToInt32(hdfParentUOMGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentUOMGroupID.Value), Convert.ToByte(cmbAmendno.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendno.SelectedValue), (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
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
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Sql_MyDataSet = (DataSet)ViewState["MM_MUOMGroup_DataSet"];

                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows.Count;

                        int VarUOMGroupID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["UOMGroupID"]; ;
                        int VarParentUOMGroupID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[pvarDataSet_RowCounter]["ParentUOMGroupID"];

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet) == true)
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_MaterialManagement.MM_MUOMGroup_Delete(VarUOMGroupID, VarParentUOMGroupID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["MM_MUOMGroup_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.

                                if (cmbAmendno.Items.Count == 0)
                                {
                                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //$$$ If last record was deleted and that was deleted suceessfully.
                                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                        {
                                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                        }
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                                        Set_Navigate_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                }
                                else
                                {
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                                    SearchResult = objWS_MaterialManagement.MM_MUOMGroup_Search(0, 0, "", "", 0, 0, false, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);

                                    //$$$ If in search system found records
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, pvarDataSet_RowCounter, true);
                                        Set_Amendno_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    //$$$ If in search system not found record
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    }
                                }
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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MUOMGroup_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_MUOMGroup_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }

                        Set_Amendno_Combo(Convert.ToByte((ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                        Set_Control_Value_From_DataSet((ViewState["MM_MUOMGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                }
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

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Amendno_Combo(Convert.ToByte((ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                Set_Control_Value_From_DataSet((ViewState["MM_MUOMGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);

            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);

                Set_Amendno_Combo(Convert.ToByte((ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                Set_Control_Value_From_DataSet((ViewState["MM_MUOMGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["MM_MUOMGroup_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MUOMGroup].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtRecord.Text)) - 1;

                    Set_Amendno_Combo(Convert.ToByte((ViewState["MM_MUOMGroup_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroup].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                    Set_Control_Value_From_DataSet((ViewState["MM_MUOMGroup_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.

        protected void grdUnitOfMeasureInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdUnitOfMeasureInformation.Items.Count; i++)
                {
                    grdUnitOfMeasureInformation.Items[i][pconst_grdUnitOfMeasureInformation_Equals].Text = "=";
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdUnitOfMeasureInformation, (ViewState["MM_MUnitOfMeasureGroup_Detail"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroupDetail], pconst_grdUnitOfMeasureInformation_Edit, pconst_grdUnitOfMeasureInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdUnitOfMeasureInformation, pconst_grdUnitOfMeasureInformation_ToUnit, pconst_grdUnitOfMeasureInformation_CreationDate, pconst_grdUnitOfMeasureInformation_ModificationDate);
        }

        //Grid New Code
        protected void grdUnitOfMeasureInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdUnitOfMeasureInformation.DataSource = (DataSet)ViewState["MM_MUnitOfMeasureGroup_Detail"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdUnitOfMeasureInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdUnitOfMeasureInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdUnitOfMeasureInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

               // BL_Common.Grid_Common_Function.SetNumberFormat(item, (item[pconst_grdUnitOfMeasureInformation_ToUOMDecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdUnitOfMeasureInformation_ToUnit, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, (item[pconst_grdUnitOfMeasureInformation_ToUOMDecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdUnitOfMeasureInformation_ToUnit, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                
                //(item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477;
                 
                //if ((item[pconst_grdUnitOfMeasureInformation_ToUOMDecimalAllowed].Controls[0] as CheckBox).Checked == true)
                //{
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.KeepNotRoundedValue = true;
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                //}
                //else
                //{
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                //}

                //(item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                //(item[pconst_grdUnitOfMeasureInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdUnitOfMeasureInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdUnitOfMeasureInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdUnitOfMeasureInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdUnitOfMeasureInformation, pconst_grdUnitOfMeasureInformation_ToUnit, pconst_grdUnitOfMeasureInformation_CreationDate, pconst_grdUnitOfMeasureInformation_ModificationDate);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdUnitOfMeasureInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdUnitOfMeasureInformation_BaseUOMCode].Controls[0] as TextBox), (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdUnitOfMeasureInformation, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdUnitOfMeasureInformation_BaseUOM].Controls[0] as TextBox), (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    hdfFixedColumnText1.Value = pconst_grdUnitOfMeasureInformation_BaseUOMCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfFixedColumnText1.Value = pconst_grdUnitOfMeasureInformation_BaseUOM + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
               // BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdUnitOfMeasureInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdUnitOfMeasureInformation_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;

                //(item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).MinValue = 0;
                //(item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477;

                //if ((item[pconst_grdUnitOfMeasureInformation_ToUOMDecimalAllowed].Controls[0] as CheckBox).Checked == true)
                //{
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = false;
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.KeepNotRoundedValue = true;
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                //}
                //else
                //{
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                //    (item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                //}

                //(item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                //(item[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;


                //multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtBaseUOMCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdUnitOfMeasureInformation_BaseUOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdUnitOfMeasureInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtToUOMCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdUnitOfMeasureInformation_ToUOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdUnitOfMeasureInformation.ID);


                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtBaseUOMCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOM].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdUnitOfMeasureInformation.ID + ")");

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdUnitOfMeasureInformation_BaseUOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdUnitOfMeasureInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtToUOMCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdUnitOfMeasureInformation.ID + ")");

                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdUnitOfMeasureInformation_ToUOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdUnitOfMeasureInformation.ID);
                }
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdUnitOfMeasureInformation, pconst_grdUnitOfMeasureInformation_ToUnit);
            }
        }

        //Grid New Code
        protected void grdUnitOfMeasureInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //hdfSearchComponent.Value = "";
            //$$$ If New row or exiting row information confirmed by user

            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                int varDeleteCount = 0;
                for (int i = 0; i < (ViewState["MM_MUnitOfMeasureGroup_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((ViewState["MM_MUnitOfMeasureGroup_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdUnitOfMeasureInformation_Delete]) == true)
                    {
                        varDeleteCount++;
                    }
                }
                if (grdUnitOfMeasureInformation.Items.Count - varDeleteCount == 1)
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Only Single Row Allowed");
                    return;
                }
            }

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
                ViewState["MM_MUnitOfMeasureGroup_Detail"] = null;
                ViewState["MM_MUnitOfMeasureGroup_Detail"] = (ViewState["MM_MUnitOfMeasureGroup_Detail_Original"] as DataSet).Copy();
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

                if ((e.CommandName == RadGrid.InitInsertCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (grdUnitOfMeasureInformation.EditItems.Count != 0)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdUnitOfMeasureInformation_BaseUOMID)
                {
                    ajxmngr.Alert((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUnitOfMeasureInformation, varItemIndex, pconst_grdUnitOfMeasureInformation_BaseUOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUnitOfMeasureInformation, varItemIndex, pconst_grdUnitOfMeasureInformation_BaseUOM, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdUnitOfMeasureInformation_ToUOMID)
                {
                    ajxmngr.Alert((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUnitOfMeasureInformation, varItemIndex, pconst_grdUnitOfMeasureInformation_ToUOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUnitOfMeasureInformation, varItemIndex, pconst_grdUnitOfMeasureInformation_ToUOM, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdUnitOfMeasureInformation_ToUnit)
                {
                    ajxmngr.Alert((ViewState["MM_MUOMGroup_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdUnitOfMeasureInformation, varItemIndex, pconst_grdUnitOfMeasureInformation_ToUnit, false);

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)//Check this
        {
            if (
               (Convert.ToInt32(DataSet_Row[pconst_grdUnitOfMeasureInformation_BaseUOMID.Remove(pconst_grdUnitOfMeasureInformation_BaseUOMID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdUnitOfMeasureInformation_BaseUOMID.Remove(pconst_grdUnitOfMeasureInformation_BaseUOMID.Length - 1)]) != Convert.ToInt32((ViewState["MM_MUnitOfMeasureGroupDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroupDetail].Rows[e.Item.ItemIndex][pconst_grdUnitOfMeasureInformation_BaseUOMID.Remove(pconst_grdUnitOfMeasureInformation_BaseUOMID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["MM_MUnitOfMeasureGroupDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroupDetail].Rows[e.Item.ItemIndex][pconst_grdUnitOfMeasureInformation_BaseUOMID.Remove(pconst_grdUnitOfMeasureInformation_BaseUOMID.Length - 1)]))

                || (Convert.ToInt32(DataSet_Row[pconst_grdUnitOfMeasureInformation_ToUOMID.Remove(pconst_grdUnitOfMeasureInformation_ToUOMID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdUnitOfMeasureInformation_ToUOMID.Remove(pconst_grdUnitOfMeasureInformation_ToUOMID.Length - 1)]) != Convert.ToInt32((ViewState["MM_MUnitOfMeasureGroupDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroupDetail].Rows[e.Item.ItemIndex][pconst_grdUnitOfMeasureInformation_ToUOMID.Remove(pconst_grdUnitOfMeasureInformation_ToUOMID.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["MM_MUnitOfMeasureGroupDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroupDetail].Rows[e.Item.ItemIndex][pconst_grdUnitOfMeasureInformation_ToUOMID.Remove(pconst_grdUnitOfMeasureInformation_ToUOMID.Length - 1)]))

                || (Convert.ToDecimal(DataSet_Row[pconst_grdUnitOfMeasureInformation_ToUnit.Remove(pconst_grdUnitOfMeasureInformation_ToUnit.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdUnitOfMeasureInformation_ToUnit.Remove(pconst_grdUnitOfMeasureInformation_ToUnit.Length - 1)]) != Convert.ToDecimal((ViewState["MM_MUnitOfMeasureGroupDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroupDetail].Rows[e.Item.ItemIndex][pconst_grdUnitOfMeasureInformation_ToUnit.Remove(pconst_grdUnitOfMeasureInformation_ToUnit.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (ViewState["MM_MUnitOfMeasureGroupDetail_Compare"] as DataSet).Tables[pconstDataSet_Table_MM_MUOMGroupDetail].Rows[e.Item.ItemIndex][pconst_grdUnitOfMeasureInformation_ToUnit.Remove(pconst_grdUnitOfMeasureInformation_ToUnit.Length - 1)]))

               )
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            ViewState["MM_MUnitOfMeasureGroupDetail_Compare"] = (ViewState["MM_MUnitOfMeasureGroup_Detail"] as DataSet).Copy();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MUnitOfMeasureGroup_Detail"];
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
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdUnitOfMeasureInformation_Delete] = false;
                                DataSet_Row[pconst_grdUnitOfMeasureInformation_UOMGroupDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["MM_MUnitOfMeasureGroup_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdUnitOfMeasureInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                {
                                    DataSet_Row[pconst_grdUnitOfMeasureInformation_Edit] = true;
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdUnitOfMeasureInformation_Edit] = false;
                                    ViewState["Detail_Info_Changed"] = false;
                                }
                                ViewState["MM_MUnitOfMeasureGroup_Detail"] = SQL_MyDataSet_Detail_Information;

                            }
                           // ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdUnitOfMeasureInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["MM_MUnitOfMeasureGroup_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdUnitOfMeasureInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdUnitOfMeasureInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdUnitOfMeasureInformation_Delete].ToString()));
                    ViewState["MM_MUnitOfMeasureGroup_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdUnitOfMeasureInformation_Row"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["SearchComponentButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdUnitOfMeasureInformation_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdUnitOfMeasureInformation_BaseUOMCode.ToString()))
                        {
                            txtBaseUOMCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOMCode].Controls[0] as TextBox), e);
                        }
                        else if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdUnitOfMeasureInformation_ToUOMCode.ToString()))
                        {
                            txtToUOMCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMCode].Controls[0] as TextBox), e);
                        }
                    }
                    else
                    {
                        if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdUnitOfMeasureInformation_BaseUOM.ToString()))
                        {
                            txtBaseUOMCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOM].Controls[0] as TextBox), e);
                        }
                        else if (varGridSearchComponent[3] == HttpUtility.UrlEncode(pconst_grdUnitOfMeasureInformation_ToUOM.ToString()))
                        {
                            txtToUOMCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup);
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

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);
                                        }
                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Self);

                                        if (txtCode.Text != "")
                                        {
                                            ViewState["Search_From_TextChange"] = true;
                                            btnSearch_Click(sender, e);
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdUnitOfMeasureInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdUnitOfMeasureInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdUnitOfMeasureInformation_BaseUOMCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOM].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOMCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_BaseUOM].Controls[0] as TextBox));
                                                        }
                                                    }

                                                }
                                                if (varSearchComponent[2].ToString() == pconst_grdUnitOfMeasureInformation_ToUOMCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMDecimalAllowed].Controls[0] as CheckBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);


                                                  //  BL_Common.Grid_Common_Function.SetNumberFormat((e1.Item as GridEditableItem), ((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMDecimalAllowed].Controls[0] as CheckBox).Checked, pconst_grdUnitOfMeasureInformation_ToUnit, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);


                                                    //if ((Convert.ToBoolean(((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMDecimalAllowed].Controls[0] as CheckBox).Checked)) == false)
                                                    //{
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                                                    //}
                                                    //else
                                                    //{
                                                    //    ((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 4;
                                                    //}

                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as TextBox));

                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOMCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdUnitOfMeasureInformation_Row"] = null;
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

        //Search_Component 
        protected void imgbtnSearchCode_click(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MUOMGroup, txtCode.Text.Trim(), true, true, txtCode.ID, out My_DataRow);
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }
        //Search_Component
        protected void txtBaseUOMCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdUnitOfMeasureInformation_BaseUOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, 0, false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdUnitOfMeasureInformation_BaseUOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdUnitOfMeasureInformation_BaseUOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdUnitOfMeasureInformation_BaseUOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            

            if (My_DataRow["ID"].ToString() == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUnitOfMeasureInformation_BaseUOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUnitOfMeasureInformation_BaseUOM].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUnitOfMeasureInformation_ToUOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
            hdfSearchComponent.Value = "";
        }

        protected void txtToUOMCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdUnitOfMeasureInformation_ToUOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, 0, false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdUnitOfMeasureInformation_ToUOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdUnitOfMeasureInformation_ToUOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdUnitOfMeasureInformation_ToUOMDecimalAllowed].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["DecimalAllowed"].ToString() == "" ? "false" : My_DataRow["DecimalAllowed"].ToString());
                       

            ViewState["SearchComponentButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUnitOfMeasureInformation_ToUOMCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUnitOfMeasureInformation_ToUOM].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdUnitOfMeasureInformation_ToUnit].Controls[0] as TextBox));
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>



    }
}

