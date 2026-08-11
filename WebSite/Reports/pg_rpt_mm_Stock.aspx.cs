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


namespace DentaSoft.Reports
{
    public partial class pg_rpt_mm_Stock : System.Web.UI.Page
    {
        //*** Replace MM_Tpurchaseorder With the your table name
        //*** Replace WS_materialManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_Admin objWS_Admin;
        const byte pconstDataSet_Table_Item = 0;
        const byte pconstDataSet_Table_Item_Detail = 0;

        const byte pconstDataSet_Table_ItemSL = 0;
        const byte pconstDataSet_Table_ItemSL_Detail = 0;

        const byte pconstDataSet_Table_Item_ItemWise = 0;
        const byte pconstDataSet_Table_Item_ItemWise_Detail = 0;

        const byte pconstDataSet_Table_OrganizationUnit = 0;
        const byte pconstDataSet_Table_OrganizationUnit_Detail = 0;

        const byte pconstDataSet_Table_OrganizationUnit2 = 0;
        const byte pconstDataSet_Table_OrganizationUnit_Detail2 = 0;

        const byte pconstDataSet_Table_ScopeLevel = 0;
        const byte pconstDataSet_Table_ScopeLevel_Detail = 0;

        const byte pconstDataSet_Table_Company = 0;
        const byte pconstDataSet_Table_Company_Detail = 0;

        const byte pconstDataSet_Table_MovementType = 0;
        const byte pconstDataSet_Table_MovementType_Detail = 0;

        const byte pconstDataSet_Table_OrganizationUnitSL = 0;
        const byte pconstDataSet_Table_OrganizationUnit_DetailSL = 0;

        const string pconst_grdOrganizationUnitInformation_Select = "Select";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnitCode = "OrganizationUnitCode";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnit = "OrganizationUnit";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnit1 = "OrganizationUnit1";
        const string pconst_grdOrganizationUnitInformation_WarehouseID = "WarehouseID";
        const string pconst_grdOrganizationUnitInformation_WarehouseCode = "WarehouseCode";
        const string pconst_grdOrganizationUnitInformation_WarehouseDescription = "WarehouseDescription";
        const string pconst_grdOrganizationUnitInformation_WarehouseDescription1 = "WarehouseDescription1";

        const int pconst_grdOrganizationUnitInformation_ColIndex_Select = 0;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitID = 1;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitCode = 2;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit = 3;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1 = 4;
        const int pconst_grdOrganizationUnitInformation_ColIndex_WarehouseID = 5;
        const int pconst_grdOrganizationUnitInformation_ColIndex_WarehouseCode = 6;
        const int pconst_grdOrganizationUnitInformation_ColIndex_WarehouseDescription = 7;
        const int pconst_grdOrganizationUnitInformation_ColIndex_WarehouseDescription1 = 8;

        const string pconst_grdItemInformation_Select = "Select";
        const string pconst_grdItemInformation_ItemID = "ItemID";
        const string pconst_grdItemInformation_ItemCode = "Code";
        const string pconst_grdItemInformation_Item = "Description";
        const string pconst_grdItemInformation_Item1 = "Description1";

        const int pconst_grdItemInformation_ColIndex_Select = 0;
        const int pconst_grdItemInformation_ColIndex_ItemID = 1;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 2;
        const int pconst_grdItemInformation_ColIndex_Item = 3;
        const int pconst_grdItemInformation_ColIndex_Item1 = 4;

        const string pconst_grdItemGroupInformationIGWise_Select = "Select";
        const string pconst_grdItemGroupInformationIGWise_ItemGroupID = "ItemGroupID";
        const string pconst_grdItemGroupInformationIGWise_ItemGroupCode = "Code";
        const string pconst_grdItemGroupInformationIGWise_ItemGroup = "Description";
        const string pconst_grdItemGroupInformationIGWise_ItemGroup1 = "Description1";

        const int pconst_grdItemGroupInformationIGWise_ColIndex_Select = 0;
        const int pconst_grdItemGroupInformationIGWise_ColIndex_ItemGroupID = 1;
        const int pconst_grdItemGroupInformationIGWise_ColIndex_ItemGroupCode = 2;
        const int pconst_grdItemGroupInformationIGWise_ColIndex_ItemGroup = 3;
        const int pconst_grdItemGroupInformationIGWise_ColIndex_ItemGroup1 = 4;

        const string pconst_grdItemCategoryInformationICWise_Select = "Select";
        const string pconst_grdItemCategoryInformationICWise_ItemCategoryID = "ItemCategoryID";
        const string pconst_grdItemCategoryInformationICWise_ItemCategoryCode = "Code";
        const string pconst_grdItemCategoryInformationICWise_ItemCategory = "Description";
        const string pconst_grdItemCategoryInformationICWise_ItemCategory1 = "Description1";

        const int pconst_grdItemCategoryInformationICWise_ColIndex_Select = 0;
        const int pconst_grdItemCategoryInformationICWise_ColIndex_ItemCategoryID = 1;
        const int pconst_grdItemCategoryInformationICWise_ColIndex_ItemCategoryCode = 2;
        const int pconst_grdItemCategoryInformationICWise_ColIndex_ItemCategory = 3;
        const int pconst_grdItemCategoryInformationICWise_ColIndex_ItemCategory1 = 4;


        const string pconst_grdItemInformationOUWise_Select = "Select";
        const string pconst_grdItemInformationOUWise_ItemID = "ItemID";
        const string pconst_grdItemInformationOUWise_ItemCode = "Code";
        const string pconst_grdItemInformationOUWise_Item = "Description";
        const string pconst_grdItemInformationOUWise_Item1 = "Description1";

        const int pconst_grdItemInformationOUWise_ColIndex_Select = 0;
        const int pconst_grdItemInformationOUWise_ColIndex_ItemID = 1;
        const int pconst_grdItemInformationOUWise_ColIndex_ItemCode = 2;
        const int pconst_grdItemInformationOUWise_ColIndex_Item = 3;
        const int pconst_grdItemInformationOUWise_ColIndex_Item1 = 4;

        const string pconst_grdOrganizationUnitInformationItemWise_Select = "Select";
        const string pconst_grdOrganizationUnitInformationItemWise_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdOrganizationUnitInformationItemWise_OrganizationUnitCode = "Code";
        const string pconst_grdOrganizationUnitInformationItemWise_OrganizationUnit = "Description";
        const string pconst_grdOrganizationUnitInformationItemWise_OrganizationUnit1 = "Description1";

        const int pconst_grdOrganizationUnitInformationItemWise_ColIndex_Select = 0;
        const int pconst_grdOrganizationUnitInformationItemWise_ColIndex_OrganizationUnitID = 1;
        const int pconst_grdOrganizationUnitInformationItemWise_ColIndex_OrganizationUnitCode = 2;
        const int pconst_grdOrganizationUnitInformationItemWise_ColIndex_OrganizationUnit = 3;
        const int pconst_grdOrganizationUnitInformationItemWise_ColIndex_OrganizationUnit1 = 4;

        const string pconst_grdItemGroupInformationOUWise_Select = "Select";
        const string pconst_grdItemGroupInformationOUWise_ItemGroupID = "ItemGroupID";
        const string pconst_grdItemGroupInformationOUWise_ItemGroupCode = "Code";
        const string pconst_grdItemGroupInformationOUWise_ItemGroup = "Description";
        const string pconst_grdItemGroupInformationOUWise_ItemGroup1 = "Description1";

        const int pconst_grdItemGroupInformationOUWise_ColIndex_Select = 0;
        const int pconst_grdItemGroupInformationOUWise_ColIndex_ItemGroupID = 1;
        const int pconst_grdItemGroupInformationOUWise_ColIndex_ItemGroupCode = 2;
        const int pconst_grdItemGroupInformationOUWise_ColIndex_ItemGroup = 3;
        const int pconst_grdItemGroupInformationOUWise_ColIndex_ItemGroup1 = 4;

        const string pconst_grdItemCategoryInformationOUWise_Select = "Select";
        const string pconst_grdItemCategoryInformationOUWise_ItemCategoryID = "ItemCategoryID";
        const string pconst_grdItemCategoryInformationOUWise_ItemCategoryCode = "Code";
        const string pconst_grdItemCategoryInformationOUWise_ItemCategory = "Description";
        const string pconst_grdItemCategoryInformationOUWise_ItemCategory1 = "Description1";

        const int pconst_grdItemCategoryInformationOUWise_ColIndex_Select = 0;
        const int pconst_grdItemCategoryInformationOUWise_ColIndex_ItemCategoryID = 1;
        const int pconst_grdItemCategoryInformationOUWise_ColIndex_ItemCategoryCode = 2;
        const int pconst_grdItemCategoryInformationOUWise_ColIndex_ItemCategory = 3;
        const int pconst_grdItemCategoryInformationOUWise_ColIndex_ItemCategory1 = 4;


        const string pconst_grdMovementtype_Select = "Select";
        const string pconst_grdMovementtype_SoftwareSubComponentID = "SoftwareSubComponentID";
        const string pconst_grdMovementtype_Description = "Description";
        const string pconst_grdMovementtype_Description1 = "Description1";

        const int pconst_grdMovementtype_ColIndex_Select = 0;
        const int pconst_grdMovementtype_ColIndex_SoftwareSubComponentID = 1;
        const int pconst_grdMovementtype_ColIndex_Description = 2;
        const int pconst_grdMovementtype_ColIndex_Description1 = 3;

        const string pconst_grdScopeLevelWise_Select = "Select";
        const string pconst_grdScopeLevelWise_OUID = "OrganizationUnitID";
        const string pconst_grdScopeLevelWise_WHID = "WarehouseID";
        const string pconst_grdScopeLevelWise_CompanyID = "CompanyID";
        const string pconst_grdScopeLevelWise_Code = "Code";
        const string pconst_grdScopeLevelWise_Description = "Description";
        const string pconst_grdScopeLevelWise_Description1 = "Description1";

        const int pconst_grdScopeLevelWise_ColIndex_Select = 0;
        const int pconst_grdScopeLevelWise_ColIndex_OUID = 1;
        const int pconst_grdScopeLevelWise_ColIndex_WHID = 2;
        const int pconst_grdScopeLevelWise_ColIndex_CompanyID = 3;
        const int pconst_grdScopeLevelWise_ColIndex_Code = 4;
        const int pconst_grdScopeLevelWise_ColIndex_Description = 5;
        const int pconst_grdScopeLevelWise_ColIndex_Description1 = 6;

        const string pconst_grdCompany_Select = "Select";
        const string pconst_grdCompany_CompanyID = "CompanyID";
        const string pconst_grdCompany_Code = "Code";
        const string pconst_grdCompany_Description = "Description";
        const string pconst_grdCompany_Description1 = "Description1";

        const int pconst_grdCompany_ColIndex_Select = 0;
        const int pconst_grdCompany_ColIndex_CompanyID = 1;
        const int pconst_grdCompany_ColIndex_Code = 2;
        const int pconst_grdCompany_ColIndex_Description = 3;
        const int pconst_grdCompany_ColIndex_Description1 = 4;

        const string pconst_grdItemInformationScopeLevelWise_Select = "Select";
        const string pconst_grdItemInformationScopeLevelWise_ItemID = "ItemID";
        const string pconst_grdItemInformationScopeLevelWise_Code = "Code";
        const string pconst_grdItemInformationScopeLevelWise_Description = "Description";
        const string pconst_grdItemInformationScopeLevelWise_Description1 = "Description1";

