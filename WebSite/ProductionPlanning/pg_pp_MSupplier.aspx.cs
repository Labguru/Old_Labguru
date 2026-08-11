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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MSupplier : System.Web.UI.Page
    {
        //*** Replace PP_MSupplier With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MSupplier = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvSupplierAccountGroup.ErrorMessage = (ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvNatureofBusiness.ErrorMessage = (ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvLanguage.ErrorMessage = (ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvCompany.ErrorMessage = (ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();

                set_Link_Button_Information();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["PP_MSupplier_DataSet"] == null ? null : (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region set Link Button

        private void ActivateRelatedButtons()
        {
            lnkbtnAccountingInfo.Attributes.Add("OnClick", "Open_Supplier_AccountInfo(" + hdfCompanyID.ClientID + "," + Convert.ToInt32(ViewState["SupplierID"]) + "," + txtCode.ClientID + "," + txtDescription.ClientID + ")");
            lnkbtnBranchInformation.Attributes.Add("OnClick", "Open_Supplier_BranchInformation(" + Convert.ToInt32(ViewState["SupplierID"]) + " ," + txtCode.ClientID + "," + txtDescription.ClientID + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier) + ")");
            lnkbtnCompanyLevel.Attributes.Add("OnClick", "Open_Common_AvailiblityRule(" + Convert.ToInt32(ViewState["SupplierID"]) + " ,'" + Server.UrlEncode(txtCode.Text.Trim()).Replace("'", "\\'") + "','" + Server.UrlEncode(txtDescription.Text.Trim()).Replace("'", "\\'") + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier) + ")");
            lnkbtnOpeningBalanceDocument.Attributes.Add("OnClick", "Open_Supplier_OpeningBalanceDocumentWindow(" + ViewState["SupplierID"].ToString() + " ,'" + txtCode.Text + "','" + txtDescription.Text + "'," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier) + ")");
            lnkbtnPortalInformation.Attributes.Add("OnClick", "Open_Supplier_PortalInformation(" + Convert.ToInt32(ViewState["SupplierID"]) + " ," + txtCode.ClientID + "," + txtDescription.ClientID + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier) + ")");
            set_Link_Button_Information();

        }
        private void DeActivateRelatedButtons()
        {

            lnkbtnAccountingInfo.Attributes.Remove("Onclick");
            lnkbtnBranchInformation.Attributes.Remove("Onclick");
            lnkbtnCompanyLevel.Attributes.Remove("Onclick");
            lnkbtnOpeningBalanceDocument.Attributes.Remove("Onclick");
            lnkbtnPortalInformation.Attributes.Remove("Onclick");
        }

        protected void set_Link_Button_Information()
        {
            if ((bool)ViewState["ScreenInEditMode"])
            {
                lnkbtnAccountingInfo.Enabled = true;
                lnkbtnBranchInformation.Enabled = true;
                lnkbtnCompanyLevel.Enabled = true;
                lnkbtnOpeningBalanceDocument.Enabled = true;
                lnkbtnPortalInformation.Enabled = true;
            }
            else
            {
                DeActivateRelatedButtons();
                lnkbtnAccountingInfo.Enabled = false;
                lnkbtnBranchInformation.Enabled = false;
                lnkbtnCompanyLevel.Enabled = false;
                lnkbtnOpeningBalanceDocument.Enabled = false;
                lnkbtnPortalInformation.Enabled = false;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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
                ViewState["SupplierID"] = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierID"].ToString();
                hdfCodeID.Value = ViewState["SupplierID"].ToString();

                txtLegacyCode.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["LegacyCode"].ToString();
                txtCode.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                //hdfSupplierGroupAccountID.Value = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountGroupID"].ToString();
                //txtSupplierAccountGroupCode.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountGroupCode"].ToString();
                //txtSupplierAccountGroupDescription.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountGroup"].ToString();

                hdfParentsupplierID.Value = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["ParentsupplierID"].ToString();
                txtParentsupplierCode.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["ParentsupplierCode"].ToString();
                txtParentsupplierDescription.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Parentsupplier"].ToString();

                cmbNatureofBusiness.SelectedValue = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["NatureofBusinessID"].ToString();

                cmbCurrency.SelectedValue = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();
                cmbLanguage.SelectedValue = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierLanguageID"].ToString();
                if (Convert.ToBoolean((Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["IsGroupSupplier"].ToString()) == true)
                {
                    chkIsgroupSupplier.Checked = true;
                    lblCompany.Font.Bold = true;
                    rqfvCompany.Enabled = true;
                }
                else
                {
                    chkIsgroupSupplier.Checked = false;
                    lblCompany.Font.Bold = false;
                    rqfvCompany.Enabled = false;
                }
                hdfCompanyID.Value = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanycode.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Company"].ToString();


                txtParticulars.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Particulars"].ToString();

                Fill_Combo();

                ActivateRelatedButtons();


                lblCreatedBy.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_MSupplier_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MSupplier].Rows.Count.ToString();

                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == true)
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
                Sql_MyDataSet = (DataSet)Session["PP_MSupplier_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes

                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountGroupCode"] = txtSupplierAccountGroupCode.Text;
                //Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountGroup"] = txtSupplierAccountGroupDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountGroupCode"] = "";
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierAccountGroup"] = "";

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["LegacyCode"] = txtLegacyCode.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["NatureofBusinessID"] = cmbNatureofBusiness.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["ParentsupplierID"] = hdfParentsupplierID.Value;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["ParentsupplierCode"] = txtParentsupplierCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Parentsupplier"] = txtParentsupplierDescription.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["CurrencyID"] = cmbCurrency.SelectedValue;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["CompanyID"] = cmbCurrency.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanycode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text; ;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["IsGroupSupplier"] = chkIsgroupSupplier.Checked;


                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierLanguageID"] = cmbLanguage.SelectedValue;


                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["Particulars"] = txtParticulars.Text;




                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_MSupplier_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter].Delete();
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

        private void Clear_Page_Control()
        {

            try
            {
                //*** Screen wise changes

                ViewState["SupplierID"] = 0;
                txtCode.Text = "";
                txtDescription.Text = "";
                hdfCodeID.Value = "";

                //hdfSupplierGroupAccountID.Value = "";
                //txtSupplierAccountGroupCode.Text = "";
                //txtSupplierAccountGroupDescription.Text = "";

                lblCompany.Font.Bold = false;
                rqfvCompany.Enabled = false;

                cmbCurrency.Text = "";
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                cmbLanguage.Text = "";
                cmbLanguage.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                cmbNatureofBusiness.Text = "";
                cmbNatureofBusiness.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtParentsupplierCode.Text = "";
                txtParentsupplierDescription.Text = "";
                hdfParentsupplierID.Value = "";

                txtCompanycode.Text = "";
                txtCompany.Text = "";
                hdfCompanyID.Value = "";
                chkIsgroupSupplier.Checked = false;


                txtLegacyCode.Text = "";
                txtParticulars.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                Session[BL_Common.Common.Const_Languagewise_Data_Session + BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier] = null;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MSupplier_DataAdapter"] = null;
                Session["PP_MSupplier_DataSet"] = null;


                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    txtCode.ReadOnly = true;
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
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLanguage, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Language, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNatureofBusiness, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_pp_supplier_natureofbusiness, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }

        #endregion



        #region Set_Component_Search_Attribute

        protected void Set_Search_Component_And_Language_Attribute()
        {
            //imgbtnSupplierAccountGroup.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Finance) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination) + ",'" + txtSupplierAccountGroupCode.ID.ToString() + "')");
            imgbtnCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Production_Planning) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier) + ",'" + txtCode.ID.ToString() + "')");

            imgbtnParentsupplierCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Production_Planning) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier) + ",'" + txtParentsupplierCode.ID.ToString() + "')");

            //txtSupplierAccountGroupCode.Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Finance) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination) + ",'" + txtSupplierAccountGroupCode.ID.ToString() + "')");
            txtCode.Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Production_Planning) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier) + ",'" + txtCode.ID.ToString() + "')");
            txtParentsupplierCode.Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Production_Planning) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier) + ",'" + txtParentsupplierCode.ID.ToString() + "')");

        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, txtSupplierAccountGroupCode, txtSupplierAccountGroupCode.ID, imgbtnSupplierAccountGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtParentsupplierCode, txtParentsupplierCode.ID, imgbtnParentsupplierCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, hlnkHelp);
        }
        #endregion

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


                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MSupplier_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    ViewState["SupplierID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Company();
                    set_Link_Button_Information();
                    Set_Operation_Button();

                    cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbNatureofBusiness.SelectedIndex = 1;

                    switch (objLogin_Information.LoginRoleTypeID)
                    {
                        case (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Company_User:

                            cmbLanguage.SelectedValue = objLogin_Information.LoginLanguageID.ToString();
                            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User:

                            cmbLanguage.SelectedValue = objLogin_Information.LoginLanguageID.ToString();
                            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();

                            break;

                        default:
                            break;
                    }
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if ((Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"]) == false) && (Convert.ToBoolean(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"]) == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                            rqfvCode.Enabled = false;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void Set_Company()
        {
            if (chkIsgroupSupplier.Checked == true)
            {
                lblCompany.Font.Bold = true;
                rqfvCompany.Enabled = true;
                txtCompanycode.ReadOnly = false;
                imgbtnCompany.Enabled = true;

            }
            else
            {
                lblCompany.Font.Bold = false;
                rqfvCompany.Enabled = false;
                txtCompanycode.ReadOnly = true;
                imgbtnCompany.Enabled = false;
                txtCompanycode.Text = "";
                txtCompany.Text = "";
                hdfCompanyID.Value = "";
            }
        }

        protected void chkIsgroupSupplier_CheckedChanged(object sender, EventArgs e)
        {
            Set_Company();
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if (chkIsgroupSupplier.Checked == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    if (objWS_ProductionPlanning.Check_GroupSupplier_Exists_ForCompany(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(ViewState["SupplierID"])) == true)
                    {
                        ajxmngr.Alert((ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIsgroupSupplier);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                {
                    string[] varResponse = hdfSoftwareSubComponentID.Value.Split(',');
                    if (varResponse[1] == "" ? false : Convert.ToBoolean(varResponse[1]) == true)
                    {
                        txtCode.Text = ViewState["TransactionNo"].ToString();
                        hdfCodeID.Value = ViewState["SupplierID"].ToString();
                        ViewState["Search_From_TextChange"] = true;
                        btnSearch_Click(sender, e);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["TransactionNo"].ToString();
                        //ViewState["ScreenInEditMode"] = true;
                        //ActivateRelatedButtons();
                    }
                    else
                    {
                        Clear_Page_Control();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["TransactionNo"].ToString();
                    }
                    ViewState["ConfirmationPostBack"] = false;
                    hdfSoftwareSubComponentID.Value = "";
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    string varSupplierCode = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    int varSupplierID;
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        try
                        {
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                DataSet Sql_MyDataSet = new DataSet();
                                Sql_MyDataSet = (DataSet)Session["PP_MSupplier_DataSet"];

                                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];


                                varError_Number = objWS_ProductionPlanning.PP_MSupplier_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier,
                                    objLogin_Information.LoginLanguageID, (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierID"],
                                    0, txtLegacyCode.Text.Trim(), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbNatureofBusiness.SelectedValue), Convert.ToInt32(hdfParentsupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentsupplierID.Value), chkIsgroupSupplier.Checked, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(cmbLanguage.SelectedValue), txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"]);

                                Sql_MyDataSet = null;

                                if (varError_Number == 0)
                                {
                                    if (Update_Into_DataSet())
                                    {
                                        Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier)] = null;
                                        rqfvCompany.Enabled = false;
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();

                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                    }
                                }
                            }
                            else
                            {
                                varError_Number = objWS_ProductionPlanning.PP_MSupplier_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier,
                                                objLogin_Information.LoginLanguageID, 0,
                                                txtLegacyCode.Text.Trim(), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbNatureofBusiness.SelectedValue), Convert.ToInt32(hdfParentsupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentsupplierID.Value), chkIsgroupSupplier.Checked, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(cmbLanguage.SelectedValue), txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], out varSupplierCode, out varSupplierID);

                                if (varError_Number == 0)
                                {
                                    ViewState["TransactionNo"] = varSupplierCode;
                                    ViewState["SupplierID"] = varSupplierID;
                                    hdfCompanyID.Value = "";
                                    BL_Common.Error_Message.ShowConfirm((ViewState["PP_MSupplier_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString(), btnSave.ID, hdfSoftwareSubComponentID.ID);
                                    ViewState["ConfirmationPostBack"] = true;
                                    return;
                                    // Clear_Page_Control();
                                    // lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varSupplierCode.ToString();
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
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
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
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MSupplier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCodeID.Value), 0, "", txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, 0, 0, 0, 0, "", false, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MSupplier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCodeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCodeID.Value), 0, txtLegacyCode.Text.Trim(), txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbNatureofBusiness.SelectedValue), Convert.ToInt32(hdfParentsupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentsupplierID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToByte(cmbLanguage.SelectedValue), txtParticulars.Text.Trim(), false, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);

                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MSupplier_DataSet"] = Sql_MyDataSet;
                    Session["PP_MSupplier_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();

                    Set_Operation_Button();
                    set_Link_Button_Information();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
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
                //objWS_ProductionPlanning = new DentaSoft.WebRef_Admin.WS_ProductionPlanning();
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["PP_MSupplier_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows.Count;

                    int varDeletedSupplierID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows[pvarDataSet_RowCounter]["SupplierID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MSupplier_Delete(varDeletedSupplierID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_MSupplier_DataSet"] = Sql_MyDataSet;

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

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["PP_MSupplier_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
                Set_Operation_Button();
                set_Link_Button_Information();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MSupplier_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_MSupplier_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MSupplier].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                    Clear_Page_Control();
                    cmbNatureofBusiness.SelectedIndex = 1;

                    switch (objLogin_Information.LoginRoleTypeID)
                    {
                        case (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Company_User:

                            cmbLanguage.SelectedValue = objLogin_Information.LoginLanguageID.ToString();
                            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                            break;

                        case (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User:

                            cmbLanguage.SelectedValue = objLogin_Information.LoginLanguageID.ToString();
                            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();

                            break;

                        default:
                            break;
                    }

                    Set_Operation_Button();
                    set_Link_Button_Information();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        //protected void imgbtnSupplierAccountGroup_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtSupplierAccountGroup_TextChanged(sender, e);
        //}

        protected void imgbtnParentsupplierCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentsupplierCode_TextChanged(sender, e);
        }

        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanycode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompany);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
            }
        }

        protected void imgbtnCompany_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }

        protected void txtParentsupplierCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtParentsupplierCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentsupplierCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfParentsupplierID.Value = My_DataRow["ID"].ToString();
            txtParentsupplierCode.Text = My_DataRow["Code"].ToString();
            txtParentsupplierDescription.Text = My_DataRow["Description"].ToString();
            ViewState["Search_From_TextChange"] = true;
            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentsupplierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureofBusiness);
            }

        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                #region cases
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if ((txtCode.Text != "") && (txtDescription.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtParentsupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentsupplierID);
                                            varControlArrayList.Add(txtParentsupplierCode);
                                            varControlArrayList.Add(txtParentsupplierDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfParentsupplierID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNatureofBusiness);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentsupplierCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination:
                                    {
                                        //if (varSearchComponent[2].ToString() == txtSupplierAccountGroupCode.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfSupplierGroupAccountID);
                                        //    varControlArrayList.Add(txtSupplierAccountGroupCode);
                                        //    varControlArrayList.Add(txtSupplierAccountGroupDescription);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //    if (hdfSupplierGroupAccountID.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLegacyCode);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
                                        //    }
                                        //}

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanycode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanycode);
                                            varControlArrayList.Add(txtCompany);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParticulars);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                            }
                                        }
                                    }
                                    break;
                                #endregion
                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        //        protected void txtSupplierAccountGroup_TextChanged(object sender, EventArgs e)
        //        {            
        //            DataRow My_DataRow;
        ////            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, txtSupplierAccountGroupCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierAccountGroupCode.ID, out My_DataRow);
        //            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, txtSupplierAccountGroupCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierAccountGroupCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.FI_Acc_MSupplierGroupAccountDefination, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, "", txtSupplierAccountGroupCode.Text.Trim(), 0, false, false, true);
        //            ViewState["ImageButtonClicked"] = false;
        //            hdfSupplierGroupAccountID.Value = My_DataRow["ID"].ToString();
        //            txtSupplierAccountGroupCode.Text = My_DataRow["Code"].ToString();
        //            txtSupplierAccountGroupDescription.Text = My_DataRow["Description"].ToString();
        //            ViewState["Search_From_TextChange"] = true;
        //            if (My_DataRow["Description"].ToString() == "")
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierAccountGroupCode);
        //            }
        //            else
        //            {
        //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtLegacyCode);
        //            }
        //        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MSupplier, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}
