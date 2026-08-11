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
using System.IO;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MScanDocumentSettings : System.Web.UI.Page
    {
        //*** Replace PP_MScanDocumentSetting With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MScanDocumentSetting = 0;
        const byte pconstDataSet_Table_PP_MScanDocumentSettingDetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_grdScanDocumentInformation_Edit = "Edit";
        const string pconst_grdScanDocumentInformation_Delete = "Delete";
        const string pconst_grdScanDocumentInformation_ScanDocumentSettingDetailID = "ScanDocumentSettingDetailID";
        const string pconst_grdScanDocumentInformation_ScanDocumentSettingID = "ScanDocumentSettingID";
        const string pconst_grdScanDocumentInformation_ClassAttributeID = "ClassAttributeID";
        const string pconst_grdScanDocumentInformation_AttributeID = "AttributeID#";
        const string pconst_grdScanDocumentInformation_AttributeCode = "AttributeCode@";
        const string pconst_grdScanDocumentInformation_Attribute = "Attribute$";
        const string pconst_grdScanDocumentInformation_MultiPage = "MultiPage";
        const string pconst_grdScanDocumentInformation_MultiSite = "MultiSite";
        const string pconst_grdScanDocumentInformation_PageSideID = "PageSideID";
        const string pconst_grdScanDocumentInformation_PageSide = "PageSide";
        const string pconst_grdScanDocumentInformation_PageNumberID = "PageNumberID";
        const string pconst_grdScanDocumentInformation_PageNumber = "PageNumber";
        const string pconst_grdScanDocumentInformation_Prefix = "Prefix";
        const string pconst_grdScanDocumentInformation_ConsiderFieldValueID = "ConsiderFieldValueID#";
        const string pconst_grdScanDocumentInformation_ConsiderFieldValue = "ConsiderFieldValue";
        const string pconst_grdScanDocumentInformation_Suffix = "Suffix";
        const string pconst_grdScanDocumentInformation_FileTypeID = "FileTypeID#";
        const string pconst_grdScanDocumentInformation_FileType = "FileType";
        const string pconst_grdScanDocumentInformation_Createdby = "Createdby";
        const string pconst_grdScanDocumentInformation_CreationDate = "CreationDate";
        const string pconst_grdScanDocumentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdScanDocumentInformation_ModificationDate = "ModificationDate";


        const int pconst_grdScanDocumentInformation_ColIndex_Edit = 0;
        const int pconst_grdScanDocumentInformation_ColIndex_Delete = 1;
        const int pconst_grdScanDocumentInformation_ColIndex_ScanDocumentSettingDetailID = 2;
        const int pconst_grdScanDocumentInformation_ColIndex_ScanDocumentSettingID = 3;
        const int pconst_grdScanDocumentInformation_ColIndex_ClassAttributeID = 4;
        const int pconst_grdScanDocumentInformation_ColIndex_AttributeID = 5;
        const int pconst_grdScanDocumentInformation_ColIndex_AttributeCode = 6;
        const int pconst_grdScanDocumentInformation_ColIndex_Attribute = 7;
        const int pconst_grdScanDocumentInformation_ColIndex_MultiPage = 8;
        const int pconst_grdScanDocumentInformation_ColIndex_MultiSite = 9;
        const int pconst_grdScanDocumentInformation_ColIndex_PageSideID = 10;
        const int pconst_grdScanDocumentInformation_ColIndex_PageSide = 11;
        const int pconst_grdScanDocumentInformation_ColIndex_PageNumberID = 12;
        const int pconst_grdScanDocumentInformation_ColIndex_PageNumber = 13;
        const int pconst_grdScanDocumentInformation_ColIndex_Prefix = 14;
        const int pconst_grdScanDocumentInformation_ColIndex_ConsiderFieldValueID = 15;
        const int pconst_grdScanDocumentInformation_ColIndex_ConsiderFieldValue = 16;
        const int pconst_grdScanDocumentInformation_ColIndex_Suffix = 17;
        const int pconst_grdScanDocumentInformation_ColIndex_FileTypeID = 18;
        const int pconst_grdScanDocumentInformation_ColIndex_FileType = 19;
        const int pconst_grdScanDocumentInformation_ColIndex_Createdby = 20;
        const int pconst_grdScanDocumentInformation_ColIndex_CreationDate = 21;
        const int pconst_grdScanDocumentInformation_ColIndex_ModifyBy = 22;
        const int pconst_grdScanDocumentInformation_ColIndex_ModificationDate = 23;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvDocumentClass.ErrorMessage = (ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvOrganizationUnit.ErrorMessage = (ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvSelectPath.ErrorMessage = (ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["PP_MScanDocumentSetting_DataSet"] as DataSet) == null ? null : (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege],
                    (ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem],
                    (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                    (bool)ViewState["ScreenInEditMode"],
                    false, pnlOperationButton, false);
                Set_Navigate_Button();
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
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["ScanDocumentSettingID"] = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["ScanDocumentSettingID"].ToString();
                cmbDocument.SelectedValue = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["ClassManagementID"].ToString();
                txtDocumentClass.Text = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["ClassManagement"].ToString();

                hdfOrganizationUnitID.Value = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();
                cmbFolderSelection.SelectedItem.Text = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["Path"].ToString();
                // txtOrganizationUnitCode.ReadOnly = true;
                //imgOU.Enabled = true;
                // cmbDocument.Enabled = false;
                //*** Screen wise changes

                ViewState["Set_Edit_Delete_Column"] = true;
                BL_Common.Grid_Common_Function.Clear_Grid(grdScanDocumentInformation);
                Set_Grid_Value_From_DataSet(false);
                lblCreatedBy.Text = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows.Count.ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFolderSelection);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["ClassManagement"] = txtDocumentClass.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["Path"] = cmbFolderSelection.SelectedItem.Text.Trim();

                Sql_MyDataSet.AcceptChanges();
                Session["PP_MScanDocumentSetting_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                ViewState["ScanDocumentSettingID"] = 0;
                txtDocumentClass.Text = "";
                cmbDocument.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                cmbFolderSelection.SelectedItem.Text = "";
                //*** Screen wise changes
                ViewState["Set_Edit_Delete_Column"] = true;
                cmbDocument.Enabled = true;
                BL_Common.Grid_Common_Function.Clear_Grid(grdScanDocumentInformation);

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                SetLoginOrganizationUnitDetail();

                (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdScanDocumentInformation.DataSource = (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet);
                grdScanDocumentInformation.DataBind();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MScanDocumentSetting_DataAdapter"] = null;
                Session["PP_MScanDocumentSetting_DataSet"] = null;

                Set_Operation_Button();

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
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MScanDocumentSettingDetail_DataSet"];

            try
            {
                if ((grdScanDocumentInformation.EditItems.Count != 0) || (grdScanDocumentInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanDocumentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet).Tables[0], pconst_grdScanDocumentInformation_ScanDocumentSettingDetailID, pconst_grdScanDocumentInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanDocumentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdScanDocumentInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet).Tables[0], pconst_grdScanDocumentInformation_ColIndex_ScanDocumentSettingDetailID, pconst_grdScanDocumentInformation_ColIndex_Delete, false, pconst_grdScanDocumentInformation_ColIndex_AttributeID, pconst_grdScanDocumentInformation_ColIndex_PageSideID, pconst_grdScanDocumentInformation_ColIndex_PageNumberID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScanDocumentInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_Delete]) == false)
                    {
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ConsiderFieldValueID.Remove(pconst_grdScanDocumentInformation_ConsiderFieldValueID.Length - 1)]) == 0)
                        {
                            ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, i, pconst_grdScanDocumentInformation_ConsiderFieldValueID);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["FileTypeID"]) == 0)
                        {
                            ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, i, pconst_grdScanDocumentInformation_FileTypeID);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }                        

                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MultiPage"]) == true)
                        {
                            if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageNumberID"]) == 0)
                            {
                                ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, i, pconst_grdScanDocumentInformation_PageNumberID);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MultiSite"]) == true)
                        {
                            if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageSideID"]) == 0)
                            {
                                ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, i, pconst_grdScanDocumentInformation_PageSideID);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }
                        //if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MultiPage"]) == true ||
                        //    Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MultiSite"]) == true)
                        //{
                        //    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ConsiderFieldValueID.Remove(pconst_grdScanDocumentInformation_ConsiderFieldValueID.Length-1)]) == 0)
                        //    {
                        //        ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        //        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, i, pconst_grdScanDocumentInformation_ConsiderFieldValueID);
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}
                    }
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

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
                imgOU.Enabled = false;
                ViewState["ScreenInEditMode"] = false;
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgOU.Enabled = true;
            }
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromClearScreen == true)
                {
                    (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_MScanDocumentSettingDetail_DataSet_Original"] = (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MScanDocumentSetting_Search_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MScanDocumentSetting,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        0,
                        Convert.ToInt32(ViewState["ScanDocumentSettingID"]),
                        Convert.ToByte(BL_Common.Common.Enum_Auto_admin_infotype.Document),
                        Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue),
                        Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry)
                        );


                    Session["PP_MScanDocumentSettingDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MScanDocumentSettingDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdScanDocumentInformation.DataSource = (DataSet)Session["PP_MScanDocumentSettingDetail_DataSet"];
                    grdScanDocumentInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());

            }
        }

        #endregion

        protected void imgbtnOrgUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                ViewState["ScreenInEditMode"] = false;              
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFolderSelection);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                 BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement,
                 BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                 BL_Common.Common.Enum_Auto_admin_infotype.Document,
                 BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                 objLogin_Information.LoginLanguageID, 0, 0,
                 false, true, false, true);
                cmbDocument.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            //  BL_Common.Form_Common_Method.Combo_Fill(Session, cmbApplicableTo, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassApplicableTo, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbDocument.SelectedValue, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_admin_infotype.Document, true);    
            //  cmbApplicableTo.SelectedValue = Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit).ToString();
        }
        #endregion

        //#region Fill_Applicable_To_Combo

        //protected void Fill_Applicable_To_Combo()
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbApplicableTo, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassApplicableTo, BL_Common.Common.Enum_ComboListType.Clt_Boundid, cmbDocument.SelectedValue, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_admin_infotype.Document, true);
        //}
        //#endregion

        #region FOlder_Browser_RelatedCode

        private static string driveLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private DirectoryInfo folder;

        private string fixPath(RadTreeNode node)
        {
            string sRet = "";
            try
            {
                sRet = node.FullPath;
                int index = sRet.IndexOf("\\");

                if (index >= 0)
                {
                    sRet = node.FullPath.Remove(index, 1);
                }

            }
            catch 
            {

            }
            return sRet;
        }

        private void getSubDirs(RadTreeNode parent)
        {
            DirectoryInfo directory;
            try
            {
                // if we have not scanned this folder before
                if (parent.Nodes.Count == 0)
                {
                    directory = new DirectoryInfo(parent.FullPath);
                    foreach (DirectoryInfo dir in directory.GetDirectories())
                    {
                        RadTreeNode newNode = new RadTreeNode(dir.Name);
                        parent.Nodes.Add(newNode);
                    }
                }

                foreach (RadTreeNode node in parent.Nodes)
                {
                    // if we have not scanned this node before.
                    if (node.Nodes.Count == 0)
                    {
                        // get the folder information for the specified path.
                        directory = new DirectoryInfo(node.FullPath);
                        // check this folder for any possible sub-folders
                        string[] varAttribute = directory.Attributes.ToString().Split(',');
                        if (varAttribute[0] == FileAttributes.Directory.ToString())
                        {
                            foreach (DirectoryInfo dir in directory.GetDirectories())
                            {
                                // make a new TreeNode and add it to the treeView.
                                RadTreeNode newNode = new RadTreeNode(dir.Name);
                                node.Nodes.Add(newNode);
                            }
                        }
                    }
                }
            }
            catch  
            {

            }
        }

        private void fillTree()
        {
            DirectoryInfo directory;
            string sCurPath = "";

            (cmbFolderSelection.Items[cmbFolderSelection.SelectedIndex].FindControl("rdtrvwFolder") as RadTreeView).Nodes.Clear();
            foreach (char c in driveLetters)
            {
                sCurPath = c + ":\\";
                try
                {
                    // get the directory informaiton for this path.
                    directory = new DirectoryInfo(sCurPath);

                    if (directory.Exists == true)
                    {
                        RadTreeNode newNode = new RadTreeNode(directory.FullName);

                        (cmbFolderSelection.Items[cmbFolderSelection.SelectedIndex].FindControl("rdtrvwFolder") as RadTreeView).Nodes.Add(newNode);
                        getSubDirs(newNode);			// scan for any sub folders on this drive.
                    }
                }
                catch  
                {

                }
            }
        }

        protected void NodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {
            getSubDirs(e.Node);					// get the sub-folders for the selected node.
            cmbFolderSelection.SelectedItem.Text = fixPath(e.Node);// update the user selection text box.
            folder = new DirectoryInfo(e.Node.FullPath);	// get it's Directory info.
        }

        #endregion

        protected void dsPageSide_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPageSide, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PageSide);
        }

        protected void dsPageNumber_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPageNumber, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PageNumber);
        }

        protected void dsConsiderFieldValue_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsConsiderFieldValue, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ConsiderFieldValue);
        }

        protected void dsFileType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsFileType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_FileType);
        }

        protected void cmbDocument_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationUnitID.Value == "")
            {
                ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            if (cmbDocument.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType && cmbDocument.SelectedValue != "")
            {
                txtDocumentClass.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ViewState["ScreenInEditMode"] = false;
                Search_Record();
            }
            else
            {
                txtDocumentClass.Text = "";
                (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                grdScanDocumentInformation.DataSource = (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet);
                grdScanDocumentInformation.DataBind();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocument);
            }
        }

        protected void fn_My_Clear_Page_Control()
        {
            ViewState["ScanDocumentSettingID"] = 0;
            ViewState["ScreenInEditMode"] = false;
            Set_Operation_Button();
            cmbFolderSelection.SelectedItem.Text = "";
            Set_Grid_Value_From_DataSet(true);
            lblRecord.Text = "";
            txtRecord.Text = "";
            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
        }

        // not in use timebeing ........... bt may require
        private void SetDefault_GridValueFor_InfoType_Document()
        {
            hdfDocumentClassID.Value = cmbDocument.SelectedValue;
            txtDocumentClass.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;

            if (hdfDocumentClassID.Value != "")
            {
                Set_Grid_Value_From_DataSet(false);
            }
            else
            {
                ViewState["Document_SelectedIndex"] = 0;
                ViewState["Document_Class_ID"] = 0;

                ViewState["Document_Class_Description"] = "";
                grdScanDocumentInformation.Rebind();
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgOU.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MScanDocumentSetting, hlnkHelp);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MScanDocumentSetting, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ScanDocumentSettingID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Fill_Combo();
                    Set_Operation_Button();
                    SetLoginOrganizationUnitDetail();
                    Set_Grid_Value_From_DataSet(false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    // Folder Selection tree 
                    fillTree();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //$$$ If Screen is in edit mode then update record
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_ProductionPlanning.PP_MScanDocumentSetting_Update((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MScanDocumentSetting,
                        Convert.ToInt32((Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[pvarDataSet_RowCounter]["ScanDocumentSettingID"].ToString()),
                        cmbFolderSelection.SelectedItem.Text,
                        objLogin_Information.LoginUserID,
                        (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet)
                        );

                        //$$$ If update into database is sucessful
                        if (varError_Number == 0)
                        {
                            //$$$ If insert into dataset is sucessful
                            if (Update_Into_DataSet() == true)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            //$$$ If update into dataset is not sucessful
                            else
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();

                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                        }
                        //$$$ If update into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                        }
                    }

                    //$$$ If Screen is in insert mode then insert record
                    else
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_ProductionPlanning.PP_MScanDocumentSetting_Insert((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MScanDocumentSetting,
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(cmbDocument.SelectedValue),
                        Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry),
                        cmbFolderSelection.SelectedItem.Text,
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginUserID,
                        (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            Clear_Page_Control();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString();
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                        }
                    }
                }
                catch
                {
                    //$$$ If Screen is in edit mode
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    //$$$ If Screen is in insert mode
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }


        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Search_Record();
        }

        public void Search_Record()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_ProductionPlanning.PP_MScanDocumentSetting_Search((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MScanDocumentSetting,
                                objLogin_Information.OrganizationLanguageID,
                                objLogin_Information.LoginLanguageID,
                                0,
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue),
                                Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry),
                                out Sql_MyDataSet,
                                out SQL_MyDataAdapter);


                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MScanDocumentSetting_DataSet"] = Sql_MyDataSet;
                    Session["PP_MScanDocumentSetting_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    Set_Grid_Value_From_DataSet(false);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet);
                    int varTotalCount = (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows.Count;
                    int varDeletedScanDocumentSettingID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows[(int)ViewState["DataSet_RowCounter"]]["ScanDocumentSettingID"]);

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MScanDocumentSetting_Delete(varDeletedScanDocumentSettingID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_MScanDocumentSetting_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }


        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_MScanDocumentSetting_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
        }


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnCancel);
            }
        }


        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MScanDocumentSetting_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_MScanDocumentSetting_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MScanDocumentSetting].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.
        protected void grdScanDocumentInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdScanDocumentInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdScanDocumentInformation, (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MScanDocumentSettingDetail], pconst_grdScanDocumentInformation_Edit, pconst_grdScanDocumentInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        //$$$ Rebinds the grid. And sets a falag to true so that the readonly or any previously deleted row information user gets as it is.
        protected void grdScanDocumentInformation_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            if ((grdScanDocumentInformation.EditItems.Count != 0) || (grdScanDocumentInformation.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdScanDocumentInformation.Rebind();
        }

        //Grid New Code
        protected void grdScanDocumentInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdScanDocumentInformation.DataSource = (DataSet)Session["PP_MScanDocumentSettingDetail_DataSet"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdScanDocumentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdScanDocumentInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdScanDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdScanDocumentInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                if ((item[pconst_grdScanDocumentInformation_MultiPage].Controls[0] as CheckBox).Checked)
                {
                    (item[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = true;
                }
                else
                {
                    (item[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = false;
                }

                if ((item[pconst_grdScanDocumentInformation_MultiSite].Controls[0] as CheckBox).Checked)
                {
                    (item[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = true;
                }
                else
                {
                    (item[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = false;
                }

                //if (((item[pconst_grdScanDocumentInformation_MultiSite].Controls[0] as CheckBox).Checked == true) || ((item[pconst_grdScanDocumentInformation_MultiPage].Controls[0] as CheckBox).Checked == true))
                //{
                //    (item[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = true;
                //    (item[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).ReadOnly = false;
                //    (item[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).ReadOnly = false;

                //    (item[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).ReadOnly = false;
                //    (item[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).ReadOnly = false;
                //}
                //else
                //{
                //    (item[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = false;

                //    if (e.Item.ItemIndex > 0)
                //    {
                //        (item[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).ReadOnly = true;
                //        (item[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).ReadOnly = true;

                //        (item[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).ReadOnly = true;
                //        (item[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).ReadOnly = true;
                //    }
                //}

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdScanDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox), (item[pconst_grdScanDocumentInformation_FileTypeID].Controls[0] as RadComboBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdScanDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox), (item[pconst_grdScanDocumentInformation_FileTypeID].Controls[0] as RadComboBox));
                }
            }

            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdScanDocumentInformation_Attribute + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdScanDocumentInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {

                Session["grdAttributeInformation_Row"] = e;
                //multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAttributeCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdScanDocumentInformation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdScanDocumentInformation_AttributeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdScanDocumentInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).TextChanged += new EventHandler(txtAttributeCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdScanDocumentInformation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdScanDocumentInformation_Attribute.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdScanDocumentInformation.ID);

                }


            }
        }

        //Grid New Code
        protected void grdScanDocumentInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                if (cmbDocument.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDocument);
                    e.Canceled = true;

                }
            }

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
                Session["PP_MScanDocumentSettingDetail_DataSet"] = null;
                Session["PP_MScanDocumentSettingDetail_DataSet"] = (Session["PP_MScanDocumentSettingDetail_DataSet_Original"] as DataSet).Copy();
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
                    if (grdScanDocumentInformation.EditItems.Count != 0 || grdScanDocumentInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varRowIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdScanDocumentInformation_AttributeID)
                {
                    ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, varRowIndex, pconst_grdScanDocumentInformation_AttributeCode);
                }
                if (varColumnUniqueName == pconst_grdScanDocumentInformation_FileTypeID)
                {
                    ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, varRowIndex, pconst_grdScanDocumentInformation_FileTypeID);
                }
                if (varColumnUniqueName == pconst_grdScanDocumentInformation_ConsiderFieldValueID)
                {
                    ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, varRowIndex, pconst_grdScanDocumentInformation_ConsiderFieldValueID);
                }
                              
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MScanDocumentSettingDetail_DataSet"];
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
                            ViewState["Detail_Info_Changed"] = true;
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdScanDocumentInformation_Delete] = false;
                                DataSet_Row[pconst_grdScanDocumentInformation_ScanDocumentSettingDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["PP_MScanDocumentSettingDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdScanDocumentInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdScanDocumentInformation_Edit] = true;
                                Session["PP_MScanDocumentSettingDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdScanDocumentInformation.Items.Count + " );", true);
                        }

                    }
                }
                else
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MScanDocumentSettingDetail_DataSet"];

                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdScanDocumentInformation_MultiSite]) == false &&
                    Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdScanDocumentInformation_MultiPage]) == false)
                    {
                        ajxmngr.Alert((ViewState["PP_MScanDocumentSetting_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                        (Session["PP_MScanDocumentSettingDetail_DataSet"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdScanDocumentInformation_Delete] = false;
                        e.Canceled = true;
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.CurrentPageIndex * grdScanDocumentInformation.PageSize) + e.Item.ItemIndex][pconst_grdScanDocumentInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.CurrentPageIndex * grdScanDocumentInformation.PageSize) + e.Item.ItemIndex][pconst_grdScanDocumentInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.CurrentPageIndex * grdScanDocumentInformation.PageSize) + e.Item.ItemIndex][pconst_grdScanDocumentInformation_Delete].ToString()));
                        Session["PP_MScanDocumentSettingDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    }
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

        protected void txtAttributeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow; DataSet My_DataSet = new DataSet(); 
            //SqlDataAdapter My_SqlDataAdapter;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdScanDocumentInformation_AttributeCode.ToString()), out My_DataRow,
           cmbDocument.SelectedValue, BL_Common.Common.Enum_Auto_admin_infotype.Document,
                    objLogin_Information.LoginLanguageID,
                    objLogin_Information.OrganizationLanguageID,
                    (sender as TextBox).Text.ToString(),
                     true, true);

            (varGridEditableItem[pconst_grdScanDocumentInformation_ClassAttributeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ClassAttributeID"].ToString();
            (varGridEditableItem[pconst_grdScanDocumentInformation_AttributeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (My_DataRow["MultiSite"].ToString() != "")
            {
                (varGridEditableItem[pconst_grdScanDocumentInformation_MultiSite].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["MultiSite"]);

                if (Convert.ToBoolean(My_DataRow["MultiSite"]) == false)
                {
                    (varGridEditableItem[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox));
                }
            }

            if (My_DataRow["Multipage"].ToString() != "")
            {
                (varGridEditableItem[pconst_grdScanDocumentInformation_MultiPage].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["Multipage"]);
                if (Convert.ToBoolean(My_DataRow["Multipage"]) == false)
                {
                    (varGridEditableItem[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox));
                }

            }

            if (My_DataRow["Multipage"].ToString() != "" && My_DataRow["MultiSite"].ToString() != "")
            {
                //if (Convert.ToBoolean(My_DataRow["Multipage"]) == true || Convert.ToBoolean(My_DataRow["MultiSite"]) == true)
                //{
                //    (varGridEditableItem[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = true;
                //}
                //else
                //{
                //    (varGridEditableItem[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = false;
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdScanDocumentInformation_Prefix].Controls[0] as TextBox));
                //}
            }

            ViewState["SearchComponentButtonClicked"] = false;

        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttributeInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAttributeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAttributeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (varSearchComponent.Length > 1)
            {

                switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                        {
                            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute:
                                        {

                                            if (varSearchComponent_Grid[2] == grdScanDocumentInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttributeInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdScanDocumentInformation_AttributeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_ClassAttributeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(hdfMultisite);
                                                    varControlArrayList.Add(hdfMultipage);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (hdfMultisite.Value != "")
                                                    {
                                                        if (Convert.ToBoolean(hdfMultisite.Value) == true)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = true;
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox));
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = false;
                                                        }
                                                    }
                                                    if (hdfMultipage.Value != "")
                                                    {
                                                        if (Convert.ToBoolean(hdfMultipage.Value) == true)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = true;
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox));
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = false;
                                                        }
                                                    }
                                                    //if (hdfMultisite.Value != "" && hdfMultipage.Value != "")
                                                    //{
                                                    //    if (Convert.ToBoolean(hdfMultipage.Value) == true || Convert.ToBoolean(hdfMultisite.Value) == true)
                                                    //    {
                                                    //        ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = true;
                                                    //    }
                                                    //    else
                                                    //    {
                                                    //        ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = false;
                                                    //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Prefix].Controls[0] as TextBox));

                                                    //    }
                                                    //}

                                                }
                                                Session["grdAttributeInformation_Row"] = null;
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbFolderSelection);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;

                                }
                            }
                        }
                        break;

                }

            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
        }


    }
}

