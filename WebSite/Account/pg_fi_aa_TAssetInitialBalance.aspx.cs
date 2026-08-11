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
using AjaxControlToolkit;

namespace DentaSoft.Account
{
    public partial class pg_fi_aa_TAssetInitialBalance : System.Web.UI.Page
    {

        //*** Replace fi_aa_tassetinitialbalancedetail With the your table name
        //*** Replace WS_account With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_fi_aa_tassetinitialbalancedetail = 0;
        const byte pconstDataSet_Table_fi_aa_tassetinitialbalance = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        int pvarDataSet_RowCounter;

        const string pconst_grdAssetinformationdetail_Edit = "Edit";
        const string pconst_grdAssetinformationdetail_Delete = "Delete";
        const string pconst_grdAssetinformationdetail_AssetInitialBalanceID = "AssetInitialBalanceID";
        const string pconst_grdAssetinformationdetail_ReferenceID = "ReferenceID";
        const string pconst_grdAssetinformationdetail_CompanyID = "CompanyID#";
        const string pconst_grdAssetinformationdetail_CompanyCode = "CompanyCode@";
        const string pconst_grdAssetinformationdetail_Company = "Company$";
        const string pconst_grdAssetinformationdetail_AssetClassDefinationID = "AssetClassDefinationID#";
        const string pconst_grdAssetinformationdetail_AssetClassDefinationCode = "AssetClassDefinationCode@";
        const string pconst_grdAssetinformationdetail_AssetClassDefination = "AssetClassDefination$";
        const string pconst_grdAssetinformationdetail_LegacyCode = "LegacyCode";
        const string pconst_grdAssetinformationdetail_AssetCode = "AssetCode#";
        const string pconst_grdAssetinformationdetail_AssetDescription = "AssetDescription#";
        const string pconst_grdAssetinformationdetail_AssetDescription1 = "AssetDescription1#";
        const string pconst_grdAssetinformationdetail_TagCode = "TagCode#";
        const string pconst_grdAssetinformationdetail_TagDescription = "TagDescription#";
        const string pconst_grdAssetinformationdetail_TagDescription1 = "TagDescription1#";
        const string pconst_grdAssetinformationdetail_DepreciationCategoryID = "DepreciationCategoryID";
        const string pconst_grdAssetinformationdetail_DepreciationCategoryCode = "DepreciationCategoryCode@";
        const string pconst_grdAssetinformationdetail_DepreciationCategory = "DepreciationCategory$$";
        const string pconst_grdAssetinformationdetail_CurrencyID = "CurrencyID#";
        const string pconst_grdAssetinformationdetail_Currency = "Currency$";
        const string pconst_grdAssetinformationdetail_CapitalizationDate = "CapitalizationDate";
        const string pconst_grdAssetinformationdetail_AssetCost = "AssetCost#";
        const string pconst_grdAssetinformationdetail_TagCost = "TagCost#";
        const string pconst_grdAssetinformationdetail_CumulativeDepreciationAmount = "CumulativeDepreciationAmount";
        const string pconst_grdAssetinformationdetail_AssetBookValue = "AssetBookValue";
        const string pconst_grdAssetinformationdetail_AssetStatusID = "AssetStatusID#";
        const string pconst_grdAssetinformationdetail_AssetStatus = "AssetStatus";
        const string pconst_grdAssetinformationdetail_AssetLocationID = "AssetLocationID#";
        const string pconst_grdAssetinformationdetail_AssetLocationCode = "AssetLocationCode@";
        const string pconst_grdAssetinformationdetail_AssetLocation = "AssetLocation$";
        const string pconst_grdAssetinformationdetail_CostCenterID = "CostCenterID";
        const string pconst_grdAssetinformationdetail_CostCenterCode = "CostCenterCode@";
        const string pconst_grdAssetinformationdetail_CostCenter = "CostCenter$$";
        const string pconst_grdAssetinformationdetail_InventoryCycleDurationID = "InventoryCycleDurationID#";
        const string pconst_grdAssetinformationdetail_InventoryCycleDuration = "InventoryCycleDuration";
        const string pconst_grdAssetinformationdetail_InServiceDate = "InServiceDate#";
        const string pconst_grdAssetinformationdetail_BusinessUsePercentage = "BusinessUsePercentage";
        const string pconst_grdAssetinformationdetail_DisposalTypeID = "DisposalTypeID";
        const string pconst_grdAssetinformationdetail_DisposalType = "DisposalType";
        const string pconst_grdAssetinformationdetail_DisposalDate = "DisposalDate";
        const string pconst_grdAssetinformationdetail_SaleValue = "SaleValue";
        const string pconst_grdAssetinformationdetail_SalvageValue = "SalvageValue";
        const string pconst_grdAssetinformationdetail_RefDocNumber = "RefDocNumber";
        const string pconst_grdAssetinformationdetail_RefDocNumber1 = "RefDocNumber1";
        const string pconst_grdAssetinformationdetail_Manufacture = "Manufacture";
        const string pconst_grdAssetinformationdetail_Manufacture1 = "Manufacture1";
        const string pconst_grdAssetinformationdetail_BarCodeNumber = "BarCodeNumber";
        const string pconst_grdAssetinformationdetail_BarCodeNumber1 = "BarCodeNumber1";
        const string pconst_grdAssetinformationdetail_AssetSerialNumber = "AssetSerialNumber";
        const string pconst_grdAssetinformationdetail_AssetSerialNumber1 = "AssetSerialNumber1";
        const string pconst_grdAssetinformationdetail_WarrentyNumber = "WarrentyNumber";
        const string pconst_grdAssetinformationdetail_WarrentyNumber1 = "WarrentyNumber1";
        const string pconst_grdAssetinformationdetail_Model = "Model";
        const string pconst_grdAssetinformationdetail_Model1 = "Model1";
        const string pconst_grdAssetinformationdetail_Remark = "Remark";
        const string pconst_grdAssetinformationdetail_Remark1 = "Remark1";
        const string pconst_grdAssetinformationdetail_Language = "Language";
        const string pconst_grdAssetinformationdetail_Createdby = "Createdby";
        const string pconst_grdAssetinformationdetail_CreationDate = "CreationDate";
        const string pconst_grdAssetinformationdetail_ModifyBy = "ModifyBy";
        const string pconst_grdAssetinformationdetail_ModificationDate = "ModificationDate";

