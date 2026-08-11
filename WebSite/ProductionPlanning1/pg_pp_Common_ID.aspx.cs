using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Telerik.Web.UI;
using System.Configuration;
using System.Collections;

namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_pp_Common_ID : System.Web.UI.Page
    {
        //*** Replace WS_admin With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_Numberingsystem = 0;
        const byte pconstDataSet_Table_PP_Common_IDDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;

        const string pconst_grdNumberingInformation_Edit = "Edit";
        const string pconst_grdNumberingInformation_Delete = "Delete";
        const string pconst_grdNumberingInformation_SoftwareSubComponentID = "SoftwareSubComponentID";
        const string pconst_grdNumberingInformation_ReferenceID = "ReferenceID";
        const string pconst_grdNumberingInformation_ColumnSequence = "ColumnSequence";
        const string pconst_grdNumberingInformation_NumberingsystemDetailID = "NumberingsystemDetailID	";
        const string pconst_grdNumberingInformation_LastGeneratedID = "LastGeneratedID";
        const string pconst_grdNumberingInformation_MaxID = "MaxID";
        const string pconst_grdNumberingInformation_UpdateDateTime = "UpdateDateTime";
        const string pconst_grdNumberingInformation_LastUpdatedSSCID = "LastUpdatedSSCID";
        const string pconst_grdNumberingInformation_Suffix = "Suffix";
        const string pconst_grdNumberingInformation_LastGeneratedNo = "LastGeneratedNo";
        const string pconst_grdNumberingInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdNumberingInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdNumberingInformation_IsDefault = "IsDefault";
        const string pconst_grdNumberingInformation_Startingfrom = "StartingFrom#";
        const string pconst_grdNumberingInformation_Deactivate = "Deactivate";//added bY VivEk
        const string pconst_grdNumberingInformation_Createdby = "Createdby";
        const string pconst_grdNumberingInformation_CreationDate = "CreationDate";
        const string pconst_grdNumberingInformation_ModifyBy = "ModifyBy";
        const string pconst_grdNumberingInformation_ModificationDate = "ModificationDate";

        const int pconst_grdNumberingInformation_ColIndex_Edit = 0;
        const int pconst_grdNumberingInformation_ColIndex_Delete = 1;
        const int pconst_grdNumberingInformation_ColIndex_SoftwareSubComponentID = 2;
        const int pconst_grdNumberingInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdNumberingInformation_ColIndex_ColumnSequence = 4;
        const int pconst_grdNumberingInformation_ColIndex_NumberingsystemDetailID = 5;
        const int pconst_grdNumberingInformation_ColIndex_LastGeneratedID = 6;
        const int pconst_grdNumberingInformation_ColIndex_MaxID = 7;
        const int pconst_grdNumberingInformation_ColIndex_UpdateDateTime = 8;
        const int pconst_grdNumberingInformation_ColIndex_LastUpdatedSSCID = 9;
        const int pconst_grdNumberingInformation_ColIndex_Suffix = 10;
        const int pconst_grdNumberingInformation_ColIndex_LastGeneratedNo = 11;
        const int pconst_grdNumberingInformation_ColIndex_EffectiveFrom = 12;
        const int pconst_grdNumberingInformation_ColIndex_EffectiveTo = 13;
        const int pconst_grdNumberingInformation_ColIndex_IsDefault = 14;
        const int pconst_grdNumberingInformation_ColIndex_Startingfrom = 15;
        const int pconst_grdNumberingInformation_ColIndex_Deactivate = 16;//added bY VivEk
        const int pconst_grdNumberingInformation_ColIndex_Createdby = 17;
        const int pconst_grdNumberingInformation_ColIndex_CreationDate = 18;
        const int pconst_grdNumberingInformation_ColIndex_ModifyBy = 19;
        const int pconst_grdNumberingInformation_ColIndex_ModificationDate = 20;

        #endregion



        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["NumberingsystemID"] = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["NumberingsystemID"];

                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["NumberingsystemID"]), false);
                txtOrganizationUnitCode.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                SetCheckBoxes();

                lblCreatedBy.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varNumberingsystemID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true && varNumberingsystemID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdNumberingInformation);
                    ViewState["Admin_NumberingSystem"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_NumberingSystem_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varNumberingsystemID == 0)
                {
                    (ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Rows.Clear();
                    Session["Admin_NumberingSystem_Original"] = (ViewState["Admin_NumberingSystem"] as DataSet).Copy();
                }
                else
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_NumberingSystem_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Common_ID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginReferenceID, 0, varNumberingsystemID);

                    ViewState["Admin_NumberingSystem"] = SQL_MyDataSet_Detail_Information;
                    Session["Admin_NumberingSystem_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varNumberingsystemID, bool varFromPageLoad)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdNumberingInformation);
                if (Search_Detail_Information(varNumberingsystemID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdNumberingInformation.DataSource = (DataSet)ViewState["Admin_NumberingSystem"];
                    grdNumberingInformation.VirtualItemCount = (ViewState["Admin_NumberingSystem"] as DataSet).Tables[pconstDataSet_Table_PP_Common_IDDetail].Rows.Count;
                    grdNumberingInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)ViewState["Admin_NumberingSystem_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["Admin_NumberingSystem_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {

            try
            {
                //*** Screen wise changes

                txtOrganizationUnit.Text = "";
                cmbSSC.Text = "";
                cmbSSC.SelectedValue = "";
                cmbNumberingType.SelectedValue = "";
                txtNumberingTypeDescription.Text = "";
                txtScope.Text = "";
                //  cmbUserDefine.SelectedItem.Text = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";
                cmbNumberingType.SelectedValue = "0";
                txtNumberingTypeDescription.Text = "";
                //Grid New Code
                ViewState["NumberingsystemID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Grid_Value_From_DataSet((int)ViewState["NumberingsystemID"], false);
                //Grid New Code

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["Admin_NumberingSystem_DataAdapter"] = null;
                ViewState["Admin_NumberingSystem_DataSet"] = null;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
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
                DataSet Admin_NumberingSystem_Dataset = (ViewState["Admin_NumberingSystem"] as DataSet);
                //if ((grdNumberingInformation.EditItems.Count != 0) || (grdNumberingInformation.MasterTableView.IsItemInserted == true))
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdNumberingInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Admin_NumberingSystem"] as DataSet).Tables[pconstDataSet_Table_PP_Common_IDDetail], pconst_grdNumberingInformation_ColIndex_SoftwareSubComponentID, pconst_grdNumberingInformation_ColIndex_Delete, false, pconst_grdNumberingInformation_ColIndex_NumberingsystemDetailID) == false)
                //{
                //    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdNumberingInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Admin_NumberingSystem"] as DataSet).Tables[pconstDataSet_Table_PP_Common_IDDetail], pconst_grdNumberingInformation_ColIndex_SoftwareSubComponentID, pconst_grdNumberingInformation_ColIndex_Delete, false, pconst_grdNumberingInformation_ColIndex_LastGeneratedID) == false)
                //{
                //    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                //{
                //    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdNumberingInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Admin_NumberingSystem"] as DataSet).Tables[pconstDataSet_Table_PP_Common_IDDetail], pconst_grdNumberingInformation_ColIndex_SoftwareSubComponentID, pconst_grdNumberingInformation_ColIndex_Delete, false, pconst_grdNumberingInformation_ColIndex_UpdateDateTime) == false)
                //    {
                //        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}


                //if ((bool)ViewState["ScreenInEditMode"] == true)
                //{
                //    //code will come for validation.........
                //     if
                //    (
                //    (
                //   Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Level
                //       || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Level
                //       || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Unit_Level
                //    )
                //   &&
                //   (

                //    Convert.ToInt16(cmbSSC.SelectedValue) != (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer
                //   && Convert.ToInt16(cmbSSC.SelectedValue) != (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier
                //   && Convert.ToInt16(cmbSSC.SelectedValue) != (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct

                //   )
                //)
                //    {
                //        if (Convert.ToBoolean((ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ManualNumberingtype"]) == true && chkManualNumberingType.Checked == false)
                //        {
                //            ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());

                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}

                //// --------following section the message displayed by the function internally, is wrong in this case..... 
                //// ATLEAST ONE DEFAULT VALUE MUST BE PROVIDED....................
                //if (chkDefault.Checked == false)
                //{
                //    if ((ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Select("" + pconst_grdNumberingInformation_IsDefault + "= true and " + pconst_grdNumberingInformation_Delete + "=false and " + pconst_grdNumberingInformation_Deactivate + "=false").Length == 0)
                //    {
                //        ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDefault);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //    // ONLY ONE DEFAULT VALUE MUST BE PROVIDED-------------
                //    if ((ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Select("" + pconst_grdNumberingInformation_IsDefault + "= true and " + pconst_grdNumberingInformation_Delete + "=false and " + pconst_grdNumberingInformation_Deactivate + "=false").Length > 1)
                //    {
                //        ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}
                //else
                //{
                //    if ((ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Select("" + pconst_grdNumberingInformation_IsDefault + "= true and " + pconst_grdNumberingInformation_Delete + "=false and " + pconst_grdNumberingInformation_Deactivate + "=false").Length > 0)
                //    {
                //        ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDefault);
                //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //    }
                //}

                //if (
                //        ((Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Level) && (Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer || Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier || Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                //    || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Financial_Year_Level
                //    || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.OU_Financial_Year_Level
                //   )
                //{
                //    for (int i = 0; i < Admin_NumberingSystem_Dataset.Tables[0].Rows.Count; i++)
                //    {
                //        if (Convert.IsDBNull(Admin_NumberingSystem_Dataset.Tables[pconstDataSet_Table_PP_Common_IDDetail].Rows[i][pconst_grdNumberingInformation_EffectiveTo]) == false)
                //        {
                //            if (
                //                Convert.ToDateTime(Admin_NumberingSystem_Dataset.Tables[pconstDataSet_Table_PP_Common_IDDetail].Rows[i][pconst_grdNumberingInformation_ColIndex_EffectiveFrom]) >
                //                Convert.ToDateTime(Admin_NumberingSystem_Dataset.Tables[pconstDataSet_Table_PP_Common_IDDetail].Rows[i][pconst_grdNumberingInformation_ColIndex_EffectiveTo])
                //                )
                //            {
                //                ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                //                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, i, pconst_grdNumberingInformation_EffectiveTo);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //    }
                //}
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void dsMainMenu_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMainMenu, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_Numbering_Sytem_Menuitem);
        }

        //protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtOrganizationUnit_TextChanged(sender, e);
        //}

        //protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtCompany_TextChanged(sender, e);
        //}

        protected void lnkbtnUpdate_Click(object sender, EventArgs e)
        {
            LinkButton imgbtnviewCart = sender as LinkButton;
            GridEditableItem item = (GridEditableItem)imgbtnviewCart.NamingContainer;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DateTime vardateAsString = System.DateTime.Now;
            int varSoftwareSubComponentID, varReferenceID, varColumnSequence, varNumberingsystemDetailID, varLastGeneratedID, varLastUpdatedSSCID, varMaxID;
            varSoftwareSubComponentID = Convert.ToInt32(item[pconst_grdNumberingInformation_SoftwareSubComponentID].Text);
            varReferenceID = Convert.ToInt32(item[pconst_grdNumberingInformation_ReferenceID].Text);
            varColumnSequence = Convert.ToInt32(item[pconst_grdNumberingInformation_ColumnSequence].Text);
            varNumberingsystemDetailID = Convert.ToInt32(item[pconst_grdNumberingInformation_NumberingsystemDetailID].Text);
            varLastGeneratedID = Convert.ToInt32(item[pconst_grdNumberingInformation_LastGeneratedID].Text);
            varMaxID = Convert.ToInt32(item[pconst_grdNumberingInformation_MaxID].Text);
            varLastUpdatedSSCID = Convert.ToInt32(item[pconst_grdNumberingInformation_LastUpdatedSSCID].Text);
            if (varLastGeneratedID == varMaxID)
            {
                imgbtnviewCart.Enabled = false;
            }
            else
            {
                DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
                SQL_MyDataSet_Detail_Information1 = (DataSet)ViewState["Admin_NumberingSystem_DataSet"];
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                new BL_Common.Form_Common_Method().Update_Common_ID(Convert.ToInt32(varSoftwareSubComponentID), Convert.ToInt32(varReferenceID), Convert.ToInt32(varColumnSequence), Convert.ToInt32(varNumberingsystemDetailID), Convert.ToInt32(varLastGeneratedID), Convert.ToInt32(varMaxID), Convert.ToInt32(varLastUpdatedSSCID), Convert.ToDateTime(vardateAsString));
                grdNumberingInformation.DataSource = SQL_MyDataSet_Detail_Information1;
                grdNumberingInformation.DataBind();
                btnGetDetails_Click(null, null);
            }
        }
        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);

        }
        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_Common_ID, hlnkHelp);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_Common_ID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;


                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["NumberingsystemID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet((int)ViewState["NumberingsystemID"], true);
                    SetLoginOrganizationUnitDetail();
                    //multilanguage
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    //if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    //{
                    //    grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_UpdateDateTime].Visible = true;
                    //    grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_UpdateDateTime].UniqueName = pconst_grdNumberingInformation_UpdateDateTime;
                    //    grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_IsTableID].Visible = true;
                    //}
                    //else
                    //{
                    //    grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_UpdateDateTime].Visible = false;
                    //    grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_UpdateDateTime].UniqueName = pconst_grdNumberingInformation_UpdateDateTime.Remove(pconst_grdNumberingInformation_UpdateDateTime.Length - 1);
                    //    grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_IsTableID].Visible = false;
                    //}


                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSSC, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_Numbering_Sytem_Menuitem, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUserDefine);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Admin = null;
                }
            }
        }

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbSSC.SelectedValue == "" ? "0" : cmbSSC.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_Common_ID), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                if (cmbSSC.SelectedValue == "0" || cmbSSC.SelectedValue == "")
                {
                    ajxmngr.Alert("Select Business process!");
                    return;
                }
                if (txtOrganizationUnitCode.Text != "")
                {
                    //BL_Common.Grid_Common_Function.Clear_Grid(grdJobCartInformation);
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Common_ID(objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID,
                        objLogin_Information.LoginFinancialYearID,objLogin_Information.LoginOrganizationUnitID,
                        Convert.ToInt16(cmbSSC.SelectedValue),
                        Convert.ToInt16(cmbNumberingType.SelectedValue == "" ? "0" : cmbNumberingType.SelectedValue));

                    if (SQL_MyDataSet_Detail_Information.Tables.Count != 0)
                    {
                        ViewState["Admin_NumberingSystem_DataSet"] = SQL_MyDataSet_Detail_Information;
                        grdNumberingInformation.DataSource = ViewState["Admin_NumberingSystem_DataSet"];
                        grdNumberingInformation.DataBind();
                    }
                }
                else
                {
                    ajxmngr.Alert("Provide Organization Unit !");
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
            }
        }





        //protected void btnGetDetails_Click(object sender, EventArgs e)
        //{
        //    //Grid New Code
        //    if (Page.IsValid)
        //    {
        //        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            objWS_Admin = new WS_DentaSoft.WS_Admin();
        //            int varError_Number = 0;

        //            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //            try
        //            {

        //                //$$$ If Screen is in edit mode then update record
        //                if ((bool)ViewState["ScreenInEditMode"] == true)
        //                {
        //                    DataSet Sql_MyDataSet = new DataSet();
        //                    Sql_MyDataSet = (DataSet)ViewState["Admin_NumberingSystem_DataSet"];

        //                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

        //                    //*** Screen wise changes for parameters
        //                    DataSet ds = new DataSet();
        //                    //varError_Number = objWS_Admin.Admin_NumberingSystem_Update((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Common_ID,
        //                    //    objLogin_Information.LoginLanguageID, Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["NumberingsystemID"]),
        //                    //    objLogin_Information.LoginUserID, (ViewState["Admin_NumberingSystem"] as DataSet));

        //                    ViewState["Admin_NumberingSystem_DataSet"] = ds;
        //                    grdNumberingInformation.DataSource = ViewState["Admin_NumberingSystem_DataSet"];
        //                    grdNumberingInformation.DataBind();
        //                    Sql_MyDataSet = null;
        //                }

        //            }
        //            catch
        //            {
        //                //$$$ If Screen is in edit mode
        //                if ((bool)ViewState["ScreenInEditMode"] == true)
        //                {
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
        //                }
        //                //$$$ If Screen is in insert mode
        //                else
        //                {
        //                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
        //                }
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
        //            }
        //            finally
        //            {
        //                objWS_Admin = null;

        //            }
        //        }
        //    }
        //}

        protected void Search_Record()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Admin.Admin_NumberingSystem_Search(objLogin_Information.LoginLanguageID, hdfCompanyID.Value == "" ? 0 : Convert.ToInt32(hdfCompanyID.Value), hdfOrganizationUnitID.Value == "" ? 0 : Convert.ToInt32(hdfOrganizationUnitID.Value), Convert.ToInt16(cmbSSC.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSSC.SelectedValue), out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["Admin_NumberingSystem_DataSet"] = Sql_MyDataSet;
                    Session["Admin_NumberingSystem_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                }
                else
                {

                    Set_Grid_Value_From_DataSet(0, false);
                    ViewState["ScreenInEditMode"] = false;
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
            }
            finally
            {
                objWS_Admin = null;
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["Admin_NumberingSystem_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);
                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["Admin_NumberingSystem_DataSet"] = Sql_MyDataSet;
                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();

                        cmbSSC.SelectedItem.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["SoftwareSubComponent"].ToString();

                        //cmbUserDefine.SelectedValue = 
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void NodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {
            RadTreeNodeCollection nextNode = e.Node.Nodes;
            // RadTreeView treeViewNumberingSystem = (RadTreeView)cmbUserDefine.Items[0].FindControl("rdtrvwNumberingSystem");


            lblMessage.Text = "";

            if (nextNode.Count == 0)
            {

                Set_Grid_Value_From_DataSet(0, false);
                lblMessage.Text = "";
                GetScopeLevel();
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(e.Node.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : e.Node.Value)] = null;
                //  cmbUserDefine.SelectedItem.Text = e.Node.Text;
            }
            else
            {
                Set_Grid_Value_From_DataSet(0, false);
                lblMessage.Text = "";
                //  cmbUserDefine.SelectedItem.Text = "";

            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdNumberingInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdNumberingInformation.Items.Count; i++)
                {
                    grdNumberingInformation.Items[i].Edit = true;
                }
                grdNumberingInformation.Rebind();
                // grdJobCartInformation.DataSource = (ViewState["PP_TJobsEntry_Detail_DataSet"] as DataSet);
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdNumberingInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdNumberingInformation.DataSource = (DataSet)ViewState["Admin_NumberingSystem"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdNumberingInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdNumberingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdNumberingInformation, e);

            if (e.Item is GridDataItem) // if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //GridEditableItem item = (GridEditableItem)e.Item;
                GridDataItem dataItem = e.Item as GridDataItem;
                if ((dataItem[pconst_grdNumberingInformation_MaxID]).Text == (dataItem[pconst_grdNumberingInformation_LastGeneratedID]).Text)
                {
                    (dataItem["Update"]).Enabled = false;
                    //(dataItem["Update"]).ForeColor = System.Drawing.ColorTranslator.FromHtml("#CD5C5C");
                }
            }

        }

        //Grid New Code
        protected void grdNumberingInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            //$$$ If New row or exiting row information confirmed by user

            if (e.CommandName == RadGrid.DeleteCommandName)
            {
                if (Convert.ToInt32((ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Rows[e.Item.ItemIndex]["NumberingsystemDetailID"]) != 0)
                {
                    e.Canceled = true;
                    ajxmngr.Alert("Deletion not allowed.");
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
                ViewState["Admin_NumberingSystem"] = null;
                ViewState["Admin_NumberingSystem"] = (Session["Admin_NumberingSystem_Original"] as DataSet).Copy();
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

                    //if (Convert.ToInt32(((e.Item as GridEditableItem)[pconst_grdNumberingInformation_SoftwareSubComponentID].Controls[0] as RadNumericTextBox).Text) != 0)
                    //{
                    //    (e.Item.[pconst_grdNumberingInformation_Delete].Controls[0] as CheckBox).Enabled = false;
                    //}
                    //else
                    //{
                    //    (e.Item.[pconst_grdNumberingInformation_Delete].Controls[0] as CheckBox).Enabled = true;
                    //}
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (cmbSSC.SelectedValue == "0" || cmbSSC.SelectedValue == "")
                    {
                        ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                    }
                    else if (grdNumberingInformation.EditItems.Count != 0 || grdNumberingInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    if (cmbSSC.SelectedValue != "0" && cmbSSC.SelectedValue != "")
                        Check_For_Grid_New_Row(e);
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdNumberingInformation_NumberingsystemDetailID)
                {
                    ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, varItemIndex, pconst_grdNumberingInformation_NumberingsystemDetailID);
                }
                if (varColumnUniqueName == pconst_grdNumberingInformation_LastGeneratedID)
                {
                    ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, varItemIndex, pconst_grdNumberingInformation_LastGeneratedID);
                }
                if (varColumnUniqueName == pconst_grdNumberingInformation_UpdateDateTime)
                {
                    ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, varItemIndex, pconst_grdNumberingInformation_UpdateDateTime);
                }
                if (varColumnUniqueName == pconst_grdNumberingInformation_EffectiveFrom)
                {
                    ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, varItemIndex, pconst_grdNumberingInformation_EffectiveFrom);
                }
                if (varColumnUniqueName == pconst_grdNumberingInformation_Startingfrom)
                {
                    ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, varItemIndex, pconst_grdNumberingInformation_Startingfrom);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        //multilanguage
        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_NumberingSystem"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;
                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_Common_IDDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_Common_IDDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdNumberingInformation_Delete] = false;
                                DataSet_Row[pconst_grdNumberingInformation_SoftwareSubComponentID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_Common_IDDetail].Rows.Add(DataSet_Row);

                                ViewState["Admin_NumberingSystem"] = SQL_MyDataSet_Detail_Information;
                                grdNumberingInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_Common_IDDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdNumberingInformation_Edit] = true;
                                ViewState["Admin_NumberingSystem"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdNumberingInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["Admin_NumberingSystem"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_Common_IDDetail].Rows[e.Item.ItemIndex][pconst_grdNumberingInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_Common_IDDetail].Rows[e.Item.ItemIndex][pconst_grdNumberingInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_Common_IDDetail].Rows[e.Item.ItemIndex][pconst_grdNumberingInformation_Delete].ToString()));
                    ViewState["Admin_NumberingSystem"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
                e.Canceled = true;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }



        protected void GetScopeLevel()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (cmbSSC.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                short varBusinessProcessID = 0;
                varBusinessProcessID = Convert.ToInt16(cmbSSC.SelectedValue);

                objWS_Admin = new WS_DentaSoft.WS_Admin();
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = objWS_Admin.Admin_NumberingSystem_Search_Scope(objLogin_Information.LoginLanguageID, 0, varBusinessProcessID);
                if (Sql_MyDataSet.Tables[0].Rows.Count >= 1)
                {
                    txtScope.Text = Sql_MyDataSet.Tables[0].Rows[0]["ScopeLevel"].ToString();
                    hdfScopeLevelID.Value = Sql_MyDataSet.Tables[0].Rows[0]["ScopeLevelID"].ToString();
                    SetCheckBoxes();
                    switch (Convert.ToByte(hdfScopeLevelID.Value))
                    {
                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Level:


                            Search_Record();
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Level:
                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Financial_Year_Level:


                            break;

                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Unit_Level:
                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.OU_Financial_Year_Level:


                            break;
                    }
                }
                else
                {


                    txtScope.Text = "";
                    hdfScopeLevelID.Value = "";
                }
            }
        }

        protected void chkManualNumberingType_CheckedChanged(object sender, EventArgs e)
        {
            SetCheckBoxes();
        }

        protected void SetCheckBoxes()
        {

            if (
                    ((Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Level) &&
                    (Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer ||
                    Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier ||
                    Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                    || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Financial_Year_Level
                    || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.OU_Financial_Year_Level
            )
            {

            }
            else
            {

            }
        }
        protected void cmbNumberingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbNumberingType.SelectedValue != "")
            {
                Set_Numbering_System_ViewState();
            }

        }

        private void Set_Numbering_System_ViewState()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            txtNumberingTypeDescription.Text = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblDescription") as Label).Text;
            if (cmbNumberingType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingType);
            }
            else if (Convert.ToInt32(cmbNumberingType.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
            {
                ViewState["AutomaticNumberingSystem"] = false;
            }
            else
            {
                hdfEffectiveFrom.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                hdfEffectiveTo.Value = (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingType.Items[cmbNumberingType.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                ViewState["AutomaticNumberingSystem"] = true;

            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (cmbSSC.SelectedValue != "" && cmbSSC.SelectedValue != "0")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["Description"].ToString() != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbSSC.SelectedValue == "" ? "0" : cmbSSC.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                }
                else
                {
                    cmbNumberingType.Items.Clear();
                    txtNumberingTypeDescription.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                ajxmngr.Alert("Provide 	Business process !");
            }
        }




        protected void Check_For_Grid_New_Row(GridCommandEventArgs e)
        {
            if
               (
                   (
                   Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Level
                       || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Level
                       || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Unit_Level
                   )
                   &&
                   (

                    Convert.ToInt16(cmbSSC.SelectedValue) != (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer
                   && Convert.ToInt16(cmbSSC.SelectedValue) != (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier
                   && Convert.ToInt16(cmbSSC.SelectedValue) != (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct
                    && Convert.ToInt16(cmbSSC.SelectedValue) != (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem

                   )
               )
            {
                int varDeleteCount = 0;
                for (int i = 0; i < (ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Rows[i][pconst_grdNumberingInformation_Delete]) == true)
                    {
                        varDeleteCount++;
                    }
                }
                if (grdNumberingInformation.Items.Count - varDeleteCount == 1)
                {
                    e.Canceled = true;
                    ajxmngr.Alert((Session["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_Common_ID);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            varControlArrayList.Add(hdfOUCalendarStartingDate);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt16(cmbSSC.SelectedValue == "" ? "0" : cmbSSC.SelectedValue), objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), true);
                                            }
                                            else
                                            {
                                                cmbNumberingType.Items.Clear();
                                                txtNumberingTypeDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                    }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void cmbSSC_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            lblMessage.Text = "";

            if (cmbSSC.SelectedValue != "0")
            {
                Set_Grid_Value_From_DataSet(0, false);
                txtOrganizationUnitCode_TextChanged(null,null);
                lblMessage.Text = "";
                //txtOrganizationUnit.Text = "";
                //txtOrganizationUnitCode.Text = "";
                //cmbNumberingType.SelectedValue = "0";
                //txtNumberingTypeDescription.Text = "";
                GetScopeLevel();
            }
            else
            {
                Set_Grid_Value_From_DataSet(0, false);
                lblMessage.Text = "";
                //  cmbUserDefine.SelectedItem.Text = "";
                txtScope.Text = "";
                hdfScopeLevelID.Value = "";
            }
        }
    }
}