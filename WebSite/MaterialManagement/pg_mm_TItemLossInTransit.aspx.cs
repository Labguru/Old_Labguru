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
using CrystalDecisions.CrystalReports.Engine;


namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_TItemLossInTransit : System.Web.UI.Page
    {
        //*** Replace MM_tItemLossInTransitdetail With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_MM_tItemLossInTransitdetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
         WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdDocumentDetail_Edit = "Edit";
        const string pconst_grdDocumentDetail_Delete = "Delete";
        const string pconst_grdDocumentDetail_ItemLossInTransitDetailID = "ItemLossInTransitDetailID";
        const string pconst_grdDocumentDetail_ReferenceID = "ReferenceID";
        const string pconst_grdDocumentDetail_ItemLossInTransitID = "ItemLossInTransitID";
        const string pconst_grdDocumentDetail_RefDocSoftwaresubcomponentID = "RefDocSoftwaresubcomponentID";
        const string pconst_grdDocumentDetail_RefDocID = "RefDocID";
        const string pconst_grdDocumentDetail_RefDocReferenceID = "RefDocReferenceID";
        const string pconst_grdDocumentDetail_RefDocDetailID = "RefDocDetailID";
        const string pconst_grdDocumentDetail_ItemNatureID = "ItemNatureID";
        const string pconst_grdDocumentDetail_ItemID = "ItemID";
        const string pconst_grdDocumentDetail_ItemCode = "ItemCode";
        const string pconst_grdDocumentDetail_Item = "Item";
        const string pconst_grdDocumentDetail_ClassManagementID = "ClassManagementID";
        const string pconst_grdDocumentDetail_UOMID = "UOMID#";
        const string pconst_grdDocumentDetail_UOMCode = "UOMCode@";
        const string pconst_grdDocumentDetail_UOM = "UOM$";
        const string pconst_grdDocumentDetail_DecimalAllowed = "DecimalAllowed";
        const string pconst_grdDocumentDetail_StockStatusID = "StockStatusID";
        const string pconst_grdDocumentDetail_StockStatus = "StockStatus";
        const string pconst_grdDocumentDetail_StockTypeID = "StockTypeID";
        const string pconst_grdDocumentDetail_StockType = "StockType";
        const string pconst_grdDocumentDetail_StockSubTypeID = "StockSubTypeID";
        const string pconst_grdDocumentDetail_StockSubType = "StockSubType";
        const string pconst_grdDocumentDetail_RefDocUnits = "RefDocUnits";
        const string pconst_grdDocumentDetail_LostUnits = "LostUnits#";
        const string pconst_grdDocumentDetail_LostUnits_Not_Compulsory = "LostUnits";
        const string pconst_grdDocumentDetail_Cost = "Cost";
        const string pconst_grdDocumentDetail_Rate = "Rate";
        const string pconst_grdDocumentDetail_Amount = "Amount";
        const string pconst_grdDocumentDetail_Amount_Not_Compulsory = "Amount";
        const string pconst_grdDocumentDetail_SerialNo = "SerialNo";
        const string pconst_grdDocumentDetail_Remark = "Remark";
        const string pconst_grdDocumentDetail_Remark1 = "Remark1";
        const string pconst_grdDocumentDetail_Createdby = "Createdby";
        const string pconst_grdDocumentDetail_CreationDate = "CreationDate";
        const string pconst_grdDocumentDetail_ModifyBy = "ModifyBy";
        const string pconst_grdDocumentDetail_ModificationDate = "ModificationDate";

        const int pconst_grdDocumentDetail_ColIndex_Edit = 0;
        const int pconst_grdDocumentDetail_ColIndex_Delete = 1;
        const int pconst_grdDocumentDetail_ColIndex_SerialNo = 2;
        const int pconst_grdDocumentDetail_ColIndex_ItemLossInTransitDetailID = 3;
        const int pconst_grdDocumentDetail_ColIndex_ReferenceID = 4;
        const int pconst_grdDocumentDetail_ColIndex_ItemLossInTransitID = 5;
        const int pconst_grdDocumentDetail_ColIndex_RefDocSoftwaresubcomponentID = 6;
        const int pconst_grdDocumentDetail_ColIndex_RefDocID = 7;
        const int pconst_grdDocumentDetail_ColIndex_RefDocReferenceID = 8;
        const int pconst_grdDocumentDetail_ColIndex_RefDocDetailID = 9;

        const int pconst_grdDocumentDetail_ColIndex_ItemNatureID = 10;
        const int pconst_grdDocumentDetail_ColIndex_ItemNature = 11;
        const int pconst_grdDocumentDetail_ColIndex_ItemID = 12;
        const int pconst_grdDocumentDetail_ColIndex_ItemCode = 13;
        const int pconst_grdDocumentDetail_ColIndex_Item = 14;
        const int pconst_grdDocumentDetail_ColIndex_Item1 = 15;

        const int pconst_grdDocumentDetail_ColIndex_ClassManagementID = 16;
        const int pconst_grdDocumentDetail_ColIndex_UOMID = 17;
        const int pconst_grdDocumentDetail_ColIndex_UOMCode = 18;
        const int pconst_grdDocumentDetail_ColIndex_UOM = 19;
        const int pconst_grdDocumentDetail_ColIndex_DecimalAllowed = 20;
        const int pconst_grdDocumentDetail_ColIndex_StockTypeID = 21;
        const int pconst_grdDocumentDetail_ColIndex_StockType = 22;

        const int pconst_grdDocumentDetail_ColIndex_StockSubTypeID = 23;
        const int pconst_grdDocumentDetail_ColIndex_StockSubType = 24;
        const int pconst_grdDocumentDetail_ColIndex_StockStatusID = 25;
        const int pconst_grdDocumentDetail_ColIndex_StockStatus = 26;
        const int pconst_grdDocumentDetail_ColIndex_RefDocUnits = 27;
        const int pconst_grdDocumentDetail_ColIndex_LostUnits = 28;
        const int pconst_grdDocumentDetail_ColIndex_Cost = 29;
        const int pconst_grdDocumentDetail_ColIndex_Rate = 30;
        const int pconst_grdDocumentDetail_ColIndex_Amount = 31;
        const int pconst_grdDocumentDetail_ColIndex_Remark = 32;
        const int pconst_grdDocumentDetail_ColIndex_Remark1 = 33;
        const int pconst_grdDocumentDetail_ColIndex_Createdby = 34;
        const int pconst_grdDocumentDetail_ColIndex_CreationDate = 35;
        const int pconst_grdDocumentDetail_ColIndex_ModifyBy = 36;
        const int pconst_grdDocumentDetail_ColIndex_ModificationDate = 37;

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit) + ",'" + ViewState["ItemLossInTransitID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //    btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit) + ",'" + ViewState["ItemLossInTransitID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            byte varSituationID = (byte)BL_Common.Common.Enum_SituationID.None;
            if (Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Reverse)
            {
                varSituationID = (byte)BL_Common.Common.Enum_SituationID.Two;
            }
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit) + ",'" + ViewState["ItemLossInTransitID"].ToString() + "','" + ViewState["ModuleReferenceID"].ToString() + "',0,true," + varSituationID + ")", true);
        }


        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit), txtDocumentno, txtDocumentno.ID, imgbtnDocumentno.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
           // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode, txtWareHouseCode.ID, imgbtnWareHouseCode.ID, "", 0, "");

            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.OU_ItemLostInTransit_Reversal));
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "True", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtReversalNumber, txtReversalNumber.ID, imgbtnReversalNumber.ID, "", 0, "", Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WH_ItemLostInTransit_Reversal));
            }

            // By Vikram
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, txtNumberingSystem, txtNumberingSystem.ID, "NOBUTTON", "", 0, "", Convert.ToInt16(Request.QueryString["SSCID"]));
        }
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvNumberingSystem.ErrorMessage = (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDocumentno.ErrorMessage = (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvDocumentDate.ErrorMessage = (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                rqfvRefDocNumber.ErrorMessage = (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvOrganizationUnitID.ErrorMessage = (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvCompanyCode.ErrorMessage = (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvEntryDate.ErrorMessage = (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
                rqfvRefDocType.ErrorMessage = (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString();
                rqfvReversalDate.ErrorMessage = (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString();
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton_Top, true);
                Set_Navigate_Button();
               BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton_Top, (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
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
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_TItemLossInTransit_DataSet"] == null ? null : (Session["MM_TItemLossInTransit_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["MM_TItemLossInTransit_DataSet"] == null ? null : (Session["MM_TItemLossInTransit_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["MM_TItemLossInTransit_DataSet"] as DataSet);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                ViewState["ItemLossInTransitID"] = (Session["MM_TItemLossInTransit_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ItemLossInTransitID"].ToString();
                ViewState["ModuleReferenceID"] = (Session["MM_TItemLossInTransit_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();

                hdfCompanyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                txtCompanyCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["CompanyCode"].ToString();
                txtCompany.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Company"].ToString();

                ViewState["CompanyCode"] = txtCompanyCode.Text;

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;
                hdfCurrencyID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["CurrencyID"].ToString();

                hdfOrganizationUnitID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                ViewState["RecordToBeDeleted"] = false;
                hdfWarehouseID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["WarehouseID"].ToString();
                txtWareHouseCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["WarehouseCode"].ToString();
                txtWareHouse.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Warehouse"].ToString();

                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;

                ViewState["WarehouseCode"] = txtWareHouseCode.Text;

                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                {
                    lblOrganizationUnit.Font.Bold = false;
                    lblWareHouse.Font.Bold = true;
                    rqfvOrganizationUnitID.Enabled = false;
                }
                else if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                {
                    rqfvOrganizationUnitID.Enabled = true;
                    lblWareHouse.Font.Bold = false;
                    lblOrganizationUnit.Font.Bold = true;
                }

                if (hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                }
                else
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                }

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                    Set_Numbering_System_ViewState();
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                }
                cmbNumberingSystem.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["NumberingsystemID"].ToString();
                txtNumberingSystem.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Numberingsystem"].ToString();
                Set_Numbering_System_ViewState();

                ActivateRelatedButtons();
                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);
                txtReversalNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversalTransactionnumber"].ToString();

                if ((Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]) == DBNull.Value)
                {
                    txtReversalDate.Text = "";
                    Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);
                }
                else
                {
                    txtReversalDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]).ToShortDateString());
                    Set_Calendar_Property(txtReversalDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"]));
                }
                txtReversalRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversalRemark"].ToString();

                txtDocumentno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Transactionnumber"].ToString();
                txtDocumentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Transactiondate"]).ToShortDateString());
                Set_Calendar_Property(txtDocumentDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Transactiondate"]));

                txtReferanceentryno.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"].ToString();

                txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["EntryDate"]).ToShortDateString());
                Set_Calendar_Property(txtEntryDate, Convert.ToDateTime(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["EntryDate"]));

                cmbAdjustmentType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["AdjustmentTypeID"].ToString();

                cmbRefDocType.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocSoftwaresubcomponentID"].ToString();
                hdfRefDocID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocID"].ToString();
                hdfRefDocReferenceID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"].ToString();
                txtRefDocNumber.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocNo"].ToString();

                if (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocDate"] == DBNull.Value)
                {
                    txtRefDocDate.Text = "";
                }
                else
                {
                    txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((Sql_MyDataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocDate"]).ToShortDateString());
                }
                Open_Search_Component_Window_based_ON_Reference_Doc();

                ViewState["RefDocNo"] = txtRefDocNumber.Text;

                if (Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitID"].ToString()) != 0)
                {
                    txtShippingPointCode.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnitCode"].ToString();
                    txtShippingPoint.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ShippingOrganizationUnit"].ToString();
                }
                else
                {
                    txtShippingPointCode.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ShippingWarehouseCode"].ToString();
                    txtShippingPoint.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ShippingWarehouse"].ToString();
                }

                if (Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitID"].ToString()) != 0)
                {
                    txtReceivingpointCode.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnitCode"].ToString();
                    txtReceivingpoint.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReceivingOrganizationUnit"].ToString();
                }
                else
                {
                    txtReceivingpointCode.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReceivingWarehouseCode"].ToString();
                    txtReceivingpoint.Text = (Sql_MyDataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReceivingWarehouse"].ToString();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                txtRemark.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Remark"].ToString();
                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ItemLossInTransitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), false, false);
                Reversal_Information_Related();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] = null;

                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblAuthorizedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["AuthorizedBy"].ToString();
                lblAuthorizationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["AuthorizationDate"].ToString());
                lblReversedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversedBy"].ToString();
                lblReversedDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversedDate"].ToString());

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count.ToString());
                txtRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord_Top.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count.ToString());

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TItemLossInTransit_DocumentDetail_DataSet"];
            DateTime varEffectiveFrom;
            DateTime varEffectiveTo;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                varEffectiveFrom = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text));
                varEffectiveTo = Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime((cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text));// == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)

                if (BL_Common.Form_Common_Method.TransactionDate_Validation(Session, ajxmngr, lblDocumentDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDocumentDate.Text)), objLogin_Information.NullDate, Convert.ToInt32(cmbNumberingSystem.SelectedValue), varEffectiveFrom, varEffectiveTo) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblEntryDate, lblDocumentDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text)), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDocumentDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdDocumentDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if ((Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    if (BL_Common.Form_Common_Method.EntryDate_Validation_New(Session, ajxmngr, lblReversalDate, lblDocumentDate, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text)), objLogin_Information.NullDate, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDocumentDate.Text))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    int varReturnValue = 0;
                    varReturnValue = objWS_MaterialManagement.MM_TItemLossInTransit_SavingValidations(Convert.ToInt32(ViewState["ItemLossInTransitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), objLogin_Information.LoginFinancialYearID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)) ? Convert.ToByte(hdfCurrencyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCurrencyID.Value) : Convert.ToByte( objLogin_Information.LocalCurrencyID), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToDateTime(txtRefDocDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text))), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDocumentDate.Text)), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                    switch (varReturnValue)
                    {
                        case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix:
                            {
                                ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                    }
                }


                if (Convert.ToByte(cmbStatus.SelectedValue) != (byte)BL_Common.Common.Enum_Common_Status.Canceled)
                {
                    if (grdDocumentDetail.Items.Count <= 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[0], pconst_grdDocumentDetail_ItemCode, pconst_grdDocumentDetail_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDocumentDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (Session["MM_TItemLossInTransit_DataSet"] as DataSet);
                        if (
                            (Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue) != Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocSoftwareSubComponentID"]))
                            || (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocID"]) || Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value) != Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[(int)ViewState["DataSet_RowCounter"]]["RefDocReferenceID"])))
                        {
                            ViewState["RecordToBeDeleted"] = true;
                        }
                        else
                        {
                            ViewState["RecordToBeDeleted"] = false;
                        }
                    }


                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count; i++)
                    {
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdDocumentDetail_LostUnits_Not_Compulsory]) == 0)
                        {
                            ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, i, pconst_grdDocumentDetail_LostUnits, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    // validation always.................END

                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))))
                    {

                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                        int varReturnValue = 0;
                        varReturnValue = objWS_MaterialManagement.MM_TItemLossInTransit_SavingValidations(Convert.ToInt32(ViewState["ItemLossInTransitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), objLogin_Information.LoginFinancialYearID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)) ? Convert.ToByte(hdfCurrencyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCurrencyID.Value) :Convert.ToByte( objLogin_Information.LocalCurrencyID), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), Convert.ToDateTime(txtRefDocDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRefDocDate.Text))), Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDocumentDate.Text)), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Organization_Unit]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Warehouse]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Warehouse_Company_Unmapped_Or_Locked]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                                {
                                    ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                                {
                                    ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDate);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                                {
                                    ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocDate);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }

                        // >> Saving Validations for grid

                        objWS_Common = new WS_DentaSoft.WS_Common();

                        byte varValue = 0;
                        int varOutputRowCounter = 0;
                        decimal varMaximumRate = 0;
                        decimal varMinimumRate = 0;
                        varValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail], true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDocumentDate.Text)), (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User)) ? Convert.ToByte(hdfCurrencyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCurrencyID.Value) :Convert.ToByte( objLogin_Information.LocalCurrencyID), objLogin_Information.LoginReferenceID, 0, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, 0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);
                        switch (varValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Item]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_ItemCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_Item, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Invalid_UserRights_For_Item]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_ItemCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_Item, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ItemLocked]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_ItemCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_Item, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Unit_Of_Measure]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_UOMCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_UOM, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UOM_NotConvertible]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_UOMCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_UOM, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                                {
                                    ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_ItemCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_Item, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree:
                                {
                                    ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varOutputRowCounter, pconst_grdDocumentDetail_LostUnits, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                        }


                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Saving_Validation_For_Multilanguage

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_For_Multilanguage()
        {
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet);
            if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Material_Management), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit), Convert.ToInt32(ViewState["ContractID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] = SQL_MyDataSet_MultiLanguage_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(byte varSituationID, int varItemLossInTransitID, int varReferenceID, bool varFromPageLoad, bool varFromGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDocumentDetail);
                    Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_TItemLossInTransit_DocumentDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varItemLossInTransitID == 0 && varFromGetDetail == false)
                {
                    (Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["MM_TItemLossInTransit_DocumentDetail_DataSet_Original"] = (Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //  Grid New Code
                    //*** Screen wise changes for parameter

                    SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_TItemLossInTransit_Search_Detail_Information(
                        Convert.ToInt16(Request.QueryString["SSCID"]), 0, varItemLossInTransitID, varReferenceID,
                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                        Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), varSituationID);

                    Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["MM_TItemLossInTransit_DocumentDetail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

                    // to set serial number
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[0], pconst_grdDocumentDetail_Edit, pconst_grdDocumentDetail_Delete, pconst_grdDocumentDetail_SerialNo);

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

        private void Set_Grid_Value_From_DataSet(byte varSituationID, int varItemLossInTransitID, int varReferenceID, bool varFromPageLoad, bool varFromGetDetail)
        {
            try
            {
                if (Search_Detail_Information(varSituationID, varItemLossInTransitID, varReferenceID, varFromPageLoad, varFromGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdDocumentDetail);
                    grdDocumentDetail.DataSource = (DataSet)Session["MM_TItemLossInTransit_DocumentDetail_DataSet"];
                    grdDocumentDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                Sql_MyDataSet = (Session["MM_TItemLossInTransit_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Transactionnumber"] = txtDocumentno.Text.Trim();
                }

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["CompanyCode"] = txtCompanyCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Company"] = txtCompany.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["WarehouseID"] = Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["WarehouseCode"] = txtWareHouseCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Warehouse"] = txtWareHouse.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["NumberingsystemID"] = Convert.ToInt32(cmbNumberingSystem.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Numberingsystem"] = txtNumberingSystem.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Transactiondate"] = txtDocumentDate.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReferenceEntryNumber"] = txtReferanceentryno.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["EntryDate"] = txtEntryDate.Text;

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversalTransactionNumber"] = txtReversalNumber.Text.Trim();
                if (txtReversalDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversalTransactionDate"] = txtReversalDate.Text;
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["ReversalRemark"] = txtReversalRemark.Text.Trim();

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocSoftwaresubcomponentID"] = Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocID"] = Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocReferenceID"] = Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocNo"] = txtRefDocNumber.Text;
                if (txtRefDocDate.Text == "")
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocDate"] = System.DBNull.Value;
                }
                else
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["RefDocDate"] = txtRefDocDate.Text;
                }


                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["AdjustmentTypeID"] = Convert.ToInt32(cmbAdjustmentType.SelectedValue);

                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[pvarDataSet_RowCounter]["Remark"] = txtRemark.Text.Trim();
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["MM_TItemLossInTransit_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["ItemLossInTransitID"] = 0;
                ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;

                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystem.Text = "";
                cmbNumberingSystem.Enabled = true;
                ViewState["RecordToBeDeleted"] = false;
                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    hdfOUCalendarStartingDate.Value = "";
                }

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                {
                    hdfWarehouseID.Value = "";
                    txtWareHouseCode.Text = "";
                    txtWareHouse.Text = "";
                    txtWareHouseCode.ReadOnly = false;
                    imgbtnWareHouseCode.Enabled = true;
                    hdfWarehouseCalendarStartingDate.Value = "";
                }

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                {
                    hdfCompanyID.Value = "";
                    txtCompanyCode.Text = "";
                    txtCompany.Text = "";
                    hdfCurrencyID.Value = "";
                    txtCompanyCode.ReadOnly = false;
                    imgbtnCompanyCode.Enabled = true;
                    cmbNumberingSystem.Items.Clear();
                    lblWareHouse.Font.Bold = true;
                    lblOrganizationUnit.Font.Bold = false;
                    rqfvOrganizationUnitID.Enabled = false;
                }

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {
                    lblWareHouse.Font.Bold = false;
                    lblOrganizationUnit.Font.Bold = true;
                    rqfvOrganizationUnitID.Enabled = true;
                }

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    lblWareHouse.Font.Bold = false;
                    lblOrganizationUnit.Font.Bold = false;
                    rqfvOrganizationUnitID.Enabled = true;

                    cmbNumberingSystem.Items.Clear();
                }
                cmbNumberingSystem.Enabled = true;
                cmbNumberingSystem.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtNumberingSystem.Text = "";

                lblDocumentNo.Font.Bold = true;
                lblDocumentNo.Font.Italic = true;
                rqfvDocumentno.Enabled = true;
                ViewState["AutomaticNumberingSystem"] = false;

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtDocumentno.Text = "";
                txtDocumentDate.Text = "";
                txtReferanceentryno.Text = "";
                txtEntryDate.Text = "";

                cmbAdjustmentType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtReceivingpoint.Text = "";
                txtShippingPoint.Text = "";
                txtShippingPointCode.Text = "";
                txtReceivingpointCode.Text = "";

                txtRemark.Text = "";

                txtRefDocNumber.Text = "";
                txtRefDocDate.Text = "";

                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblAuthorizedBy.Text = "";
                lblAuthorizationDate.Text = "";
                lblReversedBy.Text = "";
                lblReversedDate.Text = "";

                lblRecord_Top.Text = "";
                txtRecord_Top.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                //if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                //{
                //    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
                //    {
                //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //        {
                //            cmbNumberingSystem.SelectedValue = ViewState["NumberingSystem_Default"].ToString();
                //            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //            Set_Numbering_System_ViewState();
                //        }
                //        else
                //        {
                //            hdfEffectiveFrom.Value = "";
                //            hdfEffectiveTo.Value = "";
                //            ViewState["AutomaticNumberingSystem"] = false;
                //            lblDocumentNo.Font.Bold = true;
                //            lblDocumentNo.Font.Italic = true;
                //            rqfvDocumentno.Enabled = true;
                //            cmbNumberingSystem.Items.Clear();
                //            txtNumberingSystem.Text = "";
                //        }
                //    }
                //    Set_Default_Values_In_Control(true);
                //}

                Set_Calendar_Property(txtDocumentDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEntryDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtReversalDate, objLogin_Information.ServerDate);

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Values_In_Control(true);
                }

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU))
                    {
                        txtWareHouseCode.ReadOnly = true;
                        imgbtnWareHouseCode.Enabled = false;
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit))
                    {
                        txtOrganizationUnitCode.ReadOnly = true;
                        imgbtnOrganizationUnit.Enabled = false;
                    }
                }

                Set_Adjustment_Type_Items();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] = null;

                Set_Focus_To_Next_Control(txtCompanyCode);

                ViewState["ScreenInEditMode"] = false;
                txtReversalDate.Text = "";
                txtReversalNumber.Text = "";
                txtReversalRemark.Text = "";
                Reversal_Information_Related();
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["StatusID"] = 0;
                Session["MM_TItemLossInTransit_DataAdapter"] = null;
                Session["MM_TItemLossInTransit_DataSet"] = null;
                ActivateRelatedButtons();
                Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ItemLossInTransitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), false, false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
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

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAdjustmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_adjustmenttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]), (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]), objLogin_Information.LoginLanguageID, false);

        }

        protected void dsItemNature_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsItemNature, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Itemtype);
        }

        protected void dsStockSubType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockSubType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype_stocksubtype_mapping, objLogin_Information.LoginLanguageID, Convert.ToByte(BL_Common.Common.Enum_StockTpe.Valueated_Stock), false, true);
        }

        protected void dsStockType_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stocktype);
        }

        protected void dsStockStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsStockStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockstatus, objLogin_Information.LoginLanguageID, false, false);
        }


        #endregion

        private void Reversal_Information_Related()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                if (cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Reverse)))
                {
                    pnlReverseInformation.Enabled = true;
                    lblReversalDate.Font.Bold = true;
                    rqfvReversalDate.Enabled = true;
                }
                else
                {
                    pnlReverseInformation.Enabled = false;
                    lblReversalDate.Font.Bold = false;
                    rqfvReversalDate.Enabled = false;
                }
            }
            else
            {
                pnlReverseInformation.Enabled = true;
                lblReversalDate.Font.Bold = false;
                rqfvReversalDate.Enabled = false;
            }
        }

        #region SetLoginOrgUnitWarehouseDetail

        protected void SetLoginOrgUnitWarehouseDetail(bool varSearchNumberingSystem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU))
                {
                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;
                }
                else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit))
                {
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                }
                //if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                //{
                //    if (varSearchNumberingSystem == true)
                //    {
                //        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TDirectSaleReturn, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                //        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //        {
                //            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                //            Set_Numbering_System_ViewState();
                //        }
                //        else
                //        {
                //            cmbNumberingSystem.Items.Clear();
                //            txtNumberingSystem.Text = "";
                //        }
                //    }
                //}

                Set_Focus_To_Next_Control(txtCompanyCode);
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();

                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;
                //$$$$rqfvWarehouseCode.Enabled = false;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    if (varSearchNumberingSystem == true)
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                            Set_Numbering_System_ViewState();
                        }
                        else
                        {
                            cmbNumberingSystem.Items.Clear();
                            txtNumberingSystem.Text = "";
                        }
                    }
                    //DataRow My_DataRow;
                    if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                    {
                        //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, true, txtSalesOrganizationCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, "", false, true, BL_Common.Common.Enum_SituationID.None);

                        //hdfSalesOrganizationID.Value = My_DataRow["ID"].ToString();
                        //txtSalesOrganizationCode.Text = My_DataRow["Code"].ToString();
                        //txtSalesOrganization.Text = My_DataRow["Description"].ToString();
                        //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtSalesOrganizationCode.ID, txtOrganizationUnitCode.ID, true);

                        //hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
                        //txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
                        //txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
                        //BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtDistributionChannelCode.ID, txtOrganizationUnitCode.ID, true);

                        hdfWarehouseID.Value = "";
                        txtWareHouseCode.Text = "";
                        txtWareHouse.Text = "";
                        hdfWarehouseCalendarStartingDate.Value = "";
                        ViewState["SockIsManagedInSubDivision"] = false;
                        txtWareHouseCode.ReadOnly = true;
                        imgbtnWareHouseCode.Enabled = false;
                        //$$$$rqfvWarehouseCode.Enabled = false;
                        BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, txtWareHouseCode.ID, txtOrganizationUnitCode.ID, true);

                    }
                    BL_Common.Form_Common_Method.AjaxRequest_Setting_Test(ajxmngr, grdDocumentDetail.ID, txtOrganizationUnitCode.ID, true);

                }
                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
               // txtWareHouseCode.Text = objLogin_Information.LoginWarehouseCode;
               // txtWareHouse.Text = objLogin_Information.LoginWarehouse;
                hdfWarehouseID.Value = objLogin_Information.LoginWarehouseID.ToString();
               // hdfWarehouseCalendarStartingDate.Value = objLogin_Information.LoginWHCalenderStartingDate.ToString();

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                //$$$$rqfvOrganizationUnitCode.Enabled = false;

                if (hdfWarehouseID.Value != "" && hdfWarehouseID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                    rqfvOrganizationUnitID.Enabled = false;
                    lblOrganizationUnit.Font.Bold = false;
                    lblWareHouse.Font.Bold = true;
                }
                else
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    rqfvOrganizationUnitID.Enabled = true;
                    lblOrganizationUnit.Font.Bold = false;
                    lblWareHouse.Font.Bold = false;
                }

                if (varSearchNumberingSystem == true)
                {
                    if (hdfCompanyID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType && hdfCompanyID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                        if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                            Set_Numbering_System_ViewState();
                        }
                        else
                        {
                            cmbNumberingSystem.Items.Clear();
                            txtNumberingSystem.Text = "";
                        }
                    }
                }
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;

                Set_Focus_To_Next_Control(txtCompanyCode);
            }
            //else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Sales_Organization_User))
            //{
            //    hdfSalesOrganizationID.Value = objLogin_Information.LoginSalesOrganizationID.ToString();
            //    txtSalesOrganizationCode.Text = objLogin_Information.LoginSalesOrganizationCode;
            //    txtSalesOrganization.Text = objLogin_Information.LoginSalesOrganization;

            //    DataRow My_DataRow;
            //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, true, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSalesOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalesOrganizationCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSalesOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            //    hdfDistributionChannelID.Value = My_DataRow["DistributionChannelID"].ToString();
            //    txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
            //    txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();

            //    txtSalesOrganizationCode.ReadOnly = false;
            //    imgbtnSalesOrganization.Enabled = false;
            //}
            else
            {
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
                hdfCompanyID.Value = "";

                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                hdfOUCalendarStartingDate.Value = "";

                txtWareHouseCode.Text = "";
                txtWareHouse.Text = "";
                hdfWarehouseID.Value = "";
                hdfWarehouseCalendarStartingDate.Value = "";
                txtCompanyCode.ReadOnly = false;
                imgbtnCompanyCode.Enabled = true;
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                txtWareHouseCode.ReadOnly = false;
                imgbtnWareHouseCode.Enabled = true;

                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

                Set_Focus_To_Next_Control(txtCompanyCode);
            }
        }

        #endregion

        protected void Set_Default_Values_In_Control(bool varSearchNumberingSystem)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtDocumentDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
            txtEntryDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

            Set_Calendar_Property(txtDocumentDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
            Set_Calendar_Property(txtEntryDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            cmbAdjustmentType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_adjustmenttype);
            cmbRefDocType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]), BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);

            SetLoginOrgUnitWarehouseDetail(varSearchNumberingSystem);
        }



        protected void Set_Page_Loginwise()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
            {
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ViewState["NumberingSystem_Default"] = cmbNumberingSystem.SelectedValue;
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        hdfEffectiveFrom.Value = "";
                        hdfEffectiveTo.Value = "";
                        ViewState["AutomaticNumberingSystem"] = false;
                        lblDocumentNo.Font.Bold = true;
                        lblDocumentNo.Font.Italic = true;
                        rqfvDocumentno.Enabled = true;
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }

                }
                else
                {
                    hdfEffectiveFrom.Value = "";
                    hdfEffectiveTo.Value = "";
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblDocumentNo.Font.Bold = true;
                    lblDocumentNo.Font.Italic = true;
                    rqfvDocumentno.Enabled = true;
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
            }

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                txtCompanyCode.Text = objLogin_Information.LoginCompanyCode;
                txtCompany.Text = objLogin_Information.LoginCompany;

                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();

                lblOrganizationUnit.Font.Bold = true;
                lblWareHouse.Font.Bold = false;

                txtCompanyCode.ReadOnly = true;
                imgbtnCompanyCode.Enabled = false;

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                rqfvOrganizationUnitID.Enabled = true;

                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ViewState["NumberingSystem_Default"] = cmbNumberingSystem.SelectedValue;
                        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                        Set_Numbering_System_ViewState();
                    }
                    else
                    {
                        hdfEffectiveFrom.Value = "";
                        hdfEffectiveTo.Value = "";
                        ViewState["AutomaticNumberingSystem"] = false;
                        lblDocumentNo.Font.Bold = true;
                        lblDocumentNo.Font.Italic = true;
                        rqfvDocumentno.Enabled = true;
                        cmbNumberingSystem.Items.Clear();
                        txtNumberingSystem.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                    }

                }
                else
                {
                    hdfEffectiveFrom.Value = "";
                    hdfEffectiveTo.Value = "";
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblDocumentNo.Font.Bold = true;
                    lblDocumentNo.Font.Italic = true;
                    rqfvDocumentno.Enabled = true;
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }

            }
            else if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Warehouse_User))
            {
                hdfWarehouseID.Value = objLogin_Information.LoginWarehouseID.ToString();
                //txtWareHouseCode.Text = objLogin_Information.LoginWarehouseCode;
               // txtWareHouse.Text = objLogin_Information.LoginWarehouse;

                lblOrganizationUnit.Font.Bold = false;
                lblWareHouse.Font.Bold = true;

                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;

                rqfvOrganizationUnitID.Enabled = true;
                txtWareHouseCode.ReadOnly = true;
                imgbtnWareHouseCode.Enabled = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);

                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompany.Text = "";

                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";

                hdfEffectiveFrom.Value = "";
                hdfEffectiveTo.Value = "";
                ViewState["AutomaticNumberingSystem"] = false;
                lblDocumentNo.Font.Bold = true;
                lblDocumentNo.Font.Italic = true;
                rqfvDocumentno.Enabled = true;
            }

        }

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out  string varItemLossInTransitTransactionNumber, out int varItemLossInTransitTransactionID)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            int varError_Number = 0;
            varItemLossInTransitTransactionID = 0;
            varItemLossInTransitTransactionNumber = "";

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_MaterialManagement.MM_TItemLossInTransit_Insert(Convert.ToByte(cmbStatus.SelectedValue),
                         Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                         Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                         Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit,
                         Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                         txtDocumentno.Text.Trim(),
                         Convert.ToDateTime(txtDocumentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDocumentDate.Text))),
                         txtReferanceentryno.Text.Trim(),
                         Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                         txtReversalNumber.Text.Trim(), objLogin_Information.NullDate,
                         Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                         Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                         Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                         Convert.ToByte(cmbAdjustmentType.SelectedValue), objLogin_Information.NullDate, 0, 0, txtRemark.Text.Trim(), "",
                         (bool)ViewState["AutomaticNumberingSystem"],
                         varFromAuthorized, (Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet),
                         ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet).Copy()),
                         out varItemLossInTransitTransactionNumber);



                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();

                    }
                    if (varFromAmendment == false)
                    {
                        ViewState["FromAuthorized"] = varFromAuthorized;
                        ViewState["ItemLossInTransitNo"] = varItemLossInTransitTransactionNumber;
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Additional_Info]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_Save"] = true;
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
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                varError_Number = objWS_MaterialManagement.MM_TItemLossInTransit_Update(
                         Convert.ToInt32(ViewState["ItemLossInTransitID"]),
                         Convert.ToInt32(ViewState["ModuleReferenceID"]),
                         txtDocumentno.Text.Trim(),
                         Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDocumentDate.Text)),
                         txtReferanceentryno.Text.Trim(),
                         Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                         Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                         Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                         Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                         Convert.ToByte(cmbAdjustmentType.SelectedValue), objLogin_Information.NullDate, 0, 0,
                         txtRemark.Text.Trim(),
                         (bool)ViewState["AutomaticNumberingSystem"],
                         Convert.ToBoolean(ViewState["RecordToBeDeleted"]),
                         varFromAuthorized,
                         (Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet),
                          ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet).Copy()));


                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();
                    }
                    if (Update_Into_DataSet() == true)
                    {
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();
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

                }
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

        #region Cancel_Record

        protected void Cancel_Record()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit), Convert.ToInt32(ViewState["ItemLossInTransitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                Set_Operation_Button();
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Focus_On_Control
        protected void Set_Focus_To_Next_Control(object sender)
        {
            if (sender == txtCompanyCode)
            {
                if (txtCompanyCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                }
                else if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }

                else if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtDocumentno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                }
                else if (txtDocumentDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }

            }
            else if (sender == cmbNumberingSystem)
            {
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || cmbNumberingSystem.SelectedValue == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                }
                else if (txtOrganizationUnitCode.Text == "" && txtOrganizationUnitCode.ReadOnly == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtDocumentno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                }
                else if (txtDocumentDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }
            else if (sender == txtOrganizationUnitCode)
            {
                if (txtOrganizationUnitCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtDocumentno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                }
                else if (txtDocumentDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }

                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }

            }
            else if (sender == txtWareHouseCode)
            {
                if (txtWareHouseCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }
                else if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false && txtDocumentno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                }
                else if (txtDocumentDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentDate);
                }
                else if (cmbStatus.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                }

                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }

            }
            else if (sender == txtDocumentno)
            {
                if (txtDocumentno.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                }
                else if (txtDocumentDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentDate);
                }
                else if (txtEntryDate.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEntryDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRemark);
                }
            }

            else if (sender == cmbRefDocType)
            {
                if (cmbRefDocType.SelectedValue == "" || cmbRefDocType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                }
                else if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }
            else if (sender == txtRefDocNumber)
            {
                if (txtRefDocNumber.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                }
            }

        }
        #endregion



        #region Reference_Document_Related_Coding

        protected void cmbRefDocType_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            //   cmbAdjustmentType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

            if (grdDocumentDetail.Items.Count > 0 || grdDocumentDetail.MasterTableView.IsItemInserted == true)
            {
                BL_Common.Error_Message.ShowConfirm((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack"] = true;
                ViewState["ConfirmationFrom_Organization_Unit"] = false;
                ViewState["ConfirmationFrom_Warehouse"] = false;
                ViewState["ConfirmationFrom_Reference_Document"] = true;
                ViewState["ConfirmationFrom_Company"] = false;

                return;
            }

            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;
            ViewState["RefDocNo"] = txtRefDocNumber.Text;
            ViewState["RefDocID"] = hdfRefDocID.Value;
            ViewState["RefDocReferenceID"] = hdfRefDocReferenceID.Value;
            ViewState["RefDocDate"] = txtRefDocDate.Text;

            Open_Search_Component_Window_based_ON_Reference_Doc();

            if (cmbRefDocType.SelectedValue == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote).ToString())
            {
                cmbAdjustmentType.SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_sd_adjustmenttype.Replacement).ToString();
            }
            Set_Adjustment_Type_Items();

            hdfRefDocID.Value = "";
            hdfRefDocReferenceID.Value = "";
            txtRefDocNumber.Text = "";
            txtRefDocDate.Text = "";
            txtShippingPoint.Text = "";
            txtReceivingpoint.Text = "";


            if (Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] != null)
            {
                (Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Clear();
                grdDocumentDetail.Rebind();
            }
            Set_Focus_To_Next_Control(cmbRefDocType);
        }

        protected void Open_Search_Component_Window_based_ON_Reference_Doc()
        {
            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU))
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote))
                {
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNo.ID, "", 0, "");
                }
            }
            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit))
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote))
                {
                   // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, txtRefDocNumber, txtRefDocNumber.ID, imgbtnRefDocNo.ID, "", 0, "");
                }
            }
        }

        protected void Set_Adjustment_Type_Items()
        {
            foreach (RadComboBoxItem itm in cmbAdjustmentType.Items)
            {
                if (itm.Value == Convert.ToByte(BL_Common.Common.Enum_Auto_sd_adjustmenttype.Credit_Note).ToString())
                {
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote))
                    {
                        itm.Visible = false;
                    }
                    else
                    {
                        itm.Visible = true;
                    }
                }
            }
        }
        protected void txtRefDocNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
            {
                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0 && Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
                {
                    txtRefDocNumber.Text = "";
                    ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    if ((Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count > 0)
                    {
                        BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                        ViewState["ConfirmationPostBack_RefDocNo"] = true;
                        return;
                    }
                    else
                    {
                        DataRow My_DataRow = null;
                        if (Convert.ToInt16(cmbRefDocType.SelectedValue) ==Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip))
                        {
                            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TPackSlip, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                        }
                        else
                        {
                            if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU))
                            {
                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_OU, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                            }
                            else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit))
                            {
                                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote_Warehouse, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, objLogin_Information.LoginReferenceID, BL_Common.Common.Enum_Common_Status.Authorize, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.None);
                            }
                        }

                        ViewState["ImageButtonClicked"] = false;
                        txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                        hdfRefDocID.Value = My_DataRow["ID"].ToString();
                        hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();

                        ViewState["RefDocNo"] = txtRefDocNumber.Text;
                        if (My_DataRow["TransactionNumber"].ToString() != "")
                        {
                            txtRefDocDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime((My_DataRow["TransactionDate"])).ToShortDateString());
                        }
                        else
                        {
                            txtRefDocDate.Text = "";
                        }


                        Set_Focus_To_Next_Control(txtRefDocNumber);
                    }
                }
            }
            else
            {
                txtRefDocNumber.Text = "";
                ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        #endregion

        #region Activate_Related_Buttons

        private void ActivateRelatedButtons()
        {
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                lnkbtnUploadDocument.Enabled = true;
                lnkbtnUploadDocument.Attributes.Add("OnClick", "Open_ScanDocument('" + Convert.ToInt32(ViewState["ItemLossInTransitID"]) + "','" + Convert.ToInt32(ViewState["ModuleReferenceID"]) + "'," + (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit + "," + 0 + ")");
            }
            else
            {
                lnkbtnUploadDocument.Enabled = false;
                lnkbtnUploadDocument.Attributes.Remove("OnClick");
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent

                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU);
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit))
                    {
                        SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit);
                    }

                    //SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information((BL_Common.Common.Enum_SoftwareSubComponent)Convert.ToInt16(Request.QueryString["SSCID"]));
                    Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                   // // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmItemLossInTransit);

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, hlnkHelp);
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    Set_Adjustment_Type_Items();
                    //Set_Page_Loginwise();
                    Set_Default_Values_In_Control(true);
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ItemLossInTransitID"] = 0;
                    ViewState["ModuleReferenceID"] = objLogin_Information.LoginReferenceID;
                    ViewState["RecordToBeDeleted"] = false;


                    Set_Grid_Value_From_DataSet(0, Convert.ToInt32(ViewState["ItemLossInTransitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), true, false);
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ActivateRelatedButtons();
                    Set_Operation_Button();
                    Reversal_Information_Related();
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdDocumentDetail.Columns[pconst_grdDocumentDetail_ColIndex_Remark1].Visible = true;
                        grdDocumentDetail.Columns[pconst_grdDocumentDetail_ColIndex_Item1].Visible = true;
                    }
                    else
                    {
                        grdDocumentDetail.Columns[pconst_grdDocumentDetail_ColIndex_Remark1].Visible = false;
                        grdDocumentDetail.Columns[pconst_grdDocumentDetail_ColIndex_Item1].Visible = false;
                    }

                    Open_Search_Component_Window_based_ON_Reference_Doc();
                    Set_Focus_To_Next_Control(txtCompanyCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    if (Request["TransactionNumber"] != null)
                    {
                        ViewState["Search_From_TextChange"] = true;
                        txtDocumentno.Text = Request["TransactionNumber"].ToString();
                        btnSearch_Click(sender, e);
                    }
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


        #region Reverse_Record
        protected void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            Reversal_Information_Related();
        }
        protected void Reverse_Record(object sender)
        {
            string varOutputReversalTransactionNumber = "";
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, (short)BL_Common.Common.Enum_SoftwareSubComponent.OU_ItemLostInTransit_Reversal, 0, Convert.ToInt32(ViewState["ItemLossInTransitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet)));
            }
            else
            {
                varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session, 0, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, (short)BL_Common.Common.Enum_SoftwareSubComponent.WH_ItemLostInTransit_Reversal, 0, Convert.ToInt32(ViewState["ItemLossInTransitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), "", Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet)));
            }
            //varError_Number = BL_Common.Form_Common_Method.Update_Record_Status_Reverse(Session,0, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TItemLossInTransit_Reversal, 0, Convert.ToInt32(ViewState["ItemLossInTransitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, 0, "", Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))), txtReversalRemark.Text.Trim(), true, out varOutputReversalTransactionNumber, null, ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit)] as DataSet)));

            if (varError_Number == 0)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedSuccessfully_WithTransaction]["Description"].ToString() + " " + varOutputReversalTransactionNumber;
                cmbStatus.SelectedValue = (Convert.ToByte((BL_Common.Common.Enum_Common_Status.Reverse))).ToString();
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                txtReversalNumber.Text = varOutputReversalTransactionNumber;

                ((DataSet)Session["MM_TItemLossInTransit_DataSet"]).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                ((DataSet)Session["MM_TItemLossInTransit_DataSet"]).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionNumber"] = txtReversalNumber.Text.Trim();
                ((DataSet)Session["MM_TItemLossInTransit_DataSet"]).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalTransactionDate"] = txtReversalDate.Text;
                ((DataSet)Session["MM_TItemLossInTransit_DataSet"]).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows[(int)ViewState["DataSet_RowCounter"]]["ReversalRemark"] = txtReversalRemark.Text.Trim();
                Set_Control_Value_From_DataSet();
                Set_Operation_Button();
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_Exceed_InvoiceNo)
            {
                ajxmngr.Alert(lblReversalNumber.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Exceed_InvoiceNo]["Description"].ToString());
            }
            else if (varError_Number == BL_Common.Common.Const_DataSet_Table_No_NumberingSystem_For_Selected_TranDate)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumbSysNotAvailable_Reversal]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }

            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReversedFailed]["Description"].ToString());
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
        }

        #endregion


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            //if (Page.IsValid)
            //{
            //    try
            //    {
            //        if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //        {
            //            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //            {
            //                objWS_Report = new WS_DentaSoft.WS_Reports();

            //                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //                ReportDocument myReportDocument = new ReportDocument();

            //                switch (Convert.ToInt16(cmbReport.SelectedValue))
            //                {
            //                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeEarning:
            //                        {
            //                        }
            //                        break;
            //                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeDeduction:
            //                        {
            //                        }
            //                        break;
            //                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeAttendance:
            //                        {
            //                        }
            //                        break;
            //                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeePaySlip:
            //                        {
            //                        }
            //                        break;
            //                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_EmployeeLeaveStatement:
            //                        {
            //                        }
            //                        break;
            //                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_HR_DocumentExpiry:
            //                        {
            //                        }
            //                        break;
            //                }
            //            }
            //        }
            //    }
            //    catch
            //    {
            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
            //    }
            //}

            objWS_Report = new WS_DentaSoft.WS_Reports();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_mm_TItemLossInTransit.rpt"));
            if (objWS_Report.Item_Loss_In_Transit(Session, this, myReportDocument, Convert.ToInt16(Request.QueryString["SSCID"]), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(ViewState["ItemLossInTransitID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemLossInTransitID"]), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(ViewState["ModuleReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ModuleReferenceID"])) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                        int varError_Number = 0;
                        string varTransactionNumber = "";
                        int varItemLossInTransitTransactionID = 0;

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
                                        }
                                    }
                                    else
                                    {
                                        varError_Number = Insert_Record(false, false, out varTransactionNumber, out varItemLossInTransitTransactionID);
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Authorize:
                                {
                                    Update_Record(true);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedSuccessfully]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AuthorizedFailed]["Description"].ToString());
                                    }
                                }
                                break;
                            case (byte)BL_Common.Common.Enum_Common_Status.Reverse:
                                {
                                    Reverse_Record(sender);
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
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varError_Number = 0;
                        int varItemLossInTransitTransactionID = 0;
                        string varTransactionNumber = "";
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
                                    varError_Number = Insert_Record(false, true, out varTransactionNumber, out varItemLossInTransitTransactionID);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + varTransactionNumber;
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());

                                    }
                                }
                                break;
                        }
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
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_MaterialManagement.MM_TItemLossInTransit_Search(Convert.ToInt16(Request.QueryString["SSCID"]),
                          (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, 0, 0, 0, 0, 0, 0, txtDocumentno.Text,
                          objLogin_Information.NullDate,
                          "",
                          objLogin_Information.NullDate, txtReversalNumber.Text.Trim(), objLogin_Information.NullDate,
                          0, 0,
                          0, 0,
                          objLogin_Information.NullDate, 0,
                          "", "", out Sql_MyDataSet, out SQL_MyDataAdapter);

                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {

                    SearchResult = objWS_MaterialManagement.MM_TItemLossInTransit_Search(Convert.ToInt16(Request.QueryString["SSCID"]), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, 0,
                        Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue),
                        Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                        Convert.ToInt32(cmbNumberingSystem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingSystem.SelectedValue),
                        txtDocumentno.Text,
                        Convert.ToDateTime(txtDocumentDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtDocumentDate.Text))),
                        txtReferanceentryno.Text.Trim(),
                        Convert.ToDateTime(txtEntryDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEntryDate.Text))),
                        txtReversalNumber.Text.Trim(), Convert.ToDateTime(txtReversalDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtReversalDate.Text))),
                        Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue),
                        Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                        Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                        Convert.ToByte(cmbAdjustmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAdjustmentType.SelectedValue),
                        objLogin_Information.NullDate, 0,
                        txtRemark.Text.Trim(), txtReversalRemark.Text.Trim(), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["MM_TItemLossInTransit_DataSet"] = Sql_MyDataSet;
                    Session["MM_TItemLossInTransit_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) == 0 && Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) == 0)
            {
                ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    Set_Grid_Value_From_DataSet(Convert.ToByte(BL_Common.Common.Enum_SituationID.One), Convert.ToInt32(ViewState["ItemLossInTransitID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), false, true);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                else
                {
                    ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                }
            }

            if (hdfRefDocID.Value != "")
            {
                if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value), 0, txtRefDocNumber.Text.Trim(), BL_Common.Common.Enum_SituationID.Three);
                    if (Convert.ToInt32(My_DataRow["ShippingWarehouseID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["ShippingWarehouseID"].ToString()) != 0)
                    {
                        txtShippingPointCode.Text = My_DataRow["ShippingWarehouseCode"].ToString();
                        txtShippingPoint.Text = My_DataRow["ShippingWarehouse"].ToString();
                    }
                    else
                    {
                        txtShippingPointCode.Text = My_DataRow["ShippingOrganizationUnitCode"].ToString();
                        txtShippingPoint.Text = My_DataRow["ShippingOrganizationUnit"].ToString();
                    }

                    if (Convert.ToInt32(My_DataRow["ReceivingWarehouseID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : My_DataRow["ReceivingWarehouseID"].ToString()) != 0)
                    {
                        txtReceivingpointCode.Text = My_DataRow["ReceivingWarehouseCode"].ToString();
                        txtReceivingpoint.Text = My_DataRow["ReceivingWarehouse"].ToString();
                    }
                    else
                    {
                        txtReceivingpointCode.Text = My_DataRow["ReceivingOrganizationUnitCode"].ToString();
                        txtReceivingpoint.Text = My_DataRow["ReceivingOrganizationUnit"].ToString();
                    }
                }
            }
            else
            {
                txtShippingPointCode.Text = "";
                txtShippingPoint.Text = "";
                txtReceivingpointCode.Text = "";
                txtReceivingpoint.Text = "";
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["MM_TItemLossInTransit_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["MM_TItemLossInTransit_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count)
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
                        Clear_Page_Control(true);
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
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
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["MM_TItemLossInTransit_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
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
        }

        protected void cmbNumberingSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            Set_Numbering_System_ViewState();
        }


        #region Set_Numbering_System_ViewState

        private void Set_Numbering_System_ViewState()
        {
            if (cmbNumberingSystem.Items.Count != Convert.ToInt32(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                if (cmbNumberingSystem.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    hdfEffectiveFrom.Value = "";
                    hdfEffectiveTo.Value = "";
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblDocumentNo.Font.Bold = true;
                    lblDocumentNo.Font.Italic = true;
                    rqfvDocumentno.Enabled = true;
                }
                else if (Convert.ToInt32(cmbNumberingSystem.SelectedValue) == Convert.ToInt32(BL_Common.Common.Enum_Auto_Common_NumberingTypeDetail.Manual))
                {
                    hdfEffectiveFrom.Value = "";
                    hdfEffectiveTo.Value = "";
                    ViewState["AutomaticNumberingSystem"] = false;
                    lblDocumentNo.Font.Bold = true;
                    lblDocumentNo.Font.Italic = true;
                    rqfvDocumentno.Enabled = true;
                }
                else
                {
                    hdfEffectiveFrom.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveFrom") as Label).Text;
                    hdfEffectiveTo.Value = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text == "" ? objLogin_Information.NullDate.ToString() : (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblEffectiveTo") as Label).Text;
                    ViewState["AutomaticNumberingSystem"] = true;
                    lblDocumentNo.Font.Bold = false;
                    lblDocumentNo.Font.Italic = false;
                    rqfvDocumentno.Enabled = false;

                }
                Set_Focus_To_Next_Control(cmbNumberingSystem);
            }
        }

        #endregion

        #region Image_Button_Click_events


        protected void imgbtnOrganizationUnit_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnit_TextChanged(sender, e);
        }
        protected void imgbtnWareHouseCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWareHouseCode_TextChanged(sender, e);
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void imgbtnDocumentno_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDocumentno_TextChanged(sender, e);
        }

        protected void imgRefDocNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNumber_TextChanged(sender, e);
        }

        protected void imgbtnReversalNumber_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReversalNumber_TextChanged(sender, e);
        }

        #endregion



        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_Company"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow = null;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, objLogin_Information.LoginPurchaseOrganizationID, objLogin_Information.LoginWarehouseID, txtCompanyCode.Text.Trim(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.None);

                hdfCompanyID.Value = My_DataRow["ID"].ToString();
                txtCompanyCode.Text = My_DataRow["Code"].ToString();
                txtCompany.Text = My_DataRow["Description"].ToString();
                hdfCurrencyID.Value = My_DataRow["CurrencyID"].ToString();

                ViewState["CompanyCode"] = txtCompanyCode.Text;

                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Numbering_System_ViewState();
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }


                //}
                //else
                //{
                //    hdfEffectiveFrom.Value = "";
                //    hdfEffectiveTo.Value = "";
                //    ViewState["AutomaticNumberingSystem"] = false;
                //    lblDocumentNo.Font.Bold = true;
                //    lblDocumentNo.Font.Italic = true;
                //    rqfvDocumentno.Enabled = true;
                //    cmbNumberingSystem.Items.Clear();
                //    txtNumberingSystem.Text = "";
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                //}

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    txtRefDocNumber.Text = "";
                    txtRefDocDate.Text = "";
                    txtShippingPointCode.Text = "";
                    txtShippingPoint.Text = "";
                    txtReceivingpointCode.Text = "";
                    txtReceivingpoint.Text = "";
                }
            }
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control(txtCompanyCode);
        }

        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_OU"] = true;
                return;
            }
            else
            {
                DataRow My_DataRow = null;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
                hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
                txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
                txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
                hdfOUCalendarStartingDate.Value = My_DataRow["OUCalendarStartingDate"].ToString();

                if (hdfOrganizationUnitID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Numbering_System_ViewState();
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }

                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU), (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Operation_Button();
                }

                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;

                if (My_DataRow["ID"].ToString() != "")
                {
                    txtWareHouseCode.ReadOnly = true;
                    imgbtnWareHouseCode.Enabled = false;
                    lblWareHouse.Font.Bold = false;
                    lblOrganizationUnit.Font.Bold = true;
                }
                else
                {
                    txtWareHouseCode.ReadOnly = false;
                    imgbtnWareHouseCode.Enabled = true;
                    lblWareHouse.Font.Bold = false;
                    lblOrganizationUnit.Font.Bold = false;
                }

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU))
                    {
                        txtWareHouseCode.ReadOnly = true;
                        imgbtnWareHouseCode.Enabled = false;
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit))
                    {
                        txtOrganizationUnitCode.ReadOnly = true;
                        imgbtnOrganizationUnit.Enabled = false;
                    }
                }
                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    txtRefDocNumber.Text = "";
                    txtRefDocDate.Text = "";
                    txtShippingPointCode.Text = "";
                    txtShippingPoint.Text = "";
                    txtReceivingpointCode.Text = "";
                    txtReceivingpoint.Text = "";
                }
            }
            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtWareHouseCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow = null;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail].Rows.Count > 0)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_Message_For_Clearing_Grid]["Description"].ToString(), btnrdwinClose.ID, hdfSoftwareSubComponentID.ID);
                ViewState["ConfirmationPostBack_WH"] = true;
                return;
            }
            else
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWareHouseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWareHouseCode.ID, out My_DataRow, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, txtWareHouseCode.Text.Trim(), 0, false, true, false, true, BL_Common.Common.Enum_SituationID.None);

                hdfWarehouseID.Value = My_DataRow["ID"].ToString();
                txtWareHouseCode.Text = My_DataRow["Code"].ToString();
                txtWareHouse.Text = My_DataRow["Description"].ToString();
                hdfWarehouseCalendarStartingDate.Value = My_DataRow["WHCalendarStartingDate"].ToString();

                if (hdfWarehouseID.Value != "")
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Numbering_System_ViewState();
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                }
                else
                {
                    cmbNumberingSystem.Items.Clear();
                    txtNumberingSystem.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                }

                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit), (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Set_Operation_Button();
                }

                ViewState["WarehouseCode"] = txtWareHouseCode.Text;

                if (My_DataRow["ID"].ToString() != "")
                {
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                    rqfvOrganizationUnitID.Enabled = false;
                    lblOrganizationUnit.Font.Bold = false;
                    lblWareHouse.Font.Bold = true;
                }
                else
                {
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnit.Enabled = true;
                    rqfvOrganizationUnitID.Enabled = true;
                    lblOrganizationUnit.Font.Bold = false;
                    lblWareHouse.Font.Bold = false;
                }

                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                {
                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU))
                    {
                        txtWareHouseCode.ReadOnly = true;
                        imgbtnWareHouseCode.Enabled = false;
                    }
                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit))
                    {
                        txtOrganizationUnitCode.ReadOnly = true;
                        imgbtnOrganizationUnit.Enabled = false;
                    }
                }

                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                {
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    txtRefDocNumber.Text = "";
                    txtRefDocDate.Text = "";
                    txtShippingPointCode.Text = "";
                    txtShippingPoint.Text = "";
                    txtReceivingpointCode.Text = "";
                    txtReceivingpoint.Text = "";
                }
            }

            Set_Focus_To_Next_Control(txtWareHouseCode);
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtReversalNumber_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Ten, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(Request.QueryString["SSCID"]), txtReversalNumber.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReversalNumber.ID, out My_DataRow);
            txtReversalNumber.Text = My_DataRow["TransactionNumber"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() != "")
            {
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
            }
        }

        protected void txtDocumentno_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(Request.QueryString["SSCID"]), txtDocumentno.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDocumentno.ID, out My_DataRow,
                    Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                    Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit),
                    0, objLogin_Information.LoginReferenceID, 0, txtDocumentno.Text, Convert.ToByte(BL_Common.Common.Enum_SituationID.One)
                    );

                ViewState["ImageButtonClicked"] = false;
                if (My_DataRow["TransactionNumber"].ToString() != "")
                {
                    txtDocumentno.Text = My_DataRow["TransactionNumber"].ToString();
                    ViewState["Search_From_TextChange"] = true;
                    btnSearch_Click(sender, e);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentDate);
            }
        }

        #region Search_For_NumberingSystem
        protected void Search_For_NumberingSystem(bool varFromOU)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, 0, 0, true, true);
            if (varFromOU == true)
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            }
            else
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
            }

            if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                ViewState["NumberingSystem_Default"] = cmbNumberingSystem.SelectedValue;
                txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
                Set_Numbering_System_ViewState();
            }
            else
            {
                cmbNumberingSystem.Items.Clear();
                txtNumberingSystem.Text = "";
                ViewState["AutomaticNumberingSystem"] = false;
                Set_Focus_To_Next_Control(txtCompanyCode);
            }
        }
        #endregion

        #region btnrdwinclose & btnSearch Component

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                //By Vikram
                #region ForNumberingSystem

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForNumberingSystem:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, cmbNumberingSystem.ID, false);

                        if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0 && Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                        {
                            Search_For_NumberingSystem(true);
                        }
                        else if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                        {
                            Search_For_NumberingSystem(false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }

                        if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(Request.QueryString["SSCID"]), (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            Set_Operation_Button();
                        }
                    }
                    break;

                #endregion

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Save"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                txtDocumentno.Text = ViewState["ItemLossInTransitNo"].ToString();
                                ViewState["Search_From_TextChange"] = true;
                                btnSearch_Click(sender, e);
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["ItemLossInTransitNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["ItemLossInTransitNo"];
                                }
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                Set_Operation_Button();
                                if (ViewState["FromAuthorized"].ToString() == "" ? false : Convert.ToBoolean(ViewState["FromAuthorized"].ToString()) == true)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString() + " " + ViewState["ItemLossInTransitNo"];
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TransactionInsertSuceessful]["Description"].ToString() + " " + ViewState["ItemLossInTransitNo"];
                                }
                            }
                            ViewState["ItemLossInTransitNo"] = "";
                            ViewState["ConfirmationPostBack_Save"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Company"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, false, false);
                                txtCompanyCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtCompanyCode.Text = ViewState["CompanyCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtCompanyCode);
                            ViewState["ConfirmationPostBack_Company"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_OU"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, false, false);
                                txtOrganizationUnit_TextChanged(sender, e);
                            }
                            else
                            {
                                txtOrganizationUnitCode.Text = ViewState["OrganizationUnitCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtOrganizationUnitCode);
                            ViewState["ConfirmationPostBack_OU"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_WH"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, false, false);
                                txtWareHouseCode_TextChanged(sender, e);
                            }
                            else
                            {
                                txtWareHouseCode.Text = ViewState["WarehouseCode"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtWareHouseCode);
                            ViewState["ConfirmationPostBack_WH"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_RefDocNo"]) == true)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnSave.ID, false);
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                Set_Grid_Value_From_DataSet(0, 0, 0, false, false);
                                txtRefDocNumber_TextChanged(sender, e);
                            }
                            else
                            {
                                txtRefDocNumber.Text = ViewState["RefDocNo"].ToString();
                            }
                            Set_Focus_To_Next_Control(txtRefDocNumber);
                            ViewState["ConfirmationPostBack_RefDocNo"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit);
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
                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU:
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDocumentno.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfDocumentID);
                                                varControlArrayList.Add(null);
                                                varControlArrayList.Add(txtDocumentno);
                                                varControlArrayList.Add(txtDocumentDate);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfDocumentID.Value != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                                                }
                                            }
                                            if (varSearchComponent[2].ToString() == txtReversalNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(txtReversalNumber);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                if (txtReversalNumber.Text != "")
                                                {
                                                    ViewState["Search_From_TextChange"] = true;
                                                    btnSearch_Click(sender, e);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReversalNumber);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TStockTransferNote:
                                        {
                                            if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfRefDocID);
                                                varControlArrayList.Add(hdfRefDocReferenceID);
                                                varControlArrayList.Add(txtRefDocNumber);
                                                varControlArrayList.Add(txtRefDocDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                Set_Focus_To_Next_Control(txtRefDocNumber);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                        {
                                            if (varSearchComponent[2].ToString() == txtWareHouseCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfWarehouseID);
                                                varControlArrayList.Add(txtWareHouseCode);
                                                varControlArrayList.Add(txtWareHouse);
                                                varControlArrayList.Add(hdfWarehouseCalendarStartingDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                                ViewState["WarehouseCode"] = txtWareHouseCode.Text;

                                                if (hdfWarehouseID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWareHouseCode);
                                                }

                                                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit), (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Operation_Button();
                                                }

                                                if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
                                                {
                                                    hdfOrganizationUnitID.Value = "";
                                                    txtOrganizationUnitCode.Text = "";
                                                    txtOrganizationUnit.Text = "";

                                                    txtOrganizationUnitCode.ReadOnly = true;
                                                    imgbtnOrganizationUnit.Enabled = false;

                                                    rqfvOrganizationUnitID.Enabled = false;

                                                    lblWareHouse.Font.Bold = true;
                                                    lblOrganizationUnit.Font.Bold = false;
                                                }
                                                else
                                                {
                                                    rqfvOrganizationUnitID.Enabled = true;

                                                    txtOrganizationUnitCode.ReadOnly = false;
                                                    imgbtnOrganizationUnit.Enabled = true;

                                                    lblWareHouse.Font.Bold = false;
                                                    lblOrganizationUnit.Font.Bold = false;
                                                }

                                                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                                                {
                                                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU))
                                                    {
                                                        txtWareHouseCode.ReadOnly = true;
                                                        imgbtnWareHouseCode.Enabled = false;
                                                    }
                                                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit))
                                                    {
                                                        txtOrganizationUnitCode.ReadOnly = true;
                                                        imgbtnOrganizationUnit.Enabled = false;
                                                    }
                                                }

                                                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                                                {
                                                    hdfRefDocID.Value = "";
                                                    hdfRefDocReferenceID.Value = "";
                                                    txtRefDocNumber.Text = "";
                                                    txtRefDocDate.Text = "";
                                                    txtShippingPointCode.Text = "";
                                                    txtShippingPoint.Text = "";
                                                    txtReceivingpointCode.Text = "";
                                                    txtReceivingpoint.Text = "";
                                                }
                                                Set_Focus_To_Next_Control(txtWareHouseCode);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganization:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                varControlArrayList.Add(hdfOUCalendarStartingDate);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }

                                                if (BL_Common.Form_Common_Method.Get_NewNumberingSystem(Session, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU), (Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                {
                                                    Set_Operation_Button();
                                                }

                                                if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
                                                {
                                                    hdfWarehouseID.Value = "";
                                                    txtWareHouseCode.Text = "";
                                                    txtWareHouse.Text = "";
                                                    txtWareHouseCode.ReadOnly = true;
                                                    imgbtnWareHouseCode.Enabled = false;

                                                    lblWareHouse.Font.Bold = false;
                                                    lblOrganizationUnit.Font.Bold = true;
                                                }
                                                else
                                                {
                                                    txtWareHouseCode.ReadOnly = false;
                                                    imgbtnWareHouseCode.Enabled = true;

                                                    lblWareHouse.Font.Bold = false;
                                                    lblOrganizationUnit.Font.Bold = false;
                                                }

                                                if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Company_User))
                                                {
                                                    if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemLossInTransit_OU))
                                                    {
                                                        txtWareHouseCode.ReadOnly = true;
                                                        imgbtnWareHouseCode.Enabled = false;
                                                    }
                                                    else if (Convert.ToInt16(Request.QueryString["SSCID"]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit))
                                                    {
                                                        txtOrganizationUnitCode.ReadOnly = true;
                                                        imgbtnOrganizationUnit.Enabled = false;
                                                    }
                                                }

                                                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                                                {
                                                    hdfRefDocID.Value = "";
                                                    hdfRefDocReferenceID.Value = "";
                                                    txtRefDocNumber.Text = "";
                                                    txtRefDocDate.Text = "";
                                                    txtShippingPointCode.Text = "";
                                                    txtShippingPoint.Text = "";
                                                    txtReceivingpointCode.Text = "";
                                                    txtReceivingpoint.Text = "";
                                                }

                                                ViewState["OrganizationUnitCode"] = txtOrganizationUnitCode.Text;
                                                Set_Focus_To_Next_Control(txtOrganizationUnitCode);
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
                                                varControlArrayList.Add(hdfCurrencyID);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                ViewState["CompanyCode"] = txtCompanyCode.Text;

                                                if (Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) != 0)
                                                {
                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.WM_TItemLossInTransit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), 0, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), 0, true, true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        Set_Numbering_System_ViewState();
                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDocumentno);
                                                }
                                                else
                                                {
                                                    cmbNumberingSystem.Items.Clear();
                                                    txtNumberingSystem.Text = "";
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }

                                                //}
                                                //else
                                                //{
                                                //    hdfEffectiveFrom.Value = "";
                                                //    hdfEffectiveTo.Value = "";
                                                //    ViewState["AutomaticNumberingSystem"] = false;
                                                //    lblDocumentNo.Font.Bold = true;
                                                //    lblDocumentNo.Font.Italic = true;
                                                //    rqfvDocumentno.Enabled = true;
                                                //    cmbNumberingSystem.Items.Clear();
                                                //    txtNumberingSystem.Text = "";
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                                                //}

                                                if (Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value) != 0)
                                                {
                                                    hdfRefDocID.Value = "";
                                                    hdfRefDocReferenceID.Value = "";
                                                    txtRefDocNumber.Text = "";
                                                    txtRefDocDate.Text = "";
                                                    txtShippingPointCode.Text = "";
                                                    txtShippingPoint.Text = "";
                                                    txtReceivingpointCode.Text = "";
                                                    txtReceivingpoint.Text = "";
                                                }
                                                Set_Focus_To_Next_Control(txtCompanyCode);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdDocumentDetail.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdDocumentDetail_UOMCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDocumentDetail_UOMID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDocumentDetail_UOMCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdDocumentDetail_UOM].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        if ((((e1.Item as GridEditableItem)[pconst_grdDocumentDetail_UOMID].Controls[0] as RadNumericTextBox).Text) != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdDocumentDetail_LostUnits].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                                                        }
                                                    }
                                                }
                                                hdfSearchComponent.Value = "";
                                                Session["grdItemInformation_Row"] = null;
                                            }
                                        }
                                        break;
                                }
                            }
                        }

                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        #endregion

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingSystem.Items.Count == BL_Common.Common.Const_Numberingsystem_ItemCount)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion
        //Grid New Code
        //$$$ In this readonly column information is getting set as well as if user deletes or remove delete checked any record based on this then edit column image should changed.

        protected void grdDocumentDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdDocumentDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdDocumentDetail, (Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[pconstDataSet_Table_MM_tItemLossInTransitdetail], pconst_grdDocumentDetail_Edit, pconst_grdDocumentDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdDocumentDetail, pconst_grdDocumentDetail_SerialNo, pconst_grdDocumentDetail_RefDocUnits, pconst_grdDocumentDetail_LostUnits, pconst_grdDocumentDetail_CreationDate, pconst_grdDocumentDetail_ModificationDate);
        }



        protected void grdDocumentDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdDocumentDetail.DataSource = (DataSet)Session["MM_TItemLossInTransit_DocumentDetail_DataSet"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.

        protected void grdDocumentDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdDocumentDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDocumentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, Convert.ToBoolean((item[pconst_grdDocumentDetail_DecimalAllowed].Controls[0] as CheckBox).Checked), pconst_grdDocumentDetail_LostUnits, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdDocumentDetail_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdDocumentDetail_Amount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);

                (item[pconst_grdDocumentDetail_SerialNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdDocumentDetail_SerialNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdDocumentDetail_RefDocUnits].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdDocumentDetail_RefDocUnits].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdDocumentDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdDocumentDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdDocumentDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdDocumentDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdDocumentDetail_Rate].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdDocumentDetail_Amount].Controls[0] as TextBox).Enabled = false;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDocumentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdDocumentDetail_LostUnits].Controls[0] as TextBox), (item[pconst_grdDocumentDetail_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDocumentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdDocumentDetail_LostUnits].Controls[0] as TextBox), (item[pconst_grdDocumentDetail_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdDocumentDetail, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management, (item[pconst_grdDocumentDetail_LostUnits].Controls[0] as TextBox), (item[pconst_grdDocumentDetail_Remark].Controls[0] as TextBox));
                }

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdDocumentDetail, pconst_grdDocumentDetail_SerialNo, pconst_grdDocumentDetail_RefDocUnits, pconst_grdDocumentDetail_LostUnits, pconst_grdDocumentDetail_CreationDate, pconst_grdDocumentDetail_ModificationDate);
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.

        protected void grdDocumentDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdItemInformation_Row"] = e;
                //BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationAmount(BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, ((e.Item as GridEditableItem)[pconst_grdDocumentDetail_LostUnits].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdDocumentDetail_Rate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdDocumentDetail_Amount].Controls[0] as RadNumericTextBox), null);
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdDocumentDetail_UOMCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDocumentDetail_UOMCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdDocumentDetail_UOMCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDocumentDetail_UOMCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDocumentDetail.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdDocumentDetail_UOM].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdDocumentDetail_UOM].Controls[0] as TextBox).TextChanged += new EventHandler(txtUOM_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, ((e.Item as GridEditableItem)[pconst_grdDocumentDetail_UOM].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdDocumentDetail_UOM.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdDocumentDetail.ID);
                }
            }
        }

        protected void txtUOM_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdDocumentDetail_UOMCode.ToString()), out My_DataRow, (sender as TextBox).Text, Convert.ToInt32((varGridEditableItem[pconst_grdDocumentDetail_ItemID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdDocumentDetail_ItemID].Controls[0] as RadNumericTextBox).Text), false, false, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            (varGridEditableItem[pconst_grdDocumentDetail_UOMID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdDocumentDetail_UOMCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdDocumentDetail_UOM].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdDocumentDetail_UOMID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdDocumentDetail_LostUnits].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void grdDocumentDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_ItemGrid(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[0], pconst_grdDocumentDetail_Edit, pconst_grdDocumentDetail_Delete, pconst_grdDocumentDetail_SerialNo);
                }
            }

            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] = null;
                Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] = (Session["MM_TItemLossInTransit_DocumentDetail_DataSet_Original"] as DataSet).Copy();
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
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdDocumentDetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private void Display_Message_For_Compulsary_Column_ItemGrid(string varColumnUniqueName, int varRowIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdDocumentDetail_LostUnits)
                {
                    ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varRowIndex, pconst_grdDocumentDetail_LostUnits, false);
                }

                if (varColumnUniqueName == pconst_grdDocumentDetail_UOMID)
                {
                    ajxmngr.Alert((Session["MM_TItemLossInTransit_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varRowIndex, pconst_grdDocumentDetail_UOMCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDocumentDetail, varRowIndex, pconst_grdDocumentDetail_UOM, false);
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDocumentDetail_UOMCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtUOM_TextChanged(((e1.Item as GridEditableItem)[pconst_grdDocumentDetail_UOM].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        //Grid New Code
        private void Update_Single_Row_In_Dataset_ItemGrid(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TItemLossInTransit_DocumentDetail_DataSet"];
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
                        Display_Message_For_Compulsary_Column_ItemGrid(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdDocumentDetail_Delete] = false;
                                DataSet_Row[pconst_grdDocumentDetail_ItemLossInTransitDetailID] = 0;
                                DataSet_Row[pconst_grdDocumentDetail_SerialNo] = grdDocumentDetail.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdDocumentDetail_Edit] = true;
                                Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["MM_TItemLossInTransit_DocumentDetail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDocumentDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDocumentDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdDocumentDetail_Delete].ToString()));
                    Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void grdDocumentDetail_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalAmount = 0;

            if ((Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["MM_TItemLossInTransit_DocumentDetail_DataSet"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdDocumentDetail_Delete]) == false)
                    {
                        varTotalAmount = varTotalAmount + Convert.ToDouble(row[pconst_grdDocumentDetail_Amount_Not_Compulsory]);
                    }
                }

            }
            if (e.Column.UniqueName == pconst_grdDocumentDetail_Amount)
            {
                e.Result = varTotalAmount;
            }
        }

        protected void txtRecord_Top_TextChanged(object sender, EventArgs e)
        {
            txtRecord.Text = txtRecord_Top.Text;
        }

        protected void txtRecord_TextChanged(object sender, EventArgs e)
        {
            txtRecord_Top.Text = txtRecord.Text;
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void ValidateSelectedDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                System.DateTime varSelectedDate;
                if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
                {
                    (sender as TextBox).Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                else
                {
                    (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
                    Set_Focus_To_Next_Control(sender as TextBox);
                    Set_Calendar_Property(sender as TextBox, varSelectedDate);
                }
            }
            catch
            {
                (sender as TextBox).Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                throw;
            }
        }

        private void Set_Calendar_Property(object sender, DateTime varDate)
        {
            if ((sender as TextBox).ID == txtDocumentDate.ID)
            {
                calDocumentDate.VisibleDate = varDate;
                calDocumentDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtEntryDate.ID)
            {
                calEntryDate.VisibleDate = varDate;
                calEntryDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtReversalDate.ID)
            {
                calReversalDate.VisibleDate = varDate;
                calReversalDate.SelectedDate = varDate;
            }
        }

        protected void calDocumentDate_SelectionChanged(object sender, EventArgs e)
        {
            pceDocumentDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calDocumentDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtDocumentDate);
        }

        protected void calEntryDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEntryDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEntryDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtEntryDate);
        }

        protected void calReversalDate_SelectionChanged(object sender, EventArgs e)
        {
            pceReversalDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calReversalDate.SelectedDate.ToShortDateString()));
            Set_Focus_To_Next_Control(txtReversalDate);
        }
    }
}