        const int pconst_grdItemInformationScopeLevelWise_ColIndex_Select = 0;
        const int pconst_grdItemInformationScopeLevelWise_ColIndex_ItemID = 1;
        const int pconst_grdItemInformationScopeLevelWise_ColIndex_Code = 2;
        const int pconst_grdItemInformationScopeLevelWise_ColIndex_Description = 3;
        const int pconst_grdItemInformationScopeLevelWise_ColIndex_Description1 = 4;


        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCompanySL.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                rqfvCompanyWithGrid.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString();
                //rqfvOrganizationUnit.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvOrganizationUnitSL.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvOrganizationUnitItemWise.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvItemGroupIGWise.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvItemGroupOUWise.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvItemCategoryICWise.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //rqfvItemCategoryOUWise.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //rqfvItemOUWise.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvItem.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvItemSL.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                //rqfWarehouse.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                rqfvWareHouseSL.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
                //cvFromToDate.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString();
                rqfvReport.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvScopeLevel.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString();
                rqfvReportType.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString();
                rqfvCompareWith.ErrorMessage = (Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if (pnlDuration.Visible)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    if (txtStartingDate.Text != "")
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text)).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text)).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                        {
                            //ajxmngr.Alert(lblCust.Text + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Custom_Range_From_Date_FinacialYearDateViolation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStartingDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if (txtEndingDate.Text != "")
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text)).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text)).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Custom_Range_To_Date_FinacialYearDateViolation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEndingDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                    if (txtStartingDate.Text != "" && txtEndingDate.Text != "")
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text)).Date > Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text)).Date)
                        {
                            ajxmngr.Alert((Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStartingDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (pnlAsOnDate.Visible)
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    if (txtAsOnDate.Text != "")
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAsOnDate.Text)).Date < objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAsOnDate.Text)).Date > objLogin_Information.LoginFinYearEndingDate.Date)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_As_On_Date_FinacialYearDateViolation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAsOnDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (pnlItemInformation.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeItem.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (pnlScopeLevelWiseInformation.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (pnlOrganizationUnitScopeLevel.Visible)
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0], pconst_grdScopeLevelWise_Select) == false)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScopeLevelWise);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        if (pnlWarehouseScopeLevel.Visible)
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0], pconst_grdScopeLevelWise_Select) == false)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScopeLevelWise);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        if (pnlCompanyScopeLevel.Visible)
                            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0], pconst_grdScopeLevelWise_Select) == false)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScopeLevelWise);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }


                    }
                    if (Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformationScopeLevelWise_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformationScopeLevelWise);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }
                if (pnlCompanyWithGrid.Visible)
                {
                    if (Convert.ToByte(cmbSelectionTypeCompany.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0], pconst_grdCompany_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCompany);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                }
                //if (pnlScopeLevelWiseInformation.Visible == true)
                //{
                //    if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                //    {
                //        if (pnlOrganizationUnitScopeLevel.Visible)
                //        {
                //            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0], pconst_grdScopeLevelWise_Select) == false)
                //            {
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScopeLevelWise);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //        if (pnlCompanyScopeLevel.Visible)
                //        {
                //            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0], pconst_grdScopeLevelWise_Select) == false)
                //            {
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScopeLevelWise);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //        if (pnlOrganizationUnitScopeLevel.Visible)
                //        {
                //            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0], pconst_grdScopeLevelWise_Select) == false)
                //            {
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdScopeLevelWise);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformationScopeLevelWise_Select) == false)
                //        {
                //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformationScopeLevelWise);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}

                //Removed//
                //if (pnlOrganizationUnitInformation.Visible == true)
                //{
                //    if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                //    {
                //        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[0], pconst_grdOrganizationUnitInformation_Select) == false)
                //        {
                //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOrganizationUnitInformation);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}
                //Removed//
                //if (pnlOUWiseItemWiseInformation.Visible == true)
                //{
                //    if (Convert.ToByte(cmbSelectionTypeItemOUWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                //    {
                //        if (optItem.Checked == true)
                //        {
                //            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_MItem_Detail_DataSetOUWise"] as DataSet).Tables[0], pconst_grdItemInformationOUWise_Select) == false)
                //            {
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformationOUWise);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //        else if (optItemGroup.Checked == true)
                //        {
                //            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_MItemGroup_Detail_DataSet_OUWise"] as DataSet).Tables[0], pconst_grdItemGroupInformationOUWise_Select) == false)
                //            {
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemGroupInformationOUWise);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //        else if (optItemCategory.Checked == true)
                //        {
                //            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_MItemCategory_Detail_DataSet_OUWise"] as DataSet).Tables[0], pconst_grdItemCategoryInformationOUWise_Select) == false)
                //            {
                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemCategoryInformationOUWise);
                //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //            }
                //        }
                //    }
                //}

                //if (pnlOUWiseItemWiseInformation.Visible == true)
                //{
                //    if (Convert.ToByte(cmbSelectionTypeOrganizationUnitItemWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                //    {
                //        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["LO_MOrganizationUnit_Detail_DataSet_ItemWise"] as DataSet).Tables[0], pconst_grdItemInformation_Select) == false)
                //        {
                //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOrganizationUnitInformationItemWise);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}

                //Removed
                //if (pnlItemGroupInformation.Visible == true)
                //{
                //    if (Convert.ToByte(cmbSelectionTypeItemGroupIGWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                //    {
                //        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet).Tables[0], pconst_grdItemGroupInformationIGWise_Select) == false)
                //        {
                //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemGroupInformationIGWise);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}

                //if (pnlItemCategoryInformation.Visible == true)
                //{
                //    if (Convert.ToByte(cmbSelectionTypeItemCategoryICWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                //    {
                //        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet).Tables[0], pconst_grdItemCategoryInformationICWise_Select) == false)
                //        {
                //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemCategoryInformationICWise);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //    }
                //}
                //Removed

                if (pnlmovementtype.Visible)
                {
                    //   Session["LO_Movementtype_Detail_DataSet"]
                    if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Movement_Register))
                    {
                        int varCount = (Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Select(pconst_grdMovementtype_Select + " = 1").Length;
                        //for (int i = 0; i < (Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                        //{
                        //    if ((bool)(Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdMovementtype_Select] == true)
                        //    {
                        //        varCount++;
                        //    }
                        //}
                        //if (!((varCount == (Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Rows.Count) || varCount == 1))
                        if (
                                varCount < (Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Rows.Count
                            && varCount > 1
                            )
                        {
                            ajxmngr.Alert((Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMovementtype);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    else
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0], pconst_grdMovementtype_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMovementtype);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }

                }

                if (pnlDuration.Visible == true)
                {
                    if ((txtStartingDate.Text == "") || (txtEndingDate.Text == ""))
                    {
                        ajxmngr.Alert((Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        if (txtStartingDate.Text == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStartingDate);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEndingDate);
                        }
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if ((txtStartingDate.Text == "") && (txtEndingDate.Text == ""))
                    {
                        ajxmngr.Alert((Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStartingDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (pnlCompareWith.Visible == true)
                {
                    if ((txtCWFromDate.Text == "") || (txtCWToDate.Text == ""))
                    {
                        ajxmngr.Alert((Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        if (txtCWFromDate.Text == "")
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCWFromDate);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCWToDate);
                        }
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    else if ((txtCWFromDate.Text == "") && (txtCWToDate.Text == ""))
                    {
                        ajxmngr.Alert((Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCWFromDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (txtCWFromDate.Text != "" && txtCWToDate.Text != "")
                    {
                        if (Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtCWFromDate.Text)).Date > Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtCWToDate.Text)).Date)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCWFromDate);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Panel_On_PageLoad();
                    //cmbReport.SelectedItem.Text = "";
                    cmbReport.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    Set_Default_Value_To_Combo();
                }

                //Removed
                //if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                //{
                //    hdfCompanyID.Value = "";
                //    txtCompanyCode.Text = "";
                //    txtCompany.Text = "";
                //}
                //else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCompanyInformation.Visible == false))
                //{
                //    hdfCompanyID.Value = "";
                //    txtCompanyCode.Text = "";
                //    txtCompany.Text = "";
                //}
                //Removed

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfCompanyIDWithoutChk.Value = "";
                    txtCompanyCodeWithoutChk.Text = "";
                    txtCompanyWithoutChk.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCompanyInformationWithoutCheckBox.Visible == false))
                {
                    hdfCompanyIDWithoutChk.Value = "";
                    txtCompanyCodeWithoutChk.Text = "";
                    txtCompanyWithoutChk.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    //Removed
                    //hdfCompanyID.Value = "";
                    //txtCompanyCode.Text = "";
                    //txtCompany.Text = "";
                    //Removed
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlforstockitem.Visible == false))
                {
                    ChkDspstk.Checked = false;
                    //ChkGrpCmpStk.Checked = false;
                    //txtstkage.Text = "";

                }
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    ChkDspstk.Checked = false;
                    //ChkGrpCmpStk.Checked = false;
                    //txtstkage.Text = "";
                }
                //Removed//
                //else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlOrganizationUnitInformation.Visible == false))
                //{
                //    hdfOrganizationUnitID.Value = "";
                //    txtOrganizationUnitCode.Text = "";
                //    txtOrganizationUnit.Text = "";

                //    Set_Grid_Value_From_DataSet_OrganziationUnit(grdOrganizationUnitInformation, 0, true);
                //    cmbSelectionTypeOrganizationUnit.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                //}

                //if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                //{
                //    hdfOrganizationUnitIDWithoutGrid.Value = "";
                //    txtOrganizationUnitCodeWithoutGrid.Text = "";
                //    txtOrganizationUnitWithoutGrid.Text = "";
                //}
                //else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlOrganizationUnitWithoutGrid.Visible == false))
                //{
                //    hdfOrganizationUnitIDWithoutGrid.Value = "";
                //    txtOrganizationUnitCodeWithoutGrid.Text = "";
                //    txtOrganizationUnitWithoutGrid.Text = "";
                //}
                //Removed//
                //Removed
                //if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                //{
                //    hdfItemGroupIDIGWise.Value = "";
                //    txtItemGroupCodeIGWise.Text = "";
                //    txtItemGroupIGWise.Text = "";

                //    Set_Grid_Value_From_DataSet_ItemGroupIGWise(true);
                //    cmbSelectionTypeItemGroupIGWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                //}
                //else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlItemGroupInformation.Visible == false))
                //{
                //    hdfItemGroupIDIGWise.Value = "";
                //    txtItemGroupCodeIGWise.Text = "";
                //    txtItemGroupIGWise.Text = "";

                //    Set_Grid_Value_From_DataSet_ItemGroupIGWise(true);
                //    cmbSelectionTypeItemGroupIGWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                //}

                //if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                //{
                //    hdfItemCategoryIDICWise.Value = "";
                //    txtItemCategoryCodeICWise.Text = "";
                //    txtItemCategoryICWise.Text = "";

                //    Set_Grid_Value_From_DataSet_ItemCategoryICWise(true);
                //    cmbSelectionTypeItemCategoryICWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                //}
                //else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlItemCategoryInformation.Visible == false))
                //{
                //    hdfItemCategoryIDICWise.Value = "";
                //    txtItemCategoryCodeICWise.Text = "";
                //    txtItemCategoryICWise.Text = "";

                //    Set_Grid_Value_From_DataSet_ItemCategoryICWise(true);
                //    cmbSelectionTypeItemCategoryICWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                //}
                //Removed

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Warehouse_Change();
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlWarehouse.Visible == false))
                {
                    Warehouse_Change();
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    chkIncludeItemCategoryInTheReport.Checked = false;
                    chkIncludeItemInTheReport.Checked = false;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlItem.Visible == false))
                {
                    chkIncludeItemCategoryInTheReport.Checked = false;
                    chkIncludeItemInTheReport.Checked = false;
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    chkConsiderActualStock.Checked = false;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlConsiderActualStock.Visible == false))
                {
                    chkConsiderActualStock.Checked = false;
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtPhysicalInventoryCode.Text = "";
                    hdfPhysicalInventoryID.Value = "";
                    hdfReferenceID.Value = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlAdjustmentType.Visible == false))
                {
                    txtPhysicalInventoryCode.Text = "";
                    hdfReferenceID.Value = "";
                    hdfPhysicalInventoryID.Value = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    //ChkGrpCmpStk.Checked = false;
                    ChkDspstk.Checked = false;
                    //ChkGrpCmpStk.Enabled = true;
                    ChkDspstk.Enabled = true;
                    //txtstkage.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlforstockitem.Visible == false))
                {
                    //ChkGrpCmpStk.Checked = false;
                    ChkDspstk.Checked = false;
                    // ChkGrpCmpStk.Enabled = true;
                    ChkDspstk.Enabled = true;
                    //txtstkage.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfItemTypeID.Value = "";
                    txtItemType.Text = "";
                    txtItemTypeCode.Text = "";
                    hdfItemGroupID.Value = "";
                    txtItemGroupCode.Text = "";
                    txtItemGroup.Text = "";
                    hdfItemCategoryID.Value = "";
                    txtItemCategoryCode.Text = "";
                    txtItemCategory.Text = "";
                    hdfItemID.Value = "";
                    txtItemCode.Text = "";
                    txtItem.Text = "";

                    Set_Grid_Value_From_DataSet_Item(grdItemInformation, 0, 0, 0, true);
                    cmbSelectionTypeItem.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlItemInformation.Visible == false))
                {
                    hdfItemTypeID.Value = "";
                    txtItemType.Text = "";
                    txtItemTypeCode.Text = "";
                    hdfItemGroupID.Value = "";
                    txtItemGroupCode.Text = "";
                    txtItemGroup.Text = "";
                    hdfItemCategoryID.Value = "";
                    txtItemCategoryCode.Text = "";
                    txtItemCategory.Text = "";
                    hdfItemID.Value = "";
                    txtItemCode.Text = "";
                    txtItem.Text = "";

                    Set_Grid_Value_From_DataSet_Item(grdItemInformation, 0, 0, 0, true);
                    cmbSelectionTypeItem.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfCompanyIDScopeLevelCMPY.Value = "";
                    txtCompanyCodeScopeLevelCMPY.Text = "";
                    txtCompanyScopeLevelCMPY.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlScopeLevel_CMPY.Visible == false))
                {
                    hdfCompanyIDScopeLevelCMPY.Value = "";
                    txtCompanyCodeScopeLevelCMPY.Text = "";
                    txtCompanyScopeLevelCMPY.Text = "";
                }
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfUOMID.Value = "";
                    txtUOMCode.Text = "";
                    txtUOM.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlUOM.Visible == false))
                {
                    hdfUOMID.Value = "";
                    txtUOMCode.Text = "";
                    txtUOM.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfOrganizationUnitIDScopeLevelOU.Value = "";
                    txtOrganizationUnitCodeScopeLevelOU.Text = "";
                    txtOrganizationUnitScopeLevelOU.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlScopeLevel_OU.Visible == false))
                {
                    hdfOrganizationUnitIDScopeLevelOU.Value = "";
                    txtOrganizationUnitCodeScopeLevelOU.Text = "";
                    txtOrganizationUnitScopeLevelOU.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfWarehouseIDScopeLevelWH.Value = "";
                    txtWarehouseCodeScopeLevelWH.Text = "";
                    txtWarehouseScopeLevelWH.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlScopeLevel_WH.Visible == false))
                {
                    hdfWarehouseIDScopeLevelWH.Value = "";
                    txtWarehouseCodeScopeLevelWH.Text = "";
                    txtWarehouseScopeLevelWH.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    //ChkGrpCmpStk.Checked = false;
                    ChkDspstk.Checked = false;
                    //txtstkage.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlforstockitem.Visible == false))
                {
                    //ChkGrpCmpStk.Checked = false;
                    ChkDspstk.Checked = false;
                    //txtstkage.Text = "";
                }
                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    ViewState["ItemCategorySL"] = 0;
                    ViewState["ItemGroupSL"] = 0;
                    ViewState["ItemTypeSL"] = 0;
                    ViewState["OrganizationUnitSL"] = 0;
                    ViewState["CompanySL"] = 0;
                    hdfItemTypeIDScopeLevelWise.Value = "";
                    txtItemTypeScopeLevelWise.Text = "";
                    txtItemTypeCodeScopeLevelWise.Text = "";
                    hdfItemGroupIDScopeLevelWise.Value = "";
                    txtItemGroupCodeScopeLevelWise.Text = "";
                    txtItemGroupScopeLevelWise.Text = "";
                    hdfItemCategoryIDScopeLevelWise.Value = "";
                    txtItemCategoryCodeScopeLevelWise.Text = "";
                    txtItemCategoryScopeLevelWise.Text = "";
                    hdfItemIDScopeLevelWise.Value = "";
                    txtItemCodeScopeLevelWise.Text = "";
                    txtItemScopeLevelWise.Text = "";

                    hdfOrganizationUnitIDScopeLevel.Value = "";
                    txtOrganizationUnitCodeScopeLevel.Text = "";
                    txtOrganizationUnitScopeLevel.Text = "";

                    hdfWarehouseIDScopeLevel.Value = "";
                    txtWarehouseCodeScopeLevel.Text = "";
                    txtWarehouseScopeLevel.Text = "";

                    hdfCompanyIDScopeLevel.Value = "";
                    txtCompanyCodeScopeLevel.Text = "";
                    txtCompanyScopeLevel.Text = "";

                    hdfCompanyIDWithoutChk.Value = "";
                    txtCompanyWithoutChk.Text = "";
                    txtCompanyCodeWithoutChk.Text = "";



                    Set_Grid_Value_From_DataSet_Item(grdItemInformationScopeLevelWise, Convert.ToInt32(ViewState["ItemCategorySL"]), Convert.ToInt32(ViewState["ItemGroupSL"]), Convert.ToInt32(ViewState["ItemTypeSL"]), true);
                    if (!pnlOrganizationUnitScopeLevel.Visible)
                    {
                        Set_Grid_Value_From_DataSet_OrganziationUnit(grdScopeLevelWise, Convert.ToInt32(ViewState["OrganizationUnitSL"]), true);
                    }
                    if (!pnlWarehouseScopeLevel.Visible)
                    {
                        Set_Grid_Value_From_DataSet_Warehouse(grdScopeLevelWise, Convert.ToInt32(ViewState["OrganizationUnitSL"]), true);
                    }
                    if (!pnlCompanyScopeLevel.Visible)
                    {
                        Set_Grid_Value_From_DataSet_Company(grdScopeLevelWise, Convert.ToInt32(ViewState["CompanySL"]), true);
                    }

                    cmbSelectionTypeItemWiseSL.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    cmbSelectionTypeScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlScopeLevelWiseInformation.Visible == false))
                {
                    ViewState["ItemCategorySL"] = 0;
                    ViewState["ItemGroupSL"] = 0;
                    ViewState["ItemTypeSL"] = 0;
                    ViewState["OrganizationUnitSL"] = 0;
                    ViewState["CompanySL"] = 0;
                    hdfItemTypeIDScopeLevelWise.Value = "";
                    txtItemTypeScopeLevelWise.Text = "";
                    txtItemTypeCodeScopeLevelWise.Text = "";
                    hdfItemGroupIDScopeLevelWise.Value = "";
                    txtItemGroupCodeScopeLevelWise.Text = "";
                    txtItemGroupScopeLevelWise.Text = "";
                    hdfItemCategoryIDScopeLevelWise.Value = "";
                    txtItemCategoryCodeScopeLevelWise.Text = "";
                    txtItemCategoryScopeLevelWise.Text = "";
                    hdfItemIDScopeLevelWise.Value = "";
                    txtItemCodeScopeLevelWise.Text = "";
                    txtItemScopeLevelWise.Text = "";

                    hdfOrganizationUnitIDScopeLevel.Value = "";
                    txtOrganizationUnitCodeScopeLevel.Text = "";
                    txtOrganizationUnitScopeLevel.Text = "";

                    hdfWarehouseIDScopeLevel.Value = "";
                    txtWarehouseCodeScopeLevel.Text = "";
                    txtWarehouseScopeLevel.Text = "";

                    hdfCompanyIDScopeLevel.Value = "";
                    txtCompanyCodeScopeLevel.Text = "";
                    txtCompanyScopeLevel.Text = "";

                    hdfCompanyIDWithoutChk.Value = "";
                    txtCompanyWithoutChk.Text = "";
                    txtCompanyCodeWithoutChk.Text = "";

                    Set_Grid_Value_From_DataSet_Item(grdItemInformationScopeLevelWise, Convert.ToInt32(ViewState["ItemCategorySL"]), Convert.ToInt32(ViewState["ItemGroupSL"]), Convert.ToInt32(ViewState["ItemTypeSL"]), true);
                    if (!pnlOrganizationUnitScopeLevel.Visible)
                    {
                        Set_Grid_Value_From_DataSet_OrganziationUnit(grdScopeLevelWise, Convert.ToInt32(ViewState["OrganizationUnitSL"]), true);
                    }
                    if (!pnlWarehouseScopeLevel.Visible)
                    {
                        Set_Grid_Value_From_DataSet_Warehouse(grdScopeLevelWise, Convert.ToInt32(ViewState["OrganizationUnitSL"]), true);
                    }
                    if (!pnlCompanyScopeLevel.Visible)
                    {
                        Set_Grid_Value_From_DataSet_Warehouse(grdScopeLevelWise, Convert.ToInt32(ViewState["CompanySL"]), true);
                    }

                    //Set_Grid_Value_From_DataSet_ItemWise(Convert.ToInt32(ViewState["ItemCategory1"]), Convert.ToInt32(ViewState["ItemGroup1"]), Convert.ToInt32(ViewState["ItemType1"]), true);
                    //Set_Grid_Value_From_DataSet_ScopeLevelWise(Convert.ToInt32(ViewState["OrganizationUnit"]), true);
                    cmbSelectionTypeItemWiseSL.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    cmbSelectionTypeScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);

                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfCompanyIDWithGrid.Value = "";
                    txtCompanyCodeWithGrid.Text = "";
                    txtCompanyWithGrid.Text = "";

                    Set_Grid_Value_From_DataSet_Company(grdCompany, 0, true);
                    cmbSelectionTypeCompany.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCompanyWithGrid.Visible == false))
                {
                    hdfCompanyIDWithGrid.Value = "";
                    txtCompanyCodeWithGrid.Text = "";
                    txtCompanyWithGrid.Text = "";

                    Set_Grid_Value_From_DataSet_Company(grdCompany, 0, true);
                    cmbSelectionTypeCompany.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {

                    Set_Grid_Value_From_DataSet_Movementtype(0, 0, 0, true);
                    //cmbSelectionTypeCompany.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlmovementtype.Visible == false))
                {
                    Set_Grid_Value_From_DataSet_Movementtype(0, 0, 0, true);
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtAsOnDate.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlAsOnDate.Visible == false))
                {
                    txtAsOnDate.Text = "";
                }

                //if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                //{
                //    txtCWFromDate.Text = "";
                //}
                //else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCompareWith.Visible == false))
                //{
                //    txtAsOnDate.Text = "";
                //}

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_CWDuration_Information(true);

                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlCompareWith.Visible == false))
                {
                    Set_CWDuration_Information(true);
                }

                //Nikhil
                //Set_Default_Value_To_Combo();
                //Nikhil
                //Reomved//Set_Control_SelectionTypeOrganizationUnit();

                //Removed
                //Set_Control_SelectionTypeItemGroupIGWise();
                //Set_Control_SelectionTypeItemCategoryICWise();
                //Removed

                Set_Calendar_Property(txtStartingDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEndingDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtAsOnDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtCWFromDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtCWToDate, objLogin_Information.ServerDate);

                Set_Control_SelectionTypeItem();
                Set_Control_SelectionTypeItemSL();
                Set_Control_SelectionTypeOrganizationUnitSL();
                Set_Control_SelectionTypeWarehouseSL();
                Set_Control_SelectionTypeCompanySL();
                Set_Control_SelectionTypeCompany(false);

                chkIncludeZeroInformation.Checked = false;
                chkIndividualPages.Checked = false;
                chkIncludeSubGroupInReport.Checked = false;
                chkIncludeItemsInReports.Checked = false;
                chkIncludeItemCategoryInTheReport.Checked = false;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Duration_Information(true);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlDuration.Visible == false))
                {
                    Set_Duration_Information(true);
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
            }
        }

        #endregion

        #region Search_Detail_Information_OrganziationUnit

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_OrganziationUnit
            (
            RadGrid varGridName,
            int varOrganizationUnitID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information2_OU = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    //Reomved//
                    //if (varGridName == grdOrganizationUnitInformation)
                    //{
                    //    SQL_MyDataSet_Detail_Information2_OU = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOrganizationUnitInformation);
                    //    Session["LO_MOrganizationUnit_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU.Copy();
                    //    (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    //}
                    //else
                    //Reomved//
                    if (varGridName == grdScopeLevelWise)
                    {
                        SQL_MyDataSet_Detail_Information2_OU = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdScopeLevelWise);
                        Session["LO_MOrganizationUnitSL_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU.Copy();
                        (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    }
                }
                else
                {
                    SqlDataAdapter SQL_MyDataSet_Detail_Adapter;
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    SQL_MyDataSet_Detail_Information2_OU = objWS_Admin.Admin_MOrganizationUnit_WithUser_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_OrganizationUnitPerformanceAnalysis, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, "", out SQL_MyDataSet_Detail_Adapter);

                    //*** Screen wise changes for parameter
                    //SearchResult = objWS_Logistic.Admin_MOrganizationUnit_QuickSearch(objLogin_Information.LoginCompanyID, varOrganizationUnitID, "", false, true,
                    //                    Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information2_OU, out SQL_My_DataAdapter);
                    ////Reomved//
                    //if (varGridName == grdOrganizationUnitInformation)
                    //{
                    //    Session["LO_MOrganizationUnit_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU;
                    //}
                    //else 
                    //Reomved//
                    if (varGridName == grdScopeLevelWise)
                    {
                        Session["LO_MOrganizationUnitSL_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU;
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
                SQL_MyDataSet_Detail_Information2_OU = null;
            }
            return returnVal;
        }

        #endregion

        #region Search_Detail_Information_Warehouse

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Warehouse
            (
            RadGrid varGridName,
            int varWarehouseID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information2_OU = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    //Reomved//
                    //if (varGridName == grdOrganizationUnitInformation)
                    //{
                    //    SQL_MyDataSet_Detail_Information2_OU = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOrganizationUnitInformation);
                    //    Session["LO_MOrganizationUnit_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU.Copy();
                    //    (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    //}
                    //else 
                    //Reomved//
                    if (varGridName == grdScopeLevelWise)
                    {
                        SQL_MyDataSet_Detail_Information2_OU = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdScopeLevelWise);
                        Session["LO_MOrganizationUnitSL_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU.Copy();
                        (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    }
                }
                else
                {
                    //SqlDataAdapter SQL_My_DataAdapter;
                    //objWS_WarehouseManagement = new WS_DentaSoft.WS_WarehouseManagement();

                    //*** Screen wise changes for parameter
                    // SearchResult = objWS_WarehouseManagement.WM_MWarehouse_QuickSearch(0, varWarehouseID, "", 0, false, true, true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information2_OU, out SQL_My_DataAdapter);
                    //Reomved//
                    //if (varGridName == grdOrganizationUnitInformation)
                    //{
                    //    Session["LO_MOrganizationUnit_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU;
                    //}
                    //else 
                    //Reomved//
                    if (varGridName == grdScopeLevelWise)
                    {
                        Session["LO_MOrganizationUnitSL_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU;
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
                SQL_MyDataSet_Detail_Information2_OU = null;
            }
            return returnVal;
        }

        #endregion

        #region Search_Detail_Information_Company

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Company
            (
            RadGrid varGridName,
            int varCompanyID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_CPY = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_Finance = new WS_DentaSoft.WS_Finance();

            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    if (varGridName == grdScopeLevelWise)
                    {
                        SQL_MyDataSet_Detail_Information_CPY = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdScopeLevelWise);
                    }
                    if (varGridName == grdCompany)
                    {
                        SQL_MyDataSet_Detail_Information_CPY = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCompany);
                    }
                    Session["FI_MCompany_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_CPY.Copy();
                    (Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();


                }
                else
                {
                    //SqlDataAdapter SQL_My_DataAdapter;
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //*** Screen wise changes for parameter
                    //  lets see
                    //SearchResult = objWS_Admin.Admin_MCompany_Search(0, 0, "", false, true, objLogin_Information.LoginCompanyChartOfAccountID, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five), out SQL_MyDataSet_Detail_Information_CPY, out SQL_My_DataAdapter);

                    Session["FI_MCompany_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_CPY;


                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_CPY = null;
            }
            return returnVal;
        }

        #endregion

        #region Search_Detail_Information_Movementtype

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Movementtype(byte varSoftwareSubComponentUsageID, short varSoftwareSubComponentID, byte varSituationID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information2_OU = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information2_OU = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdMovementtype);
                    Session["LO_Movementtype_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU.Copy();
                    (Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    //SqlDataAdapter SQL_My_DataAdapter;
                    objWS_Report = new WS_DentaSoft.WS_Reports();

                    ////*** Screen wise changes for parameter
                    SearchResult = objWS_Report.Search_For_Bussiness_Process(Session, varSoftwareSubComponentUsageID, varSoftwareSubComponentID, varSituationID, out SQL_MyDataSet_Detail_Information2_OU);
                    Session["LO_Movementtype_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information2_OU = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_OrganziationUnit

        private void Set_Grid_Value_From_DataSet_OrganziationUnit
            (
            RadGrid varGridName,
            int varOrganizationUnitID,
            bool varFromPageLoad
            )
        {
            try
            {
                //if (varGridName == grdOrganizationUnitInformation)
                //{
                //    if (Search_Detail_Information_OrganziationUnit(grdOrganizationUnitInformation, varOrganizationUnitID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //    {
                //        grdOrganizationUnitInformation.DataSource = (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
                //        grdOrganizationUnitInformation.VirtualItemCount = (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail].Rows.Count;
                //        grdOrganizationUnitInformation.DataBind();
                //        //ViewState["OrganizationUnitInformation2_Edit_Row"] = true;
                //    }
                //}
                //else 
                if (varGridName == grdScopeLevelWise)
                {
                    if (Search_Detail_Information_OrganziationUnit(grdScopeLevelWise, varOrganizationUnitID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        grdScopeLevelWise.DataSource = (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
                        grdScopeLevelWise.VirtualItemCount = (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail].Rows.Count;
                        grdScopeLevelWise.DataBind();
                        ViewState["ScopeLevel_Edit_Row"] = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Warehouse

        private void Set_Grid_Value_From_DataSet_Warehouse
            (
            RadGrid varGridName,
            int varWarehouseID,
            bool varFromPageLoad
            )
        {
            try
            {
                //Reomved//
                //if (varGridName == grdOrganizationUnitInformation)
                //{
                //    if (Search_Detail_Information_Warehouse(grdOrganizationUnitInformation, varWarehouseID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //    {
                //        grdOrganizationUnitInformation.DataSource = (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
                //        grdOrganizationUnitInformation.DataBind();
                //        //ViewState["OrganizationUnitInformation2_Edit_Row"] = true;
                //    }
                //}
                //else 
                //Reomved//
                if (varGridName == grdScopeLevelWise)
                {
                    if (Search_Detail_Information_Warehouse(grdScopeLevelWise, varWarehouseID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        grdScopeLevelWise.DataSource = (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
                        grdScopeLevelWise.DataBind();
                        ViewState["ScopeLevel_Edit_Row"] = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        #region Set_Grid_Value_From_DataSet_Company

        private void Set_Grid_Value_From_DataSet_Company
            (
            RadGrid varGridName,
            int varCompanyID,
            bool varFromPageLoad
            )
        {
            try
            {

                if (Search_Detail_Information_Company(varGridName, varCompanyID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varGridName == grdScopeLevelWise)
                    {
                        grdScopeLevelWise.DataSource = (Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_ScopeLevel_Detail];
                        grdScopeLevelWise.DataBind();
                        //ViewState["ScopeLevel_Edit_Row"] = true;
                    }
                    if (varGridName == grdCompany)
                    {
                        grdCompany.DataSource = (Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_ScopeLevel_Detail];
                        grdCompany.DataBind();
                        //ViewState["ScopeLevel_Edit_Row"] = true;
                    }
                }


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Movementtype

        private void Set_Grid_Value_From_DataSet_Movementtype(byte varSoftwareSubComponentUsageID, short varSoftwareSubComponentID, byte varSituationID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_Movementtype(varSoftwareSubComponentUsageID, varSoftwareSubComponentID, varSituationID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdMovementtype.DataSource = (Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0];
                    grdMovementtype.VirtualItemCount = (Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Rows.Count;
                    grdMovementtype.DataBind();
                    ViewState["OrganizationUnitInformation2_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_ItemGroupIGWise
        //Removed
        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_ItemGroupIGWise
        //    (
        //    bool varFromPageLoad
        //    )
        //{
        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
        //    DataSet SQL_MyDataSet_Detail_Information_ItemGroupIGWise = new DataSet();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
        //    try
        //    {
        //        if (varFromPageLoad == true)
        //        {
        //            SQL_MyDataSet_Detail_Information_ItemGroupIGWise = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemGroupInformationIGWise);
        //            Session["MM_MItemGroup_Detail_DataSet_IGWise"] = SQL_MyDataSet_Detail_Information_ItemGroupIGWise.Copy();
        //            (Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet).Tables[0].Rows.Clear();
        //        }
        //        else
        //        {
        //            SqlDataAdapter SQL_My_DataAdapter;
        //            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

        //            //*** Screen wise changes for parameter
        //            SearchResult = objWS_MaterialManagement.MM_MItemGroup_QuickSearch("", 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information_ItemGroupIGWise, out SQL_My_DataAdapter);
        //            Session["MM_MItemGroup_Detail_DataSet_IGWise"] = SQL_MyDataSet_Detail_Information_ItemGroupIGWise;
        //        }
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //    }
        //    catch
        //    {
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Detail_Information_ItemGroupIGWise = null;
        //    }
        //    return returnVal;
        //}
        //Removed
        #endregion

        #region Set_Grid_Value_From_DataSet_ItemGroupIGWise

        //Removed
        //private void Set_Grid_Value_From_DataSet_ItemGroupIGWise
        //    (
        //    bool varFromPageLoad
        //    )
        //{
        //    try
        //    {
        //        if (Search_Detail_Information_ItemGroupIGWise(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            grdItemGroupInformationIGWise.DataSource = (Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet).Tables[pconstDataSet_Table_Item_ItemWise];
        //            grdItemGroupInformationIGWise.VirtualItemCount = (Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet).Tables[pconstDataSet_Table_Item_ItemWise].Rows.Count;
        //            grdItemGroupInformationIGWise.DataBind();
        //            //ViewState["ItemInformation_Edit_Row"] = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}
        //Removed

        #endregion

        #region Search_Detail_Information_ItemCategoryICWise

        //Removed//
        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_ItemCategoryICWise
        //    (
        //    bool varFromPageLoad
        //    )
        //{
        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
        //    DataSet SQL_MyDataSet_Detail_Information_ItemCategoryICWise = new DataSet();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
        //    try
        //    {
        //        if (varFromPageLoad == true)
        //        {
        //            SQL_MyDataSet_Detail_Information_ItemCategoryICWise = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemCategoryInformationICWise);
        //            Session["MM_MItemCategory_Detail_DataSet_ICWise"] = SQL_MyDataSet_Detail_Information_ItemCategoryICWise.Copy();
        //            (Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet).Tables[0].Rows.Clear();
        //        }
        //        else
        //        {
        //            SqlDataAdapter SQL_My_DataAdapter;
        //            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

        //            //*** Screen wise changes for parameter
        //            SearchResult = objWS_MaterialManagement.MM_MItemCategory_QuickSearch("", 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information_ItemCategoryICWise, out SQL_My_DataAdapter);
        //            Session["MM_MItemCategory_Detail_DataSet_ICWise"] = SQL_MyDataSet_Detail_Information_ItemCategoryICWise;
        //        }
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //    }
        //    catch
        //    {
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Detail_Information_ItemCategoryICWise = null;
        //    }
        //    return returnVal;
        //}
        //Removed//

        #endregion

        #region Set_Grid_Value_From_DataSet_ItemCategoryICWise

        //Removed
        //private void Set_Grid_Value_From_DataSet_ItemCategoryICWise
        //    (
        //    bool varFromPageLoad
        //    )
        //{
        //    try
        //    {
        //        if (Search_Detail_Information_ItemCategoryICWise(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            grdItemCategoryInformationICWise.DataSource = (Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet).Tables[pconstDataSet_Table_Item_ItemWise];
        //            grdItemCategoryInformationICWise.VirtualItemCount = (Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet).Tables[pconstDataSet_Table_Item_ItemWise].Rows.Count;
        //            grdItemCategoryInformationICWise.DataBind();
        //            //ViewState["ItemInformation_Edit_Row"] = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}
        //Removed

        #endregion

        //#region Search_Detail_Information_ItemGroupOUWise

        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_ItemGroupOUWise
        //    (
        //    bool varFromPageLoad
        //    )
        //{
        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
        //    DataSet SQL_MyDataSet_Detail_Information_ItemGroupOUWise = new DataSet();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
        //    try
        //    {
        //        if (varFromPageLoad == true)
        //        {
        //            //SQL_MyDataSet_Detail_Information_ItemGroupOUWise = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemGroupInformationOUWise);
        //            //Session["MM_MItemGroup_Detail_DataSet_OUWise"] = SQL_MyDataSet_Detail_Information_ItemGroupOUWise.Copy();
        //            //(Session["MM_MItemGroup_Detail_DataSet_OUWise"] as DataSet).Tables[0].Rows.Clear();
        //        }
        //        else
        //        {
        //            SqlDataAdapter SQL_My_DataAdapter;
        //            objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

        //            //*** Screen wise changes for parameter
        //            SearchResult = objWS_MaterialManagement.MM_MItemGroup_QuickSearch("", 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information_ItemGroupOUWise, out SQL_My_DataAdapter);
        //            Session["MM_MItemGroup_Detail_DataSet_OUWise"] = SQL_MyDataSet_Detail_Information_ItemGroupOUWise;
        //        }
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //    }
        //    catch
        //    {
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Detail_Information_ItemGroupOUWise = null;
        //    }
        //    return returnVal;
        //}

        //#endregion

        //#region Set_Grid_Value_From_DataSet_ItemGroupOUWise

        //private void Set_Grid_Value_From_DataSet_ItemGroupOUWise
        //    (
        //    bool varFromPageLoad
        //    )
        //{
        //    try
        //    {
        //        if (Search_Detail_Information_ItemGroupOUWise(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            //grdItemGroupInformationOUWise.DataSource = (Session["MM_MItemGroup_Detail_DataSet_OUWise"] as DataSet).Tables[pconstDataSet_Table_Item_ItemWise];
        //            //grdItemGroupInformationOUWise.VirtualItemCount = (Session["MM_MItemGroup_Detail_DataSet_OUWise"] as DataSet).Tables[pconstDataSet_Table_Item_ItemWise].Rows.Count;
        //            //grdItemGroupInformationOUWise.DataBind();
        //            //ViewState["ItemInformation_Edit_Row"] = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        //#endregion

        #region Search_Detail_Information_ItemCategoryOUWise

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_ItemCategoryOUWise
            (
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_ItemCategoryOUWise = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    //SQL_MyDataSet_Detail_Information_ItemCategoryOUWise = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemCategoryInformationOUWise);
                    Session["MM_MItemCategory_Detail_DataSet_OUWise"] = SQL_MyDataSet_Detail_Information_ItemCategoryOUWise.Copy();
                    (Session["MM_MItemCategory_Detail_DataSet_OUWise"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.MM_MItemCategory_QuickSearch("", 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information_ItemCategoryOUWise, out SQL_My_DataAdapter);
                    Session["MM_MItemCategory_Detail_DataSet_OUWise"] = SQL_MyDataSet_Detail_Information_ItemCategoryOUWise;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_ItemCategoryOUWise = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_ItemCategoryOUWise

        private void Set_Grid_Value_From_DataSet_ItemCategoryOUWise
            (
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_ItemCategoryOUWise(varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //grdItemCategoryInformationOUWise.DataSource = (Session["MM_MItemCategory_Detail_DataSet_OUWise"] as DataSet).Tables[pconstDataSet_Table_Item_ItemWise];
                    //grdItemCategoryInformationOUWise.VirtualItemCount = (Session["MM_MItemCategory_Detail_DataSet_OUWise"] as DataSet).Tables[pconstDataSet_Table_Item_ItemWise].Rows.Count;
                    //grdItemCategoryInformationOUWise.DataBind();
                    //ViewState["ItemInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_ItemOUWise

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_ItemOUWise
            (
            int varItemCategoryID,
            int varItemGroupID,
            int varItemTypeID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_ItemOUWise = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    //SQL_MyDataSet_Detail_Information_ItemOUWise = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformationOUWise);
                    Session["MM_MItem_Detail_DataSetOUWise"] = SQL_MyDataSet_Detail_Information_ItemOUWise.Copy();
                    (Session["MM_MItem_Detail_DataSetOUWise"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.MM_MItem_QuickSearch(objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, "", false, true,
                                        varItemCategoryID, varItemGroupID, varItemTypeID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seventeen), out SQL_MyDataSet_Detail_Information_ItemOUWise, out SQL_My_DataAdapter);
                    Session["MM_MItem_Detail_DataSetOUWise"] = SQL_MyDataSet_Detail_Information_ItemOUWise;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_ItemOUWise = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_ItemOUWise

        private void Set_Grid_Value_From_DataSet_ItemOUWise
            (
            int varItemCategoryID,
            int varItemGroupID,
            int varItemTypeID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_ItemOUWise(varItemCategoryID, varItemGroupID, varItemTypeID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //grdItemInformationOUWise.DataSource = (Session["MM_MItem_Detail_DataSetOUWise"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
                    //grdItemInformationOUWise.VirtualItemCount = (Session["MM_MItem_Detail_DataSetOUWise"] as DataSet).Tables[pconstDataSet_Table_Item_Detail].Rows.Count;
                    //grdItemInformationOUWise.DataBind();
                    //ViewState["ItemInformationOUWise_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        //#region Search_Detail_Information_OrganziationUnitItemWise

        //private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_OrganziationUnitItemWise
        //    (
        //    int varOrganizationUnitID,
        //    bool varFromPageLoad
        //    )
        //{
        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
        //    DataSet SQL_MyDataSet_Detail_Information_OrganizationUnitOUWise = new DataSet();

        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
        //    try
        //    {
        //        if (varFromPageLoad == true)
        //        {
        //            //SQL_MyDataSet_Detail_Information_OrganizationUnitOUWise = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOrganizationUnitInformationItemWise);
        //            Session["LO_MOrganizationUnit_Detail_DataSet_ItemWise"] = SQL_MyDataSet_Detail_Information_OrganizationUnitOUWise.Copy();
        //            (Session["LO_MOrganizationUnit_Detail_DataSet_ItemWise"] as DataSet).Tables[0].Rows.Clear();
        //        }
        //        else
        //        {
        //            SqlDataAdapter SQL_My_DataAdapter;
        //            objWS_Logistic = new WS_DentaSoft.WS_Logistic();

        //            //*** Screen wise changes for parameter
        //            SearchResult = objWS_Logistic.Admin_MOrganizationUnit_QuickSearch(objLogin_Information.LoginCompanyID, varOrganizationUnitID, "", false, true,
        //                                Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information_OrganizationUnitOUWise, out SQL_My_DataAdapter);
        //            Session["LO_MOrganizationUnit_Detail_DataSet_ItemWise"] = SQL_MyDataSet_Detail_Information_OrganizationUnitOUWise;
        //        }
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        //    }
        //    catch
        //    {
        //        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
        //    }
        //    finally
        //    {
        //        SQL_MyDataSet_Detail_Information_OrganizationUnitOUWise = null;
        //    }
        //    return returnVal;
        //}

        //#endregion

        //#region Set_Grid_Value_From_DataSet_OrganziationUnitItemWise

        //private void Set_Grid_Value_From_DataSet_OrganziationUnitItemWise
        //    (
        //    int varOrganizationUnitID,
        //    bool varFromPageLoad
        //    )
        //{
        //    try
        //    {
        //        if (Search_Detail_Information_OrganziationUnitItemWise(varOrganizationUnitID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
        //        {
        //            //grdOrganizationUnitInformationItemWise.DataSource = (Session["LO_MOrganizationUnit_Detail_DataSet_ItemWise"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
        //            //grdOrganizationUnitInformationItemWise.VirtualItemCount = (Session["LO_MOrganizationUnit_Detail_DataSet_ItemWise"] as DataSet).Tables[pconstDataSet_Table_Item_Detail].Rows.Count;
        //            //grdOrganizationUnitInformationItemWise.DataBind();
        //            //ViewState["OrganizationUnitInformation2_Edit_Row"] = true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
        //        throw ex;
        //    }
        //}

        //#endregion

        #region Search_Detail_Information_Item

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Item
            (
            RadGrid varGridName,
            int varItemCategoryID,
            int varItemGroupID,
            int varItemTypeID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_Item = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                if (varFromPageLoad == true)
                {
                    if (varGridName == grdItemInformation)
                    {
                        SQL_MyDataSet_Detail_Information_Item = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                        Session["MM_MItem_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Item.Copy();
                        (Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    }
                    else if (varGridName == grdItemInformationScopeLevelWise)
                    {
                        SQL_MyDataSet_Detail_Information_Item = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformationScopeLevelWise);
                        Session["MM_MItemSL_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Item.Copy();
                        (Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    }
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.MM_MItem_QuickSearch(objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, "", false, true,
                                        varItemCategoryID, varItemGroupID, varItemTypeID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Seventeen), out SQL_MyDataSet_Detail_Information_Item, out SQL_My_DataAdapter);

                    if (varGridName == grdItemInformation)
                    {
                        Session["MM_MItem_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Item;
                    }
                    else if (varGridName == grdItemInformationScopeLevelWise)
                    {
                        Session["MM_MItemSL_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Item;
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
                SQL_MyDataSet_Detail_Information_Item = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Item

        private void Set_Grid_Value_From_DataSet_Item
            (
            RadGrid varGridName,
            int varItemCategoryID,
            int varItemGroupID,
            int varItemTypeID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (varGridName == grdItemInformationScopeLevelWise)
                {
                    if (Search_Detail_Information_Item(grdItemInformationScopeLevelWise, varItemCategoryID, varItemGroupID, varItemTypeID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        grdItemInformationScopeLevelWise.DataSource = (Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
                        grdItemInformationScopeLevelWise.VirtualItemCount = (Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail].Rows.Count;
                        grdItemInformationScopeLevelWise.CurrentPageIndex = 0;
                        grdItemInformationScopeLevelWise.DataBind();

                        //ViewState["ItemInformation_Edit_Row"] = true;
                    }
                }
                else if (varGridName == grdItemInformation)
                {
                    if (Search_Detail_Information_Item(grdItemInformation, varItemCategoryID, varItemGroupID, varItemTypeID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        grdItemInformation.DataSource = (Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
                        grdItemInformation.VirtualItemCount = (Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail].Rows.Count;
                        grdItemInformationScopeLevelWise.CurrentPageIndex = 0;
                        grdItemInformation.DataBind();
                        //ViewState["ItemInformationSL_Edit_Row"] = true;
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_Item = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_OrganizationUnit = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_ItemOUWise = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_OrganizationUnitItemWise = new DataSet();

            DataSet SQL_MyDataSet_Detail_Information_ItemSL = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_OrganizationUnitSL = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_WarehouseSL = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_CompanySL = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Company = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_MovementType = new DataSet();

            DataSet SQL_MyDataSet_Detail_Information_ItemGroupOUWise = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_ItemCategoryOUWise = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_ItemGroupIGWise = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_ItemCategoryICWise = new DataSet();

            try
            {
                if (grdItemInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Item = (DataSet)Session["MM_MItem_Detail_DataSet"];
                    for (int i = 0; i < grdItemInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Item.Tables[pconstDataSet_Table_Item].Rows[(grdItemInformation.CurrentPageIndex * grdItemInformation.PageSize) + i][pconst_grdItemInformation_Select] = (grdItemInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["MM_MItem_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Item;
                }
                //if (grdOrganizationUnitInformation.Items.Count > 0)
                //{
                //    SQL_MyDataSet_Detail_Information_OrganizationUnit = (DataSet)Session["LO_MOrganizationUnit_Detail_DataSet"];
                //    for (int i = 0; i < grdOrganizationUnitInformation.Items.Count; i++)
                //    {
                //        SQL_MyDataSet_Detail_Information_OrganizationUnit.Tables[pconstDataSet_Table_OrganizationUnit2].Rows[i][pconst_grdOrganizationUnitInformationItemWise_Select] = (grdOrganizationUnitInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    }
                //    Session["LO_MOrganizationUnit_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_OrganizationUnit;
                //}

                if (grdItemInformationScopeLevelWise.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_ItemSL = (DataSet)Session["MM_MItemSL_Detail_DataSet"];
                    for (int i = 0; i < grdItemInformationScopeLevelWise.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_ItemSL.Tables[pconstDataSet_Table_ItemSL].Rows[(grdItemInformationScopeLevelWise.CurrentPageIndex * grdItemInformationScopeLevelWise.PageSize) + i][pconst_grdItemInformationScopeLevelWise_Select] = (grdItemInformationScopeLevelWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["MM_MItemSL_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_ItemSL;
                }

                if (grdScopeLevelWise.Items.Count > 0)
                {
                    if (pnlOrganizationUnitScopeLevel.Visible)
                    {
                        SQL_MyDataSet_Detail_Information_OrganizationUnitSL = (DataSet)Session["LO_MOrganizationUnitSL_Detail_DataSet"];
                        for (int i = 0; i < grdScopeLevelWise.Items.Count; i++)
                        {
                            SQL_MyDataSet_Detail_Information_OrganizationUnitSL.Tables[pconstDataSet_Table_ScopeLevel].Rows[i][pconst_grdScopeLevelWise_Select] = (grdScopeLevelWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                        }
                        Session["LO_MOrganizationUnitSL_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_OrganizationUnitSL;
                    }
                    if (pnlWarehouseScopeLevel.Visible)
                    {
                        SQL_MyDataSet_Detail_Information_WarehouseSL = (DataSet)Session["LO_MOrganizationUnitSL_Detail_DataSet"];
                        for (int i = 0; i < grdScopeLevelWise.Items.Count; i++)
                        {
                            SQL_MyDataSet_Detail_Information_WarehouseSL.Tables[pconstDataSet_Table_ScopeLevel].Rows[i][pconst_grdScopeLevelWise_Select] = (grdScopeLevelWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                        }
                        Session["LO_MOrganizationUnitSL_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_WarehouseSL;
                    }
                    if (pnlCompanyScopeLevel.Visible)
                    {
                        SQL_MyDataSet_Detail_Information_CompanySL = (DataSet)Session["FI_MCompany_Detail_DataSet"];
                        for (int i = 0; i < grdScopeLevelWise.Items.Count; i++)
                        {
                            SQL_MyDataSet_Detail_Information_CompanySL.Tables[pconstDataSet_Table_ScopeLevel].Rows[i][pconst_grdScopeLevelWise_Select] = (grdScopeLevelWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                        }
                        Session["FI_MCompany_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_CompanySL;
                    }
                }

                if (grdCompany.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Company = (DataSet)Session["FI_MCompany_Detail_DataSet"];
                    for (int i = 0; i < grdCompany.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Company.Tables[pconstDataSet_Table_Company].Rows[i][pconst_grdCompany_Select] = (grdCompany.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["FI_MCompany_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Company;
                }
                //if (grdItemInformationOUWise.Items.Count > 0)
                //{
                //    SQL_MyDataSet_Detail_Information_ItemOUWise = (DataSet)Session["MM_MItem_Detail_DataSetOUWise"];
                //    for (int i = 0; i < grdItemInformationOUWise.Items.Count; i++)
                //    {
                //        SQL_MyDataSet_Detail_Information_ItemOUWise.Tables[pconstDataSet_Table_Item_ItemWise].Rows[i][pconst_grdItemInformationOUWise_Select] = (grdItemInformationOUWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    }
                //    Session["MM_MItem_Detail_DataSetOUWise"] = SQL_MyDataSet_Detail_Information_ItemOUWise;
                //}
                //if (grdOrganizationUnitInformationItemWise.Items.Count > 0)
                //{
                //    SQL_MyDataSet_Detail_Information_OrganizationUnitItemWise = (DataSet)Session["LO_MOrganizationUnit_Detail_DataSet_ItemWise"];
                //    for (int i = 0; i < grdOrganizationUnitInformationItemWise.Items.Count; i++)
                //    {
                //        SQL_MyDataSet_Detail_Information_OrganizationUnitItemWise.Tables[pconstDataSet_Table_OrganizationUnit].Rows[i][pconst_grdOrganizationUnitInformation_Select] = (grdOrganizationUnitInformationItemWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    }
                //    Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] = SQL_MyDataSet_Detail_Information_OrganizationUnitItemWise;
                //}
                //if (grdItemGroupInformationOUWise.Items.Count > 0)
                //{
                //    SQL_MyDataSet_Detail_Information_ItemGroupOUWise = (DataSet)Session["MM_MItemGroup_Detail_DataSet_OUWise"];
                //    for (int i = 0; i < grdItemGroupInformationOUWise.Items.Count; i++)
                //    {
                //        SQL_MyDataSet_Detail_Information_ItemGroupOUWise.Tables[pconstDataSet_Table_Item_ItemWise].Rows[i][pconst_grdItemGroupInformationOUWise_Select] = (grdItemGroupInformationOUWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    }
                //    Session["MM_MItemGroup_Detail_DataSet_OUWise"] = SQL_MyDataSet_Detail_Information_ItemGroupOUWise;
                //}
                //if (grdItemCategoryInformationOUWise.Items.Count > 0)
                //{
                //    SQL_MyDataSet_Detail_Information_ItemCategoryOUWise = (DataSet)Session["MM_MItemCategory_Detail_DataSet_OUWise"];
                //    for (int i = 0; i < grdItemCategoryInformationOUWise.Items.Count; i++)
                //    {
                //        SQL_MyDataSet_Detail_Information_ItemCategoryOUWise.Tables[pconstDataSet_Table_Item_ItemWise].Rows[i][pconst_grdItemCategoryInformationOUWise_Select] = (grdItemCategoryInformationOUWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    }
                //    Session["MM_MItemCategory_Detail_DataSet_OUWise"] = SQL_MyDataSet_Detail_Information_ItemCategoryOUWise;
                //}

                //Removed
                //if (grdItemGroupInformationIGWise.Items.Count > 0)
                //{
                //    SQL_MyDataSet_Detail_Information_ItemGroupIGWise = (DataSet)Session["MM_MItemGroup_Detail_DataSet_IGWise"];
                //    for (int i = 0; i < grdItemGroupInformationIGWise.Items.Count; i++)
                //    {
                //        SQL_MyDataSet_Detail_Information_ItemGroupIGWise.Tables[pconstDataSet_Table_Item_ItemWise].Rows[i][pconst_grdItemGroupInformationIGWise_Select] = (grdItemGroupInformationIGWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    }
                //    Session["MM_MItemGroup_Detail_DataSet_IGWise"] = SQL_MyDataSet_Detail_Information_ItemGroupIGWise;
                //}
                //if (grdItemCategoryInformationICWise.Items.Count > 0)
                //{
                //    SQL_MyDataSet_Detail_Information_ItemCategoryICWise = (DataSet)Session["MM_MItemCategory_Detail_DataSet_ICWise"];
                //    for (int i = 0; i < grdItemCategoryInformationICWise.Items.Count; i++)
                //    {
                //        SQL_MyDataSet_Detail_Information_ItemCategoryICWise.Tables[pconstDataSet_Table_Item_ItemWise].Rows[i][pconst_grdItemCategoryInformationICWise_Select] = (grdItemCategoryInformationICWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    }
                //    Session["MM_MItemCategory_Detail_DataSet_ICWise"] = SQL_MyDataSet_Detail_Information_ItemCategoryICWise;
                //}
                //Removed

                if (grdMovementtype.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_MovementType = (DataSet)Session["LO_Movementtype_Detail_DataSet"];
                    for (int i = 0; i < grdMovementtype.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_MovementType.Tables[pconstDataSet_Table_MovementType].Rows[i][pconst_grdMovementtype_Select] = (grdMovementtype.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["LO_Movementtype_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_MovementType;
                }

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_Item = null;
                SQL_MyDataSet_Detail_Information_OrganizationUnit = null;
                SQL_MyDataSet_Detail_Information_ItemOUWise = null;
                SQL_MyDataSet_Detail_Information_OrganizationUnitItemWise = null;

                SQL_MyDataSet_Detail_Information_ItemGroupOUWise = null;
                SQL_MyDataSet_Detail_Information_ItemCategoryOUWise = null;
                SQL_MyDataSet_Detail_Information_ItemGroupIGWise = null;
                SQL_MyDataSet_Detail_Information_ItemCategoryICWise = null;
            }
            return returnVal;
        }

        #region Set_Duration_Information

        public void Set_Duration_Default_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DateTime varStartDate, varEndDate;
            BL_Common.Form_Common_Method.Get_StartAndEndDate_New(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
            txtStartingDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varStartDate.ToShortDateString());
            txtEndingDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varEndDate.ToShortDateString());

            txtAsOnDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());

            Set_Calendar_Property(txtStartingDate, varStartDate);
            Set_Calendar_Property(txtEndingDate, varEndDate);
            Set_Calendar_Property(txtAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));
        }

        public void OptionDuration_Change()
        {
            if (optDuration.Checked == true)
            {
                cmbDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate_New(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                txtStartingDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varStartDate.ToShortDateString());
                txtEndingDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varEndDate.ToShortDateString());

                Set_Calendar_Property(txtStartingDate, varStartDate);
                Set_Calendar_Property(txtEndingDate, varEndDate);
            }
            else if (optCustomRange.Checked == true)
            {
                txtStartingDate.Enabled = true;
                txtEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }
        }

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;


                optCustomRange.Checked = false;
                txtStartingDate.Text = "";
                txtEndingDate.Text = "";

                Set_Calendar_Property(txtStartingDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEndingDate, objLogin_Information.ServerDate);

                txtStartingDate.Enabled = false;
                txtEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                }

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate_New(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                txtStartingDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varStartDate.ToShortDateString());
                txtEndingDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varEndDate.ToShortDateString());

                Set_Calendar_Property(txtStartingDate, varStartDate);
                Set_Calendar_Property(txtEndingDate, varEndDate);

                txtStartingDate.Enabled = false;
                txtEndingDate.Enabled = false;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtStartingDate.Text = "";
                    txtEndingDate.Text = "";

                    Set_Calendar_Property(txtStartingDate, objLogin_Information.ServerDate);
                    Set_Calendar_Property(txtEndingDate, objLogin_Information.ServerDate);

                }
            }
            if (optCustomRange.Checked == true)
            {
                txtStartingDate.Enabled = true;
                txtEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            }

        }

        #endregion

        #region Set_Default_Panel_On_PageLoad
        protected void Set_Default_Panel_On_PageLoad()
        {
            pnlBr1.Visible = false;
            pnlBr2.Visible = false;
            pnlBr3.Visible = false;
            pnlReportType.Visible = false;
            //Removed
            //pnlStockValueOptionInformation.Visible = false;
            //pnlOrgunitandwarehouse.Visible = false;
            //pnlCompanyInformation.Visible = false;
            //Removed
            //Reomved//pnlOrganizationUnitInformation.Visible = false;
            pnlItemInformation.Visible = false;
            //Reomved//pnlOrganizationUnitWithoutGrid.Visible = false;

            //Removed
            //pnlItemGroupInformation.Visible = false;
            //pnlItemCategoryInformation.Visible = false;
            //pnlOUWiseItemWiseInformation.Visible = false;
            //pnlOUWiseItemWiseGridInformation.Visible = false;
            //Removed

            pnlDuration.Visible = false;
            pnlIndividualPages.Visible = false;
            pnlIncludeZeroInformation.Visible = false;
            //pnlOptionButton.Visible = false;
            pnlItem.Visible = false;
            pnlforstockitem.Visible = false;
            pnlIncludeSubGroupInformation.Visible = false;
            pnlIncludeItemsInformation.Visible = false;
            pnlmovementtype.Visible = false;
            //Nikhil
            pnlUOM.Visible = false;
            pnlWarehouse.Visible = false;
            pnlScopeLevel_CMPY.Visible = false;
            pnlScopeLevel_OU.Visible = false;
            pnlScopeLevel_WH.Visible = false;
            pnlsuppliercustomer.Visible = false;
            pnlGroupby.Visible = false;
            pnlCompanyInformationWithoutCheckBox.Visible = false;
            pnlScopeLevelWiseInformation.Visible = false;
            pnlScopeLevelWiseInformationGrid.Visible = false;
            pnlScopeLevel.Visible = false;
            pnlCompanyScopeLevel.Visible = false;
            pnlOrganizationUnitScopeLevel.Visible = false;
            pnlWarehouseScopeLevel.Visible = false;
            pnlCompanyWithGrid.Visible = false;
            pnlAdjustmentType.Visible = false;
            //pnlAdjustmentCategory.Visible = false;
            pnlCompareWith.Visible = false;
            pnlAsOnDate.Visible = false;
            PnlCombomovementtype.Visible = false;
            pnlConsiderActualStock.Visible = false;
            //Nikhil

            //Reomved//Set_Control_SelectionTypeOrganizationUnit();
            //Removed
            //Set_Control_SelectionTypeItemGroupIGWise();
            //Set_Control_SelectionTypeItemCategoryICWise();
            //Removed
            Set_Control_SelectionTypeItem();

            //Nikhil
            Set_Control_SelectionTypeItemSL();
            Set_Control_SelectionTypeOrganizationUnitSL();
            Set_Control_SelectionTypeWarehouseSL();
            Set_Control_SelectionTypeCompanySL();
            Set_Control_SelectionTypeCompany(false);
            //Nikhil
        }

        #endregion

        #region Fill_Combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAdjustmentCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_StockAdjustmentCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAdjustmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockadjustmenttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCWDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Fill_TreeView(Session, (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport"), BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwaresubcomponent_usage_user_wise, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Purchase_Report), objLogin_Information.RoleTypeID, objLogin_Information.LoginRoleID, objLogin_Information.LoginUserID, false, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReport, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwaresubcomponent_usage_user_wise, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Stock_Report), objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginRoleID, objLogin_Information.LoginUserID, false, true);
            //Removed//BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeWarehouse, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            //Removed//BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            //Removed//BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeItemGroupIGWise, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            //Removed//BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeItemCategoryICWise, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeItem, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeItemWiseSL, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeScopeLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbmovement, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_movementtype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbgroupby, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Groupby), objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeCompany, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCompareWith, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Item_Wise_Movement, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbScopeLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.CurrentStockScopeLevel), false, false);

        }

        #endregion

        protected void Set_Default_Value_To_Combo()
        {
            cmbDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
            cmbCWDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
            //cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            //Removed//cmbSelectionTypeOrganizationUnit.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbCompareWith.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_CompareWith);
            //Removed
            //cmbSelectionTypeItemGroupIGWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            //cmbSelectionTypeItemCategoryICWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            //Removed

            cmbSelectionTypeItem.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeItemWiseSL.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //Removed//BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode, txtWarehouseCode.ID, imgbtnWarehouseCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCodeScopeLevel, txtOrganizationUnitCodeScopeLevel.ID, imgbtnOrganizationUnitScopeLevel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCodeScopeLevel, txtWarehouseCodeScopeLevel.ID, imgbtnWarehouseScopeLevel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode, txtWarehouseCode.ID, imgbtnWarehouse.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCodeScopeLevelOU, txtOrganizationUnitCodeScopeLevelOU.ID, imgbtnOrganizationUnitScopeLevelOU.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCodeScopeLevelWH, txtWarehouseCodeScopeLevelWH.ID, imgbtnWarehouseScopeLevelWH.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupppler.ID, "", 0, "");
            //Removed//BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCodeWithoutGrid, txtOrganizationUnitCodeWithoutGrid.ID, imgbtnOrganizationUnitWithoutGrid.ID, "", 0, "");

            //Removed
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCodeIGWise, txtItemGroupCodeIGWise.ID, imgbtnItemGroupIGWise.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCodeICWise, txtItemCategoryCodeICWise.ID, imgbtnItemCategoryICWise.ID, "", 0, "");
            //Removed

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan, txtPhysicalInventoryCode, txtPhysicalInventoryCode.ID, imgbtnPhysicalInventoryPlan.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItem.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtnItemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode, txtItemGroupCode.ID, imgbtnItemGroup.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCodeScopeLevelWise, txtItemCodeScopeLevelWise.ID, imgbtnItemScopeLevelWise.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCodeScopeLevelWise, txtItemCategoryCodeScopeLevelWise.ID, imgbtnItemCategoryScopeLevelWise.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCodeScopeLevelWise, txtItemGroupCodeScopeLevelWise.ID, imgbtnItemGroupScopeLevelWise.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtnItemType.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCodeScopeLevelWise, txtItemTypeCodeScopeLevelWise.ID, imgbtnItemTypeScopeLevelWise.ID, "", 0, "");

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCodeOUWise, txtItemCodeOUWise.ID, imgbtnItemOUWise.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCodeOUWise, txtItemCategoryCodeOUWise.ID, imgbtnItemCategoryOUWise.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCodeOUWise, txtItemGroupCodeOUWise.ID, imgbtnItemGroupOUWise.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCodeOUWise, txtItemTypeCodeOUWise.ID, imgbtnItemTypeOUWise.ID, "", 0, "");

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCodeItemWise, txtOrganizationUnitCodeItemWise.ID, imgbtnOrganizationUnitItemWise.ID, "", 0, "");

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCodeWithoutChk, txtCompanyCodeWithoutChk.ID, imgbtnCompanyWithoutChk.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtUOMCode, txtUOMCode.ID, imgbtnUOM.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCodeScopeLevel, txtCompanyCodeScopeLevel.ID, imgbtnCompanyScopeLevel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCodeScopeLevelCMPY, txtCompanyCodeScopeLevelCMPY.ID, imgbtnCompanyScopeLevelCMPY.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCodeWithGrid, txtCompanyCodeWithGrid.ID, imgbtnCompanyWithGrid.ID, "", 0, "");
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock);
                    Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMMStock);

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    Set_Default_Value_To_Combo();
                    Set_Duration_Information(true);
                    CWradiooperation();
                    Set_Value_To_CW_DateTime_Controls();
                    Set_Default_Panel_On_PageLoad();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    //Removed//SelectionTypeOrganizationUnitChange();
                    //Removed
                    //SelectionTypeWarehouseChange();
                    //SelectionTypeItemGroupIGWiseChange();
                    //SelectionTypeItemCategoryICWiseChange();
                    //Removed
                    SelectionTypeItemChange();
                    SelectionTypeItemChangeSL(null);
                    SelectionTypeScopeLevelChange();
                    SelectionTypeCompanyChange();
                    //SelectionTypeItem_OUWiseChange();
                    //SelectionTypeOU_ItemWiseChange();
                    ViewState["OrganizationUnitInformation2_Edit_Row"] = false;
                    ViewState["ItemInformationSL_Edit_Row"] = false;
                    ViewState["ScopeLevel_Edit_Row"] = false;
                    //Removed//Set_Grid_Value_From_DataSet_OrganziationUnit(grdOrganizationUnitInformation, 0, true);
                    Set_Grid_Value_From_DataSet_OrganziationUnit(grdScopeLevelWise, 0, true);
                    Set_Grid_Value_From_DataSet_Movementtype(0, 0, 0, true);
                    //RemovedSet_Grid_Value_From_DataSet_ItemGroupIGWise(true);
                    //RemovedSet_Grid_Value_From_DataSet_ItemCategoryICWise(true);
                    Set_Grid_Value_From_DataSet_Item(grdItemInformation, 0, 0, 0, true);
                    Set_Grid_Value_From_DataSet_Item(grdItemInformationScopeLevelWise, 0, 0, 0, true);
                    Set_Grid_Value_From_DataSet_Company(grdCompany, 0, true);

                    //Set_Grid_Value_From_DataSet_ItemOUWise(0, 0, 0, true);
                    //Set_Grid_Value_From_DataSet_ItemGroupOUWise(true);
                    //Set_Grid_Value_From_DataSet_ItemCategoryOUWise(true);
                    //Set_Grid_Value_From_DataSet_OrganziationUnitItemWise(0, true);

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            //Removed//grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = true;

                            //Removed
                            //grdItemGroupInformationIGWise.Columns[pconst_grdItemGroupInformationIGWise_ColIndex_ItemGroup1].Visible = true;
                            //grdItemCategoryInformationICWise.Columns[pconst_grdItemCategoryInformationICWise_ColIndex_ItemCategory1].Visible = true;
                            //Removed

                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                            grdScopeLevelWise.Columns[pconst_grdScopeLevelWise_ColIndex_Description1].Visible = true;
                            grdItemInformationScopeLevelWise.Columns[pconst_grdItemInformationScopeLevelWise_ColIndex_Description1].Visible = true;
                            grdCompany.Columns[pconst_grdCompany_ColIndex_Description1].Visible = true;
                            //grdItemGroupInformationOUWise.Columns[pconst_grdItemGroupInformationOUWise_ColIndex_ItemGroup1].Visible = true;
                            //grdItemCategoryInformationOUWise.Columns[pconst_grdItemCategoryInformationOUWise_ColIndex_ItemCategory1].Visible = true;
                            //grdOrganizationUnitInformationItemWise.Columns[pconst_grdOrganizationUnitInformationItemWise_ColIndex_OrganizationUnit1].Visible = true;
                            //grdItemInformationOUWise.Columns[pconst_grdItemInformationOUWise_ColIndex_Item1].Visible = true;
                        }
                        else
                        {
                            //Removed//grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = false;

                            //Removed
                            //grdItemGroupInformationIGWise.Columns[pconst_grdItemGroupInformationIGWise_ColIndex_ItemGroup1].Visible = false;
                            //grdItemCategoryInformationICWise.Columns[pconst_grdItemCategoryInformationICWise_ColIndex_ItemCategory1].Visible = false;
                            ////Removed

                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                            grdScopeLevelWise.Columns[pconst_grdScopeLevelWise_ColIndex_Description1].Visible = false;
                            grdItemInformationScopeLevelWise.Columns[pconst_grdItemInformationScopeLevelWise_ColIndex_Description1].Visible = false;
                            grdCompany.Columns[pconst_grdCompany_ColIndex_Description1].Visible = false;
                            //grdItemGroupInformationOUWise.Columns[pconst_grdItemGroupInformationOUWise_ColIndex_ItemGroup1].Visible = false;
                            //grdItemCategoryInformationOUWise.Columns[pconst_grdItemCategoryInformationOUWise_ColIndex_ItemCategory1].Visible = false;
                            //grdOrganizationUnitInformationItemWise.Columns[pconst_grdOrganizationUnitInformationItemWise_ColIndex_OrganizationUnit1].Visible = false;
                            //grdItemInformationOUWise.Columns[pconst_grdItemInformationOUWise_ColIndex_Item1].Visible = false;
                        }
                    }
                    else
                    {
                        //Removed//grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitCode].Visible = false;
                        //Removed
                        //grdItemGroupInformationIGWise.Columns[pconst_grdItemGroupInformationIGWise_ColIndex_ItemGroupCode].Visible = false;
                        //grdItemCategoryInformationICWise.Columns[pconst_grdItemCategoryInformationICWise_ColIndex_ItemCategoryCode].Visible = false;
                        //Removed
                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].Visible = false;
                        //grdScopeLevelWise.Columns[pconst_grdScopeLevelWise_ColIndex_Code].Visible = false;
                        //grdItemInformationScopeLevelWise.Columns[pconst_grdItemInformationScopeLevelWise_ColIndex_Code].Visible = false;
                        //grdCompany.Columns[pconst_grdCompany_ColIndex_Code].Visible = false;
                        //grdItemGroupInformationOUWise.Columns[pconst_grdItemGroupInformationOUWise_ColIndex_ItemGroupCode].Visible = false;
                        //grdItemCategoryInformationOUWise.Columns[pconst_grdItemCategoryInformationOUWise_ColIndex_ItemCategoryCode].Visible = false;
                        //grdOrganizationUnitInformationItemWise.Columns[pconst_grdOrganizationUnitInformationItemWise_ColIndex_OrganizationUnitCode].Visible = false;
                        //grdItemInformationOUWise.Columns[pconst_grdItemInformationOUWise_ColIndex_ItemCode].Visible = false;

                        if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        {
                            //Removed//grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = false;

                            //Removed
                            //grdItemGroupInformationIGWise.Columns[pconst_grdItemGroupInformationIGWise_ColIndex_ItemGroup1].Visible = false;
                            //grdItemCategoryInformationICWise.Columns[pconst_grdItemCategoryInformationICWise_ColIndex_ItemCategory1].Visible = false;
                            //Removed

                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                            grdScopeLevelWise.Columns[pconst_grdScopeLevelWise_ColIndex_Description1].Visible = false;
                            grdItemInformationScopeLevelWise.Columns[pconst_grdItemInformationScopeLevelWise_ColIndex_Description1].Visible = false;
                            grdCompany.Columns[pconst_grdCompany_ColIndex_Description1].Visible = false;
                            //grdItemGroupInformationOUWise.Columns[pconst_grdItemGroupInformationOUWise_ColIndex_ItemGroup1].Visible = false;
                            //grdItemCategoryInformationOUWise.Columns[pconst_grdItemCategoryInformationOUWise_ColIndex_ItemCategory1].Visible = false;
                            //grdOrganizationUnitInformationItemWise.Columns[pconst_grdOrganizationUnitInformationItemWise_ColIndex_OrganizationUnit1].Visible = false;
                            //grdItemInformationOUWise.Columns[pconst_grdItemInformationOUWise_ColIndex_Item1].Visible = false;
                        }
                    }

                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    hdfCompanyIDWithGrid.Value = objLogin_Information.LoginCompanyID.ToString();
                    txtCompanyCodeWithGrid.Text = objLogin_Information.LoginCompanyCode;
                    txtCompanyWithGrid.Text = objLogin_Information.LoginCompany;

                    hdfCompanyIDWithoutChk.Value = objLogin_Information.LoginCompanyID.ToString();
                    txtCompanyCodeWithoutChk.Text = objLogin_Information.LoginCompanyCode;
                    txtCompanyWithoutChk.Text = objLogin_Information.LoginCompany;

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                }
                finally
                {
                    objWS_MaterialManagement = null;
                }
            }
        }

        #region Operation_Button

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            objWS_Report = new WS_DentaSoft.WS_Reports();

                            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                            ReportDocument myReportDocument = new ReportDocument();

                            switch (Convert.ToInt16(cmbReport.SelectedValue))
                            {

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Reorder_Information:
                                    {
                                        if (hdfWarehouseID.Value == "" && chkAllWarehouses.Checked == false)
                                        {
                                            ajxmngr.Alert((Session["RPT_MM_Stock_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                        }
                                        else
                                        {
                                            myReportDocument.Load(Server.MapPath("rpt_mm_ItemReorderInformation.rpt"));
                                            if (objWS_Report.Item_Reorder_Information(this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Reorder_Information, Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWiseSL.SelectedValue), Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue),
                                                Convert.ToInt32(hdfItemIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDScopeLevelWise.Value), Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value), Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToDateTime(txtAsOnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAsOnDate.Text))),
                                                Convert.ToString(cmbSelectionTypeScopeLevel.SelectedItem.Text.Trim()), txtItemTypeCodeScopeLevelWise.Text.Trim(), txtItemTypeScopeLevelWise.Text.Trim(), txtItemCategoryCodeScopeLevelWise.Text.Trim(), txtItemCategoryScopeLevelWise.Text.Trim(), txtItemGroupCodeScopeLevelWise.Text.Trim(), txtItemGroupScopeLevelWise.Text.Trim(), cmbSelectionTypeItemWiseSL.SelectedItem.Text.Trim(),
                                                ((Session["MM_MItemSL_Detail_DataSet"] as DataSet).DataSetName), ((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].TableName), ((Session["MM_MItemSL_Detail_DataSet"] as DataSet)), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName, (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName, (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeScopeLevel);
                                                return;
                                            }
                                        }
                                    }
                                    break;

                                #region Itemwise_OUwise_Transaction
                                //Commented
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Transaction:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_Item_Transaction.rpt"));
                                        //if (objWS_Report.Itemwise_OUwise_Transaction(Session, this, myReportDocument,
                                        //    (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Transaction, 
                                        //    Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value),
                                        //    Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value),
                                        //    Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), 
                                        //    Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue),
                                        //    Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue),
                                        //    Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), 
                                        //    Convert.ToInt32(hdfs.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                        //    Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), 
                                        //    Convert.ToBoolean(chkIndividualPages.Checked), chkincludeNonMovingItems.Checked, Convert.ToBoolean(chkIncludeZeroInformation.Checked),
                                        //    cmbSelectionTypeScopeLevel.Text.Trim(),
                                        //    txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(),
                                        //    txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(),
                                        //    txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), 
                                        //    cmbSelectionTypeItem.Text.Trim(), 
                                        //    Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet), 
                                        //    Convert.ToString((Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet)
                                        //    ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        //{
                                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                        //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                        //    return;
                                        //}

                                        byte varSelectionTypeCompany;
                                        byte varSelectionTypeOU;
                                        byte varSelectionTypeWH;
                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                                            varSelectionTypeCompany = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeCompany = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                                            varSelectionTypeOU = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeOU = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                                            varSelectionTypeWH = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeWH = 0;
                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                                        {
                                            if (
                                                objWS_Report.Item_Transaction(Session, this, myReportDocument,
                                                Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue),
                                                cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeScopeLevel.SelectedItem.Text.Trim(),
                                                Convert.ToInt32(hdfItemIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDScopeLevelWise.Value),
                                                Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value),
                                                txtItemTypeCodeScopeLevelWise.Text.Trim(), txtItemTypeScopeLevelWise.Text.Trim(),
                                                Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value),
                                                txtItemGroupCodeScopeLevelWise.Text.Trim(), txtItemGroupScopeLevelWise.Text.Trim(),
                                                Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value),
                                                txtItemCategoryCodeScopeLevelWise.Text.Trim(), txtItemCategoryScopeLevelWise.Text.Trim(),
                                                Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWiseSL.SelectedValue),
                                                cmbSelectionTypeItemWiseSL.SelectedItem.Text.Trim(),
                                                Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItemSL_Detail_DataSet"] as DataSet),
                                                varSelectionTypeCompany,
                                                Convert.ToInt32(hdfCompanyIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevel.Value),
                                                Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["FI_MCompany_Detail_DataSet"] as DataSet),
                                                varSelectionTypeOU,
                                                Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value),
                                                Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                varSelectionTypeWH,
                                                Convert.ToInt32(hdfWarehouseIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevel.Value),
                                                Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkincludeNonMovingItems.Checked, chkConsiderActualStock.Checked,
                                                Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))),
                                                Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text)))
                                                ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            if (objWS_Report.Item_Transaction(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeItem.SelectedItem.Text.Trim(), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(),
                                                   Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), cmbSelectionTypeItem.SelectedItem.Text.Trim(),
                                                   Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet),
                                                   0, 0, "", "", null, 0, 0, "", "", null, 0, 0, "", "", null,
                                                   Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkincludeNonMovingItems.Checked, chkConsiderActualStock.Checked,
                                                   Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text)))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                return;
                                            }
                                        }
                                    }
                                    break;
                                //Commented
                                #endregion

                                # region Inventory_Diffrence
                                //Commented
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Inventory_difference:
                                    {
                                        if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Summary))
                                        {
                                            myReportDocument.Load(Server.MapPath("rpt_mm_stk_InventoryDifference_Summary.rpt"));
                                            if (objWS_Report.Inventory_Difference_Summary(
                                                Session,
                                                this,
                                                myReportDocument,
                                                Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(),
                                                Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToString(txtItemTypeCode.Text.Trim()), txtItemType.Text.Trim(), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(),
                                                Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(),
                                                Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), cmbSelectionTypeItem.SelectedItem.Text.Trim(),
                                                Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet), Convert.ToInt32(hdfCompanyIDScopeLevelCMPY.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevelCMPY.Value), Convert.ToInt32(hdfOrganizationUnitIDScopeLevelOU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevelOU.Value), Convert.ToInt32(hdfWarehouseIDScopeLevelWH.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevelWH.Value), Convert.ToByte(cmbAdjustmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAdjustmentType.SelectedValue), cmbAdjustmentType.SelectedItem.Text.Trim(),
                                                Convert.ToByte(cmbAdjustmentCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAdjustmentCategory.SelectedValue), cmbAdjustmentCategory.SelectedItem.Text.Trim(),
                                                Convert.ToInt32(hdfPhysicalInventoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPhysicalInventoryID.Value),
                                                Convert.ToInt32(hdfReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceID.Value),
                                                txtPhysicalInventoryCode.Text.Trim(),
                                                Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToBoolean(chkIncludeItemsInReports.Checked)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                return;
                                            }
                                        }
                                        else if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Detail))
                                        {
                                            myReportDocument.Load(Server.MapPath("rpt_mm_stk_InventoryDifference_Detail.rpt"));
                                            if (objWS_Report.Inventory_Difference_Detail(
                                                Session,
                                                this,
                                                myReportDocument,
                                                Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(),
                                                Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToString(txtItemTypeCode.Text.Trim()), txtItemType.Text.Trim(), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(),
                                                Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(),
                                                Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), cmbSelectionTypeItem.SelectedItem.Text.Trim(),
                                                Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet), Convert.ToInt32(hdfCompanyIDScopeLevelCMPY.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevelCMPY.Value), Convert.ToInt32(hdfOrganizationUnitIDScopeLevelOU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevelOU.Value), Convert.ToInt32(hdfWarehouseIDScopeLevelWH.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevelWH.Value), Convert.ToByte(cmbAdjustmentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAdjustmentType.SelectedValue), cmbAdjustmentType.SelectedItem.Text.Trim(),
                                                Convert.ToByte(cmbAdjustmentCategory.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAdjustmentCategory.SelectedValue), cmbAdjustmentCategory.SelectedItem.Text.Trim(),
                                                Convert.ToInt32(hdfPhysicalInventoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPhysicalInventoryID.Value),
                                                Convert.ToInt32(hdfReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReferenceID.Value),
                                                txtPhysicalInventoryCode.Text.Trim(),
                                                Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToBoolean(chkIncludeItemsInReports.Checked)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                return;
                                            }
                                        }
                                    }
                                    break;
                                //Commented
                                #endregion

                                # region Current_Stock
                                //Commented
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock:
                                //    {
                                //        myReportDocument.Load(Server.MapPath("rpt_mm_stk_CurrentStock.rpt"));
                                //        if (objWS_Report.Current_Stock(Session, this, myReportDocument,
                                //            Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value),
                                //            Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfOrganizationUnitIDWithoutGrid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDWithoutGrid.Value), txtOrganizationUnitCodeWithoutGrid.Text.Trim(), txtOrganizationUnitWithoutGrid.Text.Trim(), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(),
                                //            Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                //        {
                                //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                //            return;
                                //        }
                                //    }
                                //    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock:
                                    {
                                        //if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID && Convert.ToInt16(cmbReport.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReport.SelectedValue) != 0)
                                        //{
                                        //    DataTable SQL_MyScreenInitialInformation_DataTable = new DataTable();
                                        //    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                                        //    SQL_MyScreenInitialInformation_DataTable = objWS_MaterialManagement.Get_Common_I18N_Information(Convert.ToInt16(cmbReport.SelectedValue));
                                        //    Session[BL_Common.Common.Const_DataTable_RPTLabelInformation_Session] = SQL_MyScreenInitialInformation_DataTable;
                                        //}

                                        myReportDocument.Load(Server.MapPath("rpt_mm_stk_CurrentStock.rpt"));

                                        byte varSelectionTypeCompany;
                                        byte varSelectionTypeOU;
                                        byte varSelectionTypeWH;
                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                                            varSelectionTypeCompany = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeCompany = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                                            varSelectionTypeOU = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeOU = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                                            varSelectionTypeWH = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeWH = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                                        {
                                            if (objWS_Report.Current_Stock(Session, this, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock), myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeScopeLevel.SelectedItem.Text.Trim(), Convert.ToInt32(hdfItemIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDScopeLevelWise.Value), Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), txtItemTypeCodeScopeLevelWise.Text.Trim(), txtItemTypeScopeLevelWise.Text.Trim(),
                                                Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), txtItemGroupCodeScopeLevelWise.Text.Trim(), txtItemGroupScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), txtItemCategoryCodeScopeLevelWise.Text.Trim(), txtItemCategoryScopeLevelWise.Text.Trim(), Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWiseSL.SelectedValue), cmbSelectionTypeItemWiseSL.SelectedItem.Text.Trim(),
                                                Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItemSL_Detail_DataSet"] as DataSet),
                                                varSelectionTypeCompany, Convert.ToInt32(hdfCompanyIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevel.Value),
                                                Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["FI_MCompany_Detail_DataSet"] as DataSet),
                                                varSelectionTypeOU, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value),
                                                Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                varSelectionTypeWH, Convert.ToInt32(hdfWarehouseIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevel.Value), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkConsiderActualStock.Checked,
                                                Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                                (Session[BL_Common.Common.Const_DataTable_RPTLabelInformation_Session] as DataTable)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            if (objWS_Report.Current_Stock(Session, this, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock), myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeItem.SelectedItem.Text.Trim(), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(),
                                                   Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), cmbSelectionTypeItem.SelectedItem.Text.Trim(),
                                                   Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet),
                                                   0, 0, "", "", null, 0, 0, "", "", null, 0, 0, "", "", null,
                                                   Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkConsiderActualStock.Checked,
                                                   Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                                   (Session[BL_Common.Common.Const_DataTable_RPTLabelInformation_Session] as DataTable)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                return;
                                            }
                                        }

                                    }

                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_CurrentStockWeight:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_stk_CurrentStockWeight.rpt"));

                                        byte varSelectionTypeCompany;
                                        byte varSelectionTypeOU;
                                        byte varSelectionTypeWH;
                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                                            varSelectionTypeCompany = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeCompany = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                                            varSelectionTypeOU = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeOU = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                                            varSelectionTypeWH = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeWH = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                                        {
                                            if (objWS_Report.Current_Stock_Weight(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeScopeLevel.SelectedItem.Text.Trim(),
                                                Convert.ToInt32(hdfUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUOMID.Value), txtUOMCode.Text.Trim(), txtUOM.Text.Trim(),
                                                Convert.ToInt32(hdfItemIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDScopeLevelWise.Value), Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), txtItemTypeCodeScopeLevelWise.Text.Trim(), txtItemTypeScopeLevelWise.Text.Trim(),
                                                Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), txtItemGroupCodeScopeLevelWise.Text.Trim(), txtItemGroupScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), txtItemCategoryCodeScopeLevelWise.Text.Trim(), txtItemCategoryScopeLevelWise.Text.Trim(), Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWiseSL.SelectedValue), cmbSelectionTypeItemWiseSL.SelectedItem.Text.Trim(),
                                                Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItemSL_Detail_DataSet"] as DataSet),
                                                varSelectionTypeCompany, Convert.ToInt32(hdfCompanyIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevel.Value),
                                                Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["FI_MCompany_Detail_DataSet"] as DataSet),
                                                varSelectionTypeOU, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value),
                                                Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                varSelectionTypeWH, Convert.ToInt32(hdfWarehouseIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevel.Value), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkConsiderActualStock.Checked,
                                                Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                                (Session[BL_Common.Common.Const_DataTable_RPTLabelInformation_Session] as DataTable)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            if (objWS_Report.Current_Stock_Weight(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeItem.SelectedItem.Text.Trim(),
                                                Convert.ToInt32(hdfUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfUOMID.Value), txtUOMCode.Text.Trim(), txtUOM.Text.Trim(),
                                                Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(),
                                                   Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), cmbSelectionTypeItem.SelectedItem.Text.Trim(),
                                                   Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet),
                                                   0, 0, "", "", null, 0, 0, "", "", null, 0, 0, "", "", null,
                                                   Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkConsiderActualStock.Checked,
                                                   Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                                   (Session[BL_Common.Common.Const_DataTable_RPTLabelInformation_Session] as DataTable)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                return;
                                            }
                                        }

                                    }

                                    break;

                                //Commented
                                #endregion

                                # region Stock_Cost[Stock Value]

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value:
                                    {
                                        switch (Convert.ToInt16(cmbReportType.SelectedValue))
                                        {
                                            case (short)BL_Common.Common.Enum_Auto_MM_ReportType.General:
                                                {
                                                    myReportDocument.Load(Server.MapPath("rpt_mm_stk_StockCost.rpt"));

                                                    byte varSelectionTypeCompany;
                                                    byte varSelectionTypeOU;
                                                    byte varSelectionTypeWH;
                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                                                        varSelectionTypeCompany = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                                    else
                                                        varSelectionTypeCompany = 0;

                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                                                        varSelectionTypeOU = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                                    else
                                                        varSelectionTypeOU = 0;

                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                                                        varSelectionTypeWH = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                                    else
                                                        varSelectionTypeWH = 0;

                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                                                    {
                                                        if (objWS_Report.Stock_Cost(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeScopeLevel.SelectedItem.Text.Trim(), Convert.ToInt32(hdfItemIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDScopeLevelWise.Value), Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), txtItemTypeCodeScopeLevelWise.Text.Trim(), txtItemTypeScopeLevelWise.Text.Trim(),
                                                            Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), txtItemGroupCodeScopeLevelWise.Text.Trim(), txtItemGroupScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), txtItemCategoryCodeScopeLevelWise.Text.Trim(), txtItemCategoryScopeLevelWise.Text.Trim(), Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWiseSL.SelectedValue), cmbSelectionTypeItemWiseSL.SelectedItem.Text.Trim(),
                                                            Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItemSL_Detail_DataSet"] as DataSet),
                                                            varSelectionTypeCompany, Convert.ToInt32(hdfCompanyIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevel.Value),
                                                            Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["FI_MCompany_Detail_DataSet"] as DataSet),
                                                            varSelectionTypeOU, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value),
                                                            Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                            varSelectionTypeWH, Convert.ToInt32(hdfWarehouseIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevel.Value), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                            Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkConsiderActualStock.Checked,
                                                            Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text)))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                        {
                                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                            return;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objWS_Report.Stock_Cost(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeItem.SelectedItem.Text.Trim(), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(),
                                                               Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), cmbSelectionTypeItem.SelectedItem.Text.Trim(),
                                                               Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet),
                                                               0, 0, "", "", null, 0, 0, "", "", null, 0, 0, "", "", null,
                                                               Convert.ToBoolean(chkIndividualPages.Checked), Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkConsiderActualStock.Checked,
                                                               Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text)))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                        {
                                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                            return;
                                                        }
                                                    }
                                                }
                                                break;
                                            case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Graph:
                                                {
                                                    myReportDocument.Load(Server.MapPath("rpt_mm_stk_StockCost_Graph.rpt"));

                                                    byte varSelectionTypeCompany;
                                                    byte varSelectionTypeOU;
                                                    byte varSelectionTypeWH;
                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                                                        varSelectionTypeCompany = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                                    else
                                                        varSelectionTypeCompany = 0;

                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                                                        varSelectionTypeOU = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                                    else
                                                        varSelectionTypeOU = 0;

                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                                                        varSelectionTypeWH = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                                    else
                                                        varSelectionTypeWH = 0;

                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                                                    {
                                                        if (objWS_Report.Stock_Cost_Graph(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeScopeLevel.SelectedItem.Text.Trim(), Convert.ToInt32(hdfItemIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDScopeLevelWise.Value), Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), txtItemTypeCodeScopeLevelWise.Text.Trim(), txtItemTypeScopeLevelWise.Text.Trim(),
                                                            Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), txtItemGroupCodeScopeLevelWise.Text.Trim(), txtItemGroupScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), txtItemCategoryCodeScopeLevelWise.Text.Trim(), txtItemCategoryScopeLevelWise.Text.Trim(), Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWiseSL.SelectedValue), cmbSelectionTypeItemWiseSL.SelectedItem.Text.Trim(),
                                                            Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItemSL_Detail_DataSet"] as DataSet),
                                                            varSelectionTypeCompany, Convert.ToInt32(hdfCompanyIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevel.Value),
                                                            Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["FI_MCompany_Detail_DataSet"] as DataSet),
                                                            varSelectionTypeOU, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value),
                                                            Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                            varSelectionTypeWH, Convert.ToInt32(hdfWarehouseIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevel.Value), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                            Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkConsiderActualStock.Checked,
                                                            Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text)))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                        {
                                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                            return;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objWS_Report.Stock_Cost_Graph(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeItem.SelectedItem.Text.Trim(), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(),
                                                               Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), cmbSelectionTypeItem.SelectedItem.Text.Trim(),
                                                               Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet),
                                                               0, 0, "", "", null, 0, 0, "", "", null, 0, 0, "", "", null,
                                                               Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkConsiderActualStock.Checked,
                                                               Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text)))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                        {
                                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                            return;
                                                        }
                                                    }
                                                }
                                                break;
                                            case (short)BL_Common.Common.Enum_Auto_MM_ReportType.Graph_Comparative:
                                                {
                                                    myReportDocument.Load(Server.MapPath("rpt_mm_stk_StockCost_Comparision_Graph.rpt"));

                                                    byte varSelectionTypeCompany;
                                                    byte varSelectionTypeOU;
                                                    byte varSelectionTypeWH;
                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                                                        varSelectionTypeCompany = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                                    else
                                                        varSelectionTypeCompany = 0;

                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                                                        varSelectionTypeOU = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                                    else
                                                        varSelectionTypeOU = 0;

                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                                                        varSelectionTypeWH = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                                    else
                                                        varSelectionTypeWH = 0;

                                                    if (Convert.ToInt16(cmbScopeLevel.SelectedValue) != Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                                                    {
                                                        if (objWS_Report.Stock_Cost_Comparative_Graph(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeScopeLevel.SelectedItem.Text.Trim(), Convert.ToInt32(hdfItemIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDScopeLevelWise.Value), Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), txtItemTypeCodeScopeLevelWise.Text.Trim(), txtItemTypeScopeLevelWise.Text.Trim(),
                                                            Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), txtItemGroupCodeScopeLevelWise.Text.Trim(), txtItemGroupScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), txtItemCategoryCodeScopeLevelWise.Text.Trim(), txtItemCategoryScopeLevelWise.Text.Trim(), Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWiseSL.SelectedValue), cmbSelectionTypeItemWiseSL.SelectedItem.Text.Trim(),
                                                            Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItemSL_Detail_DataSet"] as DataSet),
                                                            varSelectionTypeCompany, Convert.ToInt32(hdfCompanyIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevel.Value),
                                                            Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["FI_MCompany_Detail_DataSet"] as DataSet),
                                                            varSelectionTypeOU, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value),
                                                            Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                            varSelectionTypeWH, Convert.ToInt32(hdfWarehouseIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevel.Value), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                                             Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkConsiderActualStock.Checked,
                                                            Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                                            Convert.ToDateTime(txtCWFromDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtCWFromDate.Text))), Convert.ToDateTime(txtCWToDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtCWToDate.Text)))
                                                            ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                        {
                                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                            return;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objWS_Report.Stock_Cost_Comparative_Graph(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeItem.SelectedItem.Text.Trim(), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(),
                                                               Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), cmbSelectionTypeItem.SelectedItem.Text.Trim(),
                                                               Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet),
                                                               0, 0, "", "", null, 0, 0, "", "", null, 0, 0, "", "", null,
                                                               Convert.ToBoolean(chkIncludeZeroInformation.Checked), chkConsiderActualStock.Checked,
                                                               Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                                               Convert.ToDateTime(txtCWFromDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtCWFromDate.Text))), Convert.ToDateTime(txtCWToDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtCWToDate.Text)))
                                                               ) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                                        {
                                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                                            return;
                                                        }
                                                    }
                                                }
                                                break;
                                        }

                                    }

                                    break;

                                #endregion

                                # region Stock_Item

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Item:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_stk_StockItem.rpt"));


                                        if (objWS_Report.Stock_Item(Session, this, myReportDocument, Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(),
                                            Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), cmbSelectionTypeItem.SelectedItem.Text.Trim(),
                                            Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet),
                                            Convert.ToByte(cmbSelectionTypeCompany.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeCompany.SelectedValue), cmbSelectionTypeCompany.SelectedItem.Text.Trim(), Convert.ToInt32(hdfCompanyIDWithGrid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDWithGrid.Value),
                                            Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["FI_MCompany_Detail_DataSet"] as DataSet), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                            chkConsiderActualStock.Checked) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }

                                    }

                                    break;

                                #endregion

                                # region Stock_Quantity
                                //Commented
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Quantity:
                                //    {
                                //        myReportDocument.Load(Server.MapPath("rpt_mm_stk_StockQuantity.rpt"));
                                //        if (optItem1.Checked == true)
                                //        {
                                //            if (objWS_Report.Stock_quantity(Session, this, myReportDocument, Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeOrganizationUnit.SelectedValue), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), txtItemCode.Text.Trim(), txtItem.Text.Trim(), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), cmbSelectionTypeItem.SelectedItem.Text.Trim(), cmbSelectionTypeItemGroupIGWise.SelectedItem.Text.Trim(), cmbSelectionTypeItemCategoryICWise.SelectedItem.Text.Trim(), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkincludeNonMovingItems.Checked), false, true, true, Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                //            {
                                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                //                return;
                                //            }
                                //        }
                                //        if (optItemGroup1.Checked == true)
                                //        {
                                //            if (objWS_Report.Stock_quantity(Session, this, myReportDocument, Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeOrganizationUnit.SelectedValue), Convert.ToByte(cmbSelectionTypeItemGroupIGWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemGroupIGWise.SelectedValue), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), txtItemCode.Text.Trim(), txtItem.Text.Trim(), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), Convert.ToInt32(hdfItemGroupIDIGWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDIGWise.Value), txtItemGroupCodeIGWise.Text.Trim(), txtItemGroupIGWise.Text.Trim(), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), cmbSelectionTypeItem.SelectedItem.Text.Trim(), cmbSelectionTypeItemGroupIGWise.SelectedItem.Text.Trim(), cmbSelectionTypeItemCategoryICWise.SelectedItem.Text.Trim(), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkincludeNonMovingItems.Checked), true, false, true, Convert.ToString((Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet).Tables[0].TableName), (Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet), Convert.ToString((Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet).Tables[0].TableName), (Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                //            {
                                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                //                return;
                                //            }
                                //        }
                                //        if (optItemCategory1.Checked == true)
                                //        {
                                //            if (objWS_Report.Stock_quantity(Session, this, myReportDocument, Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeOrganizationUnit.SelectedValue), Convert.ToByte(cmbSelectionTypeItemCategoryICWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemCategoryICWise.SelectedValue), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), txtItemCode.Text.Trim(), txtItem.Text.Trim(), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), Convert.ToInt32(hdfItemGroupIDIGWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDIGWise.Value), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), Convert.ToInt32(hdfItemCategoryIDICWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDICWise.Value), txtItemCategoryCodeICWise.Text.Trim(), txtItemCategoryICWise.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), cmbSelectionTypeItem.SelectedItem.Text.Trim(), cmbSelectionTypeItemGroupIGWise.SelectedItem.Text.Trim(), cmbSelectionTypeItemCategoryICWise.SelectedItem.Text.Trim(), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToBoolean(chkincludeNonMovingItems.Checked), true, true, false, Convert.ToString((Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet).Tables[0].TableName), (Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet), Convert.ToString((Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet).Tables[0].TableName), (Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                //            {
                                //                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                //                return;
                                //            }
                                //        }
                                //    }
                                //    break;
                                //Commented
                                #endregion

                                #region Item Movement Register
                                //Commented
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Movement_Register:
                                    {
                                        byte varSelectionTypeCompany;
                                        byte varSelectionTypeOU;
                                        byte varSelectionTypeWH;
                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                                            varSelectionTypeCompany = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeCompany = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                                            varSelectionTypeOU = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeOU = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                                            varSelectionTypeWH = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeWH = 0;

                                        ////Nikhil
                                        //int varCount = 0;
                                        //for (int i = 0; i < (Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Rows.Count; i++)
                                        //{
                                        //    if ((bool)(Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdMovementtype_Select] == true)
                                        //    {
                                        //        varCount++;
                                        //    }
                                        //}

                                        //bool varSSCSelectedItemAll = (Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Rows.Count == varCount ? true : false;
                                        ////Nikhil
                                        bool varSSCSelectedItemAll = ((Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Select(pconst_grdMovementtype_Select + " = 1").Length == (Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].Rows.Count) ? true : false;
                                        myReportDocument.Load(Server.MapPath("rpt_mm_Item_Movement_Register.rpt"));
                                        if (objWS_Report.Item_Movement_Register(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), Convert.ToInt16(cmbmovement.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbmovement.SelectedValue), cmbmovement.SelectedItem.Text.Trim(), cmbSelectionTypeScopeLevel.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfItemIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDScopeLevelWise.Value), Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), Convert.ToString(txtItemTypeCodeScopeLevelWise.Text.Trim()), txtItemTypeScopeLevelWise.Text.Trim(),
                                            Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), txtItemGroupCodeScopeLevelWise.Text.Trim(), txtItemGroupScopeLevelWise.Text.Trim(),
                                            Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), txtItemCategoryCodeScopeLevelWise.Text.Trim(), txtItemCategoryScopeLevelWise.Text.Trim(), Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWiseSL.SelectedValue), cmbSelectionTypeItemWiseSL.SelectedItem.Text.Trim(),
                                            Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItemSL_Detail_DataSet"] as DataSet),
                                            varSelectionTypeCompany, Convert.ToInt32(hdfCompanyIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevel.Value), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["FI_MCompany_Detail_DataSet"] as DataSet),
                                            varSelectionTypeOU, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                            varSelectionTypeWH, Convert.ToInt32(hdfWarehouseIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevel.Value), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierCode.Text.Trim(), txtSupplierDescription.Text.Trim(),
                                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), txtCustomerCode.Text.Trim(), txtCustomer.Text.Trim(), Convert.ToString((Session["LO_Movementtype_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_Movementtype_Detail_DataSet"] as DataSet),
                                            Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToByte(cmbgroupby.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbgroupby.SelectedValue), cmbgroupby.SelectedItem.Text.Trim(),
                                            varSSCSelectedItemAll, chkConsiderActualStock.Checked
                                            )
                                             == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
                                //Commented
                                #endregion

                                #region Pending Issue
                                //Commented
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Issue:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_Pending_Issue.rpt"));

                                        byte varSelectionTypeCompany;
                                        byte varSelectionTypeOU;
                                        byte varSelectionTypeWH;
                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                                            varSelectionTypeCompany = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeCompany = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                                            varSelectionTypeOU = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeOU = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                                            varSelectionTypeWH = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeWH = 0;


                                        if (objWS_Report.Pending_Issue_Receipt(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeScopeLevel.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfItemIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDScopeLevelWise.Value), txtItemCodeScopeLevelWise.Text.Trim(), txtItemScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), txtItemTypeCodeScopeLevelWise.Text.Trim(), txtItemTypeScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), txtItemGroupCodeScopeLevelWise.Text.Trim(), txtItemGroupScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), txtItemCategoryCodeScopeLevelWise.Text.Trim(), txtItemCategoryScopeLevelWise.Text.Trim(),
                                            Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWiseSL.SelectedValue), cmbSelectionTypeItemWiseSL.SelectedItem.Text.Trim(), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItemSL_Detail_DataSet"] as DataSet),
                                            varSelectionTypeCompany, Convert.ToInt32(hdfCompanyIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevel.Value), txtCompanyCodeScopeLevel.Text.Trim(), txtCompanyScopeLevel.Text.Trim(), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["FI_MCompany_Detail_DataSet"] as DataSet),
                                            varSelectionTypeOU, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value), txtOrganizationUnitCodeScopeLevel.Text.Trim(), txtOrganizationUnitScopeLevel.Text.Trim(), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                            varSelectionTypeWH, Convert.ToInt32(hdfWarehouseIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevel.Value), txtWarehouseCodeScopeLevel.Text.Trim(), txtWarehouseScopeLevel.Text.Trim(), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                            Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToDateTime(txtAsOnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAsOnDate.Text))), Convert.ToString((Session["LO_Movementtype_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_Movementtype_Detail_DataSet"] as DataSet), true, false) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
                                //Commented
                                #endregion

                                #region Pending Receipt
                                //Commented

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Receipt:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_Pending_Receipt.rpt"));
                                        byte varSelectionTypeCompany;
                                        byte varSelectionTypeOU;
                                        byte varSelectionTypeWH;
                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                                            varSelectionTypeCompany = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeCompany = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                                            varSelectionTypeOU = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeOU = 0;

                                        if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                                            varSelectionTypeWH = Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeScopeLevel.SelectedValue);
                                        else
                                            varSelectionTypeWH = 0;


                                        if (objWS_Report.Pending_Issue_Receipt(Session, this, myReportDocument, Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), cmbScopeLevel.SelectedItem.Text.Trim(), cmbSelectionTypeScopeLevel.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfItemIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDScopeLevelWise.Value), txtItemCodeScopeLevelWise.Text.Trim(), txtItemScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), txtItemTypeCodeScopeLevelWise.Text.Trim(), txtItemTypeScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), txtItemGroupCodeScopeLevelWise.Text.Trim(), txtItemGroupScopeLevelWise.Text.Trim(), Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), txtItemCategoryCodeScopeLevelWise.Text.Trim(), txtItemCategoryScopeLevelWise.Text.Trim(),
                                            Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWiseSL.SelectedValue), cmbSelectionTypeItemWiseSL.SelectedItem.Text.Trim(), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItemSL_Detail_DataSet"] as DataSet),
                                            varSelectionTypeCompany, Convert.ToInt32(hdfCompanyIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevel.Value), txtCompanyCodeScopeLevel.Text.Trim(), txtCompanyScopeLevel.Text.Trim(), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["FI_MCompany_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["FI_MCompany_Detail_DataSet"] as DataSet),
                                            varSelectionTypeOU, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value), txtOrganizationUnitCodeScopeLevel.Text.Trim(), txtOrganizationUnitScopeLevel.Text.Trim(), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                            varSelectionTypeWH, Convert.ToInt32(hdfWarehouseIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevel.Value), txtWarehouseCodeScopeLevel.Text.Trim(), txtWarehouseScopeLevel.Text.Trim(), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet),
                                            Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToDateTime(txtAsOnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAsOnDate.Text))), Convert.ToString((Session["LO_Movementtype_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["LO_Movementtype_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["LO_Movementtype_Detail_DataSet"] as DataSet), false, true) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }

                                    }
                                    break;
                                //Commented
                                #endregion

                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString() + "\n" + ex.Message + "\n" + ex.InnerException);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control(true);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void chkAllWarehouses_CheckedChanged(object sender, EventArgs e)
        {
            Warehouse_Change();
        }

        protected void Warehouse_Change()
        {
            if (chkAllWarehouses.Checked == true)
            {
                hdfWarehouseID.Value = "";
                txtWarehouseCode.Text = "";
                txtWarehouse.Text = "";

                txtWarehouseCode.ReadOnly = true;
                imgbtnWarehouse.Enabled = false;
            }
            else
            {
                txtWarehouseCode.ReadOnly = false;
                imgbtnWarehouse.Enabled = true;
            }
        }

        //Removed
        //protected void btnGetDetailOrganizationUnit_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (optOrgunit.Checked == true)
        //        {
        //            Set_Grid_Value_From_DataSet_OrganziationUnit(grdOrganizationUnitInformation, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false);
        //            optWarehouse.Checked = false;
        //        }
        //        if (optWarehouse.Checked == true)
        //        {
        //            Set_Grid_Value_From_DataSet_Warehouse(grdOrganizationUnitInformation, Convert.ToInt32(hdfWarehouse.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouse.Value), false);
        //            optOrgunit.Checked = false;
        //        }

        //    }
        //    catch
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnit);
        //    }
        //}
        //Removed

        protected void btnGetDetailScopeLevelWise_Click(object sender, EventArgs e)
        {
            try
            {
                //if (pnlOrganizationUnitScopeLevel.Visible)
                //{
                //    Set_Grid_Value_From_DataSet_OrganziationUnit(grdScopeLevelWise, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false);
                //    optWarehouse.Checked = false;
                //}
                //if (optWarehouse.Checked == true)
                //{
                //    Set_Grid_Value_From_DataSet_Warehouse(grdOrganizationUnitInformation, Convert.ToInt32(hdfWarehouse.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouse.Value), false);
                //    optOrgunit.Checked = false;

                //}
                if (pnlOrganizationUnitScopeLevel.Visible)
                {
                    Set_Grid_Value_From_DataSet_OrganziationUnit(grdScopeLevelWise, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value), false);
                }
                else if (pnlWarehouseScopeLevel.Visible)
                {
                    Set_Grid_Value_From_DataSet_Warehouse(grdScopeLevelWise, Convert.ToInt32(hdfWarehouseIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseIDScopeLevel.Value), false);
                }
                else if (pnlCompanyScopeLevel.Visible)
                {
                    Set_Grid_Value_From_DataSet_Company(grdScopeLevelWise, Convert.ToInt32(hdfCompanyIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDScopeLevel.Value), false);
                }
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailScopeLevelWise);
            }
        }

        protected void btnGetDetailCompany_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_Company(grdCompany, Convert.ToInt32(hdfCompanyIDWithGrid.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyIDWithGrid.Value), false);

            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailCompany);
            }
        }

        //Removed
        //protected void btnGetDetailItemGroupIGWise_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        Set_Grid_Value_From_DataSet_ItemGroupIGWise(false);
        //    }
        //    catch
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItemGroupIGWise);
        //    }
        //}
        //Removed

        ////Removed
        //protected void btnGetDetailItemCategoryICWise_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        Set_Grid_Value_From_DataSet_ItemCategoryICWise(false);
        //    }
        //    catch
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItemCategoryICWise);
        //    }
        //}
        //Removed

        protected void btnGetDetailItem_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_Item(grdItemInformation, Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItem);
            }
        }
        protected void btnGetDetailItemScopeLevelWise_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_Item(grdItemInformationScopeLevelWise, Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItemScopeLevelWise);
            }
        }

        #endregion

        #region Grid Event [Organization Unit]
        //Removed//
        //private void SetSelectColumn_OrganizationUnit2()
        //{
        //    DataSet SQL_MyDataSet_Detail_Information_OrganizationUnit2 = new DataSet();
        //    SQL_MyDataSet_Detail_Information_OrganizationUnit2 = Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet;
        //    for (int i = 0; i < grdOrganizationUnitInformation.MasterTableView.Items.Count; i++)
        //    {
        //        (grdOrganizationUnitInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OrganizationUnit2.Tables[0].Rows[i][pconst_grdOrganizationUnitInformation_ColIndex_Select]);
        //    }
        //}
        //protected void grdOrganizationUnitInformation_OnNeedDataSource(object source, GridNeedDataSourceEventArgs e)
        //{
        //    if (e.RebindReason == GridRebindReason.ExplicitRebind)
        //    {
        //        grdOrganizationUnitInformation.DataSource = (DataSet)Session["LO_MOrganizationUnit_Detail_DataSet"];
        //    }
        //}
        //protected void grdOrganizationUnitInformation_ToggleRowSelection(object sender, EventArgs e)
        //{
        //    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        //}

        //protected void grdOrganizationUnitInformation_ToggleSelectedState(object sender, EventArgs e)
        //{
        //    if ((sender as CheckBox).Checked)
        //    {
        //        foreach (GridDataItem dataItem in grdOrganizationUnitInformation.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
        //            dataItem.Selected = true;
        //        }
        //    }
        //    else
        //    {
        //        foreach (GridDataItem dataItem in grdOrganizationUnitInformation.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
        //            dataItem.Selected = false;
        //        }
        //    }
        //}

        //protected void grdOrganizationUnitInformation_PreRender(object source, EventArgs e)
        //{
        //    if (Convert.ToBoolean(ViewState["OrganizationUnitInformation2_Edit_Row"]) == true)
        //    {
        //        for (int i = 0; i < grdOrganizationUnitInformation.Items.Count; i++)
        //        {
        //            grdOrganizationUnitInformation.Items[i].Edit = true;
        //        }
        //        grdOrganizationUnitInformation.Rebind();
        //        SetSelectColumn_OrganizationUnit2();
        //        ViewState["OrganizationUnitInformation2_Edit_Row"] = false;
        //    }
        //}
        //Removed//
        #endregion

        #region Grid_Event [ItemGroup]

        //Removed
        //private void SetSelectColumn_ItemGroup()
        //{
        //    DataSet SQL_MyDataSet_Detail_Information_ItemGroup = new DataSet();
        //    SQL_MyDataSet_Detail_Information_ItemGroup = Session["MM_MItemGroup_Detail_DataSet_IGWise"] as DataSet;
        //    for (int i = 0; i < grdItemGroupInformationIGWise.MasterTableView.Items.Count; i++)
        //    {
        //        (grdItemGroupInformationIGWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_ItemGroup.Tables[0].Rows[i][pconst_grdItemGroupInformationIGWise_ColIndex_Select]);
        //    }
        //}

        //protected void grdItemGroupInformationIGWise_ToggleRowSelection(object sender, EventArgs e)
        //{
        //    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        //}

        //protected void grdItemGroupInformationIGWise_ToggleSelectedState(object sender, EventArgs e)
        //{
        //    if ((sender as CheckBox).Checked)
        //    {
        //        foreach (GridDataItem dataItem in grdItemGroupInformationIGWise.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
        //            dataItem.Selected = true;
        //        }
        //    }
        //    else
        //    {
        //        foreach (GridDataItem dataItem in grdItemGroupInformationIGWise.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
        //            dataItem.Selected = false;
        //        }
        //    }
        //}

        //protected void grdItemGroupInformationIGWise_PreRender(object source, EventArgs e)
        //{
        //    if (Convert.ToBoolean(ViewState["ItemInformation_Edit_Row"]) == true)
        //    {
        //        for (int i = 0; i < grdItemGroupInformationIGWise.Items.Count; i++)
        //        {
        //            grdItemGroupInformationIGWise.Items[i].Edit = true;
        //        }
        //        grdItemGroupInformationIGWise.Rebind();
        //        SetSelectColumn_ItemGroup();
        //        ViewState["ItemInformation_Edit_Row"] = false;
        //    }
        //}
        //Removed

        #endregion

        #region Grid_Event [ItemCategory]

        //Removed
        //private void SetSelectColumn_ItemCategory()
        //{
        //    DataSet SQL_MyDataSet_Detail_Information_ItemCategory = new DataSet();
        //    SQL_MyDataSet_Detail_Information_ItemCategory = Session["MM_MItemCategory_Detail_DataSet_ICWise"] as DataSet;
        //    for (int i = 0; i < grdItemCategoryInformationICWise.MasterTableView.Items.Count; i++)
        //    {
        //        (grdItemCategoryInformationICWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_ItemCategory.Tables[0].Rows[i][pconst_grdItemCategoryInformationICWise_ColIndex_Select]);
        //    }
        //}

        //protected void grdItemCategoryInformationICWise_ToggleRowSelection(object sender, EventArgs e)
        //{
        //    ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        //}

        //protected void grdItemCategoryInformationICWise_ToggleSelectedState(object sender, EventArgs e)
        //{
        //    if ((sender as CheckBox).Checked)
        //    {
        //        foreach (GridDataItem dataItem in grdItemCategoryInformationICWise.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
        //            dataItem.Selected = true;
        //        }
        //    }
        //    else
        //    {
        //        foreach (GridDataItem dataItem in grdItemCategoryInformationICWise.MasterTableView.Items)
        //        {
        //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
        //            dataItem.Selected = false;
        //        }
        //    }
        //}

        //protected void grdItemCategoryInformationICWise_PreRender(object source, EventArgs e)
        //{
        //    if (Convert.ToBoolean(ViewState["ItemInformation_Edit_Row"]) == true)
        //    {
        //        for (int i = 0; i < grdItemCategoryInformationICWise.Items.Count; i++)
        //        {
        //            grdItemCategoryInformationICWise.Items[i].Edit = true;
        //        }
        //        grdItemCategoryInformationICWise.Rebind();
        //        SetSelectColumn_ItemCategory();
        //        ViewState["ItemInformation_Edit_Row"] = false;
        //    }
        //}
        //Removed
        #endregion

        #region Grid_Event [Item]

        private void SetSelectColumn_Item()
        {
            DataSet SQL_MyDataSet_Detail_Information_Item = new DataSet();
            SQL_MyDataSet_Detail_Information_Item = Session["MM_MItem_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdItemInformation.MasterTableView.Items.Count; i++)
            {
                (grdItemInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Item.Tables[0].Rows[(grdItemInformation.CurrentPageIndex * grdItemInformation.PageSize) + i][pconst_grdItemInformation_Select]);
            }
        }

        protected void grdItemInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdItemInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdItemInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdItemInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdItemInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            //if ((grdItemInformation.EditItems.Count != 0) || (grdItemInformation.MasterTableView.IsItemInserted == true))
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
            //    e.Canceled = true;
            //    return;
            //}
            if (grdItemInformation.Items.Count > 0)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    (Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item].Rows[(grdItemInformation.CurrentPageIndex * grdItemInformation.PageSize) + i][pconst_grdItemInformation_Select] = (grdItemInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                (Session["MM_MItem_Detail_DataSet"] as DataSet).AcceptChanges();
            }

            ViewState["ItemInformation_Edit_Row"] = true;
            //grdItemInformation.Rebind();
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["MM_MItem_Detail_DataSet"];
            }
        }

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ItemInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    grdItemInformation.Items[i].Edit = true;
                }
                grdItemInformation.Rebind();
                SetSelectColumn_Item();
                ViewState["ItemInformation_Edit_Row"] = false;
            }
        }

        #endregion

        #region Grid_Event [Item Scope Level]

        private void SetSelectColumn_ItemSL()
        {
            DataSet SQL_MyDataSet_Detail_Information_Item = new DataSet();
            SQL_MyDataSet_Detail_Information_Item = Session["MM_MItemSL_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdItemInformationScopeLevelWise.MasterTableView.Items.Count; i++)
            {
                (grdItemInformationScopeLevelWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Item.Tables[0].Rows[(grdItemInformationScopeLevelWise.CurrentPageIndex * grdItemInformationScopeLevelWise.PageSize) + i][pconst_grdItemInformationScopeLevelWise_Select]);
            }
        }

        protected void grdItemInformationScopeLevel_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdItemInformationScopeLevel_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdItemInformationScopeLevelWise.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdItemInformationScopeLevelWise.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }


        protected void grdItemInformationScopeLevel_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformationScopeLevelWise.DataSource = (DataSet)Session["MM_MItemSL_Detail_DataSet"];
            }
        }

        protected void grdItemInformationScopeLevel_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            //if ((grdItemInformationScopeLevelWise.EditItems.Count != 0) || (grdItemInformationScopeLevelWise.MasterTableView.IsItemInserted == true))
            //{
            //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
            //    e.Canceled = true;
            //    return;
            //}

            if (grdItemInformationScopeLevelWise.Items.Count > 0)
            {
                for (int i = 0; i < grdItemInformationScopeLevelWise.Items.Count; i++)
                {
                    (Session["MM_MItemSL_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_ItemSL].Rows[(grdItemInformationScopeLevelWise.CurrentPageIndex * grdItemInformationScopeLevelWise.PageSize) + i][pconst_grdItemInformationScopeLevelWise_Select] = (grdItemInformationScopeLevelWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                (Session["MM_MItemSL_Detail_DataSet"] as DataSet).AcceptChanges();
            }
            ViewState["ItemInformationSL_Edit_Row"] = true;
            //grdItemInformationScopeLevelWise.Rebind();
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformationScopeLevelWise);
        }

        protected void grdItemInformationScopeLevel_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ItemInformationSL_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdItemInformationScopeLevelWise.Items.Count; i++)
                {
                    grdItemInformationScopeLevelWise.Items[i].Edit = true;
                }
                grdItemInformationScopeLevelWise.Rebind();
                SetSelectColumn_ItemSL();
                ViewState["ItemInformationSL_Edit_Row"] = false;
            }
        }

        #endregion

        #region Grid Event [Organization Unit Item Wise]
        private void SetSelectColumn_OrganizationUnit_ItemWise()
        {
            //DataSet SQL_MyDataSet_Detail_Information_OrganizationUnitItemWise = new DataSet();
            //SQL_MyDataSet_Detail_Information_OrganizationUnitItemWise = Session["LO_MOrganizationUnit_Detail_DataSet_ItemWise"] as DataSet;
            //for (int i = 0; i < grdOrganizationUnitInformationItemWise.MasterTableView.Items.Count; i++)
            //{
            //    (grdOrganizationUnitInformationItemWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OrganizationUnitItemWise.Tables[0].Rows[i][pconst_grdOrganizationUnitInformationItemWise_ColIndex_Select]);
            //}
        }

        protected void grdOrganizationUnitInformationItemWise_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdOrganizationUnitInformationItemWise_ToggleSelectedState(object sender, EventArgs e)
        {
            //if ((sender as CheckBox).Checked)
            //{
            //    foreach (GridDataItem dataItem in grdOrganizationUnitInformationItemWise.MasterTableView.Items)
            //    {
            //        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
            //        dataItem.Selected = true;
            //    }
            //}
            //else
            //{
            //    foreach (GridDataItem dataItem in grdOrganizationUnitInformationItemWise.MasterTableView.Items)
            //    {
            //        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
            //        dataItem.Selected = false;
            //    }
            //}
        }

        protected void grdOrganizationUnitInformationItemWise_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["OrganizationUnitInformation2_Edit_Row"]) == true)
            //{
            //    for (int i = 0; i < grdOrganizationUnitInformationItemWise.Items.Count; i++)
            //    {
            //        grdOrganizationUnitInformationItemWise.Items[i].Edit = true;
            //    }
            //    grdOrganizationUnitInformationItemWise.Rebind();
            //    SetSelectColumn_OrganizationUnit_ItemWise();
            //    ViewState["OrganizationUnitInformation2_Edit_Row"] = false;
            //}
        }
        #endregion

        #region Grid_Event [Movement type]

        protected void grdMovementtype_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdMovementtype_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdMovementtype.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdMovementtype.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }


        protected void grdMovementtype_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["OrganizationUnitInformation2_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdMovementtype.Items.Count; i++)
                {
                    grdMovementtype.Items[i].Edit = true;
                }
                grdMovementtype.Rebind();
                SetSelectColumn_Movementtype();
                ViewState["OrganizationUnitInformation2_Edit_Row"] = false;
            }
        }


        private void SetSelectColumn_Movementtype()
        {
            DataSet SQL_MyDataSet_Detail_Information_Movement = new DataSet();
            SQL_MyDataSet_Detail_Information_Movement = Session["LO_Movementtype_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdMovementtype.MasterTableView.Items.Count; i++)
            {
                (grdMovementtype.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Movement.Tables[0].Rows[i][pconst_grdMovementtype_Select]);
            }
        }


        #endregion

        #region Grid_Event [ItemGroup OU Wise]

        private void SetSelectColumn_ItemGroupOUWise()
        {
            //DataSet SQL_MyDataSet_Detail_Information_ItemGroupOUWise = new DataSet();
            //SQL_MyDataSet_Detail_Information_ItemGroupOUWise = Session["MM_MItemGroup_Detail_DataSet_OUWise"] as DataSet;
            //for (int i = 0; i < grdItemGroupInformationOUWise.MasterTableView.Items.Count; i++)
            //{
            //    (grdItemGroupInformationOUWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_ItemGroupOUWise.Tables[0].Rows[i][pconst_grdItemGroupInformationOUWise_ColIndex_Select]);
            //}
        }

        protected void grdItemGroupInformationOUWise_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdItemGroupInformationOUWise_ToggleSelectedState(object sender, EventArgs e)
        {
            //if ((sender as CheckBox).Checked)
            //{
            //    foreach (GridDataItem dataItem in grdItemGroupInformationOUWise.MasterTableView.Items)
            //    {
            //        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
            //        dataItem.Selected = true;
            //    }
            //}
            //else
            //{
            //    foreach (GridDataItem dataItem in grdItemGroupInformationOUWise.MasterTableView.Items)
            //    {
            //        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
            //        dataItem.Selected = false;
            //    }
            //}
        }

        protected void grdItemGroupInformationOUWise_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["ItemInformation_Edit_Row"]) == true)
            //{
            //    for (int i = 0; i < grdItemGroupInformationOUWise.Items.Count; i++)
            //    {
            //        grdItemGroupInformationOUWise.Items[i].Edit = true;
            //    }
            //    grdItemGroupInformationOUWise.Rebind();
            //    SetSelectColumn_ItemGroupOUWise();
            //    ViewState["ItemInformation_Edit_Row"] = false;
            //}
        }

        #endregion

        #region Grid_Event [ItemCategory OU Wise]

        private void SetSelectColumn_ItemCategoryOUWise()
        {
            //DataSet SQL_MyDataSet_Detail_Information_ItemCategory = new DataSet();
            //SQL_MyDataSet_Detail_Information_ItemCategory = Session["MM_MItemCategory_Detail_DataSet_OUWise"] as DataSet;
            //for (int i = 0; i < grdItemCategoryInformationOUWise.MasterTableView.Items.Count; i++)
            //{
            //    (grdItemCategoryInformationOUWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_ItemCategory.Tables[0].Rows[i][pconst_grdItemCategoryInformationOUWise_ColIndex_Select]);
            //}
        }

        protected void grdItemCategoryInformationOUWise_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdItemCategoryInformationOUWise_ToggleSelectedState(object sender, EventArgs e)
        {
            //if ((sender as CheckBox).Checked)
            //{
            //    foreach (GridDataItem dataItem in grdItemCategoryInformationOUWise.MasterTableView.Items)
            //    {
            //        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
            //        dataItem.Selected = true;
            //    }
            //}
            //else
            //{
            //    foreach (GridDataItem dataItem in grdItemCategoryInformationOUWise.MasterTableView.Items)
            //    {
            //        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
            //        dataItem.Selected = false;
            //    }
            //}
        }

        protected void grdItemCategoryInformationOUWise_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["ItemInformation_Edit_Row"]) == true)
            //{
            //    for (int i = 0; i < grdItemCategoryInformationOUWise.Items.Count; i++)
            //    {
            //        grdItemCategoryInformationOUWise.Items[i].Edit = true;
            //    }
            //    grdItemCategoryInformationOUWise.Rebind();
            //    SetSelectColumn_ItemCategoryOUWise();
            //    ViewState["ItemInformation_Edit_Row"] = false;
            //}
        }

        #endregion

        #region Grid_Event [Item OU Wise]

        private void SetSelectColumn_ItemOUWise()
        {
            //DataSet SQL_MyDataSet_Detail_Information_Item = new DataSet();
            //SQL_MyDataSet_Detail_Information_Item = Session["MM_MItem_Detail_DataSetOUWise"] as DataSet;
            //for (int i = 0; i < grdItemInformationOUWise.MasterTableView.Items.Count; i++)
            //{
            //    (grdItemInformationOUWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Item.Tables[0].Rows[i][pconst_grdItemInformationOUWise_ColIndex_Select]);
            //}
        }

        protected void grdItemInformationOUWise_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdItemInformationOUWise_ToggleSelectedState(object sender, EventArgs e)
        {
            //if ((sender as CheckBox).Checked)
            //{
            //    foreach (GridDataItem dataItem in grdItemInformationOUWise.MasterTableView.Items)
            //    {
            //        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
            //        dataItem.Selected = true;
            //    }
            //}
            //else
            //{
            //    foreach (GridDataItem dataItem in grdItemInformationOUWise.MasterTableView.Items)
            //    {
            //        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
            //        dataItem.Selected = false;
            //    }
            //}
        }
        protected void grdItemInformationOUWise_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["ItemInformation_Edit_Row"]) == true)
            //{
            //    for (int i = 0; i < grdItemInformationOUWise.Items.Count; i++)
            //    {
            //        grdItemInformationOUWise.Items[i].Edit = true;
            //    }
            //    grdItemInformationOUWise.Rebind();
            //    SetSelectColumn_ItemOUWise();
            //    ViewState["ItemInformation_Edit_Row"] = false;
            //}
        }

        #endregion

        #region Grid_Event [Scope Level]

        private void SetSelectColumn_ScopeLevelItem()
        {
            DataSet SQL_MyDataSet_Detail_Information_ScopeLevel = new DataSet();
            if (pnlOrganizationUnitScopeLevel.Visible)
            {
                SQL_MyDataSet_Detail_Information_ScopeLevel = Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet;
            }
            if (pnlWarehouseScopeLevel.Visible)
            {
                SQL_MyDataSet_Detail_Information_ScopeLevel = Session["LO_MOrganizationUnitSL_Detail_DataSet"] as DataSet;
            }
            if (pnlCompanyScopeLevel.Visible)
            {
                SQL_MyDataSet_Detail_Information_ScopeLevel = Session["FI_MCompany_Detail_DataSet"] as DataSet;
            }
            for (int i = 0; i < grdScopeLevelWise.MasterTableView.Items.Count; i++)
            {
                (grdScopeLevelWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_ScopeLevel.Tables[0].Rows[i][pconst_grdScopeLevelWise_Select]);
            }
        }

        protected void grdScopeLevelWise_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdScopeLevelWise_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdScopeLevelWise.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdScopeLevelWise.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdScopeLevelWise_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["ScopeLevel_Edit_Row"]) == true)
            //{
            //    for (int i = 0; i < grdScopeLevelWise.Items.Count; i++)
            //    {
            //        grdScopeLevelWise.Items[i].Edit = true;
            //    }
            //    grdScopeLevelWise.Rebind();
            //    SetSelectColumn_ScopeLevelItem();
            //    ViewState["ScopeLevel_Edit_Row"] = false;
            //}
        }

        #endregion

        #region Grid_Event [Company]

        private void SetSelectColumn_Company()
        {
            DataSet SQL_MyDataSet_Detail_Information_ScopeLevel = new DataSet();

            SQL_MyDataSet_Detail_Information_ScopeLevel = Session["FI_MCompany_Detail_DataSet"] as DataSet;

            for (int i = 0; i < grdCompany.MasterTableView.Items.Count; i++)
            {
                (grdCompany.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_ScopeLevel.Tables[0].Rows[i][pconst_grdCompany_Select]);
            }
        }

        protected void grdCompany_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdCompany_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdCompany.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdCompany.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdCompany_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["ScopeLevel_Edit_Row"]) == true)
            //{
            //    for (int i = 0; i < grdScopeLevelWise.Items.Count; i++)
            //    {
            //        grdScopeLevelWise.Items[i].Edit = true;
            //    }
            //    grdScopeLevelWise.Rebind();
            //    SetSelectColumn_ScopeLevelItem();
            //    ViewState["ScopeLevel_Edit_Row"] = false;
            //}
        }

        #endregion

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DateTime varStartDate, varEndDate;
            BL_Common.Form_Common_Method.Get_StartAndEndDate_New(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
            txtStartingDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varStartDate.ToShortDateString());
            txtEndingDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varEndDate.ToShortDateString());

            Set_Calendar_Property(txtStartingDate, varStartDate);
            Set_Calendar_Property(txtEndingDate, varEndDate);

            txtStartingDate.Enabled = false;
            txtEndingDate.Enabled = false;

            if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                txtStartingDate.Text = "";
                txtEndingDate.Text = "";

                Set_Calendar_Property(txtStartingDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEndingDate, objLogin_Information.ServerDate);

            }
        }

        protected void cmbCWDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Value_To_CW_DateTime_Controls();
        }

        #region SelectionType_SelectedIndexChanged

        //Removed//
        //protected void cmbSelectionTypeOrganizationUnit_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    SelectionTypeOrganizationUnitChange();
        //    if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //    }
        //    else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeOrganizationUnit);
        //    }
        //    else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnit);
        //    }
        //}
        //Removed//

        protected void cmbSelectionTypeScopeLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeScopeLevelChange();
            if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                if (pnlOrganizationUnitScopeLevel.Visible)
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeScopeLevel);

                if (pnlWarehouseScopeLevel.Visible)
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCodeScopeLevel);

                if (pnlCompanyScopeLevel.Visible)
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeScopeLevel);

            }
            else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeScopeLevel);
            }
            else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailScopeLevelWise);
            }
        }

        protected void cmbSelectionTypeCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeCompanyChange();
            if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeWithGrid);

            }
            else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeCompany);
            }
            else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailCompany);
            }
        }

        //Removed
        //protected void cmbSelectionTypeWarehouse_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    SelectionTypeWarehouseChange();
        //    if (Convert.ToByte(cmbSelectionTypeWarehouse.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
        //    }
        //    else if (Convert.ToByte(cmbSelectionTypeWarehouse.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeWarehouse);
        //    }
        //    else if (Convert.ToByte(cmbSelectionTypeWarehouse.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnit);
        //    }
        //}
        //Removed

        protected void SelectionTypeScopeLevelChange()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (pnlOrganizationUnitScopeLevel.Visible)
            {
                if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    hdfOrganizationUnitIDScopeLevel.Value = "";
                    txtOrganizationUnitCodeScopeLevel.Text = "";
                    txtOrganizationUnitScopeLevel.Text = "";
                    ViewState["OrganizationUnitSL"] = 0;
                }


                if (pnlGroupby.Visible)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbgroupby, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Groupby_Item_Party_OU_WH), objLogin_Information.LoginLanguageID, false);
                }
                //if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                //{
                Set_Grid_Value_From_DataSet_OrganziationUnit(grdScopeLevelWise, Convert.ToInt32(ViewState["OrganizationUnitSL"]), true);
                //}


            }
            else
            {
                hdfOrganizationUnitIDScopeLevel.Value = "";
                txtOrganizationUnitCodeScopeLevel.Text = "";
                txtOrganizationUnitScopeLevel.Text = "";

                ViewState["OrganizationUnitSL"] = 0;
                //if (!pnlWarehouseScopeLevel.Visible && !pnlCompanyScopeLevel.Visible)
                //{
                //if (!pnlCompanyScopeLevel.Visible)
                //{
                Set_Grid_Value_From_DataSet_OrganziationUnit(grdScopeLevelWise, Convert.ToInt32(ViewState["OrganizationUnitSL"]), true);
                //}
                //}

            }
            if (pnlWarehouseScopeLevel.Visible)
            {
                if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    hdfWarehouseIDScopeLevel.Value = "";
                    txtWarehouseCodeScopeLevel.Text = "";
                    txtWarehouseScopeLevel.Text = "";

                    ViewState["OrganizationUnitSL"] = 0;
                }

                if (pnlGroupby.Visible)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbgroupby, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Groupby_Item_Party_OU_WH), objLogin_Information.LoginLanguageID, false);
                }
                //if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                //{
                Set_Grid_Value_From_DataSet_Warehouse(grdScopeLevelWise, Convert.ToInt32(ViewState["OrganizationUnitSL"]), true);
                //}


            }
            else
            {
                hdfWarehouseIDScopeLevel.Value = "";
                txtWarehouseCodeScopeLevel.Text = "";
                txtWarehouseScopeLevel.Text = "";

                ViewState["OrganizationUnitSL"] = 0;
                //if (!pnlOrganizationUnitScopeLevel.Visible && !pnlCompanyScopeLevel.Visible)
                //{
                //if (!pnlCompanyScopeLevel.Visible)
                //{
                Set_Grid_Value_From_DataSet_Warehouse(grdScopeLevelWise, Convert.ToInt32(ViewState["OrganizationUnitSL"]), true);
                //}
                //}

            }
            if (pnlCompanyScopeLevel.Visible)
            {

                if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    hdfCompanyIDScopeLevel.Value = "";
                    txtCompanyCodeScopeLevel.Text = "";
                    txtCompanyScopeLevel.Text = "";
                    ViewState["CompanySL"] = 0;
                }

                if (pnlGroupby.Visible)
                {
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbgroupby, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Groupby), objLogin_Information.LoginLanguageID, false);
                }
                //if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                //{
                Set_Grid_Value_From_DataSet_Company(grdScopeLevelWise, Convert.ToInt32(ViewState["CompanySL"]), true);
                //}


            }
            else
            {
                hdfCompanyIDScopeLevel.Value = "";
                txtCompanyCodeScopeLevel.Text = "";
                txtCompanyScopeLevel.Text = "";

                ViewState["CompanySL"] = 0;

                //if (!pnlCompanyScopeLevel.Visible)
                //{
                Set_Grid_Value_From_DataSet_Company(grdScopeLevelWise, Convert.ToInt32(ViewState["CompanySL"]), true);

                //}

            }

            if (pnlScopeLevel_CMPY.Visible)
            {
                //hdfCompanyIDScopeLevelCMPY.Value = "";
                //txtCompanyCodeScopeLevelCMPY.Text = "";
                //txtCompanyScopeLevelCMPY.Text = "";

            }
            else
            {
                hdfCompanyIDScopeLevelCMPY.Value = "";
                txtCompanyCodeScopeLevelCMPY.Text = "";
                txtCompanyScopeLevelCMPY.Text = "";

            }
            if (pnlScopeLevel_OU.Visible)
            {
                //hdfOrganizationUnitIDScopeLevelOU.Value = "";
                //txtOrganizationUnitCodeScopeLevelOU.Text = "";
                //txtOrganizationUnitScopeLevelOU.Text = "";

            }
            else
            {
                hdfOrganizationUnitIDScopeLevelOU.Value = "";
                txtOrganizationUnitCodeScopeLevelOU.Text = "";
                txtOrganizationUnitScopeLevelOU.Text = "";
            }
            if (pnlScopeLevel_WH.Visible)
            {
                //hdfWarehouseIDScopeLevelWH.Value = "";
                //txtWarehouseCodeScopeLevelWH.Text = "";
                //txtWarehouseScopeLevelWH.Text = "";

            }
            else
            {
                hdfWarehouseIDScopeLevelWH.Value = "";
                txtWarehouseCodeScopeLevelWH.Text = "";
                txtWarehouseScopeLevelWH.Text = "";
            }
            Set_Control_SelectionTypeOrganizationUnitSL();
            Set_Control_SelectionTypeWarehouseSL();
            Set_Control_SelectionTypeCompanySL();
        }

        protected void SelectionTypeCompanyChange()
        {
            hdfCompanyIDWithGrid.Value = "";
            txtCompanyCodeWithGrid.Text = "";
            txtCompanyWithGrid.Text = "";

            Set_Grid_Value_From_DataSet_Company(grdCompany, 0, true);
            Set_Control_SelectionTypeCompany(false);
        }

        //Removed//
        //protected void SelectionTypeOrganizationUnitChange()
        //{
        //    hdfOrganizationUnitID.Value = "";
        //    txtOrganizationUnitCode.Text = "";
        //    txtOrganizationUnit.Text = "";

        //    ViewState["OrganizationUnit"] = 0;
        //    Set_Grid_Value_From_DataSet_OrganziationUnit(grdOrganizationUnitInformation, Convert.ToInt32(ViewState["OrganizationUnit"]), true);

        //    Set_Control_SelectionTypeOrganizationUnit();
        //}
        //Removed//

        //Removed
        //protected void SelectionTypeWarehouseChange()
        //{
        //    hdfWarehouse.Value = "";
        //    txtWarehouseCode.Text = "";
        //    txtWarehouseDiscription.Text = "";

        //    ViewState["OrganizationUnit"] = 0;
        //    Set_Grid_Value_From_DataSet_OrganziationUnit(grdOrganizationUnitInformation, Convert.ToInt32(ViewState["OrganizationUnit"]), true);

        //    Set_Control_SelectionTypeWarehouse();
        //}
        //Removed

        protected void Set_Control_SelectionTypeWarehouseSL()
        {
            //Below Code is moved in Set_Control_SelectionTypeOrganizationUnitSL()
            //if (pnlWarehouseScopeLevel.Visible == true)
            //{
            //    if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            //    {
            //        lblWarehouseScopeLevel.Font.Bold = true;
            //        rqfvWareHouseSL.Enabled = true;
            //        txtWarehouseCodeScopeLevel.ReadOnly = false;
            //        imgbtnWarehouseScopeLevel.Enabled = true;
            //        grdScopeLevelWise.Enabled = false;
            //        btnGetDetailScopeLevelWise.Enabled = false;
            //    }
            //    else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            //    {
            //        lblWarehouseScopeLevel.Font.Bold = false;
            //        rqfvWareHouseSL.Enabled = false;
            //        txtWarehouseCodeScopeLevel.ReadOnly = true;
            //        imgbtnWarehouseScopeLevel.Enabled = false;
            //        grdScopeLevelWise.Enabled = false;
            //        btnGetDetailScopeLevelWise.Enabled = false;
            //    }
            //    else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            //    {
            //        lblWarehouseScopeLevel.Font.Bold = false;
            //        rqfvWareHouseSL.Enabled = false;
            //        txtWarehouseCodeScopeLevel.ReadOnly = true;
            //        imgbtnWarehouseScopeLevel.Enabled = false;
            //        grdScopeLevelWise.Enabled = true;
            //        btnGetDetailScopeLevelWise.Enabled = true;
            //    }
            //}
            //else
            //{
            //    lblWarehouseScopeLevel.Font.Bold = false;
            //    rqfvWareHouseSL.Enabled = false;
            //    txtWarehouseCodeScopeLevel.ReadOnly = false;
            //    imgbtnWarehouseScopeLevel.Enabled = false;
            //    grdScopeLevelWise.Enabled = false;
            //    btnGetDetailScopeLevelWise.Enabled = false;
            //}
        }
        protected void Set_Control_SelectionTypeOrganizationUnitSL()
        {
            if (pnlOrganizationUnitScopeLevel.Visible || pnlWarehouseScopeLevel.Visible || pnlCompanyScopeLevel.Visible)
            {
                if (pnlOrganizationUnitScopeLevel.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                    {
                        lblOrganizationUnitScopeLevel.Font.Bold = true;
                        rqfvOrganizationUnitSL.Enabled = true;
                        txtOrganizationUnitCodeScopeLevel.ReadOnly = false;
                        imgbtnOrganizationUnitScopeLevel.Enabled = true;
                        grdScopeLevelWise.Enabled = false;
                        btnGetDetailScopeLevelWise.Enabled = false;
                    }
                    else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                    {
                        lblOrganizationUnitScopeLevel.Font.Bold = false;
                        rqfvOrganizationUnitSL.Enabled = false;
                        txtOrganizationUnitCodeScopeLevel.ReadOnly = true;
                        imgbtnOrganizationUnitScopeLevel.Enabled = false;
                        grdScopeLevelWise.Enabled = false;
                        btnGetDetailScopeLevelWise.Enabled = false;
                    }
                    else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        lblOrganizationUnitScopeLevel.Font.Bold = false;
                        rqfvOrganizationUnitSL.Enabled = false;
                        txtOrganizationUnitCodeScopeLevel.ReadOnly = true;
                        imgbtnOrganizationUnitScopeLevel.Enabled = false;
                        grdScopeLevelWise.Enabled = true;
                        btnGetDetailScopeLevelWise.Enabled = true;
                    }
                }
                else
                {
                    lblOrganizationUnitScopeLevel.Font.Bold = false;
                    rqfvOrganizationUnitSL.Enabled = false;
                    txtOrganizationUnitCodeScopeLevel.ReadOnly = false;
                    imgbtnOrganizationUnitScopeLevel.Enabled = false;
                }

                if (pnlWarehouseScopeLevel.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                    {
                        lblWarehouseScopeLevel.Font.Bold = true;
                        rqfvWareHouseSL.Enabled = true;
                        txtWarehouseCodeScopeLevel.ReadOnly = false;
                        imgbtnWarehouseScopeLevel.Enabled = true;
                        grdScopeLevelWise.Enabled = false;
                        btnGetDetailScopeLevelWise.Enabled = false;
                    }
                    else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                    {
                        lblWarehouseScopeLevel.Font.Bold = false;
                        rqfvWareHouseSL.Enabled = false;
                        txtWarehouseCodeScopeLevel.ReadOnly = true;
                        imgbtnWarehouseScopeLevel.Enabled = false;
                        grdScopeLevelWise.Enabled = false;
                        btnGetDetailScopeLevelWise.Enabled = false;
                    }
                    else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        lblWarehouseScopeLevel.Font.Bold = false;
                        rqfvWareHouseSL.Enabled = false;
                        txtWarehouseCodeScopeLevel.ReadOnly = true;
                        imgbtnWarehouseScopeLevel.Enabled = false;
                        grdScopeLevelWise.Enabled = true;
                        btnGetDetailScopeLevelWise.Enabled = true;
                    }
                }
                else
                {
                    lblWarehouseScopeLevel.Font.Bold = false;
                    rqfvWareHouseSL.Enabled = false;
                    txtWarehouseCodeScopeLevel.ReadOnly = false;
                    imgbtnWarehouseScopeLevel.Enabled = false;
                }
                if (pnlCompanyScopeLevel.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                    {
                        lblCompanyScopeLevel.Font.Bold = true;
                        rqfvCompanySL.Enabled = true;
                        txtCompanyCodeScopeLevel.ReadOnly = false;
                        imgbtnCompanyScopeLevel.Enabled = true;
                        grdScopeLevelWise.Enabled = false;
                        btnGetDetailScopeLevelWise.Enabled = false;
                    }
                    else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                    {
                        lblCompanyScopeLevel.Font.Bold = false;
                        rqfvCompanySL.Enabled = false;
                        txtCompanyCodeScopeLevel.ReadOnly = true;
                        imgbtnCompanyScopeLevel.Enabled = false;
                        grdScopeLevelWise.Enabled = false;
                        btnGetDetailScopeLevelWise.Enabled = false;
                    }
                    else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        lblCompanyScopeLevel.Font.Bold = false;
                        rqfvCompanySL.Enabled = false;
                        txtCompanyCodeScopeLevel.ReadOnly = true;
                        imgbtnCompanyScopeLevel.Enabled = false;
                        grdScopeLevelWise.Enabled = true;
                        btnGetDetailScopeLevelWise.Enabled = true;
                    }
                }
                else
                {
                    lblCompanyScopeLevel.Font.Bold = false;
                    rqfvCompanySL.Enabled = false;
                    txtCompanyCodeScopeLevel.ReadOnly = false;
                    imgbtnCompanyScopeLevel.Enabled = false;

                }
            }
            else
            {
                lblOrganizationUnitScopeLevel.Font.Bold = false;
                rqfvOrganizationUnitSL.Enabled = false;
                txtOrganizationUnitCodeScopeLevel.ReadOnly = false;
                imgbtnOrganizationUnitScopeLevel.Enabled = false;

                lblCompanyScopeLevel.Font.Bold = false;
                rqfvCompanySL.Enabled = false;
                txtCompanyCodeScopeLevel.ReadOnly = false;
                imgbtnCompanyScopeLevel.Enabled = false;

                lblWarehouseScopeLevel.Font.Bold = false;
                rqfvWareHouseSL.Enabled = false;
                txtWarehouseCodeScopeLevel.ReadOnly = false;
                imgbtnWarehouseScopeLevel.Enabled = false;

                grdScopeLevelWise.Enabled = false;
                btnGetDetailScopeLevelWise.Enabled = false;
            }
        }
        protected void Set_Control_SelectionTypeCompanySL()
        {
            //Below Code is moved in Set_Control_SelectionTypeOrganizationUnitSL()
            //if (pnlCompanyScopeLevel.Visible == true)
            //{
            //    if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            //    {
            //        lblCompanyScopeLevel.Font.Bold = true;
            //        rqfvCompanySL.Enabled = true;
            //        txtCompanyCodeScopeLevel.ReadOnly = false;
            //        imgbtnCompanyScopeLevel.Enabled = true;
            //        grdScopeLevelWise.Enabled = false;
            //        btnGetDetailScopeLevelWise.Enabled = false;
            //    }
            //    else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            //    {
            //        lblCompanyScopeLevel.Font.Bold = false;
            //        rqfvCompanySL.Enabled = false;
            //        txtCompanyCodeScopeLevel.ReadOnly = true;
            //        imgbtnCompanyScopeLevel.Enabled = false;
            //        grdScopeLevelWise.Enabled = false;
            //        btnGetDetailScopeLevelWise.Enabled = false;
            //    }
            //    else if (Convert.ToByte(cmbSelectionTypeScopeLevel.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            //    {
            //        lblCompanyScopeLevel.Font.Bold = false;
            //        rqfvCompanySL.Enabled = false;
            //        txtCompanyCodeScopeLevel.ReadOnly = true;
            //        imgbtnCompanyScopeLevel.Enabled = false;
            //        grdScopeLevelWise.Enabled = true;
            //        btnGetDetailScopeLevelWise.Enabled = true;
            //    }
            //}
            //else
            //{
            //    lblCompanyScopeLevel.Font.Bold = false;
            //    rqfvCompanySL.Enabled = false;
            //    txtCompanyCodeScopeLevel.ReadOnly = false;
            //    imgbtnCompanyScopeLevel.Enabled = false;
            //    grdScopeLevelWise.Enabled = false;
            //    btnGetDetailScopeLevelWise.Enabled = false;
            //}
        }

        protected void Set_Control_SelectionTypeCompany(bool varForSettingDefaultValue)
        {
            if (pnlCompanyWithGrid.Visible == true)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                if (Convert.ToByte(cmbSelectionTypeCompany.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblCompanyWithGrid.Font.Bold = true;
                    rqfvCompanyWithGrid.Enabled = true;
                    txtCompanyCodeWithGrid.ReadOnly = false;
                    imgbtnCompanyWithGrid.Enabled = true;
                    grdCompany.Enabled = false;
                    btnGetDetailCompany.Enabled = false;

                    if (varForSettingDefaultValue)
                    {
                        hdfCompanyIDWithGrid.Value = objLogin_Information.LoginCompanyID.ToString();
                        txtCompanyCodeWithGrid.Text = objLogin_Information.LoginCompanyCode.ToString();
                        txtCompanyWithGrid.Text = objLogin_Information.LoginCompany.ToString();
                    }

                }
                else if (Convert.ToByte(cmbSelectionTypeCompany.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblCompanyWithGrid.Font.Bold = false;
                    rqfvCompanyWithGrid.Enabled = false;
                    txtCompanyCodeWithGrid.ReadOnly = true;
                    imgbtnCompanyWithGrid.Enabled = false;
                    grdCompany.Enabled = false;
                    btnGetDetailCompany.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeCompany.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblCompanyWithGrid.Font.Bold = false;
                    rqfvCompanyWithGrid.Enabled = false;
                    txtCompanyCodeWithGrid.ReadOnly = true;
                    imgbtnCompanyWithGrid.Enabled = false;
                    grdCompany.Enabled = true;
                    btnGetDetailCompany.Enabled = true;
                }
            }
            else
            {
                lblCompanyWithGrid.Font.Bold = false;
                rqfvCompanyWithGrid.Enabled = false;
                txtCompanyCodeWithGrid.ReadOnly = false;
                imgbtnCompanyWithGrid.Enabled = false;
                grdCompany.Enabled = false;
                btnGetDetailCompany.Enabled = false;
            }
        }

        //Removed
        //protected void Set_Control_SelectionTypeWarehouse()
        //{
        //    if (Pnlwarehouse.Visible == true)
        //    {
        //        if (Convert.ToByte(cmbSelectionTypeWarehouse.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
        //        {
        //            lblWarehouseDescriptionCap.Font.Bold = true;
        //            rqfWarehouse.Enabled = true;
        //            txtWarehouseCode.ReadOnly = false;
        //            imgbtnWarehouseCode.Enabled = true;
        //            grdOrganizationUnitInformation.Enabled = false;
        //            btnGetDetailOrganizationUnit.Enabled = false;
        //        }
        //        else if (Convert.ToByte(cmbSelectionTypeWarehouse.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
        //        {
        //            lblWarehouseDescriptionCap.Font.Bold = false;
        //            rqfWarehouse.Enabled = false;
        //            txtWarehouseCode.ReadOnly = true;
        //            imgbtnWarehouseCode.Enabled = false;
        //            grdOrganizationUnitInformation.Enabled = false;
        //            btnGetDetailOrganizationUnit.Enabled = false;
        //        }
        //        else if (Convert.ToByte(cmbSelectionTypeWarehouse.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
        //        {
        //            lblWarehouseDescriptionCap.Font.Bold = false;
        //            rqfWarehouse.Enabled = false;
        //            txtWarehouseCode.ReadOnly = true;
        //            imgbtnWarehouseCode.Enabled = false;
        //            grdOrganizationUnitInformation.Enabled = true;
        //            btnGetDetailOrganizationUnit.Enabled = true;
        //        }
        //    }
        //    else
        //    {
        //        lblWarehouseDescriptionCap.Font.Bold = false;
        //        rqfWarehouse.Enabled = false;
        //        txtWarehouseCode.ReadOnly = false;
        //        imgbtnWarehouseCode.Enabled = true;
        //        grdOrganizationUnitInformation.Enabled = true;
        //    }
        //}
        //Removed

        protected void Set_Control_For_CmbScopeLevel()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock) || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Transaction) || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value) || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_CurrentStockWeight) || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Movement_Register) || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Issue) || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Receipt))
            {
                if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                {
                    pnlCompanyInformationWithoutCheckBox.Visible = true;
                    pnlScopeLevelWiseInformation.Visible = true;
                    pnlScopeLevelWiseInformationGrid.Visible = true;
                    pnlWarehouseScopeLevel.Visible = true;
                    pnlOrganizationUnitScopeLevel.Visible = false;
                    pnlCompanyScopeLevel.Visible = false;
                    pnlItemInformation.Visible = false;
                    //if (objLogin_Information.LoginWarehouseID != 0)
                    //{
                    //    hdfWarehouseIDScopeLevel.Value = objLogin_Information.LoginWarehouseID.ToString();
                    //    txtWarehouseCodeScopeLevel.Text = objLogin_Information.LoginWarehouseCode.ToString(); ;
                    //    txtWarehouseScopeLevel.Text = objLogin_Information.LoginWarehouse.ToString();
                    //}
                    cmbSelectionTypeScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    //if (pnlGroupby.Visible)
                    //{
                    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbgroupby, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Groupby_Item_Party_OU_WH), objLogin_Information.LoginLanguageID, false);
                    //}
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeWithoutChk);

                }

                if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    pnlCompanyInformationWithoutCheckBox.Visible = false;
                    pnlScopeLevelWiseInformation.Visible = true;
                    pnlScopeLevelWiseInformationGrid.Visible = true;
                    pnlWarehouseScopeLevel.Visible = false;
                    pnlOrganizationUnitScopeLevel.Visible = true;
                    pnlCompanyScopeLevel.Visible = false;
                    pnlItemInformation.Visible = false;
                    if (objLogin_Information.LoginOrganizationUnitID != 0)
                    {
                        hdfOrganizationUnitIDScopeLevel.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                        txtOrganizationUnitCodeScopeLevel.Text = objLogin_Information.LoginOrganizationUnitCode.ToString();
                        txtOrganizationUnitScopeLevel.Text = objLogin_Information.LoginOrganizationUnit.ToString();
                    }
                    cmbSelectionTypeScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    //if (pnlGroupby.Visible)
                    //{
                    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbgroupby, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Groupby_Item_Party_OU_WH), objLogin_Information.LoginLanguageID, false);
                    //}
                    if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_CurrentStockWeight))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUOMCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeScopeLevelWise);
                    }

                }


                if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {

                    pnlCompanyInformationWithoutCheckBox.Visible = false;
                    pnlScopeLevelWiseInformation.Visible = true;
                    pnlScopeLevelWiseInformationGrid.Visible = true;
                    pnlWarehouseScopeLevel.Visible = false;
                    pnlOrganizationUnitScopeLevel.Visible = false;
                    pnlCompanyScopeLevel.Visible = true;
                    pnlItemInformation.Visible = false;
                    if (objLogin_Information.LoginCompanyID != 0)
                    {
                        txtCompanyCodeScopeLevel.Text = objLogin_Information.LoginCompanyCode.ToString();
                        txtCompanyScopeLevel.Text = objLogin_Information.LoginCompany.ToString();
                        hdfCompanyIDScopeLevel.Value = objLogin_Information.LoginCompanyID.ToString();
                    }
                    //if (pnlGroupby.Visible)
                    //{
                    //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbgroupby, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Groupby), objLogin_Information.LoginLanguageID, false);
                    //}
                    cmbSelectionTypeScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_CurrentStockWeight))
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUOMCode);
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeScopeLevelWise);
                    }

                }
                if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    pnlCompanyInformationWithoutCheckBox.Visible = false;
                    pnlScopeLevelWiseInformation.Visible = false;
                    pnlScopeLevelWiseInformationGrid.Visible = false;
                    pnlWarehouseScopeLevel.Visible = false;
                    pnlOrganizationUnitScopeLevel.Visible = false;
                    pnlCompanyScopeLevel.Visible = false;
                    pnlItemInformation.Visible = true;
                    cmbSelectionTypeScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    cmbSelectionTypeItemWiseSL.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);

                }
                SelectionTypeScopeLevelChange();
                SelectionTypeItemChangeSL(null);
                SelectionTypeItemChange();
            }
            if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Inventory_difference))
            {
                if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    pnlScopeLevel_CMPY.Visible = true;
                    pnlScopeLevel_OU.Visible = false;
                    pnlScopeLevel_WH.Visible = false;
                    if (objLogin_Information.LoginCompanyID != 0)
                    {
                        hdfCompanyIDScopeLevelCMPY.Value = objLogin_Information.LoginCompanyID.ToString();
                        txtCompanyScopeLevelCMPY.Text = objLogin_Information.LoginCompany.ToString();
                        txtCompanyCodeScopeLevelCMPY.Text = objLogin_Information.LoginCompanyCode.ToString();
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeScopeLevelCMPY);
                }
                if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    pnlScopeLevel_CMPY.Visible = false;
                    pnlScopeLevel_OU.Visible = true;
                    pnlScopeLevel_WH.Visible = false;
                    if (objLogin_Information.LoginOrganizationUnitID != 0)
                    {
                        hdfOrganizationUnitIDScopeLevelOU.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                        txtOrganizationUnitCodeScopeLevelOU.Text = objLogin_Information.LoginOrganizationUnitCode.ToString();
                        txtOrganizationUnitScopeLevelOU.Text = objLogin_Information.LoginOrganizationUnit.ToString();
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeScopeLevelOU);
                }
                if (Convert.ToInt16(cmbScopeLevel.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse))
                {
                    pnlScopeLevel_CMPY.Visible = false;
                    pnlScopeLevel_OU.Visible = false;
                    pnlScopeLevel_WH.Visible = true;
                    //if (objLogin_Information.LoginWarehouseID != 0)
                    //{
                    //    hdfWarehouseIDScopeLevelWH.Value = objLogin_Information.LoginWarehouseID.ToString();
                    //    txtWarehouseCodeScopeLevelWH.Text = objLogin_Information.LoginWarehouseCode.ToString();
                    //    txtWarehouseScopeLevelWH.Text = objLogin_Information.LoginWarehouse.ToString();
                    //}

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCodeScopeLevelWH);
                }
                SelectionTypeScopeLevelChange();
                SelectionTypeItemChange();
            }
        }

        //Removed//
        //protected void Set_Control_SelectionTypeOrganizationUnit()
        //{
        //    if (pnlOrganizationUnitInformation.Visible == true)
        //    {
        //        if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
        //        {
        //            lblOrganizationUnit.Font.Bold = true;
        //            rqfvOrganizationUnit.Enabled = true;
        //            txtOrganizationUnitCode.ReadOnly = false;
        //            imgbtnOrganizationUnit.Enabled = true;
        //            grdOrganizationUnitInformation.Enabled = false;
        //            btnGetDetailOrganizationUnit.Enabled = false;
        //        }
        //        else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
        //        {
        //            lblOrganizationUnit.Font.Bold = false;
        //            rqfvOrganizationUnit.Enabled = false;
        //            txtOrganizationUnitCode.ReadOnly = true;
        //            imgbtnOrganizationUnit.Enabled = false;
        //            grdOrganizationUnitInformation.Enabled = false;
        //            btnGetDetailOrganizationUnit.Enabled = false;
        //        }
        //        else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
        //        {
        //            lblOrganizationUnit.Font.Bold = false;
        //            rqfvOrganizationUnit.Enabled = false;
        //            txtOrganizationUnitCode.ReadOnly = true;
        //            imgbtnOrganizationUnit.Enabled = false;
        //            grdOrganizationUnitInformation.Enabled = true;
        //            btnGetDetailOrganizationUnit.Enabled = true;
        //        }
        //    }
        //    else
        //    {
        //        lblOrganizationUnit.Font.Bold = false;
        //        rqfvOrganizationUnit.Enabled = false;
        //        txtOrganizationUnitCode.ReadOnly = false;
        //        imgbtnOrganizationUnit.Enabled = true;
        //        grdOrganizationUnitInformation.Enabled = true;
        //    }
        //}
        //Removed//

        //Removed
        //protected void ChkConsiderOUinformation_CheckedChanged(object sender, EventArgs e)
        //{
        //    ConsiderOUinformation_change();
        //}
        //protected void ConsiderOUinformation_change()
        //{
        //    if (ChkConsiderOUinformation.Checked)
        //    {
        //        imgbtnOrganizationUnit.Enabled = true;
        //        lblOrganizationUnit.Enabled = true;
        //        lblOrganizationUnit.Font.Bold = true;
        //        txtOrganizationUnitCode.Enabled = true;


        //        lblSelectionTypeOrganizationUnit.Enabled = true;
        //        cmbSelectionTypeOrganizationUnit.Enabled = true;
        //        cmbSelectionTypeOrganizationUnit.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);

        //        grdOrganizationUnitInformation.Enabled = true;

        //        btnGetDetailOrganizationUnit.Enabled = true;
        //        pnlOrganizationUnitInformation.Enabled = true;
        //        rqfvOrganizationUnit.Enabled = true;
        //        Set_Control_SelectionTypeOrganizationUnit();
        //    }
        //    else
        //    {
        //        imgbtnOrganizationUnit.Enabled = false;
        //        lblOrganizationUnit.Enabled = false;
        //        lblOrganizationUnit.Font.Bold = false;

        //        txtOrganizationUnitCode.Enabled = false;
        //        txtOrganizationUnitCode.Text = "";
        //        txtOrganizationUnit.Text = "";
        //        hdfOrganizationUnitID.Value = "";

        //        lblSelectionTypeOrganizationUnit.Enabled = false;
        //        cmbSelectionTypeOrganizationUnit.Enabled = false;
        //        cmbSelectionTypeOrganizationUnit.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
        //        grdOrganizationUnitInformation.Enabled = false;


        //        btnGetDetailOrganizationUnit.Enabled = false;
        //        pnlOrganizationUnitInformation.Enabled = false;
        //        rqfvOrganizationUnit.Enabled = false;
        //        Set_Grid_Value_From_DataSet_OrganziationUnit(grdOrganizationUnitInformation, 0, true);

        //    }

        //}
        //Removed

        //Removed
        //protected void cmbSelectionTypeItemGroupIGWise_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    SelectionTypeItemGroupIGWiseChange();
        //    if (Convert.ToByte(cmbSelectionTypeItemGroupIGWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeIGWise);
        //    }
        //    else if (Convert.ToByte(cmbSelectionTypeItemGroupIGWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeItemGroupIGWise);
        //    }
        //    else if (Convert.ToByte(cmbSelectionTypeItemGroupIGWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItemGroupIGWise);
        //    }
        //}
        //Removed

        //Removed
        //protected void SelectionTypeItemGroupIGWiseChange()
        //{
        //    hdfItemGroupIDIGWise.Value = "";
        //    txtItemGroupCodeIGWise.Text = "";
        //    txtItemGroupIGWise.Text = "";

        //    Set_Grid_Value_From_DataSet_ItemGroupIGWise(true);

        //    Set_Control_SelectionTypeItemGroupIGWise();
        //}
        //Removed

        //Removed
        //protected void Set_Control_SelectionTypeItemGroupIGWise()
        //{
        //    if (pnlItemGroupInformation.Visible == true)
        //    {
        //        if (Convert.ToByte(cmbSelectionTypeItemGroupIGWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
        //        {
        //            lblItemGroupIGWise.Font.Bold = true;
        //            rqfvItemGroupIGWise.Enabled = true;
        //            txtItemGroupCodeIGWise.ReadOnly = false;
        //            imgbtnItemGroupIGWise.Enabled = true;
        //            grdItemGroupInformationIGWise.Enabled = false;
        //            btnGetDetailItemGroupIGWise.Enabled = false;
        //        }
        //        else if (Convert.ToByte(cmbSelectionTypeItemGroupIGWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
        //        {
        //            lblItemGroupIGWise.Font.Bold = false;
        //            rqfvItemGroupIGWise.Enabled = false;
        //            txtItemGroupCodeIGWise.ReadOnly = true;
        //            imgbtnItemGroupIGWise.Enabled = false;
        //            grdItemGroupInformationIGWise.Enabled = false;
        //            btnGetDetailItemGroupIGWise.Enabled = false;
        //        }
        //        else if (Convert.ToByte(cmbSelectionTypeItemGroupIGWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
        //        {
        //            lblItemGroupIGWise.Font.Bold = false;
        //            rqfvItemGroupIGWise.Enabled = false;
        //            txtItemGroupCodeIGWise.ReadOnly = true;
        //            imgbtnItemGroupIGWise.Enabled = false;
        //            grdItemGroupInformationIGWise.Enabled = true;
        //            btnGetDetailItemGroupIGWise.Enabled = true;
        //        }
        //    }
        //    else
        //    {
        //        lblItemGroupIGWise.Font.Bold = false;
        //        rqfvItemGroupIGWise.Enabled = false;
        //        txtItemGroupCodeIGWise.ReadOnly = false;
        //        imgbtnItemGroupIGWise.Enabled = true;
        //        grdItemGroupInformationIGWise.Enabled = true;
        //        btnGetDetailItemGroupIGWise.Enabled = true;
        //    }
        //}
        //Removed

        //Removed
        //protected void cmbSelectionTypeItemCategoryICWise_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    SelectionTypeItemCategoryICWiseChange();
        //    if (Convert.ToByte(cmbSelectionTypeItemCategoryICWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeICWise);
        //    }
        //    else if (Convert.ToByte(cmbSelectionTypeItemCategoryICWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeItemCategoryICWise);
        //    }
        //    else if (Convert.ToByte(cmbSelectionTypeItemCategoryICWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItemCategoryICWise);
        //    }
        //}

        //protected void SelectionTypeItemCategoryICWiseChange()
        //{
        //    hdfItemCategoryIDICWise.Value = "";
        //    txtItemCategoryCodeICWise.Text = "";
        //    txtItemCategoryICWise.Text = "";

        //    Set_Grid_Value_From_DataSet_ItemCategoryICWise(true);

        //    Set_Control_SelectionTypeItemCategoryICWise();
        //}

        //protected void Set_Control_SelectionTypeItemCategoryICWise()
        //{
        //    if (pnlItemCategoryInformation.Visible == true)
        //    {
        //        if (Convert.ToByte(cmbSelectionTypeItemCategoryICWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
        //        {
        //            lblItemCategoryICWise.Font.Bold = true;
        //            rqfvItemCategoryICWise.Enabled = true;
        //            txtItemCategoryCodeICWise.ReadOnly = false;
        //            imgbtnItemCategoryICWise.Enabled = true;
        //            grdItemCategoryInformationICWise.Enabled = false;
        //            btnGetDetailItemCategoryICWise.Enabled = false;
        //        }
        //        else if (Convert.ToByte(cmbSelectionTypeItemCategoryICWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
        //        {
        //            lblItemCategoryICWise.Font.Bold = false;
        //            rqfvItemCategoryICWise.Enabled = false;
        //            txtItemCategoryCodeICWise.ReadOnly = true;
        //            imgbtnItemCategoryICWise.Enabled = false;
        //            grdItemCategoryInformationICWise.Enabled = false;
        //            btnGetDetailItemCategoryICWise.Enabled = false;
        //        }
        //        else if (Convert.ToByte(cmbSelectionTypeItemCategoryICWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
        //        {
        //            lblItemCategoryICWise.Font.Bold = false;
        //            rqfvItemCategoryICWise.Enabled = false;
        //            txtItemCategoryCodeICWise.ReadOnly = true;
        //            imgbtnItemCategoryICWise.Enabled = false;
        //            grdItemCategoryInformationICWise.Enabled = true;
        //            btnGetDetailItemCategoryICWise.Enabled = true;
        //        }
        //    }
        //    else
        //    {
        //        lblItemCategoryICWise.Font.Bold = false;
        //        rqfvItemCategoryICWise.Enabled = false;
        //        txtItemCategoryCodeICWise.ReadOnly = false;
        //        imgbtnItemCategoryICWise.Enabled = true;
        //        grdItemCategoryInformationICWise.Enabled = true;
        //        btnGetDetailItemCategoryICWise.Enabled = true;
        //    }
        //}
        //Removed

        protected void cmbSelectionTypeItemWiseSL_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeItemChangeSL(cmbSelectionTypeItemWiseSL);
            if (Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeScopeLevelWise);
            }
            else if (Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeItemWiseSL);
            }
            else if (Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItemScopeLevelWise);
            }
        }

        protected void SelectionTypeItemChangeSL(object sender)
        {
            if ((pnlOrganizationUnitScopeLevel.Visible || pnlWarehouseScopeLevel.Visible || pnlCompanyScopeLevel.Visible))
            {
                if (sender == cmbSelectionTypeItemWiseSL)
                {
                    hdfItemIDScopeLevelWise.Value = "";
                    txtItemCodeScopeLevelWise.Text = "";
                    txtItemScopeLevelWise.Text = "";

                    ViewState["ItemCategorySL"] = 0;
                    ViewState["ItemGroupSL"] = 0;
                    ViewState["ItemTypeSL"] = 0;
                    Set_Grid_Value_From_DataSet_Item(grdItemInformationScopeLevelWise, Convert.ToInt32(ViewState["ItemCategorySL"]), Convert.ToInt32(ViewState["ItemGroupSL"]), Convert.ToInt32(ViewState["ItemTypeSL"]), true);
                }

                if (pnlScopeLevel.Visible == false)
                {
                    hdfItemTypeIDScopeLevelWise.Value = "";
                    txtItemTypeCodeScopeLevelWise.Text = "";
                    txtItemTypeScopeLevelWise.Text = "";

                    hdfItemCategoryIDScopeLevelWise.Value = "";
                    txtItemCategoryCodeScopeLevelWise.Text = "";
                    txtItemCategoryScopeLevelWise.Text = "";

                    hdfItemGroupIDScopeLevelWise.Value = "";
                    txtItemGroupCodeScopeLevelWise.Text = "";
                    txtItemGroupScopeLevelWise.Text = "";
                }
            }
            else
            {
                hdfItemTypeIDScopeLevelWise.Value = "";
                txtItemTypeCodeScopeLevelWise.Text = "";
                txtItemTypeScopeLevelWise.Text = "";

                hdfItemCategoryIDScopeLevelWise.Value = "";
                txtItemCategoryCodeScopeLevelWise.Text = "";
                txtItemCategoryScopeLevelWise.Text = "";

                hdfItemGroupIDScopeLevelWise.Value = "";
                txtItemGroupCodeScopeLevelWise.Text = "";
                txtItemGroupScopeLevelWise.Text = "";

                hdfItemIDScopeLevelWise.Value = "";
                txtItemCodeScopeLevelWise.Text = "";
                txtItemScopeLevelWise.Text = "";

                ViewState["ItemCategorySL"] = 0;
                ViewState["ItemGroupSL"] = 0;
                ViewState["ItemTypeSL"] = 0;
                Set_Grid_Value_From_DataSet_Item(grdItemInformationScopeLevelWise, Convert.ToInt32(ViewState["ItemCategorySL"]), Convert.ToInt32(ViewState["ItemGroupSL"]), Convert.ToInt32(ViewState["ItemTypeSL"]), true);
            }
            Set_Control_SelectionTypeItemSL();
        }

        protected void Set_Control_SelectionTypeItemSL()
        {
            if (pnlScopeLevelWiseInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblItemScopeLevelWise.Font.Bold = true;
                    rqfvItemSL.Enabled = true;
                    txtItemCodeScopeLevelWise.ReadOnly = false;
                    imgbtnItemScopeLevelWise.Enabled = true;
                    grdItemInformationScopeLevelWise.Enabled = false;
                    btnGetDetailItemScopeLevelWise.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblItemScopeLevelWise.Font.Bold = false;
                    rqfvItemSL.Enabled = false;
                    txtItemCodeScopeLevelWise.ReadOnly = true;
                    imgbtnItemScopeLevelWise.Enabled = false;
                    grdItemInformationScopeLevelWise.Enabled = false;
                    btnGetDetailItemScopeLevelWise.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeItemWiseSL.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblItemScopeLevelWise.Font.Bold = false;
                    rqfvItemSL.Enabled = false;
                    txtItemCodeScopeLevelWise.ReadOnly = true;
                    imgbtnItemScopeLevelWise.Enabled = false;
                    grdItemInformationScopeLevelWise.Enabled = true;
                    btnGetDetailItemScopeLevelWise.Enabled = true;
                }
            }
            else
            {
                lblItemScopeLevelWise.Font.Bold = false;
                rqfvItemSL.Enabled = false;
                txtItemCodeScopeLevelWise.ReadOnly = false;
                imgbtnItemScopeLevelWise.Enabled = false;
                grdItemInformationScopeLevelWise.Enabled = false;
                btnGetDetailItemScopeLevelWise.Enabled = false;
            }
        }

        protected void cmbSelectionTypeItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeItemChange();
            if (Convert.ToByte(cmbSelectionTypeItem.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
            else if (Convert.ToByte(cmbSelectionTypeItem.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeItem);
            }
            else if (Convert.ToByte(cmbSelectionTypeItem.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItem);
            }
        }

        protected void SelectionTypeItemChange()
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            ViewState["ItemCategory"] = 0;
            ViewState["ItemGroup"] = 0;
            ViewState["ItemType"] = 0;
            Set_Grid_Value_From_DataSet_Item(grdItemInformation, Convert.ToInt32(ViewState["ItemCategory"]), Convert.ToInt32(ViewState["ItemGroup"]), Convert.ToInt32(ViewState["ItemType"]), true);

            Set_Control_SelectionTypeItem();
        }

        protected void Set_Control_SelectionTypeItem()
        {
            if (pnlItemInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeItem.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblItem.Font.Bold = true;
                    rqfvItem.Enabled = true;
                    txtItemCode.ReadOnly = false;
                    imgbtnItem.Enabled = true;
                    grdItemInformation.Enabled = false;
                    btnGetDetailItem.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeItem.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblItem.Font.Bold = false;
                    rqfvItem.Enabled = false;
                    txtItemCode.ReadOnly = true;
                    imgbtnItem.Enabled = false;
                    grdItemInformation.Enabled = false;
                    btnGetDetailItem.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeItem.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblItem.Font.Bold = false;
                    rqfvItem.Enabled = false;
                    txtItemCode.ReadOnly = true;
                    imgbtnItem.Enabled = false;
                    grdItemInformation.Enabled = true;
                    btnGetDetailItem.Enabled = true;
                }
            }
            else
            {
                lblItem.Font.Bold = false;
                rqfvItem.Enabled = false;
                txtItemCode.ReadOnly = false;
                imgbtnItem.Enabled = false;
                grdItemInformation.Enabled = false;
                btnGetDetailItem.Enabled = false;
            }
        }

        #endregion

        #region Report_SelectedIndexChanged
        protected void cmbmovement_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbmovement.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_ItemMovementtype.Inward))
            {
                Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Inward), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), false);
            }
            else if (Convert.ToByte(cmbmovement.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_ItemMovementtype.Outward))
            {
                Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Outward), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), false);
            }
            else if (Convert.ToByte(cmbmovement.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_ItemMovementtype.All))
            {
                Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_ItemMovementtype.All), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), false);
            }
            else
            {
                Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(0), 0, 0, true);
            }
        }

        private void setSoftwareSubComponentGridValue()
        {
            if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Movement_Register))
            {
                if (Convert.ToByte(cmbmovement.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_ItemMovementtype.Inward))
                {
                    Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Inward), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), false);
                }
                else if (Convert.ToByte(cmbmovement.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_ItemMovementtype.Outward))
                {
                    Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Outward), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), false);
                }
                else if (Convert.ToByte(cmbmovement.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_ItemMovementtype.All))
                {
                    Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_ItemMovementtype.All), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), false);
                }
                else
                {
                    Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(0), 0, 0, true);
                }
            }
            else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Issue))
            {
                Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Pending_Issue), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false);
            }
            if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Receipt))
            {
                Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Pending_Receipt), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false);
            }
        }

        protected void cmbReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Clear_Page_Control();
            //Removed//reportouinformationchande();
            //Removed//optItem1.Visible = true;
            //Removed//pnlOrganizationUnitInformation.Visible = false;
            pnlItemInformation.Visible = false;
            //Removed//pnlItemGroupInformation.Visible = false;
            //Removed//pnlItemCategoryInformation.Visible = false;
            //RPT_Stock_Quantity
            if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Quantity))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;

                pnlReportType.Visible = false;
                //Removed//pnlStockValueOptionInformation.Visible = true;
                //Removed//optOrganizationUnit.Visible = false;

                //Removed//pnlOrgunitandwarehouse.Visible = false;
                //Removed//pnlCompanyInformation.Visible = true;
                //Removed//pnlOrganizationUnitInformation.Visible = true;
                pnlmovementtype.Visible = false;
                PnlCombomovementtype.Visible = false;
                pnlGroupby.Visible = false;
                pnlsuppliercustomer.Visible = false;
                pnlItemInformation.Visible = false;
                //Removed//pnlOrganizationUnitWithoutGrid.Visible = false;

                //Nikhil
                pnlCompanyInformationWithoutCheckBox.Visible = false;
                pnlScopeLevelWiseInformation.Visible = false;
                pnlScopeLevelWiseInformationGrid.Visible = false;
                pnlScopeLevel.Visible = false;
                pnlWarehouse.Visible = false;
                rqfvScopeLevel.Enabled = false;
                pnlCompanyScopeLevel.Visible = false;
                pnlOrganizationUnitScopeLevel.Visible = false;
                pnlWarehouseScopeLevel.Visible = false;
                pnlScopeLevel_CMPY.Visible = false;
                pnlScopeLevel_OU.Visible = false;
                pnlScopeLevel_WH.Visible = false;
                pnlCompanyWithGrid.Visible = false;
                pnlAdjustmentType.Visible = false;
                //pnlAdjustmentCategory.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlUOM.Visible = false;
                pnlCompareWith.Visible = false;
                pnlConsiderActualStock.Visible = false;
                //Nikhil

                //Removed//pnlStockValueOptionInformation.Visible = true;
                //Removed//optItemGroup1.Checked = true;
                //Removed//optItemCategory1.Checked = false;
                //Removed//optItem1.Checked = false;

                //Removed//ChkConsiderOUinformation.Checked = true;

                //Removed//Set_Item_Info_From_Selected_Option();
                pnlItem.Visible = false;
                pnlforstockitem.Visible = false;
                pnlDuration.Visible = true;

                //cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Quantity, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                //Set_Duration_Default_Value();

                pnlIndividualPages.Visible = false;
                pnlIncludeZeroInformation.Visible = true;
                pnlIncludeSubGroupInformation.Visible = false;
                pnlIncludeItemsInformation.Visible = false;

                //Removed//Set_Control_SelectionTypeOrganizationUnit();
                //Removed//ConsiderOUinformation_change();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbScopeLevel);
            }
            else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Movement_Register))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;

                pnlReportType.Visible = false;
                rqfvReportType.Enabled = false;
                //Removed//pnlStockValueOptionInformation.Visible = false;
                //Nikhil
                //pnlOrgunitandwarehouse.Visible = true;
                //Nikhil
                pnlGroupby.Visible = true;
                //Removed//pnlOrgunitandwarehouse.Visible = false;
                pnlmovementtype.Visible = true;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbScopeLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.ScopeLevel_OU_WH_CMPY), false, false);
                cmbScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ScopeLevel);

                //Set_Control_For_CmbScopeLevel();

                pnlsuppliercustomer.Visible = true;
                //Removed//pnlCompanyInformation.Visible = false;
                //Nikhil
                //pnlOrganizationUnitInformation.Visible = true;
                //Nikhil
                //Removed//pnlOrganizationUnitInformation.Visible = false;
                pnlItemInformation.Visible = false;
                //Removed//pnlOrganizationUnitWithoutGrid.Visible = false;

                //Nikhil
                //pnlCompanyInformationWithoutCheckBox.Visible = false;
                //pnlScopeLevelWiseInformation.Visible = false;
                pnlScopeLevel.Visible = true;
                pnlWarehouse.Visible = false;
                rqfvScopeLevel.Enabled = true;
                //pnlCompanyScopeLevel.Visible = false;
                //pnlOrganizationUnitScopeLevel.Visible = false;
                //pnlWarehouseScopeLevel.Visible = false;
                pnlScopeLevel_CMPY.Visible = false;
                pnlScopeLevel_OU.Visible = false;
                pnlScopeLevel_WH.Visible = false;
                pnlCompanyWithGrid.Visible = false;
                pnlAdjustmentType.Visible = false;
                //pnlAdjustmentCategory.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlCompareWith.Visible = false;
                Set_Control_For_CmbScopeLevel();
                pnlConsiderActualStock.Visible = true;
                //Nikhil

                //Removed//pnlStockValueOptionInformation.Visible = false;
                //Removed//optItemGroup1.Checked = false;
                //Removed//optItemCategory1.Checked = false;

                //Nikhil
                //optItem1.Checked = true;
                //Nikhil
                //Removed//optItem1.Checked = false;

                PnlCombomovementtype.Visible = true;

                //Removed//ChkConsiderOUinformation.Visible = false;
                //Removed//pnlItemGroupInformation.Visible = false;

                //Nikhil
                //pnlItemInformation.Visible = true;
                //Nikhil
                pnlItemInformation.Visible = false;
                pnlUOM.Visible = false;
                //Removed//pnlItemCategoryInformation.Visible = false;
                //Set_Item_Info_From_Selected_Option();
                pnlItem.Visible = false;
                pnlDuration.Visible = true;
                pnlforstockitem.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIncludeSubGroupInformation.Visible = false;
                pnlIncludeItemsInformation.Visible = false;
                //Nikhil
                //optOrgunit.Checked = true;
                //Nikhil
                //Removed//optOrgunit.Checked = false;
                //Removed//Set_Orgunit_warehousecolumn();
                cmbmovement.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_ItemMovementtype.Inward));
                Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Inward), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.One), false);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbScopeLevel);
            }
            //Pending Issue
            else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Issue) || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Receipt))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;

                pnlReportType.Visible = false;
                rqfvReportType.Enabled = false;
                //Removed//pnlStockValueOptionInformation.Visible = false;

                //Nikhil
                //pnlOrgunitandwarehouse.Visible = true;
                //pnlmovementtype.Visible = true;
                //Nikhil
                //Removed//pnlOrgunitandwarehouse.Visible = false;
                pnlmovementtype.Visible = true;

                PnlCombomovementtype.Visible = false;
                pnlGroupby.Visible = false;
                pnlsuppliercustomer.Visible = false;
                //Removed//pnlCompanyInformation.Visible = false;
                //Removed//pnlOrganizationUnitInformation.Visible = false;
                pnlItemInformation.Visible = false;
                //Removed//pnlOrganizationUnitWithoutGrid.Visible = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbScopeLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.ScopeLevel_OU_WH_CMPY), false, false);
                cmbScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ScopeLevel);

                //Set_Control_For_CmbScopeLevel();

                //Nikhil
                //pnlCompanyInformationWithoutCheckBox.Visible = false;
                //pnlScopeLevelWiseInformation.Visible = false;
                pnlScopeLevel.Visible = true;
                pnlWarehouse.Visible = false;
                rqfvScopeLevel.Enabled = true;
                //pnlCompanyScopeLevel.Visible = false;
                //pnlOrganizationUnitScopeLevel.Visible = false;
                //pnlWarehouseScopeLevel.Visible = false;
                pnlScopeLevel_CMPY.Visible = false;
                pnlScopeLevel_OU.Visible = false;
                pnlScopeLevel_WH.Visible = false;
                pnlCompanyWithGrid.Visible = false;
                pnlAdjustmentType.Visible = false;
                //pnlAdjustmentCategory.Visible = false;
                pnlAsOnDate.Visible = true;
                pnlUOM.Visible = false;
                pnlCompareWith.Visible = false;
                Set_Control_For_CmbScopeLevel();
                pnlConsiderActualStock.Visible = false;
                //Nikhil

                //Removed//pnlStockValueOptionInformation.Visible = false;
                //Removed//optItemGroup1.Checked = false;
                //Removed//optItemCategory1.Checked = false;

                //Nikhil
                //optItem1.Checked = true;
                //Nikhil
                //Removed//optItem1.Checked = false;

                //Removed//ChkConsiderOUinformation.Visible = false;
                //Removed//pnlItemGroupInformation.Visible = false;

                //Nikhil
                //pnlItemInformation.Visible = true;
                //Nikhil

                //Removed//pnlItemCategoryInformation.Visible = false;
                //Set_Item_Info_From_Selected_Option();
                txtAsOnDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
                Set_Calendar_Property(txtAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

                pnlItem.Visible = false;
                pnlDuration.Visible = true;
                pnlforstockitem.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIncludeSubGroupInformation.Visible = false;
                pnlIncludeItemsInformation.Visible = false;

                //Nikhil
                //optOrgunit.Checked = true;
                //Nikhil
                //Removed//optOrgunit.Checked = false;

                //Nikhil
                if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Issue))
                {
                    Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Pending_Issue), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false);
                }
                if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Receipt))
                {
                    Set_Grid_Value_From_DataSet_Movementtype(Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Pending_Receipt), Convert.ToInt16(cmbScopeLevel.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbScopeLevel.SelectedValue), Convert.ToByte(BL_Common.Common.Enum_SituationID.None), false);
                }
                //Nikhil

                //Removed//Set_Orgunit_warehousecolumn();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbScopeLevel);
            }
            //RPT_Itemwise_OUwise_transaction
            //Commented by Nikhil as It Design is changed and it is included in Current Stock case below
            //else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Transaction))
            //{
            //    pnlBr1.Visible = true;
            //    pnlBr2.Visible = false;
            //    pnlBr3.Visible = false;

            //    rqfvReportType.Enabled = false;
            //    pnlReportType.Visible = false;
            //    pnlCompanyInformation.Visible = false;
            //    pnlStockValueOptionInformation.Visible = false;
            //    pnlOrgunitandwarehouse.Visible = false;
            //    pnlOrganizationUnitInformation.Visible = true;
            //    pnlmovementtype.Visible = false;
            //    PnlCombomovementtype.Visible = false;
            //    pnlGroupby.Visible = false;
            //    pnlsuppliercustomer.Visible = false;
            //    pnlItemInformation.Visible = false;
            //    pnlOrganizationUnitWithoutGrid.Visible = false;

            //    //Nikhil
            //    pnlCompanyInformationWithoutCheckBox.Visible = false;
            //    pnlScopeLevelWiseInformation.Visible = false;
            //    pnlScopeLevel.Visible = false;
            //    pnlCompanyScopeLevel.Visible = false;
            //    pnlOrganizationUnitScopeLevel.Visible = false;
            //    pnlWarehouseScopeLevel.Visible = false;
            //    //Nikhil

            //    pnlStockValueOptionInformation.Visible = false;
            //    optItemGroup1.Checked = false;
            //    optItemCategory1.Checked = false;
            //    optItem1.Checked = true;

            //    pnlItem.Visible = false;
            //    ChkConsiderOUinformation.Visible = false;
            //    pnlItemGroupInformation.Visible = false;
            //    pnlItemInformation.Visible = true;
            //    pnlItemCategoryInformation.Visible = false;
            //    //Set_Item_Info_From_Selected_Option();
            //    pnlforstockitem.Visible = false;
            //    pnlDuration.Visible = true;
            //    pnlIndividualPages.Visible = true;
            //    pnlIncludeZeroInformation.Visible = true;
            //    pnlIncludeSubGroupInformation.Visible = false;
            //    pnlIncludeItemsInformation.Visible = false;

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

            //}
            //RPT_Stock_Item
            else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Item))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;

                rqfvReportType.Enabled = false;
                pnlReportType.Visible = false;
                //Removed//pnlCompanyInformation.Visible = false;

                //Removed//pnlStockValueOptionInformation.Visible = false;
                //Removed//optOrganizationUnit.Visible = false;

                //Removed//pnlOrgunitandwarehouse.Visible = false;

                //Removed//pnlOrganizationUnitInformation.Visible = false;
                pnlmovementtype.Visible = false;
                PnlCombomovementtype.Visible = false;
                pnlGroupby.Visible = false;
                pnlsuppliercustomer.Visible = false;
                pnlItemInformation.Visible = true;
                //Removed//pnlOrganizationUnitWithoutGrid.Visible = false;

                //Nikhil
                pnlCompanyInformationWithoutCheckBox.Visible = false;
                pnlScopeLevelWiseInformation.Visible = false;
                pnlScopeLevelWiseInformationGrid.Visible = false;
                pnlScopeLevel.Visible = false;
                pnlWarehouse.Visible = false;
                rqfvScopeLevel.Enabled = false;
                pnlCompanyScopeLevel.Visible = false;
                pnlOrganizationUnitScopeLevel.Visible = false;
                pnlWarehouseScopeLevel.Visible = false;
                pnlScopeLevel_CMPY.Visible = false;
                pnlScopeLevel_OU.Visible = false;
                pnlScopeLevel_WH.Visible = false;
                pnlCompanyWithGrid.Visible = true;
                pnlAdjustmentType.Visible = false;
                //pnlAdjustmentCategory.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlUOM.Visible = false;
                pnlCompareWith.Visible = false;
                pnlConsiderActualStock.Visible = true;
                //Nikhil

                //Removed//pnlStockValueOptionInformation.Visible = false;
                //Removed//optItemGroup1.Checked = false;
                //Removed//optItemCategory1.Checked = false;
                //Removed//optItem1.Checked = false;

                //Removed//Set_Item_Info_From_Selected_Option();

                //Removed//ChkConsiderOUinformation.Visible = false;

                //txtstkage.Text = "";
                pnlDuration.Visible = true;

                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Item, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));
                Set_Duration_Default_Value();

                pnlIndividualPages.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlforstockitem.Visible = false;
                pnlIncludeSubGroupInformation.Visible = false;
                pnlIncludeItemsInformation.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeCompany);
            }
            //RPT_Inventory_difference
            //else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Inventory_difference))
            //{
            //    pnlBr1.Visible = true;
            //    pnlBr2.Visible = false;
            //    pnlBr3.Visible = false;

            //    pnlReportType.Visible = true;
            //    rqfvReportType.Enabled = true;

            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Inventory_difference, objLogin_Information.LoginLanguageID, true);
            //    cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Inventory_difference, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            //    pnlmovementtype.Visible = false;
            //    PnlCombomovementtype.Visible = false;
            //    pnlGroupby.Visible = false;
            //    pnlsuppliercustomer.Visible = false;
            //    pnlCompanyInformation.Visible = false;
            //    pnlStockValueOptionInformation.Visible = false;
            //    pnlOrgunitandwarehouse.Visible = false;
            //    pnlOrganizationUnitInformation.Visible = false;

            //    //Nikhil
            //    pnlCompanyInformationWithoutCheckBox.Visible = false;
            //    pnlScopeLevelWiseInformation.Visible = false;
            //    pnlScopeLevel.Visible = false;
            //    pnlCompanyScopeLevel.Visible = false;
            //    pnlOrganizationUnitScopeLevel.Visible = false;
            //    pnlWarehouseScopeLevel.Visible = false;
            //    //Nikhil

            //    pnlItemInformation.Visible = false;
            //    pnlOrganizationUnitWithoutGrid.Visible = true;

            //    ChkConsiderOUinformation.Visible = false;
            //    ChkConsiderOUinformation.Checked = true;
            //    pnlItemGroupInformation.Visible = true;
            //    pnlItemInformation.Visible = false;
            //    pnlItemCategoryInformation.Visible = false;
            //    pnlforstockitem.Visible = false;
            //    pnlDuration.Visible = true;
            //    pnlmovementtype.Visible = false;
            //    PnlCombomovementtype.Visible = false;
            //    pnlGroupby.Visible = false;
            //    pnlsuppliercustomer.Visible = false;
            //    if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Summary))
            //    {
            //        pnlStockValueOptionInformation.Visible = false;
            //        optItemGroup1.Checked = false;
            //        optItemCategory1.Checked = false;
            //        optItem1.Checked = true;
            //        Set_Item_Info_From_Selected_Option();
            //        pnlIndividualPages.Visible = false;
            //    }
            //    else
            //    {
            //        pnlStockValueOptionInformation.Visible = true;
            //        optItemGroup1.Checked = true;
            //        optItemCategory1.Checked = false;
            //        optItem1.Checked = false;
            //        optItem1.Visible = false;
            //        Set_Item_Info_From_Selected_Option();
            //        pnlIndividualPages.Visible = true;
            //    }
            //    pnlItem.Visible = false;
            //    pnlIncludeZeroInformation.Visible = false;
            //    pnlforstockitem.Visible = false;
            //    pnlIncludeSubGroupInformation.Visible = true;
            //    pnlIncludeItemsInformation.Visible = true;

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //}
            else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Inventory_difference))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;

                rqfvReportType.Enabled = true;
                pnlReportType.Visible = true;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Inventory_difference, objLogin_Information.LoginLanguageID, true);
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Inventory_difference, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                ReportType_Invetory_Difference_Change();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAdjustmentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_stockadjustmenttype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAdjustmentCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_StockAdjustmentCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false, true);
                //Removed//pnlCompanyInformation.Visible = false;
                //Removed//pnlStockValueOptionInformation.Visible = false;
                //Removed//optOrganizationUnit.Visible = false;

                //Removed//pnlOrgunitandwarehouse.Visible = false;
                //Removed//optItem1.Checked = false;
                //Removed//optItemCategory1.Checked = false;
                //Removed//optItemGroup1.Checked = false;
                //Removed//optOrganizationUnit.Checked = false;
                //Removed//Set_Item_Info_StockValueWise_From_Selected_Option();
                pnlmovementtype.Visible = false;
                PnlCombomovementtype.Visible = false;
                pnlGroupby.Visible = false;
                pnlsuppliercustomer.Visible = false;
                //Removed//pnlOrganizationUnitWithoutGrid.Visible = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbScopeLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.ScopeLevel_OU_WH_CMPY), false, false);
                cmbScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ScopeLevel);

                //Set_Control_For_CmbScopeLevel();

                pnlItemInformation.Visible = true;
                //Removed//pnlOrganizationUnitWithoutGrid.Visible = false;

                //Removed//pnlItemGroupInformation.Visible = false;
                //Removed//pnlItemCategoryInformation.Visible = false;

                //Nikhil
                pnlCompanyInformationWithoutCheckBox.Visible = false;
                pnlScopeLevelWiseInformation.Visible = false;
                pnlScopeLevelWiseInformationGrid.Visible = false;
                pnlScopeLevel.Visible = true;
                pnlWarehouse.Visible = false;
                rqfvScopeLevel.Enabled = true;
                pnlCompanyScopeLevel.Visible = false;
                pnlOrganizationUnitScopeLevel.Visible = false;
                pnlWarehouseScopeLevel.Visible = false;
                pnlAdjustmentType.Visible = true;
                //pnlAdjustmentCategory.Visible = true;
                pnlAsOnDate.Visible = false;
                pnlCompanyWithGrid.Visible = false;
                pnlUOM.Visible = false;
                pnlCompareWith.Visible = false;
                Set_Control_For_CmbScopeLevel();
                pnlConsiderActualStock.Visible = false;
                //Nikhil

                //pnlOUWiseItemWiseInformation.Visible = false;
                //pnlOUWiseItemWiseGridInformation.Visible = false;
                pnlforstockitem.Visible = false;
                pnlDuration.Visible = true;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                //pnlOptionButton.Visible = false;
                pnlItem.Visible = false;
                pnlIncludeSubGroupInformation.Visible = false;
                //pnlIncludeItemsInformation.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
            }
            //RPT_Stock_Value
            //else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value))
            //{
            //    pnlBr1.Visible = true;
            //    pnlBr2.Visible = false;
            //    pnlBr3.Visible = false;

            //    rqfvReportType.Enabled = false;
            //    pnlReportType.Visible = false;
            //    pnlCompanyInformation.Visible = false;
            //    pnlStockValueOptionInformation.Visible = true;
            //    optOrganizationUnit.Visible = true;

            //    pnlOrgunitandwarehouse.Visible = false;
            //    optItem1.Checked = true;
            //    optItemCategory1.Checked = false;
            //    optItemGroup1.Checked = false;
            //    optOrganizationUnit.Checked = false;
            //    Set_Item_Info_StockValueWise_From_Selected_Option();
            //    pnlmovementtype.Visible = false;
            //    PnlCombomovementtype.Visible = false;
            //    pnlGroupby.Visible = false;
            //    pnlsuppliercustomer.Visible = false;
            //    pnlOrganizationUnitWithoutGrid.Visible = false;

            //    //Nikhil
            //    pnlCompanyInformationWithoutCheckBox.Visible = false;
            //    pnlScopeLevelWiseInformation.Visible = false;
            //    pnlScopeLevel.Visible = false;
            //    pnlCompanyScopeLevel.Visible = false;
            //    pnlOrganizationUnitScopeLevel.Visible = false;
            //    pnlWarehouseScopeLevel.Visible = false;
            //    //Nikhil

            //    //pnlOUWiseItemWiseInformation.Visible = false;
            //    //pnlOUWiseItemWiseGridInformation.Visible = false;
            //    pnlforstockitem.Visible = false;
            //    pnlDuration.Visible = true;
            //    pnlIndividualPages.Visible = false;
            //    pnlIncludeZeroInformation.Visible = true;
            //    //pnlOptionButton.Visible = false;
            //    pnlItem.Visible = false;
            //    pnlIncludeSubGroupInformation.Visible = false;
            //    pnlIncludeItemsInformation.Visible = false;

            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            //}
            //RPT_Current_Stock
            else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock) || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Transaction) || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value) || Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_CurrentStockWeight))
            {
                pnlBr1.Visible = false;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value))
                {
                    pnlReportType.Visible = true;
                    rqfvReportType.Enabled = true;
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value, objLogin_Information.LoginLanguageID, true);
                    cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], (BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value), BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                }
                else
                {
                    pnlReportType.Visible = false;
                    rqfvReportType.Enabled = false;
                }

                //Commented by Nikhil
                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock, objLogin_Information.LoginLanguageID, true);
                //cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                //Commented by Nikhil

                //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbScopeLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock, objLogin_Information.LoginLanguageID, true);
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbScopeLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.ScopeLevel_OU_WH_CMPY_Item), false, false);
                cmbScopeLevel.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Current_Stock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ScopeLevel);

                //Set_Control_For_CmbScopeLevel();

                //Removed//pnlCompanyInformation.Visible = false;
                pnlScopeLevel.Visible = true;
                pnlWarehouse.Visible = false;
                rqfvScopeLevel.Enabled = true;
                //Commented by Nikhil
                //pnlStockValueOptionInformation.Visible = true;
                //Commented by Nikhil
                //Removed//pnlStockValueOptionInformation.Visible = false;
                //Removed//optOrganizationUnit.Visible = false;

                //Removed//pnlOrgunitandwarehouse.Visible = false;
                //Removed//pnlOrganizationUnitInformation.Visible = false;

                if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_CurrentStockWeight))
                {
                    pnlUOM.Visible = true;
                }
                else
                {
                    pnlUOM.Visible = false;
                }
                //Commented by Nikhil
                //pnlItemInformation.Visible = true;
                //pnlOrganizationUnitWithoutGrid.Visible = true;
                pnlItemInformation.Visible = false;
                //Removed//pnlOrganizationUnitWithoutGrid.Visible = false;
                //Commented by Nikhil


                //Nkhil
                pnlScopeLevel_CMPY.Visible = false;
                pnlScopeLevel_OU.Visible = false;
                pnlScopeLevel_WH.Visible = false;
                pnlCompanyWithGrid.Visible = false;
                pnlAdjustmentType.Visible = false;
                //pnlAdjustmentCategory.Visible = false;
                pnlAsOnDate.Visible = false;
                Set_Control_For_CmbScopeLevel();
                pnlConsiderActualStock.Visible = true;
                //Nikhil

                //Removed//pnlItemGroupInformation.Visible = false;
                //Removed//pnlItemCategoryInformation.Visible = false;
                //pnlOUWiseItemWiseInformation.Visible = false;
                //pnlOUWiseItemWiseGridInformation.Visible = false;
                pnlforstockitem.Visible = false;
                pnlDuration.Visible = true;
                if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value))
                {
                    pnlIndividualPages.Visible = false;
                }
                else
                {
                    pnlIndividualPages.Visible = true;
                }
                pnlIncludeZeroInformation.Visible = true;

                if ((Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value)) && (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Graph_Comparative)))
                {
                    //pnlIncludeSubGroupInformation.Visible = true;
                    pnlCompareWith.Visible = true;
                }
                else
                {
                    //pnlIncludeSubGroupInformation.Visible = false;
                    cmbCWDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
                    Set_Value_To_CW_DateTime_Controls();
                    pnlCompareWith.Visible = false;
                }
                Set_CWDuration_Information(false);
                if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Transaction))
                {
                    chkincludeNonMovingItems.Visible = true;
                }
                else
                {
                    chkincludeNonMovingItems.Visible = false;
                }
                //pnlOptionButton.Visible = false;
                pnlItem.Visible = false;
                pnlIncludeSubGroupInformation.Visible = false;
                pnlIncludeItemsInformation.Visible = false;
                pnlmovementtype.Visible = false;
                PnlCombomovementtype.Visible = false;
                pnlGroupby.Visible = false;
                pnlsuppliercustomer.Visible = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbScopeLevel);
            }
            else if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Reorder_Information))
            {
                pnlBr1.Visible = false;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlReportType.Visible = false;
                //Removed//pnlCompanyInformation.Visible = false;
                //Removed//pnlOrganizationUnitInformation.Visible = false;
                pnlItemInformation.Visible = false;
                //Removed//pnlOrganizationUnitWithoutGrid.Visible = false;
                //Removed//pnlItemGroupInformation.Visible = false;
                //Removed//pnlItemCategoryInformation.Visible = false;
                //pnlOUWiseItemWiseInformation.Visible = false;
                //pnlOUWiseItemWiseGridInformation.Visible = false;
                pnlDuration.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                //pnlOptionButton.Visible = false;
                //Nikhil
                pnlCompanyInformationWithoutCheckBox.Visible = false;
                pnlScopeLevelWiseInformation.Visible = true;
                pnlScopeLevelWiseInformationGrid.Visible = true;
                pnlScopeLevel.Visible = false;
                pnlWarehouse.Visible = true;
                Warehouse_Change();
                rqfvScopeLevel.Enabled = false;
                pnlCompanyScopeLevel.Visible = false;
                pnlOrganizationUnitScopeLevel.Visible = true;
                pnlWarehouseScopeLevel.Visible = false;
                pnlScopeLevel_CMPY.Visible = false;
                pnlScopeLevel_OU.Visible = false;
                pnlScopeLevel_WH.Visible = false;
                pnlCompanyWithGrid.Visible = false;
                pnlAdjustmentType.Visible = false;
                //pnlAdjustmentCategory.Visible = false;
                pnlAsOnDate.Visible = true;
                pnlUOM.Visible = false;
                pnlConsiderActualStock.Visible = false;
                //Nikhil

                pnlItem.Visible = false;
                pnlforstockitem.Visible = false;
                pnlIncludeSubGroupInformation.Visible = false;
                pnlIncludeItemsInformation.Visible = false;
                pnlmovementtype.Visible = false;
                PnlCombomovementtype.Visible = false;
                pnlGroupby.Visible = false;
                pnlsuppliercustomer.Visible = false;
                //Removed//pnlOrgunitandwarehouse.Visible = false;
                pnlCompanyInformationWithoutCheckBox.Visible = false;
                //pnlScopeLevelWiseInformation.Visible = false;
                //pnlScopeLevelWiseInformationGrid.Visible = false;
                //pnlCompanyScopeLevel.Visible = false;
                //pnlOrganizationUnitScopeLevel.Visible = false;
                //pnlWarehouseScopeLevel.Visible = false;
            }
            else
            {
                pnlBr1.Visible = false;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlReportType.Visible = false;
                //Removed//pnlCompanyInformation.Visible = false;
                //Removed//pnlOrganizationUnitInformation.Visible = false;
                pnlItemInformation.Visible = false;
                //Removed//pnlOrganizationUnitWithoutGrid.Visible = false;
                //Removed//pnlItemGroupInformation.Visible = false;
                //Removed//pnlItemCategoryInformation.Visible = false;
                //pnlOUWiseItemWiseInformation.Visible = false;
                //pnlOUWiseItemWiseGridInformation.Visible = false;
                pnlDuration.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                //pnlOptionButton.Visible = false;
                //Nikhil
                pnlCompanyInformationWithoutCheckBox.Visible = false;
                pnlScopeLevelWiseInformation.Visible = false;
                pnlScopeLevelWiseInformationGrid.Visible = false;
                pnlScopeLevel.Visible = false;
                pnlWarehouse.Visible = false;
                rqfvScopeLevel.Enabled = false;
                pnlCompanyScopeLevel.Visible = false;
                pnlOrganizationUnitScopeLevel.Visible = false;
                pnlWarehouseScopeLevel.Visible = false;
                pnlScopeLevel_CMPY.Visible = false;
                pnlScopeLevel_OU.Visible = false;
                pnlScopeLevel_WH.Visible = false;
                pnlCompanyWithGrid.Visible = false;
                pnlAdjustmentType.Visible = false;
                //pnlAdjustmentCategory.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlUOM.Visible = false;
                pnlConsiderActualStock.Visible = false;
                //Nikhil

                pnlItem.Visible = false;
                pnlforstockitem.Visible = false;
                pnlIncludeSubGroupInformation.Visible = false;
                pnlIncludeItemsInformation.Visible = false;
                pnlmovementtype.Visible = false;
                PnlCombomovementtype.Visible = false;
                pnlGroupby.Visible = false;
                pnlsuppliercustomer.Visible = false;
                //Removed//pnlOrgunitandwarehouse.Visible = false;
                pnlCompanyInformationWithoutCheckBox.Visible = false;
                pnlScopeLevel.Visible = false;
                pnlScopeLevelWiseInformation.Visible = false;
                pnlScopeLevelWiseInformationGrid.Visible = false;
                pnlCompanyScopeLevel.Visible = false;
                pnlOrganizationUnitScopeLevel.Visible = false;
                pnlWarehouseScopeLevel.Visible = false;
            }

            //Removed//Set_Control_SelectionTypeOrganizationUnit();
            //Removed//Set_Control_SelectionTypeItemGroupIGWise();
            //Removed//Set_Control_SelectionTypeItemCategoryICWise();
            Set_Control_SelectionTypeItem();
            Set_Control_SelectionTypeItemSL();
            //Set_control_SelectinTypeScopeLevel();
            Set_Control_SelectionTypeWarehouseSL(); ;
            Set_Control_SelectionTypeOrganizationUnitSL();
            Set_Control_SelectionTypeCompanySL();
            Set_Control_SelectionTypeCompany(true);

            //if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID && Convert.ToInt16(cmbReport.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReport.SelectedValue) != 0)
            //{
            //    DataTable SQL_MyScreenInitialInformation_DataTable = new DataTable();
            //    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
            //    SQL_MyScreenInitialInformation_DataTable = objWS_MaterialManagement.Get_Common_I18N_Information(Convert.ToInt16(cmbReport.SelectedValue));
            //    Session[BL_Common.Common.Const_DataTable_RPTLabelInformation_Session] = SQL_MyScreenInitialInformation_DataTable;
            //}

        }
        #endregion


        #region ReportType_SelectedIndexChanged

        protected void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Inventory_difference))
            {
                ReportType_Invetory_Difference_Change();
            }
            if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value))
            {
                ReportType_StockCost_Change();
            }
        }

        protected void cmbScopeLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Control_For_CmbScopeLevel();
            setSoftwareSubComponentGridValue();


        }

        protected void ReportType_StockCost_Change()
        {
            if ((Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value)) && (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Graph_Comparative)))
            {
                //pnlIncludeSubGroupInformation.Visible = true;
                pnlCompareWith.Visible = true;

            }
            else if ((Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Value)) && (Convert.ToByte(cmbReportType.SelectedValue) != Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Graph_Comparative)))
            {
                //pnlIncludeSubGroupInformation.Visible = false;
                //cmbCWDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
                //Set_Value_To_CW_DateTime_Controls();
                Set_CWDuration_Information(true);
                pnlCompareWith.Visible = false;
            }
        }
        protected void ReportType_Invetory_Difference_Change()
        {
            if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Summary))
            {
                //pnlIncludeSubGroupInformation.Visible = true;
                pnlIncludeItemsInformation.Visible = false;
            }
            else
            {
                //pnlIncludeSubGroupInformation.Visible = false;
                pnlIncludeItemsInformation.Visible = false;
            }



            //Commented by Nikhil
            //if (Convert.ToByte(cmbReportType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_MM_ReportType.Summary))
            //{
            //    optItemGroup1.Checked = false;
            //    optItemCategory1.Checked = false;
            //    optItem1.Checked = true;
            //    optItem1.Visible = true;
            //    pnlStockValueOptionInformation.Visible = false;
            //    Set_Item_Info_From_Selected_Option();
            //    pnlIndividualPages.Visible = false;
            //    optOrganizationUnit.Visible = false;
            //}
            //else
            //{
            //    pnlStockValueOptionInformation.Visible = true;
            //    optItemGroup1.Checked = true;
            //    optItemCategory1.Checked = false;
            //    optItem1.Checked = false;
            //    optItem1.Visible = false;
            //    Set_Item_Info_From_Selected_Option();
            //    pnlIndividualPages.Visible = true;
            //    optOrganizationUnit.Visible = false;
            //}
            //Commented by Nikhil
        }
        #endregion

        //Commented
        //protected void ChkGrpCmpStk_OnCheckedChanged(object sender, EventArgs e)
        //{
        //    if (ChkGrpCmpStk.Checked == true)
        //    {
        //        ChkDspstk.Checked = false;
        //        ChkDspstk.Enabled = false;
        //        //txtstkage.Enabled = false;
        //        //txtstkage.Text = "";
        //    }
        //    else
        //    {
        //        ChkDspstk.Enabled = true;
        //        //txtstkage.Enabled = true;
        //    }

        //}
        //Commented

        #region Set_Value_To_CW_DateTime_Controls

        public void Set_Value_To_CW_DateTime_Controls()
        {
            DateTime varCWStartdate, varCWEnddate;
            BL_Common.Form_Common_Method.Get_StartAndEndDate_New(Session, Convert.ToByte(cmbCWDuration.SelectedValue), out varCWStartdate, out varCWEnddate);
            txtCWFromDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varCWStartdate.ToShortDateString());
            txtCWToDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varCWEnddate.ToShortDateString());

            Set_Calendar_Property(txtCWFromDate, varCWStartdate);
            Set_Calendar_Property(txtCWToDate, varCWEnddate);
        }

        #endregion

        protected void optCWOption_CheckedChanged(object sender, EventArgs e)
        {
            set_CW_txt_As_Per_Opt();
        }

        protected void chkCompareWith_CheckedChanged(object sender, EventArgs e)
        {
            CWradiooperation();
            Set_Value_To_CW_DateTime_Controls();
        }

        public void CWradiooperation()
        {
            //if (chkCompareWith.Checked == true)
            //{
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            txtCWFromDate.Text = "";
            txtCWToDate.Text = "";
            optCWDuration.Enabled = true;
            optCWDuration.Checked = true;
            cmbCWDuration.Enabled = true;
            optCustomRange.Checked = false;
            optCWCustomRange.Enabled = true;
            txtCWFromDate.Enabled = true;
            txtCWToDate.Enabled = true;

            Set_Calendar_Property(txtCWFromDate, objLogin_Information.ServerDate);
            Set_Calendar_Property(txtCWToDate, objLogin_Information.ServerDate);

            set_CW_txt_As_Per_Opt();
        }

        protected void set_CW_txt_As_Per_Opt()
        {
            if (optCWDuration.Checked)
            {
                cmbCWDuration.Enabled = true;
                txtCWFromDate.Enabled = false;
                txtCWToDate.Enabled = false;
                cmbCWDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate_New(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                txtCWFromDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varStartDate.ToShortDateString());
                txtCWToDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varEndDate.ToShortDateString());

                Set_Calendar_Property(txtCWFromDate, varStartDate);
                Set_Calendar_Property(txtCWToDate, varEndDate);
                lblCompareWith.Font.Bold = false;
                rqfvCompareWith.Enabled = false;
                //cmbCompareWith.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_CompareWith, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            }
            if (optCWCustomRange.Checked)
            {
                txtCWFromDate.Enabled = true;
                txtCWToDate.Enabled = true;
                cmbCWDuration.Enabled = false;
                cmbCWDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblCompareWith.Font.Bold = true;
                rqfvCompareWith.Enabled = true;
            }
        }

        public void Set_CWDuration_Information(bool varSetOptionButtonValue)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varSetOptionButtonValue == true)
            {
                optCWDuration.Checked = true;
                cmbCWDuration.Enabled = true;

                optCWCustomRange.Checked = false;
                txtCWFromDate.Text = "";
                txtCWToDate.Text = "";

                Set_Calendar_Property(txtCWFromDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtCWToDate, objLogin_Information.ServerDate);

                txtCWFromDate.Enabled = false;
                txtCWToDate.Enabled = false;
            }
            if (optCWDuration.Checked == true)
            {
                cmbDuration.Enabled = true;
                if (cmbCWDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbCWDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
                }
                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate_New(Session, Convert.ToByte(cmbCWDuration.SelectedValue), out varStartDate, out varEndDate);
                txtCWFromDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varStartDate.ToShortDateString());
                txtCWToDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, varEndDate.ToShortDateString());

                txtCWFromDate.Enabled = false;
                txtCWToDate.Enabled = false;

                Set_Calendar_Property(txtCWFromDate, varStartDate);
                Set_Calendar_Property(txtCWToDate, varEndDate);

                if (cmbCWDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    txtCWFromDate.Text = "";
                    txtCWToDate.Text = "";

                    Set_Calendar_Property(txtCWFromDate, objLogin_Information.ServerDate);
                    Set_Calendar_Property(txtCWToDate, objLogin_Information.ServerDate);
                }
                cmbCompareWith.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_CompareWith);
                lblCompareWith.Font.Bold = false;
                rqfvCompareWith.Enabled = false;
            }
            if (optCWCustomRange.Checked == true)
            {
                txtCWFromDate.Enabled = true;
                txtCWToDate.Enabled = true;
                cmbCWDuration.Enabled = false;
                cmbCWDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                if (cmbCompareWith.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbCompareWith.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock, BL_Common.Common.Enum_SoftwareSubComponent.Auto_sd_CompareWith);
                }
                lblCompareWith.Font.Bold = true;
                rqfvCompareWith.Enabled = true;
            }
        }

        protected void ChkDspstk_OnCheckedChanged(object sender, EventArgs e)
        {
            if (ChkDspstk.Checked == true)
            {
                //ChkGrpCmpStk.Checked = false;
                //ChkGrpCmpStk.Enabled = false;
            }
            else
            {
                //ChkGrpCmpStk.Enabled = true;
            }
        }

        //Removed
        //protected void reportouinformationchande()
        //{
        //    if (Convert.ToInt16(cmbReport.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Stock_Quantity))
        //    {
        //        ChkConsiderOUinformation.Visible = true;
        //    }
        //    else
        //    {
        //        ChkConsiderOUinformation.Visible = false;

        //    }
        //}
        //Removed

        #region Text_Change [Item]

        protected void imgbtnItem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }

        protected void imgbtnItemScopeLevelWise_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCodeScopeLevelWise_TextChanged(sender, e);
        }

        protected void imgbtnUOM_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtUOMCode_TextChanged(sender, e);
        }

        protected void imgbtnItemType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnItemTypeScopeLevelWise_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCodeScopeLevelWise_TextChanged(sender, e);
        }

        protected void imgbtnItemGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCode_TextChanged(sender, e);
        }

        protected void imgbtnItemGroupScopeLevelWise_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCodeScopeLevelWise_TextChanged(sender, e);
        }

        protected void imgbtnItemCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCode_TextChanged(sender, e);
        }

        protected void imgbtnItemCategoryScopeLevelWise_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCodeScopeLevelWise_TextChanged(sender, e);
        }

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, 0, 0, 0, 0, 0, txtItemCode.Text.Trim(), false, true, Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), BL_Common.Common.Enum_SituationID.Seventeen);

            ViewState["ImageButtonClicked"] = false;
            hdfItemID.Value = My_DataRow["ID"].ToString();
            txtItemCode.Text = My_DataRow["Code"].ToString();
            txtItem.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                if (pnlDuration.Visible == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                }
                //else if (pnlIncludeAdhocItem.Visible == true)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIncludeAdhocItem);
                //}
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
        }

        protected void txtItemCodeScopeLevelWise_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seventeen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCodeScopeLevelWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCodeScopeLevelWise.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, 0, 0, 0, 0, 0, txtItemCodeScopeLevelWise.Text.Trim(), false, true, Convert.ToInt32(hdfItemCategoryIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDScopeLevelWise.Value), Convert.ToInt32(hdfItemGroupIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDScopeLevelWise.Value), Convert.ToInt32(hdfItemTypeIDScopeLevelWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDScopeLevelWise.Value), BL_Common.Common.Enum_SituationID.Seventeen);

            ViewState["ImageButtonClicked"] = false;
            hdfItemIDScopeLevelWise.Value = My_DataRow["ID"].ToString();
            txtItemCodeScopeLevelWise.Text = My_DataRow["Code"].ToString();
            txtItemScopeLevelWise.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                if (pnlDuration.Visible == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                }
                //else if (pnlIncludeAdhocItem.Visible == true)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIncludeAdhocItem);
                //}
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeScopeLevelWise);
            }
        }

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            ViewState["ItemCategory"] = 0;
            ViewState["ItemGroup"] = 0;
            ViewState["ItemType"] = 0;

            Set_Grid_Value_From_DataSet_Item(grdItemInformation, Convert.ToInt32(ViewState["ItemCategory"]), Convert.ToInt32(ViewState["ItemGroup"]), Convert.ToInt32(ViewState["ItemType"]), true);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemType.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
        }

        protected void txtItemTypeCodeScopeLevelWise_TextChanged(object sender, EventArgs e)
        {
            hdfItemIDScopeLevelWise.Value = "";
            txtItemCodeScopeLevelWise.Text = "";
            txtItemScopeLevelWise.Text = "";

            ViewState["ItemCategorySL"] = 0;
            ViewState["ItemGroupSL"] = 0;
            ViewState["ItemTypeSL"] = 0;

            Set_Grid_Value_From_DataSet_Item(grdItemInformationScopeLevelWise, Convert.ToInt32(ViewState["ItemCategorySL"]), Convert.ToInt32(ViewState["ItemGroupSL"]), Convert.ToInt32(ViewState["ItemTypeSL"]), true);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCodeScopeLevelWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCodeScopeLevelWise.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemTypeIDScopeLevelWise.Value = My_DataRow["ID"].ToString();
            txtItemTypeCodeScopeLevelWise.Text = My_DataRow["Code"].ToString();
            txtItemTypeScopeLevelWise.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeScopeLevelWise);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeScopeLevelWise);
            }
        }

        //protected void txtItemTypeCodeScopeLevelWise_TextChanged(object sender, EventArgs e)
        //{
        //    hdfItemIDScopeLevelWise.Value = "";
        //    txtItemCodeScopeLevelWise.Text = "";
        //    txtItemScopeLevelWise.Text = "";

        //    ViewState["ItemCategorySL"] = 0;
        //    ViewState["ItemGroupSL"] = 0;
        //    ViewState["ItemTypeSL"] = 0;

        //    Set_Grid_Value_From_DataSet_Item(Convert.ToInt32(ViewState["ItemCategorySL"]), Convert.ToInt32(ViewState["ItemGroupSL"]), Convert.ToInt32(ViewState["ItemTypeSL"]), true);
        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCodeScopeLevelWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCodeScopeLevelWise.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;
        //    hdfItemTypeIDScopeLevelWise.Value = My_DataRow["ID"].ToString();
        //    txtItemTypeCodeScopeLevelWise.Text = My_DataRow["Code"].ToString();
        //    txtItemTypeScopeLevelWise.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeScopeLevelWise);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeScopeLevelWise);
        //    }
        //}

        protected void txtItemGroupCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            ViewState["ItemCategory"] = 0;
            ViewState["ItemGroup"] = 0;
            ViewState["ItemType"] = 0;
            Set_Grid_Value_From_DataSet_Item(grdItemInformation, Convert.ToInt32(ViewState["ItemCategory"]), Convert.ToInt32(ViewState["ItemGroup"]), Convert.ToInt32(ViewState["ItemType"]), true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemGroupID.Value = My_DataRow["ID"].ToString();
            txtItemGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemGroup.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void txtItemGroupCodeScopeLevelWise_TextChanged(object sender, EventArgs e)
        {
            hdfItemIDScopeLevelWise.Value = "";
            txtItemCodeScopeLevelWise.Text = "";
            txtItemScopeLevelWise.Text = "";

            ViewState["ItemCategorySL"] = 0;
            ViewState["ItemGroupSL"] = 0;
            ViewState["ItemTypeSL"] = 0;
            Set_Grid_Value_From_DataSet_Item(grdItemInformationScopeLevelWise, Convert.ToInt32(ViewState["ItemCategorySL"]), Convert.ToInt32(ViewState["ItemGroupSL"]), Convert.ToInt32(ViewState["ItemTypeSL"]), true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCodeScopeLevelWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCodeScopeLevelWise.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfItemGroupIDScopeLevelWise.Value = My_DataRow["ID"].ToString();
            txtItemGroupCodeScopeLevelWise.Text = My_DataRow["Code"].ToString();
            txtItemGroupScopeLevelWise.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeScopeLevelWise);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeScopeLevelWise);
            }
        }

        protected void txtPhysicalInventoryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan), txtPhysicalInventoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhysicalInventoryCode.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0,
                objLogin_Information.LoginReferenceID, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Closed), txtPhysicalInventoryCode.Text, BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["TransactionNumber"].ToString() != "")
            {
                hdfPhysicalInventoryID.Value = My_DataRow["ID"].ToString();
                hdfReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                txtPhysicalInventoryCode.Text = My_DataRow["TransactionNumber"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalInventoryCode);
            }
        }

        //Removed//
        //protected void imgbtnWarehouseCode_Click(object sender, ImageClickEventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtWarehouseCode_TextChanged(sender, e);
        //}
        //Removed//
        protected void imgbtnPhysicalInventoryPlan_Clicked(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPhysicalInventoryCode_TextChanged(sender, e);
        }
        protected void imgbtnWarehouseScopeLevel_click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCodeScopeLevel_TextChanged(sender, e);
        }

        protected void imgbtnWarehouse_click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCode_TextChanged(sender, e);
        }

        protected void imgbtnWarehouseScopeLevel_WH_click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCodeScopeLevel_WH_TextChanged(sender, e);
        }

        protected void imgbtnSupppler_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }
        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value), txtSupplierCode.Text.Trim(), false, true, 0, 0, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplierDescription.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
        }



        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow = null;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitIDScopeLevel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDScopeLevel.Value), 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomer.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Code"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMovementtype);
            }
        }

        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        //Removed
        //protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtWarehouseCode.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;
        //    hdfWarehouse.Value = My_DataRow["ID"].ToString();
        //    txtWarehouseCode.Text = My_DataRow["Code"].ToString();
        //    txtWarehouseDiscription.Text = My_DataRow["Description"].ToString();
        //    if (hdfWarehouse.Value != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOrganizationUnitInformation);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
        //    }
        //}
        //Removed

        protected void txtWarehouseCodeScopeLevel_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCodeScopeLevel.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtWarehouseCodeScopeLevel.ID, out My_DataRow,
                0, 0, txtWarehouseCodeScopeLevel.Text.Trim(), 0, false, true, true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;
            hdfWarehouseIDScopeLevel.Value = My_DataRow["ID"].ToString();
            txtWarehouseCodeScopeLevel.Text = My_DataRow["Code"].ToString();
            txtWarehouseScopeLevel.Text = My_DataRow["Description"].ToString();
            if (hdfWarehouseIDScopeLevel.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCodeScopeLevel);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCodeScopeLevel);
            }
        }

        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtWarehouseCode.ID, out My_DataRow,
                0, 0, txtWarehouseCode.Text.Trim(), 0, false, true, true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;
            hdfWarehouseID.Value = My_DataRow["ID"].ToString();
            txtWarehouseCode.Text = My_DataRow["Code"].ToString();
            txtWarehouse.Text = My_DataRow["Description"].ToString();
            if (hdfWarehouseID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
            }
        }

        protected void txtWarehouseCodeScopeLevel_WH_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCodeScopeLevelWH.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtWarehouseCodeScopeLevelWH.ID, out My_DataRow,
                0, 0, txtWarehouseCodeScopeLevel.Text.Trim(), 0, false, true, true, true, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;
            hdfWarehouseIDScopeLevelWH.Value = My_DataRow["ID"].ToString();
            txtWarehouseCodeScopeLevelWH.Text = My_DataRow["Code"].ToString();
            txtWarehouseScopeLevelWH.Text = My_DataRow["Description"].ToString();
            if (hdfWarehouseIDScopeLevelWH.Value != "")
            {
                if (pnlItemInformation.Visible)
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCodeScopeLevelWH);
            }
        }

        protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            ViewState["ItemCategory"] = 0;
            ViewState["ItemGroup"] = 0;
            ViewState["ItemType"] = 0;

            Set_Grid_Value_From_DataSet_Item(grdItemInformation, Convert.ToInt32(ViewState["ItemCategory"]), Convert.ToInt32(ViewState["ItemGroup"]), Convert.ToInt32(ViewState["ItemType"]), true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
            txtItemCategory.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void txtItemCategoryCodeScopeLevelWise_TextChanged(object sender, EventArgs e)
        {
            hdfItemIDScopeLevelWise.Value = "";
            txtItemCodeScopeLevelWise.Text = "";
            txtItemScopeLevelWise.Text = "";

            ViewState["ItemCategorySL"] = 0;
            ViewState["ItemGroupSL"] = 0;
            ViewState["ItemTypeSL"] = 0;

            Set_Grid_Value_From_DataSet_Item(grdItemInformationScopeLevelWise, Convert.ToInt32(ViewState["ItemCategorySL"]), Convert.ToInt32(ViewState["ItemGroupSL"]), Convert.ToInt32(ViewState["ItemTypeSL"]), true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCodeScopeLevelWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCodeScopeLevelWise.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfItemCategoryIDScopeLevelWise.Value = My_DataRow["ID"].ToString();
            txtItemCategoryCodeScopeLevelWise.Text = My_DataRow["Code"].ToString();
            txtItemCategoryScopeLevelWise.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeScopeLevelWise);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeScopeLevelWise);
            }
        }

        #endregion

        //Removed//
        //protected void imgbtnItemGroupIGWise_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtItemGroupCodeIGWise_TextChanged(sender, e);
        //}
        //Removed//

        //Removed//
        //protected void txtItemGroupCodeIGWise_TextChanged(object sender, EventArgs e)
        //{
        //    Set_Grid_Value_From_DataSet_ItemGroupIGWise(true);

        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCodeIGWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCodeIGWise.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;
        //    hdfItemGroupIDIGWise.Value = My_DataRow["ID"].ToString();
        //    txtItemGroupCodeIGWise.Text = My_DataRow["Code"].ToString();
        //    txtItemGroupIGWise.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeIGWise);
        //    }
        //}
        //Removed//

        //Removed//
        //protected void imgbtnItemCategoryICWise_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtItemCategoryCodeICWise_TextChanged(sender, e);
        //}
        //Removed//

        //Removed
        //protected void txtItemCategoryCodeICWise_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCodeICWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCodeICWise.ID, out My_DataRow);

        //    ViewState["ImageButtonClicked"] = false;
        //    hdfItemCategoryIDICWise.Value = My_DataRow["ID"].ToString();
        //    txtItemCategoryCodeICWise.Text = My_DataRow["Code"].ToString();
        //    txtItemCategoryICWise.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeICWise);
        //    }
        //}
        //Removed

        //#region Text_Change [Item Wise OU Wise]

        //protected void imgbtnItemOUWise_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtItemCodeOUWise_TextChanged(sender, e);
        //}

        //protected void imgbtnItemTypeOUWise_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtItemTypeCodeOUWise_TextChanged(sender, e);
        //}

        //protected void imgbtnItemGroupOUWise_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtItemGroupCodeOUWise_TextChanged(sender, e);
        //}

        //protected void imgbtnItemCategoryOUWise_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtItemCategoryCodeOUWise_TextChanged(sender, e);
        //}

        //protected void imgbtnOrganizationUnitItemWise_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtOrganizationUnitCodeItemWise_TextChanged(sender, e);
        //}

        //protected void txtItemCodeOUWise_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    DataRow My_DataRow = null;
        //    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCodeOUWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCodeOUWise.ID, out My_DataRow,
        //    //    objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, 0, objLogin_Information.LoginSalesOrganizationID, 0, 0, 0, txtItemCodeOUWise.Text.Trim(), false, true, Convert.ToInt32(hdfItemCategoryIDOUWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDOUWise.Value), Convert.ToInt32(hdfItemGroupIDOUWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDOUWise.Value), Convert.ToInt32(hdfItemTypeIDOUWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDOUWise.Value), BL_Common.Common.Enum_SituationID.Seven);

        //    ViewState["ImageButtonClicked"] = false;
        //    hdfItemIDOUWise.Value = My_DataRow["ID"].ToString();
        //    txtItemCodeOUWise.Text = My_DataRow["Code"].ToString();
        //    txtItemOUWise.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeItemWise);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeOUWise);
        //    }
        //}

        //protected void txtItemTypeCodeOUWise_TextChanged(object sender, EventArgs e)
        //{
        //    hdfItemIDOUWise.Value = "";
        //    txtItemCodeOUWise.Text = "";
        //    txtItemOUWise.Text = "";

        //    ViewState["ItemCategory1"] = 0;
        //    ViewState["ItemGroup1"] = 0;
        //    ViewState["ItemType1"] = 0;

        //    //Set_Grid_Value_From_DataSet_ItemOUWise(Convert.ToInt32(ViewState["ItemCategory1"]), Convert.ToInt32(ViewState["ItemGroup1"]), Convert.ToInt32(ViewState["ItemType1"]), true);

        //    DataRow My_DataRow = null;
        //    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCodeOUWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCodeOUWise.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;

        //    //hdfItemTypeIDOUWise.Value = My_DataRow["ID"].ToString();
        //    //txtItemTypeCodeOUWise.Text = My_DataRow["Code"].ToString();
        //    //txtItemTypeOUWise.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeOUWise);
        //    }
        //    else
        //    {
        //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeOUWise);
        //    }
        //}

        //protected void txtItemGroupCodeOUWise_TextChanged(object sender, EventArgs e)
        //{
        //    hdfItemIDOUWise.Value = "";
        //    txtItemCodeOUWise.Text = "";
        //    txtItemOUWise.Text = "";

        //    ViewState["ItemCategory1"] = 0;
        //    ViewState["ItemGroup1"] = 0;
        //    ViewState["ItemType1"] = 0;

        //    Set_Grid_Value_From_DataSet_ItemOUWise(Convert.ToInt32(ViewState["ItemCategory1"]), Convert.ToInt32(ViewState["ItemGroup1"]), Convert.ToInt32(ViewState["ItemType1"]), true);
        //    DataRow My_DataRow = null;
        //    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCodeOUWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCodeOUWise.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;

        //    //hdfItemGroupIDOUWise.Value = My_DataRow["ID"].ToString();
        //    //txtItemGroupCodeOUWise.Text = My_DataRow["Code"].ToString();
        //    //txtItemGroupOUWise.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() == "")
        //    {
        //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeOUWise);
        //    }
        //    else
        //    {
        //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeOUWise);
        //    }
        //}

        //protected void txtItemCategoryCodeOUWise_TextChanged(object sender, EventArgs e)
        //{
        //    hdfItemIDOUWise.Value = "";
        //    txtItemCodeOUWise.Text = "";
        //    txtItemOUWise.Text = "";

        //    ViewState["ItemCategory1"] = 0;
        //    ViewState["ItemGroup1"] = 0;
        //    ViewState["ItemType1"] = 0;

        //    Set_Grid_Value_From_DataSet_ItemOUWise(Convert.ToInt32(ViewState["ItemCategory1"]), Convert.ToInt32(ViewState["ItemGroup1"]), Convert.ToInt32(ViewState["ItemType1"]), true);

        //    DataRow My_DataRow = null;
        //    //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCodeOUWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCodeOUWise.ID, out My_DataRow);

        //    ViewState["ImageButtonClicked"] = false;
        //    //hdfItemCategoryIDOUWise.Value = My_DataRow["ID"].ToString();
        //    //txtItemCategoryCodeOUWise.Text = My_DataRow["Code"].ToString();
        //    //txtItemCategoryCodeOUWise.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        if (optItem.Checked == true)
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeOUWise);
        //        }
        //        else if (optItemCategory.Checked == true)
        //        {
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
        //        }
        //    }
        //    else
        //    {
        //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeOUWise);
        //    }
        //}

        //protected void txtOrganizationUnitCodeItemWise_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCodeItemWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCodeItemWise.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCodeItemWise.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
        //    ViewState["ImageButtonClicked"] = false;

        //    hdfOrganizationUnitIDItemWise.Value = My_DataRow["ID"].ToString();
        //    txtOrganizationUnitCodeItemWise.Text = My_DataRow["Code"].ToString();
        //    txtOrganizationUnitItemWise.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeItemWise);
        //    }
        //}

        //#endregion

        #region [OrganizationUnit]

        //Removed//
        //protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtOrganizationUnitCode_TextChanged(sender, e);
        //}
        //Removed//

        protected void imgbtnOrganizationUnitScopeLevel_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCodeScopeLevel_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnitScopeLevel_OU_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCodeScopeLevel_OU_TextChanged(sender, e);
        }

        //Removed//
        //protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        //{
        //    //1
        //    DataRow My_DataRow;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow,  objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
        //    ViewState["ImageButtonClicked"] = false;

        //    hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
        //    txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
        //    txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
        //    }
        //}
        //Removed//

        protected void txtOrganizationUnitCodeScopeLevel_TextChanged(object sender, EventArgs e)
        {
            //1
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCodeScopeLevel.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCodeScopeLevel.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCodeScopeLevel.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;

            hdfOrganizationUnitIDScopeLevel.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCodeScopeLevel.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnitScopeLevel.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeScopeLevel);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeScopeLevel);
            }
        }

        protected void txtOrganizationUnitCodeScopeLevel_OU_TextChanged(object sender, EventArgs e)
        {
            //1
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCodeScopeLevelOU.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCodeScopeLevelOU.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCodeScopeLevelOU.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;

            hdfOrganizationUnitIDScopeLevelOU.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCodeScopeLevelOU.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnitScopeLevelOU.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                if (pnlItemInformation.Visible)
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeScopeLevelOU);
            }
        }

        //Removed//
        //protected void imgbtnOrganizationUnitWithoutGrid_Click(object sender, EventArgs e)
        //{
        //    //3
        //    ViewState["ImageButtonClicked"] = true;
        //    txtOrganizationUnitCodeWithoutGrid_TextChanged(sender, e);
        //}

        //protected void txtOrganizationUnitCodeWithoutGrid_TextChanged(object sender, EventArgs e)
        //{
        //    //2
        //    DataRow My_DataRow;
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCodeWithoutGrid.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCodeWithoutGrid.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCodeWithoutGrid.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
        //    ViewState["ImageButtonClicked"] = false;

        //    hdfOrganizationUnitIDWithoutGrid.Value = My_DataRow["ID"].ToString();
        //    txtOrganizationUnitCodeWithoutGrid.Text = My_DataRow["Code"].ToString();
        //    txtOrganizationUnitWithoutGrid.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeWithoutGrid);
        //    }
        //}
        //Removed//
        #endregion

        #region Text_Change [Company]
        //Removed//
        //protected void imgbtnCompany_click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtCompanyCode_TextChanged(sender, e);
        //}
        //Removed//
        protected void imgbtnCompanyWithoutChk_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCodeWithoutChk_TextChanged(sender, e);
        }

        protected void imgbtnCompanyScopeLevel_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCodeScopeLevel_TextChanged(sender, e);
        }

        protected void imgbtnCompanyWithGrid_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCodeWithGrid_TextChanged(sender, e);
        }


        protected void imgbtnCompanyScopeLevel_CMPY_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCodeScopeLevel_CMPY_TextChanged(sender, e);
        }

        //Removed//
        //protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;
        //    hdfCompanyID.Value = My_DataRow["ID"].ToString();
        //    txtCompanyCode.Text = My_DataRow["Code"].ToString();
        //    txtCompany.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
        //    }
        //}
        //Removed//

        protected void txtCompanyCodeWithoutChk_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCodeWithoutChk.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCodeWithoutChk.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyIDWithoutChk.Value = My_DataRow["ID"].ToString();
            txtCompanyCodeWithoutChk.Text = My_DataRow["Code"].ToString();
            txtCompanyWithoutChk.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeWithoutChk);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeWithoutChk);
            }
        }

        protected void txtCompanyCodeScopeLevel_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCodeScopeLevel.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCodeScopeLevel.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyIDScopeLevel.Value = My_DataRow["ID"].ToString();
            txtCompanyCodeScopeLevel.Text = My_DataRow["Code"].ToString();
            txtCompanyScopeLevel.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeScopeLevel);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeScopeLevel);
            }
        }

        protected void txtUOMCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtUOMCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtUOMCode.ID, out My_DataRow);
            hdfUOMID.Value = My_DataRow["ID"].ToString();
            txtUOMCode.Text = My_DataRow["Code"].ToString();
            txtUOM.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeScopeLevelWise);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUOMCode);
            }
        }

        protected void txtCompanyCodeWithGrid_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCodeWithGrid.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCodeWithGrid.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyIDWithGrid.Value = My_DataRow["ID"].ToString();
            txtCompanyCodeWithGrid.Text = My_DataRow["Code"].ToString();
            txtCompanyWithGrid.Text = My_DataRow["Description"].ToString();



            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeWithGrid);
            }
        }

        protected void txtCompanyCodeScopeLevel_CMPY_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCodeScopeLevelCMPY.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCodeScopeLevelCMPY.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfCompanyIDScopeLevelCMPY.Value = My_DataRow["ID"].ToString();
            txtCompanyCodeScopeLevelCMPY.Text = My_DataRow["Code"].ToString();
            txtCompanyScopeLevelCMPY.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeScopeLevelCMPY);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeScopeLevelCMPY);
            }
        }


        #endregion

        //Removed//
        //protected void optItemGroup_CheckedChanged(object sender, EventArgs e)
        //{
        //    Set_Item_Info_From_Selected_Option();
        //}

        //protected void optItemCategory_CheckedChanged(object sender, EventArgs e)
        //{
        //    Set_Item_Info_From_Selected_Option();
        //}

        //protected void optItem_CheckedChanged(object sender, EventArgs e)
        //{
        //    Set_Item_Info_From_Selected_Option();
        //}
        //Removed//
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //Removed//
        //protected void Set_Item_Info_From_Selected_Option()
        //{
        //    if (optItem1.Checked == true)
        //    {
        //        pnlItemGroupInformation.Visible = false;
        //        pnlItemCategoryInformation.Visible = false;
        //        pnlItemInformation.Visible = true;
        //    }
        //    else if (optItemCategory1.Checked == true)
        //    {
        //        pnlItemCategoryInformation.Visible = true;
        //        pnlItemGroupInformation.Visible = false;
        //        pnlItemInformation.Visible = false;
        //    }
        //    else if (optItemGroup1.Checked == true)
        //    {
        //        pnlItemGroupInformation.Visible = true;
        //        pnlItemInformation.Visible = false;
        //        pnlItemCategoryInformation.Visible = false;
        //    }
        //    Set_Control_SelectionTypeItemGroupIGWise();
        //    Set_Control_SelectionTypeItemCategoryICWise();
        //    Set_Control_SelectionTypeItem();
        //}

        //protected void optItem1_CheckedChanged(object sender, EventArgs e)
        //{
        //    Set_Item_Info_StockValueWise_From_Selected_Option();
        //}

        //protected void optItemCategory1_CheckedChanged(object sender, EventArgs e)
        //{
        //    Set_Item_Info_StockValueWise_From_Selected_Option();
        //}

        //protected void optWarehouse_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (optWarehouse.Checked == true)
        //    {
        //        optOrgunit.Checked = false;
        //        Pnlwarehouse.Visible = true;
        //        lblSelectionTypeOrganizationUnit.Visible = false;
        //        cmbSelectionTypeOrganizationUnit.Visible = false;
        //        lblOrganizationUnit.Visible = false;
        //        txtOrganizationUnitCode.Visible = false;
        //        imgbtnOrganizationUnit.Visible = false;
        //        txtOrganizationUnit.Visible = false;
        //        Set_Grid_Value_From_DataSet_Warehouse(grdOrganizationUnitInformation, 0, true);
        //        SelectionTypeWarehouseChange();

        //    }
        //    Set_Orgunit_warehousecolumn();
        //}
        //protected void optOrgunit_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (optOrgunit.Checked == true)
        //    {
        //        optWarehouse.Checked = false;
        //        Pnlwarehouse.Visible = false;
        //        lblSelectionTypeOrganizationUnit.Visible = true;
        //        cmbSelectionTypeOrganizationUnit.Visible = true;
        //        lblOrganizationUnit.Visible = true;
        //        txtOrganizationUnitCode.Visible = true;
        //        imgbtnOrganizationUnit.Visible = true;
        //        txtOrganizationUnit.Visible = true;
        //        Set_Grid_Value_From_DataSet_OrganziationUnit(grdOrganizationUnitInformation, 0, true);
        //        SelectionTypeOrganizationUnitChange();
        //    }
        //    Set_Orgunit_warehousecolumn();
        //}
        //protected void optItemGroup1_CheckedChanged(object sender, EventArgs e)
        //{
        //    Set_Item_Info_StockValueWise_From_Selected_Option();
        //}

        //protected void optOrganizationUnit_CheckedChanged(object sender, EventArgs e)
        //{
        //    Set_Item_Info_StockValueWise_From_Selected_Option();
        //}
        //Removed//
        //Removed//
        //protected void Set_Item_Info_StockValueWise_From_Selected_Option()
        //{
        //    if (optItem1.Checked == true)
        //    {
        //        pnlOrganizationUnitInformation.Visible = false;
        //        pnlItemInformation.Visible = true;
        //        pnlItemGroupInformation.Visible = false;
        //        pnlItemCategoryInformation.Visible = false;
        //    }
        //    else if (optItemCategory1.Checked == true)
        //    {
        //        pnlOrganizationUnitInformation.Visible = false;
        //        pnlItemInformation.Visible = false;
        //        pnlItemGroupInformation.Visible = false;
        //        pnlItemCategoryInformation.Visible = true;
        //    }
        //    else if (optItemGroup1.Checked == true)
        //    {
        //        pnlOrganizationUnitInformation.Visible = false;
        //        pnlItemInformation.Visible = false;
        //        pnlItemGroupInformation.Visible = true;
        //        pnlItemCategoryInformation.Visible = false;
        //    }
        //    else if (optOrganizationUnit.Checked == true)
        //    {
        //        pnlOrganizationUnitInformation.Visible = true;
        //        pnlItemInformation.Visible = false;
        //        //Removed//pnlItemGroupInformation.Visible = false;
        //        //Removed//pnlItemCategoryInformation.Visible = false;
        //    }
        //    Set_Control_SelectionTypeOrganizationUnit();
        //    //Removed//Set_Control_SelectionTypeItemGroupIGWise();
        //    //Removed//Set_Control_SelectionTypeItemCategoryICWise();
        //    Set_Control_SelectionTypeItem();
        //}
        //Removed//
        //Removed//
        //protected void Set_Orgunit_warehousecolumn()
        //{
        //    if (optOrgunit.Checked == true)
        //    {
        //        //grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_WarehouseID].Visible = false;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_WarehouseCode].Visible = false;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_WarehouseDescription].Visible = false;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_WarehouseDescription1].Visible = false;
        //        //grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitID].Visible = true;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitCode].Visible = true;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit].Visible = true;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = false;
        //        optWarehouse.Checked = false;
        //    }
        //    if (optWarehouse.Checked == true)
        //    {
        //        //grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_WarehouseID].Visible = true;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_WarehouseCode].Visible = true;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_WarehouseDescription].Visible = true;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_WarehouseDescription1].Visible = false;
        //        //  grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitID].Visible = false;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitCode].Visible = false;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit].Visible = false;
        //        grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = false;
        //        optOrgunit.Checked = false;
        //    }


        //    grdOrganizationUnitInformation.Rebind();
        //}
        //Removed//
        //protected void Set_Item_Info_From_Selected_Option()
        //{
        //    if (optItemGroup.Checked == true)
        //    {
        //        pnlItemInformation.Visible = false;
        //        pnlItemGroupInformation.Visible = true;
        //        pnlItemCategoryInformation.Visible = false;
        //        //lblItemTypeOUWise.Visible = false;
        //        //hdfItemTypeIDOUWise.Value = "";
        //        //txtItemTypeCodeOUWise.Text = "";
        //        //txtItemTypeOUWise.Text = "";
        //        //txtItemTypeCodeOUWise.Visible = false;
        //        //txtItemTypeOUWise.Visible = false;
        //        //imgbtnItemTypeOUWise.Visible = false;

        //        //lblItemGroupOUWise.Visible = true;
        //        //hdfItemGroupIDIGWise.Value = "";
        //        //txtItemGroupCodeOUWise.Text = "";
        //        //txtItemGroupOUWise.Text = "";
        //        //txtItemGroupCodeOUWise.Visible = true;
        //        //txtItemGroupOUWise.Visible = true;
        //        //imgbtnItemGroupOUWise.Visible = true;

        //        //lblItemCategoryOUWise.Visible = false;
        //        //hdfItemCategoryIDOUWise.Value = "";
        //        //txtItemCategoryCodeOUWise.Text = "";
        //        //txtItemCategoryOUWise.Text = "";
        //        //txtItemCategoryCodeOUWise.Visible = false;
        //        //txtItemCategoryOUWise.Visible = false;
        //        //imgbtnItemCategoryOUWise.Visible = false;

        //        //lblItemOUWise.Visible = false;
        //        //hdfItemIDOUWise.Value = "";
        //        //txtItemCodeOUWise.Text = "";
        //        //txtItemOUWise.Text = "";
        //        //txtItemCodeOUWise.Visible = false;
        //        //txtItemOUWise.Visible = false;
        //        //imgbtnItemOUWise.Visible = false;

        //        //grdItemGroupInformationOUWise.Visible = true;
        //        //grdItemCategoryInformationOUWise.Visible = false;
        //        //grdItemInformationOUWise.Visible = false;
        //    }
        //    else if (optItemCategory.Checked == true)
        //    {
        //        pnlItemInformation.Visible = false;
        //        pnlItemGroupInformation.Visible = false;
        //        pnlItemCategoryInformation.Visible = true;
        //        //lblItemTypeOUWise.Visible = false;
        //        //hdfItemTypeIDOUWise.Value = "";
        //        //txtItemTypeCodeOUWise.Text = "";
        //        //txtItemTypeOUWise.Text = "";
        //        //txtItemTypeCodeOUWise.Visible = false;
        //        //txtItemTypeOUWise.Visible = false;
        //        //imgbtnItemTypeOUWise.Visible = false;

        //        //lblItemGroupOUWise.Visible = false;
        //        //hdfItemGroupIDIGWise.Value = "";
        //        //txtItemGroupCodeOUWise.Text = "";
        //        //txtItemGroupOUWise.Text = "";
        //        //txtItemGroupCodeOUWise.Visible = false;
        //        //txtItemGroupOUWise.Visible = false;
        //        //imgbtnItemGroupOUWise.Visible = false;

        //        //lblItemCategoryOUWise.Visible = true;
        //        //hdfItemCategoryIDOUWise.Value = "";
        //        //txtItemCategoryCodeOUWise.Text = "";
        //        //txtItemCategoryOUWise.Text = "";
        //        //txtItemCategoryCodeOUWise.Visible = true;
        //        //txtItemCategoryOUWise.Visible = true;
        //        //imgbtnItemCategoryOUWise.Visible = true;

        //        //lblItemOUWise.Visible = false;
        //        //hdfItemIDOUWise.Value = "";
        //        //txtItemCodeOUWise.Text = "";
        //        //txtItemOUWise.Text = "";
        //        //txtItemCodeOUWise.Visible = false;
        //        //txtItemOUWise.Visible = false;
        //        //imgbtnItemOUWise.Visible = false;

        //        //grdItemGroupInformationOUWise.Visible = false;
        //        //grdItemCategoryInformationOUWise.Visible = true;
        //        //grdItemInformationOUWise.Visible = false;
        //    }
        //    else if (optItem.Checked == true)
        //    {
        //        pnlItemInformation.Visible = true;
        //        pnlItemGroupInformation.Visible = false;
        //        pnlItemCategoryInformation.Visible = false;
        //        //lblItemTypeOUWise.Visible = true;
        //        //hdfItemTypeIDOUWise.Value = "";
        //        //txtItemTypeCodeOUWise.Text = "";
        //        //txtItemTypeOUWise.Text = "";
        //        //txtItemTypeCodeOUWise.Visible = true;
        //        //txtItemTypeOUWise.Visible = true;
        //        //imgbtnItemTypeOUWise.Visible = true;

        //        //lblItemGroupOUWise.Visible = true;
        //        //hdfItemGroupIDIGWise.Value = "";
        //        //txtItemGroupCodeOUWise.Text = "";
        //        //txtItemGroupOUWise.Text = "";
        //        //txtItemGroupCodeOUWise.Visible = true;
        //        //txtItemGroupOUWise.Visible = true;
        //        //imgbtnItemGroupOUWise.Visible = true;

        //        //lblItemCategoryOUWise.Visible = true;
        //        //hdfItemCategoryIDOUWise.Value = "";
        //        //txtItemCategoryCodeOUWise.Text = "";
        //        //txtItemCategoryOUWise.Text = "";
        //        //txtItemCategoryCodeOUWise.Visible = true;
        //        //txtItemCategoryOUWise.Visible = true;
        //        //imgbtnItemCategoryOUWise.Visible = true;

        //        //lblItemOUWise.Visible = true;
        //        //hdfItemIDOUWise.Value = "";
        //        //txtItemCodeOUWise.Text = "";
        //        //txtItemOUWise.Text = "";
        //        //txtItemCodeOUWise.Visible = true;
        //        //txtItemOUWise.Visible = true;
        //        //imgbtnItemOUWise.Visible = true;

        //        //grdItemGroupInformationOUWise.Visible = false;
        //        //grdItemCategoryInformationOUWise.Visible = false;
        //        //grdItemInformationOUWise.Visible = true;
        //    }
        //    SelectionTypeItem_OUWiseChange();
        //}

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Stock);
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
                                #region Case Organization Unit
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        //Removed//
                                        //if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfOrganizationUnitID);
                                        //    varControlArrayList.Add(txtOrganizationUnitCode);
                                        //    varControlArrayList.Add(txtOrganizationUnit);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                        //    if (hdfOrganizationUnitID.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                        //    }
                                        //}
                                        //else if (varSearchComponent[2].ToString() == txtOrganizationUnitCodeWithoutGrid.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfOrganizationUnitIDWithoutGrid);
                                        //    varControlArrayList.Add(txtOrganizationUnitCodeWithoutGrid);
                                        //    varControlArrayList.Add(txtOrganizationUnitWithoutGrid);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                        //    if (hdfOrganizationUnitIDWithoutGrid.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeWithoutGrid);
                                        //    }
                                        //}
                                        //else 
                                        //Removed//
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCodeScopeLevel.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitIDScopeLevel);
                                            varControlArrayList.Add(txtOrganizationUnitCodeScopeLevel);
                                            varControlArrayList.Add(txtOrganizationUnitScopeLevel);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitIDScopeLevel.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeScopeLevel);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeScopeLevel);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtOrganizationUnitCodeScopeLevelOU.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitIDScopeLevelOU);
                                            varControlArrayList.Add(txtOrganizationUnitCodeScopeLevelOU);
                                            varControlArrayList.Add(txtOrganizationUnitScopeLevelOU);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitIDScopeLevelOU.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeScopeLevelOU);
                                            }
                                        }
                                        //else if (varSearchComponent[2].ToString() == txtOrganizationUnitCodeItemWise.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfOrganizationUnitIDItemWise);
                                        //    varControlArrayList.Add(txtOrganizationUnitCodeItemWise);
                                        //    varControlArrayList.Add(txtOrganizationUnitItemWise);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                        //    if (hdfOrganizationUnitIDItemWise.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeItemWise);
                                        //    }
                                        //}
                                    }
                                    break;

                                #endregion

                                #region Case Company
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        //Removed//
                                        //if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfCompanyID);
                                        //    varControlArrayList.Add(txtCompanyCode);
                                        //    varControlArrayList.Add(txtCompany);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //    if (hdfCompanyID.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                        //    }
                                        //}
                                        //else
                                        //Removed//
                                        if (varSearchComponent[2].ToString() == txtCompanyCodeWithoutChk.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyIDWithoutChk);
                                            varControlArrayList.Add(txtCompanyCodeWithoutChk);
                                            varControlArrayList.Add(txtCompanyWithoutChk);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyIDWithoutChk.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeWithoutChk);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeWithoutChk);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtCompanyCodeScopeLevel.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyIDScopeLevel);
                                            varControlArrayList.Add(txtCompanyCodeScopeLevel);
                                            varControlArrayList.Add(txtCompanyScopeLevel);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyIDScopeLevel.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeScopeLevel);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeScopeLevel);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtCompanyCodeScopeLevelCMPY.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyIDScopeLevelCMPY);
                                            varControlArrayList.Add(txtCompanyCodeScopeLevelCMPY);
                                            varControlArrayList.Add(txtCompanyScopeLevelCMPY);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyIDScopeLevelCMPY.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeScopeLevelCMPY);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtCompanyCodeWithGrid.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyIDWithGrid);
                                            varControlArrayList.Add(txtCompanyCodeWithGrid);
                                            varControlArrayList.Add(txtCompanyWithGrid);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCompanyIDWithGrid.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCodeWithGrid);
                                            }
                                        }
                                    }
                                    break;
                                #endregion

                                #region Case Item Group

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                    {
                                        //Removed//
                                        //if (varSearchComponent[2].ToString() == txtItemGroupCodeIGWise.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfItemGroupIDIGWise);
                                        //    varControlArrayList.Add(txtItemGroupCodeIGWise);
                                        //    varControlArrayList.Add(txtItemGroupIGWise);
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                        //    if (hdfItemGroupIDIGWise.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeIGWise);
                                        //    }
                                        //}
                                        //Removed//else 
                                        if (varSearchComponent[2].ToString() == txtItemGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemGroupID);
                                            varControlArrayList.Add(txtItemGroupCode);
                                            varControlArrayList.Add(txtItemGroup);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemGroupID.Value != "")
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtItemGroupCodeScopeLevelWise.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemGroupIDScopeLevelWise);
                                            varControlArrayList.Add(txtItemGroupCodeScopeLevelWise);
                                            varControlArrayList.Add(txtItemGroupScopeLevelWise);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemGroupIDScopeLevelWise.Value != "")
                                            {
                                                hdfItemIDScopeLevelWise.Value = "";
                                                txtItemCodeScopeLevelWise.Text = "";
                                                txtItemScopeLevelWise.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeScopeLevelWise);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeScopeLevelWise);
                                            }
                                        }
                                        //else if (varSearchComponent[2].ToString() == txtItemGroupCodeOUWise.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfItemGroupIDOUWise);
                                        //    varControlArrayList.Add(txtItemGroupCodeOUWise);
                                        //    varControlArrayList.Add(txtItemGroupOUWise);
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                        //    if (hdfItemGroupIDOUWise.Value != "")
                                        //    {
                                        //        hdfItemIDOUWise.Value = "";
                                        //        txtItemCodeOUWise.Text = "";
                                        //        txtItemOUWise.Text = "";

                                        //        if (optItem.Checked == true)
                                        //        {
                                        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeOUWise);
                                        //        }
                                        //        else if (optItemGroup.Checked == true)
                                        //        {
                                        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                        //        }
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeOUWise);
                                        //    }
                                        //}

                                    }
                                    break;
                                #endregion

                                #region Case Item Category

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                    {
                                        //Removed//
                                        //if (varSearchComponent[2].ToString() == txtItemCategoryCodeICWise.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfItemCategoryIDICWise);
                                        //    varControlArrayList.Add(txtItemCategoryCodeICWise);
                                        //    varControlArrayList.Add(txtItemCategoryICWise);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                        //    if (hdfItemCategoryIDICWise.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeICWise);
                                        //    }
                                        //}
                                        //Removed//else 
                                        if (varSearchComponent[2].ToString() == txtItemCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemCategoryID);
                                            varControlArrayList.Add(txtItemCategoryCode);
                                            varControlArrayList.Add(txtItemCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemCategoryID.Value != "")
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtItemCategoryCodeScopeLevelWise.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemCategoryIDScopeLevelWise);
                                            varControlArrayList.Add(txtItemCategoryCodeScopeLevelWise);
                                            varControlArrayList.Add(txtItemCategoryScopeLevelWise);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemCategoryIDScopeLevelWise.Value != "")
                                            {
                                                hdfItemIDScopeLevelWise.Value = "";
                                                txtItemCodeScopeLevelWise.Text = "";
                                                txtItemScopeLevelWise.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeScopeLevelWise);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeScopeLevelWise);
                                            }
                                        }
                                        //else if (varSearchComponent[2].ToString() == txtItemCategoryCodeOUWise.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfItemCategoryIDOUWise);
                                        //    varControlArrayList.Add(txtItemCategoryCodeOUWise);
                                        //    varControlArrayList.Add(txtItemCategoryOUWise);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                        //    if (hdfItemCategoryIDOUWise.Value != "")
                                        //    {
                                        //        hdfItemIDOUWise.Value = "";
                                        //        txtItemCodeOUWise.Text = "";
                                        //        txtItemOUWise.Text = "";

                                        //        if (optItem.Checked == true)
                                        //        {
                                        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeOUWise);
                                        //        }
                                        //        else if (optItemCategory.Checked == true)
                                        //        {
                                        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                        //        }
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeOUWise);
                                        //    }
                                        //}
                                    }
                                    break;

                                #endregion

                                #region Case_Item

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemID);
                                            varControlArrayList.Add(txtItemCode);
                                            varControlArrayList.Add(txtItem);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemID.Value != "")
                                            {
                                                if (pnlDuration.Visible == true)
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                                }
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtItemCodeScopeLevelWise.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemIDScopeLevelWise);
                                            varControlArrayList.Add(txtItemCodeScopeLevelWise);
                                            varControlArrayList.Add(txtItemScopeLevelWise);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemIDScopeLevelWise.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItemScopeLevelWise);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeScopeLevelWise);
                                            }
                                        }
                                        //else if (varSearchComponent[2].ToString() == txtItemCodeOUWise.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfItemIDOUWise);
                                        //    varControlArrayList.Add(txtItemCodeOUWise);
                                        //    varControlArrayList.Add(txtItemOUWise);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        //    if (hdfItemIDOUWise.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeItemWise);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeOUWise);
                                        //    }
                                        //}

                                    }
                                    break;

                                #endregion

                                #region Case Item Type
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtItemTypeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemTypeID);
                                            varControlArrayList.Add(txtItemTypeCode);
                                            varControlArrayList.Add(txtItemType);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfItemTypeID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                hdfItemID.Value = "";
                                                txtItemCode.Text = "";
                                                txtItem.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtItemTypeCodeScopeLevelWise.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemTypeIDScopeLevelWise);
                                            varControlArrayList.Add(txtItemTypeCodeScopeLevelWise);
                                            varControlArrayList.Add(txtItemTypeScopeLevelWise);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfItemTypeIDScopeLevelWise.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeScopeLevelWise);
                                            }
                                            else
                                            {
                                                hdfItemIDScopeLevelWise.Value = "";
                                                txtItemCodeScopeLevelWise.Text = "";
                                                txtItemScopeLevelWise.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeScopeLevelWise);
                                            }
                                        }
                                        //else if (varSearchComponent[2].ToString() == txtItemTypeCodeOUWise.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfItemTypeIDOUWise);
                                        //    varControlArrayList.Add(txtItemTypeCodeOUWise);
                                        //    varControlArrayList.Add(txtItemTypeOUWise);
                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                        //    if (hdfItemTypeIDOUWise.Value == "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeOUWise);
                                        //    }
                                        //    else
                                        //    {
                                        //        hdfItemIDOUWise.Value = "";
                                        //        txtItemCodeOUWise.Text = "";
                                        //        txtItemOUWise.Text = "";

                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeOUWise);
                                        //    }
                                        //}
                                    }
                                    break;

                                #endregion

                                #region Case for Movement Type

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfCustomerID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdMovementtype);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplierDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfSupplierID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        //Removed
                                        //if (varSearchComponent[2].ToString() == txtWarehouseCode.ID.ToString())
                                        //{
                                        //    varControlArrayList.Add(hdfWarehouse);
                                        //    varControlArrayList.Add(txtWarehouseCode);
                                        //    varControlArrayList.Add(txtWarehouseDiscription);

                                        //    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                        //    if (hdfWarehouse.Value != "")
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOrganizationUnitInformation);
                                        //    }
                                        //    else
                                        //    {
                                        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                        //    }
                                        //}
                                        //else 
                                        //Removed

                                        if (varSearchComponent[2].ToString() == txtWarehouseCodeScopeLevel.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseIDScopeLevel);
                                            varControlArrayList.Add(txtWarehouseCodeScopeLevel);
                                            varControlArrayList.Add(txtWarehouseScopeLevel);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfWarehouseIDScopeLevel.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCodeScopeLevel);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCodeScopeLevel);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtWarehouseCodeScopeLevelWH.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseIDScopeLevelWH);
                                            varControlArrayList.Add(txtWarehouseCodeScopeLevelWH);
                                            varControlArrayList.Add(txtWarehouseScopeLevelWH);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfWarehouseIDScopeLevelWH.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCodeScopeLevelWH);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtWarehouseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseID);
                                            varControlArrayList.Add(txtWarehouseCode);
                                            varControlArrayList.Add(txtWarehouse);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfWarehouseID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                            }
                                        }
                                    }
                                    break;
                                #endregion

                                #region UOM
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                        if (varSearchComponent[2].ToString() == txtUOMCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfUOMID);
                                            varControlArrayList.Add(txtUOMCode);
                                            varControlArrayList.Add(txtUOM);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfUOMID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeScopeLevelWise);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUOMCode);
                                            }
                                        }
                                    }
                                    break;
                                #endregion

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_TPhysicalInventoryPlan:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPhysicalInventoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPhysicalInventoryID);
                                            varControlArrayList.Add(hdfReferenceID);
                                            varControlArrayList.Add(txtPhysicalInventoryCode);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfPhysicalInventoryID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbAdjustmentType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhysicalInventoryCode);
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
            if ((sender as TextBox).ID == txtStartingDate.ID)
            {
                calStartingDate.VisibleDate = varDate;
                calStartingDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtEndingDate.ID)
            {
                calEndingDate.VisibleDate = varDate;
                calEndingDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtAsOnDate.ID)
            {
                calAsOnDate.VisibleDate = varDate;
                calAsOnDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtCWFromDate.ID)
            {
                calCWFromDate.VisibleDate = varDate;
                calCWFromDate.SelectedDate = varDate;
            }
            else if ((sender as TextBox).ID == txtCWToDate.ID)
            {
                calCWToDate.VisibleDate = varDate;
                calCWToDate.SelectedDate = varDate;
            }
        }

        protected void calStartingDate_SelectionChanged(object sender, EventArgs e)
        {
            pceStartingDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calStartingDate.SelectedDate.ToShortDateString()));
        }

        protected void calEndingDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEndingDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEndingDate.SelectedDate.ToShortDateString()));
        }

        protected void calCWFromDate_SelectionChanged(object sender, EventArgs e)
        {
            pceCWFromDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calCWFromDate.SelectedDate.ToShortDateString()));
        }

        protected void calCWToDate_SelectionChanged(object sender, EventArgs e)
        {
            pceCWToDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calCWToDate.SelectedDate.ToShortDateString()));
        }

        protected void calAsOnDate_SelectionChanged(object sender, EventArgs e)
        {
            pceAsOnDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calAsOnDate.SelectedDate.ToShortDateString()));
        }
    }
}