        const string pconst_grdAssetinformationdetail_InServiceDate_TextBoxID = "txtInServiceDate";
        const string pconst_grdAssetinformationdetail_InServiceDate_CalenderID = "calInServiceDate";



        const int pconst_grdAssetinformationdetail_ColIndex_Edit = 0;
        const int pconst_grdAssetinformationdetail_ColIndex_Delete = 1;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetInitialBalanceID = 2;
        const int pconst_grdAssetinformationdetail_ColIndex_ReferenceID = 3;
        const int pconst_grdAssetinformationdetail_ColIndex_CompanyID = 4;
        const int pconst_grdAssetinformationdetail_ColIndex_CompanyCode = 5;
        const int pconst_grdAssetinformationdetail_ColIndex_Company = 6;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetClassDefinationID = 7;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetClassDefinationCode = 8;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetClassDefination = 9;
        const int pconst_grdAssetinformationdetail_ColIndex_LegacyCode = 10;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetCode = 11;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetDescription = 12;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetDescription1 = 13;
        const int pconst_grdAssetinformationdetail_ColIndex_TagCode = 14;
        const int pconst_grdAssetinformationdetail_ColIndex_TagDescription = 15;
        const int pconst_grdAssetinformationdetail_ColIndex_TagDescription1 = 16;
        const int pconst_grdAssetinformationdetail_ColIndex_DepreciationCategoryID = 17;
        const int pconst_grdAssetinformationdetail_ColIndex_DepreciationCategoryCode = 18;
        const int pconst_grdAssetinformationdetail_ColIndex_DepreciationCategory = 19;
        const int pconst_grdAssetinformationdetail_ColIndex_CurrencyID = 20;
        const int pconst_grdAssetinformationdetail_ColIndex_Currency = 21;
        const int pconst_grdAssetinformationdetail_ColIndex_CapitalizationDate = 22;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetCost = 23;
        const int pconst_grdAssetinformationdetail_ColIndex_TagCost = 24;
        const int pconst_grdAssetinformationdetail_ColIndex_CumulativeDepreciationAmount = 25;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetBookValue = 26;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetStatusID = 27;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetStatus = 28;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetLocationID = 29;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetLocationCode = 30;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetLocation = 31;
        const int pconst_grdAssetinformationdetail_ColIndex_CostCenterID = 32;
        const int pconst_grdAssetinformationdetail_ColIndex_CostCenterCode = 33;
        const int pconst_grdAssetinformationdetail_ColIndex_CostCenter = 34;
        const int pconst_grdAssetinformationdetail_ColIndex_InventoryCycleDurationID = 35;
        const int pconst_grdAssetinformationdetail_ColIndex_InventoryCycleDuration = 36;
        const int pconst_grdAssetinformationdetail_ColIndex_InServiceDate = 37;
        const int pconst_grdAssetinformationdetail_ColIndex_BusinessUsePercentage = 38;
        const int pconst_grdAssetinformationdetail_ColIndex_DisposalTypeID = 39;
        const int pconst_grdAssetinformationdetail_ColIndex_DisposalType = 40;
        const int pconst_grdAssetinformationdetail_ColIndex_DisposalDate = 41;
        const int pconst_grdAssetinformationdetail_ColIndex_SaleValue = 42;
        const int pconst_grdAssetinformationdetail_ColIndex_SalvageValue = 43;
        const int pconst_grdAssetinformationdetail_ColIndex_RefDocNumber = 44;
        const int pconst_grdAssetinformationdetail_ColIndex_RefDocNumber1 = 45;
        const int pconst_grdAssetinformationdetail_ColIndex_Manufacture = 46;
        const int pconst_grdAssetinformationdetail_ColIndex_Manufacture1 = 47;
        const int pconst_grdAssetinformationdetail_ColIndex_BarCodeNumber = 48;
        const int pconst_grdAssetinformationdetail_ColIndex_BarCodeNumber1 = 49;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetSerialNumber = 50;
        const int pconst_grdAssetinformationdetail_ColIndex_AssetSerialNumber1 = 51;
        const int pconst_grdAssetinformationdetail_ColIndex_WarrentyNumber = 52;
        const int pconst_grdAssetinformationdetail_ColIndex_WarrentyNumber1 = 53;
        const int pconst_grdAssetinformationdetail_ColIndex_Model = 54;
        const int pconst_grdAssetinformationdetail_ColIndex_Model1 = 55;
        const int pconst_grdAssetinformationdetail_ColIndex_Remark = 56;
        const int pconst_grdAssetinformationdetail_ColIndex_Remark1 = 57;
        const int pconst_grdAssetinformationdetail_ColIndex_Language = 58;
        const int pconst_grdAssetinformationdetail_ColIndex_Createdby = 59;
        const int pconst_grdAssetinformationdetail_ColIndex_CreationDate = 60;
        const int pconst_grdAssetinformationdetail_ColIndex_ModifyBy = 61;
        const int pconst_grdAssetinformationdetail_ColIndex_ModificationDate = 62;


        #endregion


