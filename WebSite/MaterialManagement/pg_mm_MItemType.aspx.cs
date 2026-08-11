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
using AjaxControlToolkit;
namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItemType : System.Web.UI.Page
    {
        //*** Replace MM_MItemType With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_MItemType = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["MM_MItemType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["MM_MItemType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvReferenceItem.ErrorMessage = (ViewState["MM_MItemType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["MM_MItemType_DataSet"] == null ? null : (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["MM_MItemType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["MM_MItemType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["ItemTypeID"] = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ItemTypeID"].ToString(); //Grid New Code
                txtCode.Text = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                hdfReferenceItemID.Value = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ReferenceItemTypeID"].ToString();
                txtReferenceItemCode.Text = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ReferenceItemTypeCode"].ToString();
                txtReferenceItemDescription.Text = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ReferenceItemType"].ToString();

                chkPreExists.Checked = (bool)(ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["PreExists"];
                chkReturnAllowed.Checked = (bool)(ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["IsReturns"];
                chkWeightVolumeRelevant.Checked = (bool)(ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["WeightVolumeRelevant"];

                hdfAuthorizationGroupID.Value = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["AuthorizationGroupID"].ToString();
                txtAuthorizationGroupCode.Text = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["AuthorizationGroupCode"].ToString();
                txtAuthorizationGroup.Text = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["AuthorizationGroup"].ToString();

                hdfItemCategoryID.Value = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ItemCategoryID"].ToString();
                txtItemCategoryCode.Text = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ItemCategoryCode"].ToString();
                txtItemCategory.Text = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ItemCategory"].ToString();

                chkAllowNegativeStock.Checked = Convert.ToBoolean((ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["AllowNegativeStock"]);
                ActivateRelatedButtons();

                imgbtnItemCategoryCode.Enabled = true;
                txtItemCategoryCode.Enabled = true;
                imgbtnAuthorizationGroupCode.Enabled = true;
                txtAuthorizationGroupCode.Enabled = true;

                if (hdfReferenceItemID.Value != "" && hdfReferenceItemID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    EnableDisableCheckbox(Convert.ToInt32(hdfReferenceItemID.Value));
                }
                else if ((ViewState["ItemTypeID"].ToString() != "" && ViewState["ItemTypeID"].ToString() != BL_Common.Common.Const_Zero_Value_In_String_DataType) && (chkPreExists.Checked == true))
                {
                    EnableDisableCheckbox(Convert.ToInt32(ViewState["ItemTypeID"]));
                }
                else
                {
                    chkReturnAllowed.Enabled = true;
                    chkWeightVolumeRelevant.Enabled = true;
                    chkAllowNegativeStock.Enabled = true;
                }

                chkPreExists.Enabled = false;

                if (chkPreExists.Checked == true)
                {
                    txtCode.Enabled = false;
                    imgbtnItemType.Enabled = false;
                    txtDescription.Enabled = false;
                    lblReferenceItemCode.Font.Bold = false;
                    rqfvReferenceItem.Enabled = false;
                    txtReferenceItemCode.ReadOnly = true;
                    imgbtnReferenceItemCode.Enabled = false;
                    RefrenceItemNote(Convert.ToInt32(ViewState["ItemTypeID"]));
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
                }
                else
                {
                    txtCode.Enabled = true;
                    imgbtnItemType.Enabled = true;
                    txtDescription.Enabled = true;
                    lblReferenceItemCode.Font.Bold = true;
                    rqfvReferenceItem.Enabled = true;
                    txtReferenceItemCode.ReadOnly = false;
                    imgbtnReferenceItemCode.Enabled = true;
                    RefrenceItemNote(Convert.ToInt32(hdfReferenceItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceItemID.Value));
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }

                if (objWS_MaterialManagement.MM_MItemType_Check_ItemType_Mapping(Convert.ToInt32(ViewState["ItemTypeID"])) == true)
                {
                    chkReturnAllowed.Enabled = false;
                    chkWeightVolumeRelevant.Enabled = false;
                    txtReferenceItemCode.ReadOnly = true;
                    imgbtnReferenceItemCode.Enabled = true;
                }

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType)] = null;


                //*** Screen wise changes

                lblCreatedBy.Text = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,(ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,(ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,(pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,(ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows.Count.ToString());
                //$$$ If code generation setting is automatic.




            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)ViewState["MM_MItemType_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();

                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ReferenceItemTypeID"] = Convert.ToInt32(hdfReferenceItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceItemID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ReferenceItemTypeCode"] = txtReferenceItemCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ReferenceItemType"] = txtReferenceItemDescription.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["PreExists"] = chkPreExists.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["CreatePurchaseOrderAutomatically"] = chkCreatePurchaseOrderAutomatically.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["IsReturns"] = chkReturnAllowed.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["WeightVolumeRelevant"] = chkWeightVolumeRelevant.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["QuantityUpdating"] = chkQuantityUpdating.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ValueUpdating"] = chkValueUpdating.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["AuthorizationGroupID"] = Convert.ToInt32(hdfAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["AuthorizationGroupCode"] = txtAuthorizationGroupCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["AuthorizationGroup"] = txtAuthorizationGroup.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ItemCategoryID"] = Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ItemCategoryCode"] = txtItemCategoryCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ItemCategory"] = txtItemCategory.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["AllowNegativeStock"] = chkAllowNegativeStock.Checked;


                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["MM_MItemType_DataSet"] = Sql_MyDataSet;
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
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter].Delete();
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
                hdfItemTypeID.Value = "";
                ViewState["ItemTypeID"] = 0;
                txtCode.Text = "";
                txtDescription.Text = "";
                hdfReferenceItemID.Value = "";
                txtReferenceItemCode.Text = "";
                txtReferenceItemDescription.Text = "";
                chkPreExists.Checked = false;
                chkPreExists.Enabled = true;
                chkBusinessItem.Checked = false;
                chkScheduleLineAllowed.Checked = false;
                chkReturnAllowed.Checked = false;
                chkWeightVolumeRelevant.Checked = false;
                chkAutomaticBatchDetermination.Checked = false;
                chkWithQuantityStructure.Checked = false;
                chkCreatePurchaseOrderAutomatically.Checked = false;
                chkQuantityUpdating.Checked = false;
                chkValueUpdating.Checked = false;
                chkAllowNegativeStock.Checked = false;
                hdfAuthorizationGroupID.Value = "";
                txtAuthorizationGroupCode.Text = "";
                txtAuthorizationGroup.Text = "";
                hdfItemCategoryID.Value = "";
                txtItemCategoryCode.Text = "";
                txtItemCategory.Text = "";
                //hdfItemTempletID.Value = "";
                //txtItemTempletCode.Text = "";
                //txtItemTemplet.Text = "";
                chkAllowNegativeStock.Checked = false;

                txtCode.Enabled = true;
                imgbtnItemType.Enabled = true;
                txtDescription.Enabled = true;
                lblReferenceItemCode.Font.Bold = true;
                rqfvReferenceItem.Enabled = true;

                txtReferenceItemCode.ReadOnly = false;
                imgbtnReferenceItemCode.Enabled = true;
                txtNote.Text = "";
                chkQuantityUpdating.Enabled = true;
                chkReturnAllowed.Enabled = true;
                chkValueUpdating.Enabled = true;
                chkWeightVolumeRelevant.Enabled = true;
                chkAllowNegativeStock.Enabled = true;
                imgbtnItemCategoryCode.Enabled = true;
                txtItemCategoryCode.Enabled = true;
                imgbtnAuthorizationGroupCode.Enabled = true;
                txtAuthorizationGroupCode.Enabled = true;
                //imgbtnClassCode.Enabled = true;
                //txtItemTempletCode.Enabled = true;


                // imgbtnItemType.Enabled = true;

                Session["MM_MItemType_DataAdapter"] = null;
                ViewState["MM_MItemType_DataSet"] = null;


                // Set_Grid_Value_From_DataSet(objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["ItemTypeID"]));

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType)] = null;

                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                txtRecord.Text = "";
                lblRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                // chekboxpriexit();

                //  ViewState["AutomaticNumberingSystem"] = false;
                //ViewState["UserDepartmentSelected"] = false;
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }

                //if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                //{
                //    cmbNumberingSystem.SelectedValue = ViewState["NumberingSystemCombo"].ToString();
                //    txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button btn)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            if (btn == BL_Common.Common.Enum_Operation_Button.Save)
            {
                DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType)] as DataSet);
                if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType), Convert.ToInt32(ViewState["ItemTypeID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType)] = SQL_MyDataSet_MultiLanguage_Information;

                if (Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value) != 0)
                {
                    if (objWS_MaterialManagement.Check_MM_mitemcategory_IsLastNode(Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value)) == false)
                    {
                        ajxmngr.Alert((ViewState["MM_MItemType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            if (btn == BL_Common.Common.Enum_Operation_Button.Delete)
            {
                if (((bool)(ViewState["MM_MItemType_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["PreExists"] == true))
                {
                    ajxmngr.Alert((ViewState["MM_MItemType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkPreExists);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_Component_Search_Attribute()
        {
            imgbtnItemType.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType) + ",'" + txtCode.ID.ToString() + "')");
        }

        protected void txtReferenceItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtReferenceItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferenceItemCode.ID, out My_DataRow, Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtReferenceItemCode.Text.Trim(), true, false, (byte)BL_Common.Common.Enum_SituationID.Two);

            ViewState["ImageButtonClicked"] = false;

            hdfReferenceItemID.Value = My_DataRow["ID"].ToString();
            txtReferenceItemCode.Text = My_DataRow["Code"].ToString();
            txtReferenceItemDescription.Text = My_DataRow["Description"].ToString();

            Set_Control_According_To_Reference_Item();
        }

        private void Set_Control_According_To_Reference_Item()
        {
            if (hdfReferenceItemID.Value != "" && hdfReferenceItemID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                RefrenceItemNote(Convert.ToInt32(hdfReferenceItemID.Value));

                if (Convert.ToInt32(hdfReferenceItemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Service)
                    || Convert.ToInt32(hdfReferenceItemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Production_Resource_Tools)
                    )
                {
                    chkAllowNegativeStock.Checked = false;
                    chkAllowNegativeStock.Enabled = false;
                    chkReturnAllowed.Checked = false;
                    chkReturnAllowed.Enabled = false;
                    chkWeightVolumeRelevant.Checked = false;
                    chkWeightVolumeRelevant.Enabled = false;
                }
                else if (Convert.ToInt32(hdfReferenceItemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Spare_Parts)
                    || Convert.ToInt32(hdfReferenceItemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Semi_Finished)
                    || Convert.ToInt32(hdfReferenceItemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Returnable_Packaging)
                    || Convert.ToInt32(hdfReferenceItemID.Value) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Packing_Material)
                    )
                {
                    chkReturnAllowed.Checked = false;
                    chkReturnAllowed.Enabled = false;
                    chkWeightVolumeRelevant.Enabled = true;
                    chkAllowNegativeStock.Enabled = true;
                }
                else
                {
                    chkReturnAllowed.Enabled = true;
                    chkWeightVolumeRelevant.Enabled = true;
                    chkAllowNegativeStock.Enabled = true;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
            }
            else
            {
                chkReturnAllowed.Enabled = true;
                chkWeightVolumeRelevant.Enabled = true;
                chkAllowNegativeStock.Enabled = true;
                txtNote.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceItemCode);
            }
        }

        private void RefrenceItemNote(int varItemID)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            SearchResult = objWS_MaterialManagement.MM_MItemType_Note_search(varItemID, out Sql_MyDataSet);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                txtNote.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[0]["description"].ToString();
            }
            else
            {
                txtNote.Text = "";
            }
        }

        private void EnableDisableCheckbox(int varItemID)
        {

            if (Convert.ToInt32(varItemID) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Service)
                || Convert.ToInt32(varItemID) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Production_Resource_Tools)
                )
            {
                chkAllowNegativeStock.Enabled = false;
                chkReturnAllowed.Enabled = false;
                chkWeightVolumeRelevant.Enabled = false;
            }
            else if (Convert.ToInt32(varItemID) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Spare_Parts)
                || Convert.ToInt32(varItemID) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Semi_Finished)
                || Convert.ToInt32(varItemID) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Returnable_Packaging)
                || Convert.ToInt32(varItemID) == Convert.ToInt32(BL_Common.Common.Enum_Auto_itemtype.Packing_Material)
                )
            {
                chkReturnAllowed.Enabled = false;
                chkWeightVolumeRelevant.Enabled = true;
                chkAllowNegativeStock.Enabled = true;
            }
            else
            {
                chkReturnAllowed.Enabled = true;
                chkWeightVolumeRelevant.Enabled = true;
                chkAllowNegativeStock.Enabled = true;
            }
        }

        protected void txtAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAuthorizationGroupCode.ID, out My_DataRow, txtAuthorizationGroupCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;

            hdfAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtAuthorizationGroup.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
            }
        }

        protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow, txtItemCategoryCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;

            txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
            txtItemCategory.Text = My_DataRow["Description"].ToString();
            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowNegativeStock);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void imgbtnItemType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() != "")
            {
                hdfItemTypeID.Value = My_DataRow["ID"].ToString();
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

        protected void imgbtnReferenceItemCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferenceItemCode_TextChanged(sender, e);
        }

        protected void imgbtnAuthorizationGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAuthorizationGroupCode_TextChanged(sender, e);
        }

        protected void imgbtnItemCategoryCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCode_TextChanged(sender, e);
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtCode, txtCode.ID, imgbtnItemType.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtReferenceItemCode, txtReferenceItemCode.ID, imgbtnReferenceItemCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtAuthorizationGroupCode, txtAuthorizationGroupCode.ID, imgbtnAuthorizationGroupCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtnItemCategoryCode.ID, "", 0, "");

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, txtItemTempletCode, txtItemTempletCode.ID, imgbtnClassCode.ID, "", 0, "");


        }
        //Search_Component

        #region set Link Button

        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                lnkbtnSetNumberingSystem.Enabled = true;
            }
            else
            {

                lnkbtnSetNumberingSystem.Enabled = false;
                lnkbtnSetNumberingSystem.Attributes.Remove("OnClick");
            }
        }

        #endregion

        private void ActivateRelatedButtons()
        {
            lnkbtnSetNumberingSystem.Attributes.Add("OnClick", "Open_ItemType_SetNumberingSystem()");
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType) + ",'" + ViewState["ItemTypeID"].ToString() + "',0,0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType) + ",'" + ViewState["ItemTypeID"].ToString() + "',0,0,true,0)", true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType);
                    ViewState["MM_MItemType_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, hlnkHelp);
                  //  BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmItemType);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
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

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ItemTypeID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    Set_Validator_Error_Message();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    lblReferenceItemCode.Font.Bold = true;
                    // lblReferenceItemCode.Font.Italic = true;
                    //ActivateRelatedButtons();
                    set_Link_Button_Information();
                    // Fill_Combo();
                    // Set_Default_Values_In_Controls();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_MaterialManagement = null;

                }
            }
        }

        #region Operation Button Events

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                //if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["MM_MItemTypeDetail"] != null))
                //{
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();


                    string varItemTypeCode;
                    int varError_Number = 0;

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_MaterialManagement.MM_MItemType_Update(Convert.ToInt32(ViewState["ItemTypeID"]), txtCode.Text.Trim(), txtDescription.Text.Trim(),
                            Convert.ToInt32(hdfReferenceItemID.Value), chkBusinessItem.Checked, chkScheduleLineAllowed.Checked, chkReturnAllowed.Checked, chkWithQuantityStructure.Checked,
                            chkWeightVolumeRelevant.Checked, chkAutomaticBatchDetermination.Checked, chkCreatePurchaseOrderAutomatically.Checked, chkQuantityUpdating.Checked, chkValueUpdating.Checked,
                            Convert.ToInt32(hdfAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), 0,false, (bool)ViewState["AutomaticNumberingSystem"],
                            (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType)] as DataSet).Copy()));

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    //Set_Grid_Value_From_DataSet(objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["ItemTypeID"]));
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
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_MaterialManagement.MM_MItemType_Insert(txtCode.Text.Trim(), txtDescription.Text.Trim(), false,
                                Convert.ToInt32(hdfReferenceItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceItemID.Value), chkBusinessItem.Checked,
                                chkScheduleLineAllowed.Checked, chkReturnAllowed.Checked, chkWithQuantityStructure.Checked, chkWeightVolumeRelevant.Checked, chkAutomaticBatchDetermination.Checked,
                                chkCreatePurchaseOrderAutomatically.Checked, chkQuantityUpdating.Checked, chkValueUpdating.Checked, Convert.ToInt32(hdfAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), 0,false, (bool)ViewState["AutomaticNumberingSystem"], out varItemTypeCode, (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType)] as DataSet).Copy()));

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                ViewState["Code"] = varItemTypeCode;
                                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                                ViewState["ConfirmationPostBack_Save"] = true;
                                return;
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                    }
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_MaterialManagement = null;

                    }
                }

            }
        }
        //}

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_MItemType_Search(0, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, 0, 0, 0, chkPreExists.Checked, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_MaterialManagement.MM_MItemType_Search(
                        Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(),
                        Convert.ToInt32(hdfReferenceItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceItemID.Value),
                        Convert.ToInt32(hdfAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value),
                        Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), 0,
                        chkPreExists.Checked, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                ////$$$ If in search system found records

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["MM_MItemType_DataSet"] = Sql_MyDataSet;
                    Session["MM_MItemType_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    set_Link_Button_Information();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true,Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                ////$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                //objWS_MaterialManagement = new MetaCube.WebRef_Admin.WS_MaterialManagement();
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Sql_MyDataSet = (DataSet)ViewState["MM_MItemType_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows.Count;

                        int varDeletedItemTypeID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows[pvarDataSet_RowCounter]["ItemTypeID"];

                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_MaterialManagement.MM_MItemType_Delete(varDeletedItemTypeID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["MM_MItemType_DataSet"] = Sql_MyDataSet;

                                //$$$ If only one record was present and that was deleted suceessfully.
                                if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                }
                                else
                                {
                                    //$$$ If last record was deleted and that was deleted suceessfully.
                                    if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                    {
                                        ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                    }
                                    Set_Control_Value_From_DataSet();
                                    Set_Navigate_Button();
                                }
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
                set_Link_Button_Information();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_MItemType_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["MM_MItemType_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows.Count)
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
                    }

                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                    set_Link_Button_Information();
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

        #endregion

        #region Navigation Button Events


        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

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
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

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
                Sql_MyDataSet = (DataSet)ViewState["MM_MItemType_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_MItemType].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false,txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        protected void chkWithQuantityStructure_OnCheckedChanged(object sender, EventArgs e)
        {
            //  CheckChanged();
        }

        protected void chkScheduleLineAllowed_OnCheckedChanged(object sender, EventArgs e)
        {
            //   CheckChanged();
        }

        //protected void grdUserDepartment_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        //{
        //    if (e.RebindReason == GridRebindReason.ExplicitRebind)
        //    {
        //        grdUserDepartment.DataSource = (Session["MM_MItemTypeDetail"] as DataSet);
        //    }
        //}

        //protected void CheckChanged()
        //{
        //    DataTable Sql_MYDatatable = new DataTable();
        //    Sql_MYDatatable = (Session["MM_MItemTypeDetail"] as DataSet).Tables[pconstDataSet_Table_MM_MItemType];
        //    for (int i = 0; i < grdUserDepartment.Items.Count; i++)
        //    {
        //        if (chkScheduleLineAllowed.Checked == true)
        //        {
        //            if (Convert.ToByte(Sql_MYDatatable.Rows[i][pconst_grd_UserDepartmentID].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_userdepartment.Work_Scheduling))
        //            {
        //                (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = true;
        //            }
        //            else
        //            {
        //                (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = false;
        //                (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
        //            }

        //        }
        //        else if (chkScheduleLineAllowed.Checked == false)
        //        {
        //            if (chkWithQuantityStructure.Checked == true)
        //            {
        //                if (Convert.ToByte(Sql_MYDatatable.Rows[i][pconst_grd_UserDepartmentID].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_userdepartment.Storage) || Convert.ToByte(Sql_MYDatatable.Rows[i][pconst_grd_UserDepartmentID].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_userdepartment.MaterialRequirementPlanning))
        //                {
        //                    (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = false;
        //                    (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
        //                }
        //                else
        //                {
        //                    (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = true;
        //                }

        //            }
        //            else
        //            {
        //                (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = true;
        //            }
        //        }

        //        if (chkWithQuantityStructure.Checked == true && chkScheduleLineAllowed.Checked == false)
        //        {
        //            if (Convert.ToByte(Sql_MYDatatable.Rows[i][pconst_grd_UserDepartmentID].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_userdepartment.Storage) || Convert.ToByte(Sql_MYDatatable.Rows[i][pconst_grd_UserDepartmentID].ToString()) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_userdepartment.MaterialRequirementPlanning))
        //            {
        //                (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = false;
        //                (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = false;
        //            }
        //            else
        //            {
        //                (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = true;
        //            }
        //        }
        //        else if (chkWithQuantityStructure.Checked == false && chkScheduleLineAllowed.Checked == false)
        //        {
        //            (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Enabled = true;
        //        }


        //    }
        //}

        //protected void grdUserDepartment_PreRender(object source, EventArgs e)
        //{

        //    if (Convert.ToBoolean(ViewState["UserDepartment_Edit_Row"]) == true)
        //    {
        //        for (int i = 0; i < grdUserDepartment.Items.Count; i++)
        //        {
        //            grdUserDepartment.Items[i].Edit = true;
        //        }
        //        grdUserDepartment.Rebind();
        //        SetSelectColumnForAttributes();
        //        ViewState["UserDepartment_Edit_Row"] = false;
        //    }
        //}

        //private void SetSelectColumnForAttributes()
        //{
        //    //for  Attributes//
        //    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
        //    SQL_MyDataSet_Detail_Information = Session["MM_MItemTypeDetail"] as DataSet;
        //    for (int i = 0; i < grdUserDepartment.Items.Count; i++)
        //    {
        //        (grdUserDepartment.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grd_Select]);
        //    }
        //    CheckChanged();
        //}

        //protected void grdUserDepartment_ToggleRowSelection(object sender, EventArgs e)
        //{
        //    if (grdUserDepartment.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex].Edit == true)
        //    {
        //        ViewState["UserDepartmentID"] = (grdUserDepartment.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grd_UserDepartmentID].Controls[0] as TextBox).Text;
        //    }
        //    else
        //    {
        //        ViewState["UserDepartmentID"] = grdUserDepartment.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grd_UserDepartmentID].Text;
        //    }


        //    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        //    ViewState["UserDepartmentSelected"] = (sender as CheckBox).Checked;
        //}

        //protected void grdUserDepartment_ToggleSelectedState(object sender, EventArgs e)
        //{
        //    if ((sender as CheckBox).Checked)
        //    {
        //        foreach (GridDataItem dataItem in grdUserDepartment.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
        //            dataItem.Selected = true;
        //        }
        //    }
        //    else
        //    {
        //        foreach (GridDataItem dataItem in grdUserDepartment.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
        //            dataItem.Selected = false;
        //        }
        //    }
        //}

        //protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    txtNumberingSystemDescription.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
        //   // Set_Numbering_System_ViewState();
        //}

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });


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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtCode.Text = ViewState["Code"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["Code"];
                            }
                            else
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["Code"];
                            }
                            ViewState["Code"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemTypeID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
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

                                        if (varSearchComponent[2].ToString() == txtReferenceItemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReferenceItemID);
                                            varControlArrayList.Add(txtReferenceItemCode);
                                            varControlArrayList.Add(txtReferenceItemDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);

                                            Set_Control_According_To_Reference_Item();
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAuthorizationGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfAuthorizationGroupID);
                                            varControlArrayList.Add(txtAuthorizationGroupCode);
                                            varControlArrayList.Add(txtAuthorizationGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfAuthorizationGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemCategoryID);
                                            varControlArrayList.Add(txtItemCategoryCode);
                                            varControlArrayList.Add(txtItemCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemCategoryID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowNegativeStock);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                        }
                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtItemTempletCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfItemTempletID);
                                //            varControlArrayList.Add(txtItemTempletCode);
                                //            varControlArrayList.Add(txtItemTemplet);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfItemTempletID.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowNegativeStock);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTempletCode);
                                //            }
                                //        }
                                //    }
                                //    break;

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

    }
}
