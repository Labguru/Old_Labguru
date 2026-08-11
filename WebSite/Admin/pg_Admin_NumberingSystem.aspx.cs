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

namespace DentaSoft.Admin
{
    public partial class pg_Admin_NumberingSystem : System.Web.UI.Page
    {
        //*** Replace WS_admin With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_Numberingsystem = 0;
        const byte pconstDataSet_Table_Common_NumberingSystemDetail = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;

        const string pconst_grdNumberingInformation_Edit = "Edit";
        const string pconst_grdNumberingInformation_Delete = "Delete";
        const string pconst_grdNumberingInformation_NumberingsystemDetailID = "NumberingsystemDetailID";
        const string pconst_grdNumberingInformation_LanguageID = "LanguageID";
        const string pconst_grdNumberingInformation_NumberingsystemID = "NumberingsystemID";
        const string pconst_grdNumberingInformation_Code = "Code#";
        const string pconst_grdNumberingInformation_Description = "Description#";
        const string pconst_grdNumberingInformation_OtherLanguage = "Language";
        const string pconst_grdNumberingInformation_Description1 = "Description1#";
        const string pconst_grdNumberingInformation_Prefix = "Prefix";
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
        const int pconst_grdNumberingInformation_ColIndex_NumberingsystemDetailID = 2;
        const int pconst_grdNumberingInformation_ColIndex_LanguageID = 3;
        const int pconst_grdNumberingInformation_ColIndex_NumberingsystemID = 4;
        const int pconst_grdNumberingInformation_ColIndex_Code = 5;
        const int pconst_grdNumberingInformation_ColIndex_Description = 6;
        const int pconst_grdNumberingInformation_ColIndex_OtherLanguage = 7;
        const int pconst_grdNumberingInformation_ColIndex_Description1 = 8;
        const int pconst_grdNumberingInformation_ColIndex_Prefix = 9;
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

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvUserDefine.ErrorMessage = (ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCompanyCode.ErrorMessage = (ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvOrganizationUnitCode.ErrorMessage = (ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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

                hdfScopeLevelID.Value = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ScopeLevelID"].ToString();
                txtScope.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ScopeLevel"].ToString();

                hdfCompanyID.Value = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["Company"].ToString();

                hdfOrganizationUnitID.Value = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                chkManualNumberingType.Checked = Convert.ToBoolean((ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ManualNumberingtype"]);
                chkDefault.Checked = Convert.ToBoolean((ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ManualNumberingtypeIsDefault"]);
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["NumberingsystemID"]), false);

                SetCheckBoxes();

                lblCreatedBy.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                    ViewState["Admin_NumberingSystem_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varFromPageLoad == false && varNumberingsystemID == 0)
                {
                    (ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["Admin_NumberingSystem_Original"] = (ViewState["Admin_NumberingSystem"] as DataSet).Copy();
                }
                else
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_NumberingSystem_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginReferenceID, 0, varNumberingsystemID);

                    ViewState["Admin_NumberingSystem"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Admin_NumberingSystem_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
                    grdNumberingInformation.VirtualItemCount = (ViewState["Admin_NumberingSystem"] as DataSet).Tables[pconstDataSet_Table_Common_NumberingSystemDetail].Rows.Count;
                    grdNumberingInformation.DataBind();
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
                Sql_MyDataSet = (DataSet)ViewState["Admin_NumberingSystem_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ManualNumberingtype"] = chkManualNumberingType.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ManualNumberingtypeIsDefault"] = chkDefault.Checked;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["Admin_NumberingSystem_DataSet"] = Sql_MyDataSet;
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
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
                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompany.Text = "";

                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                cmbSSC.Text = "";
                cmbSSC.SelectedValue = "";

                txtCompanyCode.ReadOnly = false;
                imgbtnCompanyCode.Enabled = false;

                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = false;

                chkDefault.Checked = false;
                chkManualNumberingType.Checked = false;

                chkDefault.Enabled = false;
                chkManualNumberingType.Enabled = false;

                txtScope.Text = "";
              //  cmbUserDefine.SelectedItem.Text = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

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
                ajxmngr.Alert(ex.Message);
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
                
                if (chkDefault.Checked == true && chkManualNumberingType.Checked == false)
                {
                    ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkManualNumberingType);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }



                if ((grdNumberingInformation.EditItems.Count != 0) || (grdNumberingInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if ((BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["Admin_NumberingSystem"] as DataSet).Tables[pconstDataSet_Table_Common_NumberingSystemDetail], pconst_grdNumberingInformation_Code, pconst_grdNumberingInformation_Delete, false) == false) && chkManualNumberingType.Checked == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdNumberingInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Admin_NumberingSystem"] as DataSet).Tables[pconstDataSet_Table_Common_NumberingSystemDetail], pconst_grdNumberingInformation_ColIndex_NumberingsystemDetailID, pconst_grdNumberingInformation_ColIndex_Delete, false, pconst_grdNumberingInformation_ColIndex_Code) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdNumberingInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Admin_NumberingSystem"] as DataSet).Tables[pconstDataSet_Table_Common_NumberingSystemDetail], pconst_grdNumberingInformation_ColIndex_NumberingsystemDetailID, pconst_grdNumberingInformation_ColIndex_Delete, false, pconst_grdNumberingInformation_ColIndex_Description) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdNumberingInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["Admin_NumberingSystem"] as DataSet).Tables[pconstDataSet_Table_Common_NumberingSystemDetail], pconst_grdNumberingInformation_ColIndex_NumberingsystemDetailID, pconst_grdNumberingInformation_ColIndex_Delete, false, pconst_grdNumberingInformation_ColIndex_Description1) == false)
                    {
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    //code will come for validation.........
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

                   )
                )
                    {
                        if (Convert.ToBoolean((ViewState["Admin_NumberingSystem_DataSet"] as DataSet).Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["ManualNumberingtype"]) == true && chkManualNumberingType.Checked == false)
                        {
                            ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkManualNumberingType);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                // --------following section the message displayed by the function internally, is wrong in this case..... 
                // ATLEAST ONE DEFAULT VALUE MUST BE PROVIDED....................
                if (chkDefault.Checked == false)
                {
                    if ((ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Select("" + pconst_grdNumberingInformation_IsDefault + "= true and " + pconst_grdNumberingInformation_Delete + "=false and " + pconst_grdNumberingInformation_Deactivate + "=false").Length == 0)
                    {
                        ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDefault);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    // ONLY ONE DEFAULT VALUE MUST BE PROVIDED-------------
                    if ((ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Select("" + pconst_grdNumberingInformation_IsDefault + "= true and " + pconst_grdNumberingInformation_Delete + "=false and " + pconst_grdNumberingInformation_Deactivate + "=false").Length > 1)
                    {
                        ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdNumberingInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if ((ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Select("" + pconst_grdNumberingInformation_IsDefault + "= true and " + pconst_grdNumberingInformation_Delete + "=false and " + pconst_grdNumberingInformation_Deactivate + "=false").Length > 0)
                    {
                        ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDefault);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (
                        ((Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Level) && (Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer || Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier || Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                    || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Financial_Year_Level
                    || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.OU_Financial_Year_Level
                   )
                {
                    for (int i = 0; i < Admin_NumberingSystem_Dataset.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.IsDBNull(Admin_NumberingSystem_Dataset.Tables[pconstDataSet_Table_Common_NumberingSystemDetail].Rows[i][pconst_grdNumberingInformation_EffectiveTo]) == false)
                        {
                            if (
                                Convert.ToDateTime(Admin_NumberingSystem_Dataset.Tables[pconstDataSet_Table_Common_NumberingSystemDetail].Rows[i][pconst_grdNumberingInformation_ColIndex_EffectiveFrom]) >
                                Convert.ToDateTime(Admin_NumberingSystem_Dataset.Tables[pconstDataSet_Table_Common_NumberingSystemDetail].Rows[i][pconst_grdNumberingInformation_ColIndex_EffectiveTo])
                                )
                            {
                                ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, i, pconst_grdNumberingInformation_EffectiveTo);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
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

        protected void dsMainMenu_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsMainMenu, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_Numbering_Sytem_Menuitem);
        }

        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnit_TextChanged(sender, e);
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompany_TextChanged(sender, e);
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, hlnkHelp);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["NumberingsystemID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet((int)ViewState["NumberingsystemID"], true);

                    //multilanguage
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    if (objLogin_Information.MultiLanguageSupported == true && (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_Description1].Visible = true;
                        grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_Description1].UniqueName = pconst_grdNumberingInformation_Description1;
                        grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_OtherLanguage].Visible = true;
                    }
                    else
                    {
                        grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_Description1].Visible = false;
                        grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_Description1].UniqueName = pconst_grdNumberingInformation_Description1.Remove(pconst_grdNumberingInformation_Description1.Length - 1);
                        grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_OtherLanguage].Visible = false;
                    }

                    txtCompanyCode.ReadOnly = true;
                    imgbtnCompanyCode.Enabled = false;

                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnitCode.Enabled = false;

                    chkManualNumberingType.Enabled = false;
                    chkDefault.Enabled = false;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSSC, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_Numbering_Sytem_Menuitem, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUserDefine);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)

                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_Admin = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            //Grid New Code
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Admin = new WS_DentaSoft.WS_Admin();
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                      
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["Admin_NumberingSystem_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Admin.Admin_NumberingSystem_Update((short)BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem,
                                objLogin_Information.LoginLanguageID, Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["NumberingsystemID"]),
                                chkManualNumberingType.Checked, chkDefault.Checked, objLogin_Information.LoginUserID, (ViewState["Admin_NumberingSystem"] as DataSet));

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Admin.Admin_NumberingSystem_Insert(BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, objLogin_Information.LoginLanguageID,
                                Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                Convert.ToInt16(cmbSSC.SelectedValue), chkManualNumberingType.Checked, chkDefault.Checked, objLogin_Information.LoginUserID,
                                objLogin_Information.LoginUserID, false, (ViewState["Admin_NumberingSystem"] as DataSet));

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                            }
                        }
                    }
                    catch (Exception ex)

                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
                    }
                    finally
                    {
                        objWS_Admin = null;

                    }
                }
            }
        }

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
                    chkManualNumberingType.Checked = false;
                    chkDefault.Checked = false;
                    Set_Grid_Value_From_DataSet(0, false);
                    ViewState["ScreenInEditMode"] = false;
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSSC);
            }
            finally
            {
                objWS_Admin = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        //protected void btnDelete_Click(object sender, EventArgs e)
        //{
        //    if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
        //    {
        //        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
        //        ViewState["Delete_Confirmation"] = true;
        //        return;
        //    }
        //    if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
        //    {
        //        ViewState["Delete_Confirmation"] = false;
        //        if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
        //        {
        //            hdfSoftwareSubComponentID.Value = "";
        //            return;
        //        }
        //        hdfSoftwareSubComponentID.Value = "";
        //        objWS_Admin = new WS_DentaSoft.WS_Admin();
        //        int varError_Number = 0;
        //        DataSet Sql_MyDataSet = new DataSet();

        //        try
        //        {
        //            Sql_MyDataSet = (DataSet)ViewState["Admin_NumberingSystem_DataSet"];


        //            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
        //            int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows.Count;

        //            int varDeletedNumberingsystemID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_Numberingsystem].Rows[pvarDataSet_RowCounter]["NumberingsystemID"]; ;

        //            //$$$ If delete from dataset is successful
        //            if (Delete_From_DataSet(Sql_MyDataSet))
        //            {
        //                //*** Screen wise changes for parameter
        //                varError_Number = objWS_Admin.Admin_NumberingSystem_Delete(varDeletedNumberingsystemID);

        //                //$$$ If delete from database is successful
        //                if (varError_Number == 0)
        //                {
        //                    Sql_MyDataSet.AcceptChanges();
        //                    ViewState["Admin_NumberingSystem_DataSet"] = Sql_MyDataSet;

        //                    //$$$ If only one record was present and that was deleted suceessfully.
        //                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
        //                    {
        //                        Clear_Page_Control();
        //                        Set_Operation_Button();
        //                    }

        //                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
        //                }
        //                //$$$ If delete from database is not successful
        //                else
        //                {
        //                    if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
        //                    {
        //                        Sql_MyDataSet.RejectChanges();
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
        //                    }
        //                    else
        //                    {
        //                        Sql_MyDataSet.RejectChanges();
        //                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //                    }
        //                }
        //            }
        //            //$$$ If delete from dataset is not successful
        //            else
        //            {
        //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUserDefine);
        //            }
        //        }
        //        catch
        //        {
        //            Sql_MyDataSet.RejectChanges();
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbUserDefine);
        //        }
        //        finally
        //        {
        //            objWS_Admin = null;
        //            Sql_MyDataSet = null;

        //        }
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
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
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

            txtOrganizationUnitCode.Text = "";
            txtOrganizationUnit.Text = "";
            hdfOrganizationUnitID.Value = "";
            txtCompanyCode.Text = "";
            txtCompany.Text = "";
            hdfCompanyID.Value = "";

            txtCompanyCode.ReadOnly = true;
            txtOrganizationUnitCode.ReadOnly = true;
            imgbtnCompanyCode.Enabled = false;
            imgbtnOrganizationUnitCode.Enabled = false;

            chkManualNumberingType.Enabled = false;
            chkDefault.Enabled = false;
            chkManualNumberingType.Checked = false;
            chkDefault.Checked = false;

            lblMessage.Text = "";

            if (nextNode.Count == 0)
            {
                chkManualNumberingType.Enabled = true;
                chkDefault.Enabled = true;
                chkManualNumberingType.Checked = false;
                chkDefault.Checked = false;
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
                txtScope.Text = "";
                hdfScopeLevelID.Value = "";

                txtCompanyCode.ReadOnly = true;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                imgbtnOrganizationUnitCode.Enabled = false;

                chkManualNumberingType.Enabled = false;
                chkDefault.Enabled = false;
                chkManualNumberingType.Checked = false;
                chkDefault.Checked = false;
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
                    BL_Common.Form_Common_Method.Set_Edit_Delete_Column(grdNumberingInformation, (ViewState["Admin_NumberingSystem"] as DataSet).Tables[pconstDataSet_Table_Common_NumberingSystemDetail], pconst_grdNumberingInformation_Edit, pconst_grdNumberingInformation_Delete, i);

                    //if (Convert.ToInt32((ViewState["Admin_NumberingSystem"] as DataSet).Tables[0].Rows[i]["NumberingsystemDetailID"]) != 0)
                    //{
                    //    grdNumberingInformation.Items[i]["Delete"].Enabled = false;
                    //}
                    //else
                    //{
                    //    grdNumberingInformation.Items[i]["Delete"].Enabled = true;
                    //}
                }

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
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdNumberingInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdNumberingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdNumberingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (item[pconst_grdNumberingInformation_Code].Controls[0] as TextBox), (item[pconst_grdNumberingInformation_Deactivate].Controls[0] as CheckBox));
            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdNumberingInformation_Code + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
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
                ViewState["Admin_NumberingSystem"] = (ViewState["Admin_NumberingSystem_Original"] as DataSet).Copy();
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

                    //if (Convert.ToInt32(((e.Item as GridEditableItem)[pconst_grdNumberingInformation_NumberingsystemDetailID].Controls[0] as RadNumericTextBox).Text) != 0)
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
                        ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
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
                if (varColumnUniqueName == pconst_grdNumberingInformation_Code)
                {
                    ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, varItemIndex, pconst_grdNumberingInformation_Code);
                }
                if (varColumnUniqueName == pconst_grdNumberingInformation_Description)
                {
                    ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, varItemIndex, pconst_grdNumberingInformation_Description);
                }
                if (varColumnUniqueName == pconst_grdNumberingInformation_Description1)
                {
                    ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, varItemIndex, pconst_grdNumberingInformation_Description1);
                }
                if (varColumnUniqueName == pconst_grdNumberingInformation_EffectiveFrom)
                {
                    ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, varItemIndex, pconst_grdNumberingInformation_EffectiveFrom);
                }
                if (varColumnUniqueName == pconst_grdNumberingInformation_Startingfrom)
                {
                    ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdNumberingInformation, varItemIndex, pconst_grdNumberingInformation_Startingfrom);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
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
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_NumberingSystemDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_NumberingSystemDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdNumberingInformation_NumberingsystemDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_NumberingSystemDetail].Rows.Add(DataSet_Row);

                                ViewState["Admin_NumberingSystem"] = SQL_MyDataSet_Detail_Information;
                                grdNumberingInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_NumberingSystemDetail].Rows.Count;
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
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_NumberingSystemDetail].Rows[e.Item.ItemIndex][pconst_grdNumberingInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_NumberingSystemDetail].Rows[e.Item.ItemIndex][pconst_grdNumberingInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Common_NumberingSystemDetail].Rows[e.Item.ItemIndex][pconst_grdNumberingInformation_Delete].ToString()));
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

        protected void SetEffectiveFromTo()
        {
            
            if (
                    ((Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Level) && (Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer || Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier || Convert.ToInt16(cmbSSC.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                    || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Financial_Year_Level
                    || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.OU_Financial_Year_Level
                )
            {
                grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_EffectiveFrom].UniqueName = pconst_grdNumberingInformation_EffectiveFrom;
                grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_EffectiveFrom].Visible = true;
                grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_EffectiveTo].Visible = true;
            }
            else
            {
                grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_EffectiveFrom].UniqueName = pconst_grdNumberingInformation_EffectiveFrom.Remove(pconst_grdNumberingInformation_EffectiveFrom.Length - 1);
                grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_EffectiveFrom].Visible = false;
                grdNumberingInformation.Columns[pconst_grdNumberingInformation_ColIndex_EffectiveTo].Visible = false;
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

                            txtCompanyCode.ReadOnly = true;
                            txtCompany.Text = "";
                            txtCompanyCode.Text = "";
                            hdfCompanyID.Value = "";
                            rqfvCompanyCode.Enabled = false;
                            imgbtnCompanyCode.Enabled = false;

                            txtOrganizationUnitCode.ReadOnly = true;
                            txtOrganizationUnitCode.Text = "";
                            txtOrganizationUnit.Text = "";
                            hdfOrganizationUnitID.Value = "";
                            rqfvOrganizationUnitCode.Enabled = false;
                            imgbtnOrganizationUnitCode.Enabled = false;

                            Search_Record();
                            SetEffectiveFromTo();
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Level:
                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Financial_Year_Level:
                            txtCompanyCode.ReadOnly = false;
                            rqfvCompanyCode.Enabled = true;
                            imgbtnCompanyCode.Enabled = true;

                            txtOrganizationUnitCode.Enabled = false;
                            txtOrganizationUnitCode.Text = "";
                            txtOrganizationUnit.Text = "";
                            rqfvOrganizationUnitCode.Enabled = false;
                            imgbtnOrganizationUnitCode.Enabled = false;
                            SetEffectiveFromTo();
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Unit_Level:
                        case (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.OU_Financial_Year_Level:
                            txtCompanyCode.ReadOnly = false;
                            rqfvCompanyCode.Enabled = true;
                            imgbtnCompanyCode.Enabled = true;

                            txtOrganizationUnitCode.ReadOnly = false;
                            rqfvOrganizationUnitCode.Enabled = true;
                            imgbtnOrganizationUnitCode.Enabled = true;
                            SetEffectiveFromTo();
                            break;
                    }
                }
                else
                {
                    txtCompanyCode.ReadOnly = true;
                    txtCompany.Text = "";
                    txtCompanyCode.Text = "";
                    hdfCompanyID.Value = "";
                    rqfvCompanyCode.Enabled = false;
                    imgbtnCompanyCode.Enabled = false;

                    txtOrganizationUnitCode.ReadOnly = true;
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    hdfOrganizationUnitID.Value = "";
                    rqfvOrganizationUnitCode.Enabled = false;
                    imgbtnOrganizationUnitCode.Enabled = false;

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
                chkDefault.Enabled = true;
            }
            else
            {
                chkDefault.Checked = chkManualNumberingType.Checked;
                chkDefault.Enabled = false;
            }
        }

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();

            txtOrganizationUnitCode.Text = "";
            txtOrganizationUnit.Text = "";
            hdfOrganizationUnitID.Value = "";


            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }

            if (hdfCompanyID.Value != "" && (Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Level
            || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Financial_Year_Level))
            {
                Search_Record();
            }
            else
            {
                Set_Grid_Value_From_DataSet(0, false);
            }
        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.LoginUserID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), "", txtOrganizationUnitCode.Text, 0, 0, 0, objLogin_Information.LoginOrganizationUnitID, true);
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkManualNumberingType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

            if (hdfOrganizationUnitID.Value != "" && (Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Unit_Level
                || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.OU_Financial_Year_Level))
            {
                Search_Record();
            }
            else
            {
                Set_Grid_Value_From_DataSet(0, false);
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
                    ajxmngr.Alert((ViewState["Admin_NumberingSystem_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompany);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            txtOrganizationUnitCode.Text = "";
                                            txtOrganizationUnit.Text = "";
                                            hdfOrganizationUnitID.Value = "";


                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }

                                            if (hdfCompanyID.Value != "" && (Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Level
                                            || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Company_Financial_Year_Level))
                                            {
                                                Search_Record();
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet(0, false);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkManualNumberingType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }

                                            if (hdfOrganizationUnitID.Value != "" && (Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.Organization_Unit_Level
                                                || Convert.ToByte(hdfScopeLevelID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfScopeLevelID.Value) == (byte)BL_Common.Common.Enum_Auto_softwaresubcomponent_scope.OU_Financial_Year_Level))
                                            {
                                                Search_Record();
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet(0, false);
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void cmbSSC_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            
            txtOrganizationUnitCode.Text = "";
            txtOrganizationUnit.Text = "";
            hdfOrganizationUnitID.Value = "";
            txtCompanyCode.Text = "";
            txtCompany.Text = "";
            hdfCompanyID.Value = "";

            txtCompanyCode.ReadOnly = true;
            txtOrganizationUnitCode.ReadOnly = true;
            imgbtnCompanyCode.Enabled = false;
            imgbtnOrganizationUnitCode.Enabled = false;

            chkManualNumberingType.Enabled = false;
            chkDefault.Enabled = false;
            chkManualNumberingType.Checked = false;
            chkDefault.Checked = false;

            lblMessage.Text = "";

            if (cmbSSC.SelectedValue != "0")
            {
                chkManualNumberingType.Enabled = true;
                chkDefault.Enabled = true;
                chkManualNumberingType.Checked = false;
                chkDefault.Checked = false;
                Set_Grid_Value_From_DataSet(0, false);
                lblMessage.Text = "";
                GetScopeLevel();
            }
            else
            {
                Set_Grid_Value_From_DataSet(0, false);
                lblMessage.Text = "";
              //  cmbUserDefine.SelectedItem.Text = "";
                txtScope.Text = "";
                hdfScopeLevelID.Value = "";

                txtCompanyCode.ReadOnly = true;
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                imgbtnOrganizationUnitCode.Enabled = false;

                chkManualNumberingType.Enabled = false;
                chkDefault.Enabled = false;
                chkManualNumberingType.Checked = false;
                chkDefault.Checked = false;
            }
        }
    }
}