        protected void Page_Load(object sender, EventArgs e)
        
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_Account = new WS_DentaSoft.WS_Account();

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmTAssetInitialBalance);
                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Values();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ReferenceID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["StatusID"] = cmbStatus.SelectedValue;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), 0, 0, "", "", 0, true);


                    if (objLogin_Information.MultiLanguageSupported == true)
                    {

                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetDescription1].Visible = true;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_TagDescription1].Visible = true;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_RefDocNumber1].Visible = true;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Manufacture1].Visible = true;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_BarCodeNumber1].Visible = true;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetSerialNumber1].Visible = true;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_WarrentyNumber1].Visible = true;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Model1].Visible = true;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Remark1].Visible = true;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Language].Visible = false;
                        }
                        else
                        {
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetDescription1].Visible = false;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_TagDescription1].Visible = false;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_RefDocNumber1].Visible = false;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Manufacture1].Visible = false;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_BarCodeNumber1].Visible = false;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetSerialNumber1].Visible = false;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_WarrentyNumber1].Visible = false;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Model1].Visible = false;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Remark1].Visible = false;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Language].Visible = true;
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetDescription1].UniqueName = pconst_grdAssetinformationdetail_AssetDescription1.Remove(pconst_grdAssetinformationdetail_AssetDescription1.Length - 1);
                            grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_TagDescription1].UniqueName = pconst_grdAssetinformationdetail_TagDescription1.Remove(pconst_grdAssetinformationdetail_TagDescription1.Length - 1);

                        }
                    }
                    else
                    {
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetDescription1].Visible = false;
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_TagDescription1].Visible = false;
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_RefDocNumber1].Visible = false;
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Manufacture1].Visible = false;
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_BarCodeNumber1].Visible = false;
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetSerialNumber1].Visible = false;
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_WarrentyNumber1].Visible = false;
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Model1].Visible = false;
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Remark1].Visible = false;
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_Language].Visible = false;
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetDescription1].UniqueName = pconst_grdAssetinformationdetail_AssetDescription1.Remove(pconst_grdAssetinformationdetail_AssetDescription1.Length - 1);
                        grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_TagDescription1].UniqueName = pconst_grdAssetinformationdetail_TagDescription1.Remove(pconst_grdAssetinformationdetail_TagDescription1.Length - 1);

                    }
                    Set_Operation_Button();
                    Set_Validator_Error_Message();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();



                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                }
                finally
                {
                    objWS_Account = null;
                }
            }
        }

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance), objLogin_Information.LoginLanguageID, true);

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
            SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_TAssetInitialBalanceDetail"];

            try
            {

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //$$ Grid Validation
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssetinformationdetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet).Tables[0], pconst_grdAssetinformationdetail_AssetClassDefinationCode, pconst_grdAssetinformationdetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetinformationdetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAssetinformationdetail, (Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAssetinformationdetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAssetinformationdetail_ColIndex_AssetDescription, pconst_grdAssetinformationdetail_ColIndex_TagCode) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetinformationdetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAssetinformationdetail, (Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAssetinformationdetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAssetinformationdetail_ColIndex_AssetDescription, pconst_grdAssetinformationdetail_ColIndex_TagDescription) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetinformationdetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                /*Autorize  Validation for Grid */

                if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize))) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize))
                {
                    //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    //{

                    //    if ((grdAssetinformationdetail.Items.Count > 0) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    //    {
                            int varOutputRowCounter = 0;
                            decimal varMinimumRate = 0;
                            decimal varMaximumRate = 0;
                            int varReturnValue = 0;
                            varReturnValue = objWS_Common.Saving_Validation(BL_Common.Common.Enum_GridType.EditDelete, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance,
                                (Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetinitialbalancedetail], true,
                                objLogin_Information.LoginFinYearStartingDate, 0,
                                objLogin_Information.LoginReferenceID, 0, objLogin_Information.LoginCompanyID,
                                0, 0, 0,
                                0, 0, 0, 0, 0, 0, 0, false, out varOutputRowCounter, out varMaximumRate, out varMinimumRate);


                            switch (varReturnValue)
                            {
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                        
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                
                            }
                   
                            ////int varReturn_Val = 0;
                            varReturnValue = objWS_Account.FI_AA_TAssetInitialBalance_SavingValidations((Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet),objLogin_Information.LoginOrganizationUnitID);
                            switch (varReturnValue)
                            {
                                
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                       
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                                        
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                        
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                                        
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                         return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo:
                                    {
                                        ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());

                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                            }
                    }


                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion


        #region Set_Default_Values

        protected void Set_Default_Values()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
            hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
            txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
            txtCompany.Text = objLogin_Information.LoginCompany.ToString();
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode, txtAssetClassCode.ID, imgbtnAssetClassCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode, txtAssetLocationCode.ID, imgbtnAssetLocation.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");

        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvStatus.ErrorMessage = (Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();

                //rqfvDefaultPriceListCode.ErrorMessage = (Session["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }


        #endregion

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_acc_masset_initial_balance.rpt"));
            if (objWS_Report.Asset_Initial_Balance(Session, this, myReportDocument,
                0, "", "",
                0, "", "",
                0, "", "",
                0, "", "",
                0, "",
                Convert.ToByte(BL_Common.Common.Enum_Auto_Common_GroupBy.Asset_class),
                "",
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
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet Sql_MyDataSet = new DataSet();

                SearchResult = objWS_Account.FI_AA_TAssetInitialBalance_Search(objLogin_Information.LoginReferenceID, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    Session["FI_AA_MAssetInitialBalance_DataSet"] = Sql_MyDataSet;
                    Session["FI_AA_MAssetInitialBalance_DataSet_DataAdapter"] = SQL_MyDataAdapter;
                    ViewState["ReferenceID"] = (Session["FI_AA_MAssetInitialBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetinitialbalance].Rows[0]["ReferenceID"].ToString();
                    ViewState["StatusID"] = (Session["FI_AA_MAssetInitialBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetinitialbalance].Rows[0]["StatusID"].ToString();

                }
                else if (Convert.ToByte(cmbStatus.SelectedValue) != (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                {
                    ViewState["ReferenceID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                }
                //else 
                //{
                //    ViewState["ReferenceID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //    ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                //}
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //Merge_Detail_DataSet();
                    int varAssetInitialReferenceID = 0;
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
                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, out varAssetInitialReferenceID);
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
                    }
                }
            }
        }

        protected void btnSaveAndAuthorize_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataSet Sql_MyDataSet = new DataSet();

                SearchResult = objWS_Account.FI_AA_TAssetInitialBalance_Search(objLogin_Information.LoginReferenceID, 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    Session["FI_AA_MAssetInitialBalance_DataSet"] = Sql_MyDataSet;
                    Session["FI_AA_MAssetInitialBalance_DataSet_DataAdapter"] = SQL_MyDataAdapter;
                    ViewState["ReferenceID"] = (Session["FI_AA_MAssetInitialBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetinitialbalance].Rows[0]["ReferenceID"].ToString();
                    ViewState["StatusID"] = (Session["FI_AA_MAssetInitialBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetinitialbalance].Rows[0]["StatusID"].ToString();

                }
                else if (Convert.ToByte(cmbStatus.SelectedValue) != (byte)BL_Common.Common.Enum_Common_Status.Authorize)
                {
                    ViewState["ReferenceID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["StatusID"] = Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                }

                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varAssetInitialReferenceID = 0;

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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(true, out varAssetInitialReferenceID);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Sucessful]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Authorized_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                }
                            }
                            break;
                    }
                }
            }
        }

        protected void imgbtnCompanyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompany_TextChanged(sender, e);
        }

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow MyDataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out MyDataRow, 0, objLogin_Information.LoginWarehouseID, txtCompanyCode.Text.Trim(), true, true, 0, 0, BL_Common.Common.Enum_SituationID.None);

            hdfCompanyID.Value = MyDataRow["ID"].ToString();
            txtCompanyCode.Text = MyDataRow["Code"].ToString();
            txtCompany.Text = MyDataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfCompanyID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);

            }
            //Set_Focus_To_Next_Control(sender as Control);

        }

        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;


            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Account.FI_AA_TAssetInitialBalance_Search(objLogin_Information.LoginReferenceID, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), out Sql_MyDataSet, out SQL_MyDataAdapter);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["FI_AA_MAssetInitialBalance_DataSet"] = Sql_MyDataSet;
                    Session["FI_AA_MAssetInitialBalance_DataSet_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["ScreenInEditMode"] = true;
                    ViewState["ReferenceID"] = (Session["FI_AA_MAssetInitialBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetinitialbalance].Rows[0]["ReferenceID"].ToString();
                    cmbStatus.SelectedValue = (Session["FI_AA_MAssetInitialBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetinitialbalance].Rows[0]["StatusID"].ToString();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), txtAssetCodeFrom.Text, txtAssetCodeTo.Text, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), false);
                }
                //$$$ If in search system not found record
                else
                {
                    Set_Grid_Value_From_DataSet(0, 0, 0, "", "", 0, true);
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);

            }

            //try
            //{
            //    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), txtAssetCodeFrom.Text, txtAssetCodeTo.Text,Convert.ToByte(cmbStatus.SelectedValue==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:cmbStatus.SelectedValue), false);

            //}
            //catch
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            //}


        }

        #region Insert_Record

        private int Insert_Record(bool varFromAuthorized, out int varAssetInitialReferenceID)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            varAssetInitialReferenceID = 0;
            int varError_Number = 0;

            try
            {

                if ((ViewState["ReferenceID"]).ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    //*** Screen wise changes for parameters
                    varError_Number = objWS_Account.FI_AA_TAssetInitialBalance_Insert(Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), (Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)), varFromAuthorized, out varAssetInitialReferenceID);
                }
                else
                {
                    Update_Record(false);
                }

                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    ViewState["ReferenceID"] = varAssetInitialReferenceID;

                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        // Update_Into_DataSet();
                    }

                    //Clear_Page_Control(true);
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch (Exception ex)
            {
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["FI_AA_MAssetInformation_DataSet"] as DataSet);
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
            try
            {
                // varError_Number = objWS_HR.HR_MPayScale_Update(BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale, objLogin_Information.LoginLanguageID, (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PayScale].Rows[pvarDataSet_RowCounter]["PayScaleID"], Convert.ToInt32(hdfParentPayscaleID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPayscaleID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, Convert.ToByte(cmbCurrency.SelectedValue), Convert.ToDateTime(dtpNewEffectiveFrom.SelectedDate), objLogin_Information.NullDate, txtParticulars.Text.Trim(), objLogin_Information.LoginUserID, Session["HR_MPayScale_MScaleDetail"] as DataSet, (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MPayScale)] as DataSet).Copy(), (bool)ViewState["AutomaticNumberingSystem"], varFromAuthorized);
                varError_Number = objWS_Account.FI_AA_TAssetInitialBalance_Update(Convert.ToInt32(ViewState["ReferenceID"]), varFromAuthorized, (Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance) + BL_Common.Common.Const_Zero_Value_In_String_DataType] as DataSet)));

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Authorize)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    else
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), txtAssetCodeFrom.Text, txtAssetCodeTo.Text, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), false);
                        Set_Operation_Button();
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
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                 
                varError_Number = -1;
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            hdfCompanyID.Value = "";
            txtCompanyCode.Text = "";
            txtCompany.Text = "";
            hdfAssetClassID.Value = "";
            txtAssetClassCode.Text = "";
            txtAssetClassDescription.Text = "";
            hdfAssetLocationID.Value = "";
            txtAssetLocationCode.Text = "";
            txtAssetLocation.Text = "";
            txtAssetCodeFrom.Text = "";
            txtAssetCodeTo.Text = "";
            ViewState["ScreenInEditMode"] = false;
            ViewState["ReferenceID"] = objLogin_Information.LoginReferenceID;

            lblCreatedBy.Text = "";
            lblCreationDate.Text = "";
            lblModificationDate.Text = "";
            lblModifyBy.Text = "";

            if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
            {
                Set_Default_Values();

            }
            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            //Grid New Code
            ViewState["grdAssetinformationdetail_ItemsCount"] = 0;
            Session["FI_AA_TAssetInitialBalanceDetail"] = null;
            ViewState["Set_Edit_Delete_Column"] = true;

            Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["RefernceID"]), 0, 0, "", "", 0, true);


            Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance) + BL_Common.Common.Const_Zero_Value_In_String_DataType] = null;
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);


        }

        #endregion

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
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["FI_AA_MAssetInitialBalance_DataSet_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_fi_aa_tassetinitialbalance].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["FI_AA_MAssetInitialBalance_DataSet"] = Sql_MyDataSet;

                        cmbStatus.SelectedValue = (Session["FI_AA_MAssetInitialBalance_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetinitialbalance].Rows[0]["StatusID"].ToString();

                        // Set_Control_Value_From_DataSet((Session["FI_AA_MAssetInformation_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"]);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        // Clear_Page_Control();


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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
                btnPrint.Enabled = Convert.ToBoolean((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_View_Report]["Hasprivilege"]);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varReferenceID, int varAssetClassID, int varAssetLocationID, string varassetCodeFrom, string varassetCodeTo, byte varStatusID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdAssetinformationdetail);
                if (varFromPageLoad == true && varReferenceID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAssetinformationdetail);
                    Session["FI_AA_TAssetInitialBalanceDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_AA_TAssetInitialBalanceDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                //else if (varFromPageLoad == false && varReferenceID == 0)
                //{
                //    (Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet).Tables[0].Rows.Clear();
                //    Session["FI_AA_TAssetInitialBalanceDetail_Original"] = (Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet).Copy();
                //}
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_AA_TAssetInitialBalance_Search_Detail_Information(0, Convert.ToInt32(ViewState["ReferenceID"]), Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), Convert.ToInt32(hdfAssetLocationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetLocationID.Value), Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtAssetCodeFrom.Text, txtAssetCodeTo.Text, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue));

                    Session["FI_AA_TAssetInitialBalanceDetail"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_AA_TAssetInitialBalanceDetail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varReferenceID, int varAssetClassID, int varAssetLocationID, string varassetCodeFrom, string varassetCodeTo, byte varStatusID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varReferenceID, varAssetClassID, varAssetLocationID, varassetCodeFrom, varassetCodeTo, varStatusID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdAssetinformationdetail.DataSource = (DataSet)Session["FI_AA_TAssetInitialBalanceDetail"];
                    grdAssetinformationdetail.VirtualItemCount = (Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet).Tables[0].Rows.Count;
                    grdAssetinformationdetail.CurrentPageIndex = 0;
                    grdAssetinformationdetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Asset Information Detail

        protected void grdAssetinformationdetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_TAssetInitialBalanceDetail"];
                for (int i = 0; i < grdAssetinformationdetail.Items.Count; i++)
                {

                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAssetinformationdetail, (Session["FI_AA_TAssetInitialBalanceDetail"] as DataSet).Tables[pconstDataSet_Table_fi_aa_tassetinitialbalancedetail], pconst_grdAssetinformationdetail_Edit, pconst_grdAssetinformationdetail_Delete, i);
                    //for (int j = 0; j < (grdAssetinformationdetail.Items[i][grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_InServiceDate].UniqueName].Controls.Count); j++)
                    //{
                    //    if ((grdAssetinformationdetail.Items[i][grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_InServiceDate].UniqueName].Controls[j] is TextBox))
                    //    {
                    //        if ((grdAssetinformationdetail.Items[i][grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_InServiceDate].UniqueName].Controls[j] as TextBox).Text != "")
                    //        {
                    //            (grdAssetinformationdetail.Items[i][grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_InServiceDate].UniqueName].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (grdAssetinformationdetail.Items[i][grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_InServiceDate].UniqueName].Controls[j] as TextBox).Text)).ToShortDateString());
                    //        }
                    //    }

                    //}
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, null, grdAssetinformationdetail,
                 pconst_grdAssetinformationdetail_AssetCost,
                 pconst_grdAssetinformationdetail_TagCost,
                 pconst_grdAssetinformationdetail_CumulativeDepreciationAmount,
                 pconst_grdAssetinformationdetail_AssetBookValue,
                 pconst_grdAssetinformationdetail_BusinessUsePercentage,
                 pconst_grdAssetinformationdetail_CreationDate,
                 pconst_grdAssetinformationdetail_ModificationDate);
        }
        protected void grdAssetinformationdetail_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            if ((grdAssetinformationdetail.EditItems.Count != 0) || (grdAssetinformationdetail.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdAssetinformationdetail.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetinformationdetail);
        }

        protected void grdAssetinformationdetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssetinformationdetail.DataSource = (DataSet)Session["FI_AA_TAssetInitialBalanceDetail"];
            }
        }

        protected void grdAssetinformationdetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssetinformationdetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAssetinformationdetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                varModuleDetailID = Convert.ToInt32((item[pconst_grdAssetinformationdetail_AssetInitialBalanceID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAssetinformationdetail_AssetInitialBalanceID].Controls[0] as RadNumericTextBox).Text);
                ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdAssetinformationdetail_Language].FindControl("imgbtnLanguage");
                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdAssetinformationdetail_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                }
                else
                {
                    ViewState["grdAssetinformationdetail_ItemsCount"] = grdAssetinformationdetail.Items.Count;
                }
                //imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdAssetinformationdetail_ItemsCount"].ToString() + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SituationID.None) + ")");
                imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + (byte)BL_Common.Common.Enum_SoftwareComponent.Account + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance) + ",'" + varModuleDetailID + "'," + 0 + ", " + ViewState["grdAssetinformationdetail_ItemsCount"].ToString() + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SituationID.None) + ")");
               
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdAssetinformationdetail_AssetCost, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdAssetinformationdetail_TagCost, BL_Common.Common.Enum_TypeOfDecimalColumns.Cost);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,false, Session, item, true, pconst_grdAssetinformationdetail_CumulativeDepreciationAmount, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);
                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdAssetinformationdetail_BusinessUsePercentage, BL_Common.Common.Enum_TypeOfDecimalColumns.Amount);


                //(item[pconst_grdAssetinformationdetail_BusinessUsePercentage].Controls[0] as TextBox).MaxValue = 100;

                (item[pconst_grdAssetinformationdetail_AssetBookValue].Controls[0] as TextBox).Enabled = false;
                (item[pconst_grdAssetinformationdetail_AssetBookValue].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdAssetinformationdetail_CurrencyID].Controls[0] as RadComboBox).Enabled = false;

                //(item[pconst_grdAssetinformationdetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAssetinformationdetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdAssetinformationdetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdAssetinformationdetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAssetinformationdetail, pconst_grdAssetinformationdetail_InServiceDate, pconst_grdAssetinformationdetail_InServiceDate_TextBoxID, pconst_grdAssetinformationdetail_InServiceDate_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces,Session, false, (e.Item as GridEditableItem), grdAssetinformationdetail,
                  pconst_grdAssetinformationdetail_AssetCost,
                  pconst_grdAssetinformationdetail_TagCost,
                  pconst_grdAssetinformationdetail_CumulativeDepreciationAmount,
                  pconst_grdAssetinformationdetail_AssetBookValue,
                  pconst_grdAssetinformationdetail_BusinessUsePercentage,
                  pconst_grdAssetinformationdetail_CreationDate,
                  pconst_grdAssetinformationdetail_ModificationDate);

                if (grdAssetinformationdetail.MasterTableView.IsItemInserted == true)
                {
                    if (((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CompanyID].Controls[0] as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType || ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CompanyID].Controls[0] as RadNumericTextBox).Text == "")
                    {
                        (item[pconst_grdAssetinformationdetail_CompanyID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyID.ToString();
                        (item[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyCode.ToString();
                        (item[pconst_grdAssetinformationdetail_Company].Controls[0] as TextBox).Text = objLogin_Information.LoginCompany.ToString();
                        (item[pconst_grdAssetinformationdetail_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                    }
                }
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                    {

                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetinformationdetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox), (item[pconst_grdAssetinformationdetail_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetinformationdetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox), (item[pconst_grdAssetinformationdetail_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssetinformationdetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox), (item[pconst_grdAssetinformationdetail_Remark].Controls[0] as TextBox));
                }
            }
            //if (e.Item is GridCommandItem)
            //{
            //    BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
            //    hdfFixedColumnText1.Value = grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetClassDefinationCode].UniqueName + "," + grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetClassDefination].UniqueName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}


        }

        protected void grdAssetinformationdetail_ItemCreated(object sender, GridItemEventArgs e)
        
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //multilanguage
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdAssetinformationdetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetinformationdetail.ID);


                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategoryCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategoryCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDepreciationCategory_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategoryCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_DepreciationCategoryCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetinformationdetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssetLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_AssetLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetinformationdetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssetClass_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetClassDefination].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_AssetClassDefinationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetinformationdetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenterCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenterCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenterCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenterCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_CostCenterCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetinformationdetail.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_Company].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_Company].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompanyCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_Company].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetinformationdetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategory].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategory].Controls[0] as TextBox).TextChanged += new EventHandler(txtDepreciationCategory_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategory].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_DepreciationCategoryCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetinformationdetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocation].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocation].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssetLocation_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocation].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_AssetLocationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetinformationdetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox).TextChanged += new EventHandler(txtAssetClass_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_AssetClassDefination].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_AssetClassDefinationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetinformationdetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenter].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenter].Controls[0] as TextBox).TextChanged += new EventHandler(txtCostCenterCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Controlling, BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenter].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_CostCenterCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssetinformationdetail.ID);

                }

                //((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_TagCost].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_TagCost].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(CalculateAmount);

                //((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CumulativeDepreciationAmount].Controls[0] as RadNumericTextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CumulativeDepreciationAmount].Controls[0] as RadNumericTextBox).TextChanged += new EventHandler(CalculateAmount);

                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculationOFAssetBookValue(Session, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_TagCost].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CumulativeDepreciationAmount].Controls[0] as TextBox), ((e.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetBookValue].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdAssetinformationdetail, pconst_grdAssetinformationdetail_AssetCost,pconst_grdAssetinformationdetail_BusinessUsePercentage);
            }

        }

        protected void grdAssetinformationdetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_TagDetail(e);

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["FI_AA_TAssetInitialBalanceDetail"] = null;
                Session["FI_AA_TAssetInitialBalanceDetail"] = (Session["FI_AA_TAssetInitialBalanceDetail_Original"] as DataSet).Copy();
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
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_TAssetInitialBalanceDetail"];

                }

                if ((e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssetinformationdetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAssetinformationdetail_CompanyID)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_CompanyCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_Company, false);
                    }

                }
                if (varColumnUniqueName == pconst_grdAssetinformationdetail_AssetClassDefinationID)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_AssetClassDefinationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_AssetClassDefination, false);
                    }

                }
                if (varColumnUniqueName == pconst_grdAssetinformationdetail_AssetCode)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_AssetCode, false);

                }
                if (varColumnUniqueName == pconst_grdAssetinformationdetail_AssetDescription)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_AssetDescription, false);
                }
                if (varColumnUniqueName == pconst_grdAssetinformationdetail_AssetDescription1)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_AssetDescription1, false);
                }

                if (varColumnUniqueName == pconst_grdAssetinformationdetail_CurrencyID)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_CurrencyID, false);

                }
                if (varColumnUniqueName == pconst_grdAssetinformationdetail_InServiceDate)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());

                    //BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_InServiceDate, false);
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_InServiceDate);
                }

                if (varColumnUniqueName == pconst_grdAssetinformationdetail_AssetLocationID)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_AssetLocationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_AssetLocation, false);
                    }

                }


                if (varColumnUniqueName == pconst_grdAssetinformationdetail_TagDescription)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_TagDescription, false);

                }

                if (varColumnUniqueName == pconst_grdAssetinformationdetail_TagDescription1)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_TagDescription1, false);

                }
                //if (varColumnUniqueName == pconst_grdAssetinformationdetail_DepreciationCategoryID)
                //{
                //    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_DepreciationCategoryCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_DepreciationCategory, false);
                //    }

                //}
                if (varColumnUniqueName == pconst_grdAssetinformationdetail_AssetCost)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_AssetCost, false);

                }
                if (varColumnUniqueName == pconst_grdAssetinformationdetail_TagCost)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_TagCost, false);

                }
                if (varColumnUniqueName == pconst_grdAssetinformationdetail_AssetStatusID)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_AssetStatusID, false);

                }
                if (varColumnUniqueName == pconst_grdAssetinformationdetail_InventoryCycleDurationID)
                {
                    ajxmngr.Alert((Session["FI_AA_TAssetInitialBalance_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString());

                    BL_Common.Grid_Common_Function.Set_Focus_New(true, ajxmngr, grdAssetinformationdetail, varItemIndex, pconst_grdAssetinformationdetail_InventoryCycleDurationID, false);

                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset_TagDetail(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_TAssetInitialBalanceDetail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdAssetinformationdetail.PageSize * grdAssetinformationdetail.CurrentPageIndex) + e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, (grdAssetinformationdetail.PageSize * grdAssetinformationdetail.CurrentPageIndex) + e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {

                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdAssetinformationdetail_Delete] = false;
                                DataSet_Row[pconst_grdAssetinformationdetail_AssetInitialBalanceID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["FI_AA_TAssetInitialBalanceDetail"] = SQL_MyDataSet_Detail_Information;
                                grdAssetinformationdetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAssetinformationdetail_Edit] = true;
                                Session["FI_AA_TAssetInitialBalanceDetail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + (grdAssetinformationdetail.PageSize * grdAssetinformationdetail.CurrentPageIndex) + e.Item.ItemIndex + ", " + grdAssetinformationdetail.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_AA_TAssetInitialBalanceDetail"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_fi_aa_tassetinitialbalancedetail].Rows[(grdAssetinformationdetail.PageSize * grdAssetinformationdetail.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdAssetinformationdetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_fi_aa_tassetinitialbalancedetail].Rows[(grdAssetinformationdetail.PageSize * grdAssetinformationdetail.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdAssetinformationdetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_fi_aa_tassetinitialbalancedetail].Rows[(grdAssetinformationdetail.PageSize * grdAssetinformationdetail.CurrentPageIndex) + e.Item.ItemIndex][pconst_grdAssetinformationdetail_Delete].ToString()));
                    Session["FI_AA_TAssetInitialBalanceDetail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssetinformationdetail);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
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
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetinformationdetail_Row"];


                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCompanyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCompanyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_Company].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtDepreciationCategory_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategoryCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtDepreciationCategory_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategory].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAssetClass_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAssetClass_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAssetLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAssetLocation_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocation].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCostCenterCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenterCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCostCenterCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenter].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow, 0, Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), txtCompanyCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Three);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_CompanyCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdAssetinformationdetail_CompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_Company].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_CurrencyID].Controls[0] as RadComboBox).SelectedValue= My_DataRow["CurrencyID"].ToString();


            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAssetinformationdetail_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_Company].Controls[0] as TextBox));
                }
            }

        }


        protected void txtDepreciationCategory_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_DepreciationCategoryCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefinationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefinationID].Controls[0] as RadNumericTextBox).Text
                , BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdAssetinformationdetail_DepreciationCategoryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_DepreciationCategoryCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_DepreciationCategory].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAssetinformationdetail_DepreciationCategoryID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetCost].Controls[0] as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_DepreciationCategoryCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_DepreciationCategory].Controls[0] as TextBox));
                }
            }
        }

        protected void txtAssetClass_TextChanged(object sender, EventArgs e)
        
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None,false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_DepreciationCategoryCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, (sender as TextBox).Text, Convert.ToInt32(hdfAssetClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAssetClassID.Value), BL_Common.Common.Enum_SituationID.None);


            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_AssetClassDefinationCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefinationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            //hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefinationID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_LegacyCode].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdAssetinformationdetail, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox).Text);
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox));
                }
            }

        }

        protected void txtAssetLocation_TextChanged(object sender, EventArgs e)
            {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.Account,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation,
                (sender as TextBox).Text.ToString(), false,
                Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_AssetLocationCode.ToString()),
                out My_DataRow);

            (varGridEditableItem[pconst_grdAssetinformationdetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_AssetLocationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_AssetLocation].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAssetinformationdetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_InventoryCycleDurationID].Controls[0] as RadComboBox));
                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_CostCenterCode].Controls[0] as TextBox));
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_CostCenter].Controls[0] as TextBox));
                //}
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetLocationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetLocation].Controls[0] as TextBox));
                }
            }

        }

        protected void txtCostCenterCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.Controlling,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter,
                (sender as TextBox).Text.Trim(), false,
                Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]),
                HttpUtility.UrlEncode(pconst_grdAssetinformationdetail_CostCenterCode.ToString()),
                out My_DataRow,
                (sender as TextBox).Text.Trim(), 0, 0, BL_Common.Common.Enum_SituationID.None);

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            //hdfCostCenterID.Value = My_DataRow["ID"].ToString();
            //txtCostCenterCode.Text = My_DataRow["Code"].ToString();
            //txtCostCenter.Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdAssetinformationdetail_CostCenterID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_CostCenterCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssetinformationdetail_CostCenter].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdAssetinformationdetail_CostCenterID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_InventoryCycleDurationID].Controls[0] as RadComboBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_CostCenterCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_CostCenter].Controls[0] as TextBox));
                }
            }
        }

        protected void dsInventoryCycleDerationID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsInventoryCycleDerationID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_TAssetInitialbalance, objLogin_Information.LoginLanguageID, true);
        }

        protected void dsDisposalType_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsDisposalType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_retirementtype);
        }

        protected void dsCurrencyID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrencyID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_admin_currency, true);
        }

        protected void dsAssetStatus_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsAssetStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_fi_aa_assetstatus, objLogin_Information.LoginLanguageID, true);
        }

        protected void CalculateAmount(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

            RadNumericTextBox txtAssetCost = varGridEditableItem[pconst_grdAssetinformationdetail_TagCost].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtCumulativeDepamount = varGridEditableItem[pconst_grdAssetinformationdetail_CumulativeDepreciationAmount].Controls[0] as RadNumericTextBox;
            RadNumericTextBox txtAssetBookValue = varGridEditableItem[pconst_grdAssetinformationdetail_AssetBookValue].Controls[0] as RadNumericTextBox;

            txtAssetBookValue.Text = (Convert.ToDecimal(txtAssetCost.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAssetCost.Text.Trim()) - Convert.ToDecimal(txtCumulativeDepamount.Text.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCumulativeDepamount.Text.Trim())).ToString();
            if (txtAssetBookValue.Text != "")
            {
                (varGridEditableItem[pconst_grdAssetinformationdetail_AssetBookValue].Controls[0] as RadNumericTextBox).Text = (Convert.ToDecimal(txtAssetBookValue.Text)).ToString();

            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssetinformationdetail_AssetStatusID].Controls[0] as RadComboBox));

        }



        #endregion

        protected void imgbtnAssetClassCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetClassCode_TextChanged(sender, e);
        }

        protected void imgbtnAssetLocation_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAssetLocationCode_TextChanged(sender, e);
        }

        protected void txtAssetClassCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination, txtAssetClassCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetClassCode.ID, out My_DataRow);
            hdfAssetClassID.Value = My_DataRow["ID"].ToString();
            txtAssetClassCode.Text = My_DataRow["Code"].ToString();
            txtAssetClassDescription.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (hdfAssetClassID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);

            }

        }

        protected void txtAssetLocationCode_TextChanged(object sender, EventArgs e)
        
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetLocation, txtAssetLocationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAssetLocationCode.ID, out My_DataRow);
            hdfAssetLocationID.Value = My_DataRow["ID"].ToString();
            txtAssetLocationCode.Text = My_DataRow["Code"].ToString();
            txtAssetLocation.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfAssetLocationID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCodeFrom);

            }



        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MAssetInformation:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtAssetCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfAssetID);
                                //            varControlArrayList.Add(txtAssetCode);
                                //            varControlArrayList.Add(txtAssetDescription);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if ((txtAssetCode.Text != ""))
                                //            {
                                //                ViewState["Search_From_TextChange"] = true;
                                //                btnSearch_Click(sender, e);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCode);
                                //            }
                                //        }


                                //    }
                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_acc_MAssetClassDefination:
                                    {
                                        if (varSearchComponent[2].ToString() == txtAssetClassCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfAssetClassID);
                                            varControlArrayList.Add(txtAssetClassCode);
                                            varControlArrayList.Add(txtAssetClassDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfAssetClassID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);

                                            }
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                            if (varSearchComponent_Grid[2] == grdAssetinformationdetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetinformationdetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAssetinformationdetail_AssetClassDefinationCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefinationID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefinationID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_LegacyCode].Controls[0] as TextBox));
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdAssetinformationdetail, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdAssetinformationdetail_Row"] = null;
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
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetCodeFrom);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetLocationCode);
                                            }
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {

                                            //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                            if (varSearchComponent_Grid[2] == grdAssetinformationdetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetinformationdetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAssetinformationdetail_AssetLocationCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocationID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocation].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocationID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_InventoryCycleDurationID].Controls[0] as RadComboBox));
                                                        //if (objLogin_Information.MultiLanguageSupported == true)
                                                        //{
                                                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenterCode].Controls[0] as TextBox));
                                                        //}
                                                        //else
                                                        //{
                                                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenter].Controls[0] as TextBox));
                                                        //}
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocationCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetLocation].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdAssetinformationdetail_Row"] = null;
                                            }

                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.CTRL_MCostCenter:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2].ToString() == grdAssetinformationdetail.ID.ToString())
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetinformationdetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAssetinformationdetail_CostCenterCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenterID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenterCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenter].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenterID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_InventoryCycleDurationID].Controls[0] as RadComboBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenterCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CostCenter].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdAssetinformationdetail_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompany);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAssetClassCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);

                                            }
                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdAssetinformationdetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetinformationdetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAssetinformationdetail_CompanyCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CompanyID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_Company].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CurrencyID].Controls[0] as RadComboBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefinationCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetClassDefination].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_CompanyCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_Company].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdAssetinformationdetail_Row"] = null;
                                            }
                                        }
                                    }
                                    break;



                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_AA_MDepreciationCategory:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdAssetinformationdetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAssetinformationdetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAssetinformationdetail_DepreciationCategoryCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategoryID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategoryCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategory].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategoryID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_AssetCost].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategoryCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssetinformationdetail_DepreciationCategoryCode].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdAssetinformationdetail_Row"] = null;
                                            }
                                        }
                                    }
                                    break;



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
        //protected void calInServiceDate_SelectionChanged(object sender, EventArgs e)
        //{
        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    PopupControlExtender pceInServiceDate = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceInServiceDate");
        //    pceInServiceDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAssetinformationdetail_BusinessUsePercentage].Controls[0] as TextBox));
         
        //}
        //protected void txtInServiceDate_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        GridEditableItem itm = (sender as TextBox).NamingContainer as GridEditableItem;

        //        System.DateTime varSelectedDate;
        //        if (System.DateTime.TryParse(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, (sender as TextBox).Text), out varSelectedDate) == false)
        //        {
        //            (sender as TextBox).Text = "";
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        }
        //        else
        //        {
        //            (sender as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Convert.ToDateTime(varSelectedDate).ToShortDateString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[pconst_grdAssetinformationdetail_BusinessUsePercentage].Controls[0] as TextBox));
        //        }
        //        (itm[pconst_grdAssetinformationdetail_InServiceDate].FindControl("calInServiceDate") as Calendar).SelectedDate = varSelectedDate;
        //        (itm[pconst_grdAssetinformationdetail_InServiceDate].FindControl("calInServiceDate") as Calendar).VisibleDate = varSelectedDate;
        
        //    }
        //    catch
        //    {
        //        (sender as TextBox).Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
        //        throw;
        //    }
        //}
        //protected void calInServiceDate_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        //{
        //    Page page = HttpContext.Current.CurrentHandler as Page;

        //    GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdAssetinformationdetail.Columns[pconst_grdAssetinformationdetail_ColIndex_InServiceDate].UniqueName].FindControl("txtInServiceDate") as TextBox));

        //}
    }
}
