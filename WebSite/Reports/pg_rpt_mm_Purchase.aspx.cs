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
    public partial class pg_rpt_mm_Purchase : System.Web.UI.Page
    {
        //*** Replace MM_Tpurchaseorder With the your table name
        //*** Replace WS_materialManagement With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        //*** Changes required if module is different
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_Admin objWS_Admin;

        const byte pconstDataSet_Table_Item = 0;
        const byte pconstDataSet_Table_Item_Detail = 0;

        const byte pconstDataSet_Table_Item_ItemWise = 0;
        const byte pconstDataSet_Table_Item_ItemWise_Detail = 0;

        const byte pconstDataSet_Table_Supplier = 0;
        const byte pconstDataSet_Table_Supplier_Detail = 0;

        const byte pconstDataSet_Table_OrganizationUnit = 0;
        const byte pconstDataSet_Table_OrganizationUnit_Detail = 0;

        const byte pconstDataSet_Table_OrganizationUnit2 = 0;
        const byte pconstDataSet_Table_OrganizationUnit_Detail2 = 0;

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

        const string pconst_grdSupplierInformation_Select = "Select";
        const string pconst_grdSupplierInformation_SupplierID = "SupplierID";
        const string pconst_grdSupplierInformation_SupplierCode = "Code";
        const string pconst_grdSupplierInformation_Supplier = "Description";
        const string pconst_grdSupplierInformation_Supplier1 = "Description1";

        const int pconst_grdSupplierInformation_ColIndex_Select = 0;
        const int pconst_grdSupplierInformation_ColIndex_SupplierID = 1;
        const int pconst_grdSupplierInformation_ColIndex_SupplierCode = 2;
        const int pconst_grdSupplierInformation_ColIndex_Supplier = 3;
        const int pconst_grdSupplierInformation_ColIndex_Supplier1 = 4;

        const string pconst_grdItemInformation1_Select = "Select";
        const string pconst_grdItemInformation1_ItemID = "ItemID";
        const string pconst_grdItemInformation1_ItemCode = "Code";
        const string pconst_grdItemInformation1_Item = "Description";
        const string pconst_grdItemInformation1_Item1 = "Description1";

        const int pconst_grdItemInformation1_ColIndex_Select = 0;
        const int pconst_grdItemInformation1_ColIndex_ItemID = 1;
        const int pconst_grdItemInformation1_ColIndex_ItemCode = 2;
        const int pconst_grdItemInformation1_ColIndex_Item = 3;
        const int pconst_grdItemInformation1_ColIndex_Item1 = 4;

        const string pconst_grdOrganizationUnitInformation_Select = "Select";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnitCode = "Code";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnit = "Description";
        const string pconst_grdOrganizationUnitInformation_OrganizationUnit1 = "Description1";

        const int pconst_grdOrganizationUnitInformation_ColIndex_Select = 0;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitID = 1;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitCode = 2;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit = 3;
        const int pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1 = 4;

        const string pconst_grdOrganizationUnitInformation_OUWise_Select = "Select";
        const string pconst_grdOrganizationUnitInformation_OUWise_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdOrganizationUnitInformation_OUWise_OrganizationUnitCode = "Code";
        const string pconst_grdOrganizationUnitInformation_OUWise_OrganizationUnit = "Description";
        const string pconst_grdOrganizationUnitInformation_OUWise_OrganizationUnit1 = "Description1";

        const int pconst_grdOrganizationUnitInformation_OUWise_ColIndex_Select = 0;
        const int pconst_grdOrganizationUnitInformation_OUWise_ColIndex_OrganizationUnitID = 1;
        const int pconst_grdOrganizationUnitInformation_OUWise_ColIndex_OrganizationUnitCode = 2;
        const int pconst_grdOrganizationUnitInformation_OUWise_ColIndex_OrganizationUnit = 3;
        const int pconst_grdOrganizationUnitInformation_OUWise_ColIndex_OrganizationUnit1 = 4;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvItem.ErrorMessage = (Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvItem1.ErrorMessage = (Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvSupplier.ErrorMessage = (Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvReport.ErrorMessage = (Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                //cvFromToDate.ErrorMessage = (Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString();
                rqfvOrganizationunit.ErrorMessage = (Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvOrganizationunit2.ErrorMessage = (Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                //rqfvReportType.ErrorMessage = (Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
                rqfvCurrency.ErrorMessage = (Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString();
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
                            ajxmngr.Alert((Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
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
                if (pnlSupplierInformation.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[0], pconst_grdSupplierInformation_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSupplierInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (pnlItemWiseOUWiseInformation.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).Tables[0], pconst_grdItemInformation1_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformationItemWise);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    if (Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).Tables[0], pconst_grdOrganizationUnitInformation_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOrganizationUnitInformationOUWise);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }


                if (pnlOrganizationUnitInformation.Visible == true)
                {
                    if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[0], pconst_grdItemInformation1_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdOrganizationUnitInformation);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (pnlDuration.Visible == true)
                {
                    if ((txtStartingDate.Text == "") || (txtEndingDate.Text == ""))
                    {
                        ajxmngr.Alert((Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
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
                        ajxmngr.Alert((Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtStartingDate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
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
                    cmbReport.SelectedItem.Text = "";
                    //cmbReport.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    Set_Default_Value_To_Combo();
                }

                //if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                //{
                //    Set_Default_Value_To_Combo();
                //    Set_Duration_Information(true);
                //}

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    ViewState["ItemCategory1"] = 0;
                    ViewState["ItemGroup1"] = 0;
                    ViewState["ItemType1"] = 0;
                    ViewState["OrganizationUnit"] = 0;
                    hdfItemTypeIDItemWise.Value = "";
                    txtItemTypeItemWise.Text = "";
                    txtItemTypeCodeItemWise.Text = "";
                    hdfItemGroupIDItemWise.Value = "";
                    txtItemGroupCodeItemWise.Text = "";
                    txtItemGroupItemWise.Text = "";
                    hdfItemCategoryIDItemWise.Value = "";
                    txtItemCategoryCodeItemWise.Text = "";
                    txtItemCategoryItemWise.Text = "";
                    hdfItemIDItemWise.Value = "";
                    txtItemCodeItemWise.Text = "";
                    txtItemItemWise.Text = "";

                    hdfOrganizationUnitIDOUWise.Value = "";
                    txtOrganizationUnitCodeOUWise.Text = "";
                    txtOrganizationUnitOUWise.Text = "";

                    Set_Grid_Value_From_DataSet_ItemWise(Convert.ToInt32(ViewState["ItemCategory1"]), Convert.ToInt32(ViewState["ItemGroup1"]), Convert.ToInt32(ViewState["ItemType1"]), true);
                    Set_Grid_Value_From_DataSet_OUWise(Convert.ToInt32(ViewState["OrganizationUnit"]), true);
                    cmbSelectionTypeItemWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    cmbSelectionTypeOUWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlItemWiseOUWiseInformation.Visible == false))
                {
                    ViewState["ItemCategory1"] = 0;
                    ViewState["ItemGroup1"] = 0;
                    ViewState["ItemType1"] = 0;
                    ViewState["OrganizationUnit"] = 0;
                    hdfItemTypeIDItemWise.Value = "";
                    txtItemTypeItemWise.Text = "";
                    txtItemTypeCodeItemWise.Text = "";
                    hdfItemGroupIDItemWise.Value = "";
                    txtItemGroupCodeItemWise.Text = "";
                    txtItemGroupItemWise.Text = "";
                    hdfItemCategoryIDItemWise.Value = "";
                    txtItemCategoryCodeItemWise.Text = "";
                    txtItemCategoryItemWise.Text = "";
                    hdfItemIDItemWise.Value = "";
                    txtItemCodeItemWise.Text = "";
                    txtItemItemWise.Text = "";

                    hdfOrganizationUnitIDOUWise.Value = "";
                    txtOrganizationUnitCodeOUWise.Text = "";
                    txtOrganizationUnitOUWise.Text = "";

                    Set_Grid_Value_From_DataSet_ItemWise(Convert.ToInt32(ViewState["ItemCategory1"]), Convert.ToInt32(ViewState["ItemGroup1"]), Convert.ToInt32(ViewState["ItemType1"]), true);
                    Set_Grid_Value_From_DataSet_OUWise(Convert.ToInt32(ViewState["OrganizationUnit"]), true);
                    cmbSelectionTypeItemWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                    cmbSelectionTypeOUWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);

                }


                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtReceivingWHCode.Enabled = true;
                    txtReceivingWHDescription.Enabled = true;
                    imgbtnReceivingWHCode.Enabled = true;
                    txtReceivingOUCode.Enabled = true;
                    txtReceivingOU.Enabled = true;
                    imgbtnReceivingOUCode.Enabled = true;

                    hdfReceivingOUID.Value = "";
                    txtReceivingOUCode.Text = "";
                    txtReceivingOU.Text = "";

                    hdfReceivingWHID.Value = "";
                    txtReceivingWHCode.Text = "";
                    txtReceivingWHDescription.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (PnlPurchaseorder.Visible == false))
                {
                    txtReceivingWHCode.Enabled = true;
                    txtReceivingWHDescription.Enabled = true;
                    imgbtnReceivingWHCode.Enabled = true;
                    txtReceivingOUCode.Enabled = true;
                    txtReceivingOU.Enabled = true;
                    imgbtnReceivingOUCode.Enabled = true;

                    hdfReceivingOUID.Value = "";
                    txtReceivingOUCode.Text = "";
                    txtReceivingOU.Text = "";

                    hdfReceivingWHID.Value = "";
                    txtReceivingWHCode.Text = "";
                    txtReceivingWHDescription.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    txtRefDocNumber.Text = "";
                    cmbSelectionOrderType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ordertype);
                    cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    SetRefDocComboElements();
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlPendingPurchaseOrder.Visible == false))
                {
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    txtRefDocNumber.Text = "";
                    cmbSelectionOrderType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ordertype);
                    cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    SetRefDocComboElements();
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfPurRefDocID.Value = "";
                    hdfPurRefDocReferenceID.Value = "";
                    txtPurRefDocNumber.Text = "";
                    cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlPurchaseRequestRegisterInfo.Visible == false))
                {
                    hdfPurRefDocID.Value = "";
                    hdfPurRefDocReferenceID.Value = "";
                    txtPurRefDocNumber.Text = "";
                    cmbPurRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfPaytermsalesorder.Value = "";
                    txtPaytermsalesorderCode.Text = "";
                    txtPaytermsalesorder.Text = "";
                    hdfPPOSupplierID.Value = "";
                    txtPPOSupplierCode.Text = "";
                    txtPPOSupplierDescription.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlPaytermAndSupplier.Visible == false))
                {
                    hdfPaytermsalesorder.Value = "";
                    txtPaytermsalesorderCode.Text = "";
                    txtPaytermsalesorder.Text = "";
                    hdfPPOSupplierID.Value = "";
                    txtPPOSupplierCode.Text = "";
                    txtPPOSupplierDescription.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfPreferredSupplierID.Value = "";
                    txtPreferredSupplierCode.Text = "";
                    txtPreferredSupplier.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlPreferredSupplier.Visible == false))
                {
                    hdfPreferredSupplierID.Value = "";
                    txtPreferredSupplierCode.Text = "";
                    txtPreferredSupplier.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfPurchasingOrganisationID.Value = "";
                    hdfPO_CompanyID.Value = "";
                    hdfPO_OrganizationUnitID.Value = "";
                    txtPurchasingOrganisationCode.Text = "";
                    txtPurchasingOrganisationDescription.Text = "";

                    cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    txtRefDocNumber.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlPurchasingOrganisation.Visible == false))
                {
                    hdfPurchasingOrganisationID.Value = "";
                    hdfPO_CompanyID.Value = "";
                    hdfPO_OrganizationUnitID.Value = "";
                    txtPurchasingOrganisationCode.Text = "";
                    txtPurchasingOrganisationDescription.Text = "";

                    cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    hdfRefDocID.Value = "";
                    hdfRefDocReferenceID.Value = "";
                    txtRefDocNumber.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    ViewState["SupplierCategory"] = 0;
                    ViewState["SupplierGroup"] = 0;
                    hdfSupplierGroupID.Value = "";
                    txtSupplierGroupCode.Text = "";
                    txtSupplierGroup.Text = "";
                    hdfSupplierCategoryID.Value = "";
                    txtSupplierCategoryCode.Text = "";
                    txtSupplierCategory.Text = "";
                    hdfSupplierID.Value = "";
                    txtSupplierCode.Text = "";
                    txtSupplier.Text = "";

                    Set_Grid_Value_From_DataSet_Supplier(Convert.ToInt32(ViewState["SupplierCategory"]), Convert.ToInt32(ViewState["SupplierGroup"]), true);
                    cmbSelectionTypeSupplier.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlSupplierInformation.Visible == false))
                {
                    ViewState["SupplierCategory"] = 0;
                    ViewState["SupplierGroup"] = 0;
                    hdfSupplierGroupID.Value = "";
                    txtSupplierGroupCode.Text = "";
                    txtSupplierGroup.Text = "";
                    hdfSupplierCategoryID.Value = "";
                    txtSupplierCategoryCode.Text = "";
                    txtSupplierCategory.Text = "";
                    hdfSupplierID.Value = "";
                    txtSupplierCode.Text = "";
                    txtSupplier.Text = "";

                    Set_Grid_Value_From_DataSet_Supplier(Convert.ToInt32(ViewState["SupplierCategory"]), Convert.ToInt32(ViewState["SupplierGroup"]), true);
                    cmbSelectionTypeSupplier.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    ViewState["ItemCategory"] = 0;
                    ViewState["ItemGroup"] = 0;
                    ViewState["ItemType"] = 0;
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

                    Set_Grid_Value_From_DataSet_Item(Convert.ToInt32(ViewState["ItemCategory"]), Convert.ToInt32(ViewState["ItemGroup"]), Convert.ToInt32(ViewState["ItemType"]), true);
                    cmbSelectionTypeItem.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlItemInformation.Visible == false))
                {
                    ViewState["ItemCategory"] = 0;
                    ViewState["ItemGroup"] = 0;
                    ViewState["ItemType"] = 0;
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

                    Set_Grid_Value_From_DataSet_Item(Convert.ToInt32(ViewState["ItemCategory"]), Convert.ToInt32(ViewState["ItemGroup"]), Convert.ToInt32(ViewState["ItemType"]), true);
                    cmbSelectionTypeItem.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtOrgunitcode.Text = "";
                    txtOrgunit.Text = "";
                    hdfOrgunitID.Value = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (PnlOrganizationtextchange.Visible == false))
                {
                    txtOrgunitcode.Text = "";
                    txtOrgunit.Text = "";
                    hdfOrgunitID.Value = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtRequirementTrackingNumber.Text = "";
                    txtRequisitioneremployeeCode.Text = "";
                    txtRequisitioneremployee.Text = "";
                    hdfRequisitioneremployeeID.Value = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlItem_request.Visible == false))
                {
                    txtRequirementTrackingNumber.Text = "";
                    txtRequisitioneremployeeCode.Text = "";
                    txtRequisitioneremployee.Text = "";
                    hdfRequisitioneremployeeID.Value = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    txtAsOnDate.Text = "";
                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlAsOnDate.Visible == false))
                {
                    txtAsOnDate.Text = "";
                }

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";

                    ViewState["OrganizationUnit2"] = 0;
                    Set_Grid_Value_From_DataSet_OrganziationUnit(Convert.ToInt32(ViewState["OrganizationUnit2"]), true);
                    cmbSelectionTypeOrganizationUnit.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);

                }
                else if ((arrArgumentClearPage.GetUpperBound(0) == -1) && (pnlOrganizationUnitInformation.Visible == false))
                {
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";

                    ViewState["OrganizationUnit2"] = 0;
                    Set_Grid_Value_From_DataSet_OrganziationUnit(Convert.ToInt32(ViewState["OrganizationUnit2"]), true);
                    cmbSelectionTypeOrganizationUnit.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
                }
                //Nikhil
                //Set_Default_Value_To_Combo();
                //Nikhil
                Set_Control_SelectionTypeItem();
                Set_Control_SelectionTypeSupplier();
                Set_Control_SelectionTypeItem1();
                Set_Control_SelectionTypeOUWise();
                Set_Control_SelectionTypeOrganizationUnit();

                Set_Calendar_Property(txtStartingDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtEndingDate, objLogin_Information.ServerDate);
                Set_Calendar_Property(txtAsOnDate, objLogin_Information.ServerDate);

                //chkShowOneTimeSupplier.Checked = false;
                //chkIncludeAdhocItem.Checked = false;
                chkIncludeZeroInformation.Checked = false;
                chkIndividualPages.Checked = false;
                //chkIncludePurchase.Checked = false;
                chkIncludePurchaseReturn.Checked = false;
                chkDisplayOnlyThosePurchaseWhenStockIsNegative.Checked = false;
                //txtAsOnDate.Text = Convert.ToDateTime(objLogin_Information.ServerDate);

                cmbReferenceDocumentType.SelectedValue = "";
                cmbReferenceDocumentTypeCurrency.SelectedValue = "";
                hdfCompanyID.Value = "";
                txtCompanyCode.Text = "";
                txtCompany.Text = "";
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

        #region Search_Detail_Information_Item

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Item
            (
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
                    SQL_MyDataSet_Detail_Information_Item = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["MM_MItem_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Item.Copy();
                    (Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.MM_MItem_QuickSearch(objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, "", false, true,
                                        varItemCategoryID, varItemGroupID, varItemTypeID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Fifteen), out SQL_MyDataSet_Detail_Information_Item, out SQL_My_DataAdapter);
                    Session["MM_MItem_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Item;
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
            int varItemCategoryID,
            int varItemGroupID,
            int varItemTypeID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_Item(varItemCategoryID, varItemGroupID, varItemTypeID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
                    grdItemInformation.VirtualItemCount = (Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail].Rows.Count;
                    grdItemInformation.DataBind();
                    //ViewState["ItemInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion`

        #region Search_Detail_Information_Supplier

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_Supplier
            (
            int varSupplierCategoryID,
            int varSupplierGroupID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_Supplier = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_Supplier = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSupplierInformation);
                    Session["MM_MSupplier_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Supplier.Copy();
                    (Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.Supplier_QuickSearch(objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, "", false, true, 0, 0,
                        varSupplierCategoryID, varSupplierGroupID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information_Supplier, out SQL_My_DataAdapter);
                    Session["MM_MSupplier_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Supplier;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_Supplier = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Supplier

        private void Set_Grid_Value_From_DataSet_Supplier
            (
            int varSupplierCategoryID,
            int varSupplierGroupID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_Supplier(varSupplierCategoryID, varSupplierGroupID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSupplierInformation.DataSource = (Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Supplier_Detail];
                    grdSupplierInformation.VirtualItemCount = (Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Supplier_Detail].Rows.Count;
                    grdSupplierInformation.DataBind();
                    //ViewState["SupplierInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information_ItemWise

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_ItemWise
            (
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
                    SQL_MyDataSet_Detail_Information_Item = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformationItemWise);
                    Session["MM_MItem_Detail_DataSet_ItemWise"] = SQL_MyDataSet_Detail_Information_Item.Copy();
                    (Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_My_DataAdapter;
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                    //*** Screen wise changes for parameter
                    SearchResult = objWS_MaterialManagement.MM_MItem_QuickSearch(objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, "", false, true,
                                        varItemCategoryID, varItemGroupID, varItemTypeID, Convert.ToByte(BL_Common.Common.Enum_SituationID.Fifteen), out SQL_MyDataSet_Detail_Information_Item, out SQL_My_DataAdapter);
                    Session["MM_MItem_Detail_DataSet_ItemWise"] = SQL_MyDataSet_Detail_Information_Item;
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

        #region Set_Grid_Value_From_DataSet_ItemWise

        private void Set_Grid_Value_From_DataSet_ItemWise
            (
            int varItemCategoryID,
            int varItemGroupID,
            int varItemTypeID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_ItemWise(varItemCategoryID, varItemGroupID, varItemTypeID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformationItemWise.DataSource = (Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).Tables[pconstDataSet_Table_Item_ItemWise_Detail];
                    grdItemInformationItemWise.VirtualItemCount = (Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).Tables[pconstDataSet_Table_Item_ItemWise_Detail].Rows.Count;
                    grdItemInformationItemWise.DataBind();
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

        #region Search_Detail_Information_OUWise

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_OUWise
            (
            int varOrganizationUnitID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_OU = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_OU = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOrganizationUnitInformationOUWise);
                    Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] = SQL_MyDataSet_Detail_Information_OU.Copy();
                    (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_MyDataSet_Detail_Adapter;
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information_OU = objWS_Admin.Admin_MOrganizationUnit_WithUser_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_OrganizationUnitPerformanceAnalysis, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, "", out SQL_MyDataSet_Detail_Adapter);

                    //SearchResult = objWS_MaterialManagement.Admin_MOrganizationUnit_QuickSearch(objLogin_Information.LoginCompanyID, varOrganizationUnitID, "", false, true,
                    //                    Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information_OU, out SQL_My_DataAdapter);
                    Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] = SQL_MyDataSet_Detail_Information_OU;
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_OU = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_OUWise

        private void Set_Grid_Value_From_DataSet_OUWise
            (
            int varOrganizationUnitID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_OUWise(varOrganizationUnitID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOrganizationUnitInformationOUWise.DataSource = (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
                    grdOrganizationUnitInformationOUWise.VirtualItemCount = (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).Tables[pconstDataSet_Table_Item_Detail].Rows.Count;
                    grdOrganizationUnitInformationOUWise.DataBind();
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

        #region Search_Detail_Information_OrganziationUnit

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_OrganziationUnit
            (
            int varOrganizationUnitID,
            bool varFromPageLoad
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information2_OU = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information2_OU = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdOrganizationUnitInformation);
                    Session["LO_MOrganizationUnit_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU.Copy();
                    (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                }
                else
                {
                    SqlDataAdapter SQL_MyDataSet_Detail_Adapter;
                    objWS_Admin = new WS_DentaSoft.WS_Admin();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information2_OU = objWS_Admin.Admin_MOrganizationUnit_WithUser_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_OrganizationUnitPerformanceAnalysis, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, "", out SQL_MyDataSet_Detail_Adapter);

                    //SearchResult = objWS_MaterialManagement.Admin_MOrganizationUnit_QuickSearch(objLogin_Information.LoginCompanyID, varOrganizationUnitID, "", false, true,
                    //                    Convert.ToByte(BL_Common.Common.Enum_SituationID.Four), out SQL_MyDataSet_Detail_Information2_OU, out SQL_My_DataAdapter);
                    Session["LO_MOrganizationUnit_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OU;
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
            int varOrganizationUnitID,
            bool varFromPageLoad
            )
        {
            try
            {
                if (Search_Detail_Information_OrganziationUnit(varOrganizationUnitID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdOrganizationUnitInformation.DataSource = (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail];
                    grdOrganizationUnitInformation.VirtualItemCount = (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_Item_Detail].Rows.Count;
                    grdOrganizationUnitInformation.DataBind();
                    //ViewState["OrganizationUnitInformation2_Edit_Row"] = true;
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
            DataSet SQL_MyDataSet_Detail_Information_Item1 = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Supplier = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_OrganizationUnit = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information2_OrganizationUnit = new DataSet();

            try
            {
                if (grdItemInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Item = (DataSet)Session["MM_MItem_Detail_DataSet"];
                    for (int i = 0; i < grdItemInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Item.Tables[pconstDataSet_Table_Item].Rows[i][pconst_grdItemInformation_Select] = (grdItemInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["MM_MItem_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Item;
                }
                if (grdItemInformationItemWise.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Item1 = (DataSet)Session["MM_MItem_Detail_DataSet_ItemWise"];
                    for (int i = 0; i < grdItemInformationItemWise.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Item1.Tables[pconstDataSet_Table_Item_ItemWise].Rows[i][pconst_grdItemInformation1_Select] = (grdItemInformationItemWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["MM_MItem_Detail_DataSet_ItemWise"] = SQL_MyDataSet_Detail_Information_Item1;
                }
                if (grdSupplierInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_Supplier = (DataSet)Session["MM_MSupplier_Detail_DataSet"];
                    for (int i = 0; i < grdSupplierInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_Supplier.Tables[pconstDataSet_Table_Item].Rows[i][pconst_grdSupplierInformation_Select] = (grdSupplierInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["MM_MSupplier_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_Supplier;
                }
                if (grdOrganizationUnitInformationOUWise.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information_OrganizationUnit = (DataSet)Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"];
                    for (int i = 0; i < grdOrganizationUnitInformationOUWise.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information_OrganizationUnit.Tables[pconstDataSet_Table_OrganizationUnit].Rows[i][pconst_grdOrganizationUnitInformation_Select] = (grdOrganizationUnitInformationOUWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] = SQL_MyDataSet_Detail_Information_OrganizationUnit;
                }
                if (grdOrganizationUnitInformation.Items.Count > 0)
                {
                    SQL_MyDataSet_Detail_Information2_OrganizationUnit = (DataSet)Session["LO_MOrganizationUnit_Detail_DataSet"];
                    for (int i = 0; i < grdOrganizationUnitInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information2_OrganizationUnit.Tables[pconstDataSet_Table_OrganizationUnit2].Rows[i][pconst_grdOrganizationUnitInformation_OUWise_Select] = (grdOrganizationUnitInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                    }
                    Session["LO_MOrganizationUnit_Detail_DataSet"] = SQL_MyDataSet_Detail_Information2_OrganizationUnit;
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
                SQL_MyDataSet_Detail_Information_Item1 = null;
                SQL_MyDataSet_Detail_Information_Supplier = null;
                SQL_MyDataSet_Detail_Information_OrganizationUnit = null;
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
            pnlBr1.Visible = true;
            pnlBr2.Visible = false;
            pnlBr3.Visible = false;
            pnlItemWiseOUWiseInformation.Visible = false;
            pnlItemWiseOUWiseInformationGrid.Visible = false;
            pnlGroupby.Visible = false;
            pnlPendingPurchaseOrder.Visible = false;
            pnlPreferredSupplier.Visible = false;
            pnlPaytermAndSupplier.Visible = false;
            pnlPurchaseRequestRegisterInfo.Visible = false;
            pnlSupplierInformation.Visible = false;
            pnlSupplierInformationGrid.Visible = false;
            pnlCompanyReferenceDocument.Visible = false;
            PnlCurrency.Visible = false;
            pnlItemInformation.Visible = false;
            pnlItemInformationGrid.Visible = false;
            pnlOrganizationUnitInformation.Visible = false;
            pnlOrganizationUnitInformationGrid.Visible = false;
            PnlOrganizationtextchange.Visible = false;
            pnlPurchasingOrganisation.Visible = false;
            PnlPurchaseorder.Visible = false;
            pnlItem_request.Visible = false;
            pnlDuration.Visible = false;
            pnlAsOnDate.Visible = false;
            pnlDocumentstatus.Visible = false;
            //pnlIncludeAdhocItem.Visible = false;
            pnlIncludeZeroInformation.Visible = false;
            pnlIndividualPages.Visible = false;
            pnlAsOnDate.Visible = false;
            //pnlIncludePurchase.Visible = false;
            pnlIncludePurchaseReturn.Visible = false;
            pnlforstockitem.Visible = false;
            pnlReportType.Visible = false;

            Set_Control_SelectionTypeItem();
            Set_Control_SelectionTypeSupplier();
            Set_Control_SelectionTypeItem1();
            Set_Control_SelectionTypeOUWise();
            Set_Control_SelectionTypeOrganizationUnit();
        }

        #endregion

        #region Fill_Combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Fill_TreeView(Session, (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport"), BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwaresubcomponent_usage_user_wise, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Purchase_Report), objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginRoleID, objLogin_Information.LoginUserID, false, false);
            
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReport, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_softwaresubcomponent_usage_user_wise, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, Convert.ToInt32(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Purchase_Report), objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginRoleID, objLogin_Information.LoginUserID, false, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbOrdertype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ordertype, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionOrderType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ordertype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeItem, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeSupplier, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeItemWise, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeOUWise, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSelectionTypeOrganizationUnit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbgroupby, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, Convert.ToByte(BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.Groupby), objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferenceDocumentTypeCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReferenceDocumentType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Opening_Balance, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, objLogin_Information.LoginLanguageID, true);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocumentstatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest), objLogin_Information.LoginLanguageID, false);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbconsiderdays, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration_MM, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.Consider_Days, objLogin_Information.LoginLanguageID, true);
            cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
        }

        #endregion

        protected void Set_Company_Default_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
            txtCompanyCode.Text = objLogin_Information.LoginCompanyCode.ToString();
            txtCompany.Text = objLogin_Information.LoginCompany.ToString();
            cmbReferenceDocumentTypeCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
            cmbReferenceDocumentType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Opening_Balance, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier);
        }
        protected void Set_Default_Value_To_Combo()
        {
            cmbDuration.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration);
            //cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
            cmbSelectionTypeItem.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeSupplier.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeItemWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeOUWise.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbSelectionTypeOrganizationUnit.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_SelectionType);
            cmbgroupby.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_groupby_sortby);
            cmbSelectionOrderType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ordertype);

        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode, txtItemCode.ID, imgbtnItem.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtnItemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode, txtItemGroupCode.ID, imgbtnItemGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtnItemType.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtReceivingOUCode, txtReceivingOUCode.ID, imgbtnReceivingOUCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWHCode, txtReceivingWHCode.ID, imgbtnReceivingWHCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPaytermsalesorderCode, txtPaytermsalesorderCode.ID, imgbtnPaytermsalesorder.ID, "", 0, "");

            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomersaleorderCode, txtCustomersaleorderCode.ID, imgbtnCustomersaleorder.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtPPOSupplierCode, txtPPOSupplierCode.ID, imgbtnPPOSupplier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtPreferredSupplierCode, txtPreferredSupplierCode.ID, imgbtnPreferredSupplier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.One, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization, txtPurchasingOrganisationCode, txtPurchasingOrganisationCode.ID, imgbtnPurchasingOrganization.ID, "", 0, "");


            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode, txtSupplierCode.ID, imgbtnSupplier.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup, txtSupplierGroupCode, txtSupplierGroupCode.ID, imgbtnSupplierGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierCategory, txtSupplierCategoryCode, txtSupplierCategoryCode.ID, imgbtnSupplierCategory.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCodeItemWise, txtItemCodeItemWise.ID, imgbtnItemItemWise.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCodeItemWise, txtItemCategoryCodeItemWise.ID, imgbtnItemCategoryItemWise.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCodeItemWise, txtItemGroupCodeItemWise.ID, imgbtnItemGroupItemWise.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCodeItemWise, txtItemTypeCodeItemWise.ID, imgbtnItemTypeItemWise.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtRequisitioneremployeeCode, txtRequisitioneremployeeCode.ID, imgbtnRequisitioneremployeeCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCodeOUWise, txtOrganizationUnitCodeOUWise.ID, imgbtnOrganizationUnitOUWise.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrgunitcode, imgbtnOrgunit.ID, imgbtnOrgunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");

            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode, txtCompanyCode.ID, imgbtnCompanyCode.ID, "", 0, "");
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Report = new WS_DentaSoft.WS_Reports();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    SQL_MyScreenInitialInformation_DataSet = objWS_Report.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase);
                    Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMMPurchase);

                    Set_Validator_Error_Message();
                    Fill_Combo();
                    Set_Default_Value_To_Combo();
                    Set_Duration_Information(true);
                    Set_Default_Panel_On_PageLoad();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    SelectionTypeItemChange();
                    SelectionTypeSupplierChange();
                    SelectionTypeOUChange();
                    SelectionTypeOrganizationUnitChange();

                    Set_Grid_Value_From_DataSet_Item(0, 0, 0, true);
                    Set_Grid_Value_From_DataSet_Supplier(0, 0, true);
                    Set_Grid_Value_From_DataSet_ItemWise(0, 0, 0, true);
                    Set_Grid_Value_From_DataSet_OUWise(0, true);
                    Set_Grid_Value_From_DataSet_OrganziationUnit(0, true);

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                            grdItemInformationItemWise.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = true;
                            grdSupplierInformation.Columns[pconst_grdSupplierInformation_ColIndex_Supplier1].Visible = true;
                            grdOrganizationUnitInformationOUWise.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = true;
                            grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_OUWise_ColIndex_OrganizationUnit1].Visible = true;
                        }
                        else
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                            grdItemInformationItemWise.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                            grdSupplierInformation.Columns[pconst_grdSupplierInformation_ColIndex_Supplier1].Visible = false;
                            grdOrganizationUnitInformationOUWise.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = false;
                            grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_OUWise_ColIndex_OrganizationUnit1].Visible = false;
                        }
                    }
                    else
                    {
                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_ItemCode].Visible = false;
                        //grdItemInformationItemWise.Columns[pconst_grdItemInformation1_ColIndex_ItemCode].Visible = false;
                        //grdSupplierInformation.Columns[pconst_grdSupplierInformation_ColIndex_SupplierCode].Visible = false;
                        //grdOrganizationUnitInformationOUWise.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnitCode].Visible = false;
                        //grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_OUWise_ColIndex_OrganizationUnitCode].Visible = false;

                        if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                            grdItemInformationItemWise.Columns[pconst_grdItemInformation_ColIndex_Item1].Visible = false;
                            grdSupplierInformation.Columns[pconst_grdSupplierInformation_ColIndex_Supplier1].Visible = false;
                            grdOrganizationUnitInformationOUWise.Columns[pconst_grdOrganizationUnitInformation_ColIndex_OrganizationUnit1].Visible = false;
                            grdOrganizationUnitInformation.Columns[pconst_grdOrganizationUnitInformation_OUWise_ColIndex_OrganizationUnit1].Visible = false;
                        }
                    }

                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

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

        #region Print_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Print_Validation(BL_Common.Common.Enum_SoftwareSubComponent enum_SoftwareSubcomponentID)
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                switch (enum_SoftwareSubcomponentID)
                {
                    case BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Statement:
                        {
                            if (objWS_Admin.Check_Systemconfiguration_MPhase(objLogin_Information.LoginCompanyID, Convert.ToInt16(BL_Common.Common.Enum_SituationID.One)) == false)
                            {
                                ajxmngr.Alert((Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        break;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objWS_Admin = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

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
                            RadTreeView treeViewBusinessProcess = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");
                            objWS_Report = new WS_DentaSoft.WS_Reports();

                            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                            ReportDocument myReportDocument = new ReportDocument();
                            switch (Convert.ToInt16(treeViewBusinessProcess.SelectedValue))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Opening_Balance:
                                    {

                                        myReportDocument.Load(Server.MapPath("rpt_mm_SupplierOpeningBalanceDocument.rpt"));
                                        if (objWS_Report.Supplier_Opening_Balance_Document(Session, this, myReportDocument, Convert.ToInt16(cmbReferenceDocumentType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocumentType.SelectedValue), cmbReferenceDocumentType.SelectedItem.Text.ToString(),
                                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierCode.Text.Trim(), txtSupplier.Text.Trim(),
                                            Convert.ToInt32(hdfSupplierGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupID.Value), txtSupplierGroupCode.Text.Trim(), txtSupplierGroup.Text.Trim(),
                                            Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value), txtSupplierCategoryCode.Text.Trim(), txtSupplierCategory.Text.Trim(),
                                            Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeSupplier.SelectedValue), cmbSelectionTypeSupplier.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value), txtCompanyCode.Text.Trim(), txtCompany.Text.Trim(),
                                            Convert.ToByte(cmbReferenceDocumentTypeCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReferenceDocumentTypeCurrency.SelectedValue), cmbReferenceDocumentTypeCurrency.SelectedItem.Text.ToString(), chkIndividualPages.Checked,
                                            Convert.ToString((Session["MM_MSupplier_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MSupplier_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            return;
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_LastThree_Purchase:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_Last3Purchase.rpt"));
                                        if (objWS_Report.ItemWise_LastThree_Purchase(Session, this, myReportDocument, Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), cmbSelectionTypeItem.SelectedItem.Text.ToString(), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), true, true, true, true, Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                            return;
                                        }
                                    }
                                    break;

                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Reorder_Information:
                                //    {
                                //        myReportDocument.Load(Server.MapPath("rpt_mm_ItemReorderInformation.rpt"));
                                //        if (objWS_Report.Item_Reorder_Information(this, myReportDocument, Convert.ToInt16(treeViewBusinessProcess.SelectedValue), Convert.ToInt32(hdfItemTypeIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDItemWise.Value), Convert.ToInt32(hdfItemGroupIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDItemWise.Value), Convert.ToInt32(hdfItemCategoryIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDItemWise.Value), Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWise.SelectedValue),
                                //            Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeOUWise.SelectedValue), Convert.ToInt32(hdfItemIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDItemWise.Value), Convert.ToInt32(hdfOrganizationUnitIDOUWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDOUWise.Value), Convert.ToDateTime(txtAsOnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management,BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAsOnDate.Text))),
                                //            Convert.ToString(cmbSelectionTypeOUWise.SelectedItem.Text.Trim()), txtItemTypeCodeItemWise.Text.Trim(), txtItemTypeItemWise.Text.Trim(), txtItemCategoryCodeItemWise.Text.Trim(), txtItemCategoryItemWise.Text.Trim(), txtItemGroupCodeItemWise.Text.Trim(), txtItemGroupItemWise.Text.Trim(), cmbSelectionTypeItemWise.SelectedItem.Text.Trim(),
                                //            ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).DataSetName), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).Tables[0].TableName), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet)), (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).DataSetName, (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).Tables[0].TableName, (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                //        {
                                //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                //            return;
                                //        }
                                //    }
                                //    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Wise_OUWise_Purchase:
                                    {
                                        if (chkDisplayOnlyThosePurchaseWhenStockIsNegative.Checked == true)
                                        {
                                            myReportDocument.Load(Server.MapPath("rpt_mm_ItemWise_OuWise_Purchase[Negative_Stock].rpt"));
                                            if (objWS_Report.Item_Wise_OUWise_Purchase_NegativeStock(this, myReportDocument, Convert.ToInt16(treeViewBusinessProcess.SelectedValue), Convert.ToInt32(hdfItemTypeIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDItemWise.Value), Convert.ToInt32(hdfItemGroupIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDItemWise.Value), Convert.ToInt32(hdfItemCategoryIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDItemWise.Value), Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWise.SelectedValue), Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeOUWise.SelectedValue),
                                                Convert.ToInt32(hdfItemIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDItemWise.Value), Convert.ToInt32(hdfOrganizationUnitIDOUWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDOUWise.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToString(cmbCurrency.SelectedItem.Text), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), chkIncludeZeroInformation.Checked, Convert.ToString(cmbSelectionTypeOUWise.SelectedItem.Text.Trim()), txtItemTypeCodeItemWise.Text.Trim(), txtItemTypeItemWise.Text.Trim(), txtItemCategoryCodeItemWise.Text.Trim(), txtItemCategoryItemWise.Text.Trim(), txtItemGroupCodeItemWise.Text.Trim(), txtItemGroupItemWise.Text.Trim(), cmbSelectionTypeItemWise.SelectedItem.Text.Trim(), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).DataSetName), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).Tables[0].TableName), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet)), (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).DataSetName, (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).Tables[0].TableName, (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet), chkIndividualPages.Checked) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            myReportDocument.Load(Server.MapPath("rpt_mm_ItemWise_OuWise_Purchase.rpt"));
                                            if (objWS_Report.Item_Wise_OUWise_Purchase(this, myReportDocument, Convert.ToInt16(treeViewBusinessProcess.SelectedValue), Convert.ToInt32(hdfItemTypeIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDItemWise.Value), Convert.ToInt32(hdfItemGroupIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDItemWise.Value), Convert.ToInt32(hdfItemCategoryIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDItemWise.Value), Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWise.SelectedValue), Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeOUWise.SelectedValue),
                                                Convert.ToInt32(hdfItemIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDItemWise.Value), Convert.ToInt32(hdfOrganizationUnitIDOUWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDOUWise.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToString(cmbCurrency.SelectedItem.Text), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Wise_OUWise_Purchase ? chkIncludePurchaseReturn.Checked : true), chkIncludeZeroInformation.Checked, Convert.ToString(cmbSelectionTypeOUWise.SelectedItem.Text.Trim()), txtItemTypeCodeItemWise.Text.Trim(), txtItemTypeItemWise.Text.Trim(), txtItemCategoryCodeItemWise.Text.Trim(), txtItemCategoryItemWise.Text.Trim(), txtItemGroupCodeItemWise.Text.Trim(), txtItemGroupItemWise.Text.Trim(), cmbSelectionTypeItemWise.SelectedItem.Text.Trim(), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).DataSetName), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).Tables[0].TableName), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet)), (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).DataSetName, (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).Tables[0].TableName, (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet), chkIndividualPages.Checked) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                                return;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_OUWise_Purchase_Return:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_ItemWise_OuWise_PurchaseReturn.rpt"));
                                        if (objWS_Report.Item_Wise_OUWise_PurchaseReturn(this, myReportDocument, Convert.ToInt16(treeViewBusinessProcess.SelectedValue), Convert.ToInt32(hdfItemTypeIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDItemWise.Value), Convert.ToInt32(hdfItemGroupIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDItemWise.Value), Convert.ToInt32(hdfItemCategoryIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDItemWise.Value), Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWise.SelectedValue), Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeOUWise.SelectedValue),
                                            Convert.ToInt32(hdfItemIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDItemWise.Value), Convert.ToInt32(hdfOrganizationUnitIDOUWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDOUWise.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToString(cmbCurrency.SelectedItem.Text), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), chkIncludeZeroInformation.Checked, Convert.ToString(cmbSelectionTypeOUWise.SelectedItem.Text.Trim()), txtItemTypeCodeItemWise.Text.Trim(), txtItemTypeItemWise.Text.Trim(), txtItemCategoryCodeItemWise.Text.Trim(), txtItemCategoryItemWise.Text.Trim(), txtItemGroupCodeItemWise.Text.Trim(), txtItemGroupItemWise.Text.Trim(), cmbSelectionTypeItemWise.SelectedItem.Text.Trim(), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).DataSetName), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).Tables[0].TableName), ((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet)), (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).DataSetName, (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).Tables[0].TableName, (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet), chkIndividualPages.Checked) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_Purchase:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_ItemWise_Purchase.rpt"));
                                        if (objWS_Report.ItemWise_Purchase(Session, this, myReportDocument, Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), txtItemCategoryCode.Text.Trim(), txtItemCategoryCode.Text.Trim(), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), cmbSelectionTypeItem.SelectedItem.Text.ToString(), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), true, true, Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Order_Register:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_Purchase_Order.rpt"));
                                        if (objWS_Report.Purchase_order_Register(Session, this, myReportDocument, Convert.ToInt32(hdfPO_CompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPO_CompanyID.Value), Convert.ToInt32(hdfPO_OrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPO_OrganizationUnitID.Value), Convert.ToInt32(hdfPurchasingOrganisationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganisationID.Value),
                                            Convert.ToInt16(cmbSelectionOrderType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionOrderType.SelectedValue),
                                            Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value),
                                            Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue),
                                            Convert.ToByte(cmbDocumentstatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentstatus.SelectedValue), 0, Convert.ToInt32(hdfPPOSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPPOSupplierID.Value), txtPPOSupplierCode.Text.Trim(), Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                                            Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfPaytermsalesorder.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermsalesorder.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                            Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                            (Session["MM_MItem_Detail_DataSet"] as DataSet), Convert.ToString(cmbDocumentstatus.SelectedItem.Text),
                                            txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), cmbSelectionTypeItem.SelectedItem.Text.ToString(),
                                            txtPurchasingOrganisationCode.Text.Trim(), txtPurchasingOrganisationDescription.Text.Trim(), txtPaytermsalesorderCode.Text.Trim(), txtPaytermsalesorder.Text.Trim(), txtPPOSupplierCode.Text.Trim(), txtPPOSupplierDescription.Text.Trim(), txtPurchasingOrganisationCode.Text.Trim(), txtPurchasingOrganisationDescription.Text.Trim(), Convert.ToString(cmbRefDocType.SelectedItem.Text), txtRefDocNumber.Text.Trim(), txtReceivingOUCode.Text.Trim(), txtReceivingOU.Text.Trim(), txtReceivingWHCode.Text.Trim(), txtReceivingWHDescription.Text.Trim(), Convert.ToString(cmbCurrency.SelectedItem.Text), Convert.ToString(cmbSelectionOrderType.SelectedItem.Text)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                            return;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Release_Slip:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_ReleaseSlip_Register.rpt"));
                                        if (objWS_Report.Show_ReleaseSlip(Session, this, myReportDocument, Convert.ToInt32(hdfPO_CompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPO_CompanyID.Value), Convert.ToInt32(hdfPO_OrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPO_OrganizationUnitID.Value), Convert.ToInt32(hdfPurchasingOrganisationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganisationID.Value),
                                            Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value),
                                            Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value),
                                            Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                                            Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), Convert.ToByte(cmbDocumentstatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentstatus.SelectedValue), 0, Convert.ToInt32(hdfPPOSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPPOSupplierID.Value), txtPPOSupplierCode.Text.Trim(),
                                            Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfPaytermsalesorder.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermsalesorder.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                            Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                            (Session["MM_MItem_Detail_DataSet"] as DataSet), Convert.ToString(cmbDocumentstatus.SelectedItem.Text),
                                            txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), cmbSelectionTypeItem.SelectedItem.Text.ToString(),
                                            txtPurchasingOrganisationCode.Text.Trim(), txtPurchasingOrganisationDescription.Text.Trim(), txtPaytermsalesorderCode.Text.Trim(), txtPaytermsalesorder.Text.Trim(), txtPPOSupplierCode.Text.Trim(), txtPPOSupplierDescription.Text.Trim(), txtPurchasingOrganisationCode.Text.Trim(), txtPurchasingOrganisationDescription.Text.Trim(), Convert.ToString(cmbRefDocType.SelectedItem.Text), txtRefDocNumber.Text.Trim(), txtReceivingOUCode.Text.Trim(), txtReceivingOU.Text.Trim(), txtReceivingWHCode.Text.Trim(), txtReceivingWHDescription.Text.Trim(), Convert.ToString(cmbCurrency.SelectedItem.Text)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                            return;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Scheduling_Aggrement:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_SchedulingAgreement_Register.rpt"));
                                        if (objWS_Report.Show_SchedulingAgreement(Session, this, myReportDocument, Convert.ToInt32(hdfPO_CompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPO_CompanyID.Value), Convert.ToInt32(hdfPO_OrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPO_OrganizationUnitID.Value), Convert.ToInt32(hdfPurchasingOrganisationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganisationID.Value),
                                            Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value),
                                            Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value),
                                            Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), Convert.ToByte(cmbDocumentstatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentstatus.SelectedValue), 0, Convert.ToInt32(hdfPPOSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPPOSupplierID.Value), txtPPOSupplierCode.Text.Trim(),
                                            Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfReceivingWHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfReceivingWHID.Value), Convert.ToInt32(hdfPaytermsalesorder.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermsalesorder.Value), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                            Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName),
                                            Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                            (Session["MM_MItem_Detail_DataSet"] as DataSet), Convert.ToString(cmbDocumentstatus.SelectedItem.Text), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), txtItemGroupCode.Text.Trim(),
                                            txtItemGroup.Text.Trim(), txtReceivingOUCode.Text.Trim(), txtReceivingOU.Text.Trim(), txtReceivingWHCode.Text.Trim(), txtReceivingWHDescription.Text.Trim(),
                                            cmbSelectionTypeItem.SelectedItem.Text.ToString(), txtPurchasingOrganisationCode.Text.Trim(), txtPurchasingOrganisationDescription.Text.Trim(), txtPaytermsalesorderCode.Text.Trim(), txtPaytermsalesorder.Text.Trim(), txtPPOSupplierCode.Text.Trim(), txtPPOSupplierDescription.Text.Trim(), txtPurchasingOrganisationCode.Text.Trim(), txtPurchasingOrganisationDescription.Text.Trim(), txtReceivingOUCode.Text.Trim(), txtReceivingOU.Text.Trim(), txtReceivingWHCode.Text.Trim(), txtReceivingWHDescription.Text.Trim(), Convert.ToString(cmbCurrency.SelectedItem.Text)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                                            return;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Statement:
                                    {
                                        if (Print_Validation(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Statement) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                        {
                                            myReportDocument.Load(Server.MapPath("rpt_mm_SupplierWise_Statement.rpt"));
                                            if (objWS_Report.MM_SupplierStatement(Session, this, myReportDocument, Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeSupplier.SelectedValue),
                                                Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value),
                                                Convert.ToInt32(hdfSupplierGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupID.Value),
                                                Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value),
                                                Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToBoolean(chkIncludeZeroInformation.Checked), Convert.ToString((Session["MM_MSupplier_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MSupplier_Detail_DataSet"] as DataSet), (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                                return;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Supplier_Wise_Unbilled_Delivery:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_Unbilled_Delivery.rpt"));
                                        if (objWS_Report.MM_Unbilled_Delivery(Session, this, myReportDocument, Convert.ToInt32(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), cmbCurrency.SelectedItem.Text.Trim(),
                                            Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeSupplier.SelectedValue), cmbSelectionTypeSupplier.SelectedItem.Text.Trim(),
                                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), txtSupplierCode.Text.Trim(), txtSupplier.Text.Trim(),
                                            Convert.ToInt32(hdfSupplierGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupID.Value), txtSupplierGroupCode.Text.Trim(), txtSupplierGroup.Text.Trim(),
                                            Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value), txtSupplierCategoryCode.Text.Trim(), txtSupplierCategory.Text.Trim(),
                                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier), chkIndividualPages.Checked,
                                            Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                            Convert.ToDateTime(txtAsOnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAsOnDate.Text))),
                                            Convert.ToString((Session["MM_MSupplier_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MSupplier_Detail_DataSet"] as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierGroupCode);
                                            return;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase:
                                    {
                                        if (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase)
                                        {
                                            myReportDocument.Load(Server.MapPath("rpt_mm_OuWise_Purchase.rpt"));
                                        }
                                        else
                                        {
                                            myReportDocument.Load(Server.MapPath("rpt_mm_SupplierWise_Purchase.rpt"));
                                        }
                                        if (objWS_Report.SupplierWise_OUWise_Purchase(Session, this, myReportDocument, Convert.ToInt16(treeViewBusinessProcess.SelectedValue), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? "" : txtSupplierGroupCode.Text.Trim()),
                                           (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? "" : txtSupplierGroup.Text.Trim()), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? 0 : Convert.ToInt32(hdfSupplierGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupID.Value)), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToString(cmbCurrency.SelectedItem.Text), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? "" : txtSupplierCategoryCode.Text.Trim()), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? "" : txtSupplierCategory.Text.Trim()), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? 0 : Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value)), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? (byte)0 : Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeSupplier.SelectedValue)), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeOrganizationUnit.SelectedValue) : (byte)0),
                                            Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), txtOrganizationUnitCode.Text.Trim(), txtOrganizationUnit.Text.Trim(), cmbSelectionTypeOrganizationUnit.SelectedItem.Text.Trim(), cmbSelectionTypeSupplier.SelectedItem.Text.Trim(), chkIncludeZeroInformation.Checked, false, true, chkIndividualPages.Checked, (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? "" : (Session["MM_MSupplier_Detail_DataSet"] as DataSet).DataSetName), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? "" : (Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[0].TableName), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? null : (Session["MM_MSupplier_Detail_DataSet"] as DataSet)), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).DataSetName : ""), (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet).Tables[0].TableName : ""),
                                            (Convert.ToInt16(treeViewBusinessProcess.SelectedValue) == (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase ? (Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet) : null)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_SupplierWise_PurchaseReturn.rpt"));
                                        if (objWS_Report.Supplier_Wise_Purchase_Return(Session, this, myReportDocument, Convert.ToInt32(hdfSupplierGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupID.Value), Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value), Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeSupplier.SelectedValue), Convert.ToInt32(hdfSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierID.Value), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), chkIncludeZeroInformation.Checked, true, true, chkIndividualPages.Checked, txtSupplierGroupCode.Text.Trim(), txtSupplierGroup.Text.Trim(), txtSupplierCategoryCode.Text.Trim(), txtSupplierCategory.Text.Trim(), cmbSelectionTypeSupplier.SelectedItem.Text.Trim(), Convert.ToString((Session["MM_MSupplier_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MSupplier_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MSupplier_Detail_DataSet"] as DataSet), Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue), Convert.ToString(cmbCurrency.SelectedItem.Text)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                            return;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Request_Register:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_Item_Request_Register.rpt"));
                                        if (objWS_Report.Item_Request_Register(Session, this, myReportDocument, Convert.ToInt32(hdfOrgunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrgunitID.Value),
                                            Convert.ToByte(cmbDocumentstatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentstatus.SelectedValue), txtRequirementTrackingNumber.Text.Trim(),
                                            Convert.ToInt32(hdfRequisitioneremployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRequisitioneremployeeID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value),
                                            Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value),
                                            Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue), Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value),
                                            0, "", Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))), Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                            Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName), (Session["MM_MItem_Detail_DataSet"] as DataSet), Convert.ToString(cmbDocumentstatus.SelectedItem.Text),
                                            txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(),
                                            txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(), Convert.ToString(cmbSelectionTypeItem.SelectedItem.Text.Trim()), txtOrgunitcode.Text.Trim(), txtOrgunit.Text.Trim(), txtRequisitioneremployeeCode.Text.Trim(), txtRequisitioneremployee.Text.Trim(),
                                            txtRequirementTrackingNumber.Text.Trim()) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                            return;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Request_Register:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_PurchaseRequest_Register.rpt"));
                                        if (objWS_Report.Purchase_Request_Register(Session, this, myReportDocument, Convert.ToInt32(hdfOrgunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrgunitID.Value), Convert.ToByte(cmbDocumentstatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocumentstatus.SelectedValue),
                                            Convert.ToInt16(cmbPurRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurRefDocType.SelectedValue), Convert.ToInt32(hdfPurRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurRefDocID.Value), Convert.ToInt32(hdfPurRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurRefDocReferenceID.Value),
                                            Convert.ToInt32(hdfPreferredSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPreferredSupplierID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value),
                                                    Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToByte(cmbSelectionTypeItem.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItem.SelectedValue),
                                                    Convert.ToInt32(hdfItemID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemID.Value), 0, "", Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))),
                                                    Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).DataSetName), Convert.ToString((Session["MM_MItem_Detail_DataSet"] as DataSet).Tables[0].TableName),
                                                    (Session["MM_MItem_Detail_DataSet"] as DataSet), Convert.ToString(cmbDocumentstatus.SelectedItem.Text), txtItemTypeCode.Text.Trim(), txtItemType.Text.Trim(), txtItemCategoryCode.Text.Trim(), txtItemCategory.Text.Trim(), txtItemGroupCode.Text.Trim(), txtItemGroup.Text.Trim(),
                                                    Convert.ToString(cmbSelectionTypeItem.SelectedItem.Text.Trim()), txtOrgunitcode.Text.Trim(), txtOrgunit.Text.Trim(), Convert.ToString(txtPreferredSupplierCode.Text.Trim()), Convert.ToString(txtPreferredSupplier.Text.Trim()), Convert.ToString(cmbPurRefDocType.SelectedItem.Text), Convert.ToString(txtPurRefDocNumber.Text.Trim())) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                            return;
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Purchase_Order:
                                    {
                                        myReportDocument.Load(Server.MapPath("rpt_mm_Pending_PurchaseOrder.rpt"));
                                        if (objWS_Report.Pending_Purchase_Order(Session, this, myReportDocument, Convert.ToInt32(hdfOrganizationUnitIDOUWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDOUWise.Value), Convert.ToInt32(hdfItemIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemIDItemWise.Value), Convert.ToByte(cmbSelectionOrderType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionOrderType.SelectedValue), Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeItemWise.SelectedValue),
                                            Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbSelectionTypeOUWise.SelectedValue), Convert.ToInt32(hdfItemTypeIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDItemWise.Value), Convert.ToInt32(hdfItemGroupIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDItemWise.Value), Convert.ToInt32(hdfItemCategoryIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDItemWise.Value), Convert.ToInt32(hdfPaytermsalesorder.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPaytermsalesorder.Value),
                                            Convert.ToInt32(hdfPPOSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPPOSupplierID.Value), Convert.ToDateTime(txtStartingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtStartingDate.Text))),
                                            Convert.ToDateTime(txtEndingDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtEndingDate.Text))),
                                            Convert.ToString((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).DataSetName),
                                            Convert.ToString((Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet).Tables[0].TableName),
                                            (Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet), Convert.ToString((Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).DataSetName),
                                            Convert.ToString((Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet).Tables[0].TableName),
                                            (Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet), Convert.ToDateTime(txtAsOnDate.Text == "" ? objLogin_Information.NullDate : Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtAsOnDate.Text))), ChkDspstk.Checked,
                                            txtPPOSupplierCode.Text.Trim(), txtPPOSupplierDescription.Text.Trim(),
                                            txtPaytermsalesorderCode.Text.Trim(), txtPaytermsalesorder.Text.Trim(),
                                            txtItemTypeCodeItemWise.Text.Trim(), txtItemTypeItemWise.Text.Trim(),
                                            txtItemCategoryCodeItemWise.Text.Trim(), txtItemCategoryItemWise.Text.Trim(),
                                            txtItemGroupCodeItemWise.Text.Trim(), txtItemGroupItemWise.Text.Trim(),
                                            Convert.ToString(cmbSelectionTypeOUWise.SelectedItem.Text.Trim()), Convert.ToString(cmbSelectionTypeItemWise.SelectedItem.Text.Trim()), Convert.ToString(cmbSelectionOrderType.SelectedItem.Text), Convert.ToByte(cmbgroupby.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbgroupby.SelectedValue), chkIndividualPages.Checked) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                        {
                                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);
                                            return;
                                        }
                                    }
                                    break;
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

        protected void btnGetDetailItem_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_Item(Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItem);
            }
        }

        protected void btnGetDetailSupplier_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_Supplier(Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value), Convert.ToInt32(hdfSupplierGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupID.Value), false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItem);
            }
        }

        protected void btnGetDetailItemItemWise_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_ItemWise(Convert.ToInt32(hdfItemCategoryIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDItemWise.Value), Convert.ToInt32(hdfItemGroupIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDItemWise.Value), Convert.ToInt32(hdfItemTypeIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDItemWise.Value), false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItemItemWise);
            }
        }

        protected void btnGetDetailOrganizationUnitOUWise_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_OUWise(Convert.ToInt32(hdfOrganizationUnitIDOUWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitIDOUWise.Value), false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnit);
            }
        }

        protected void btnGetDetailOrganizationUnit_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet_OrganziationUnit(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false);
            }
            catch
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnit);
            }
        }

        #endregion

        #region Grid_Event [Item]

        private void SetSelectColumn_Item()
        {
            DataSet SQL_MyDataSet_Detail_Information_Item = new DataSet();
            SQL_MyDataSet_Detail_Information_Item = Session["MM_MItem_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdItemInformation.MasterTableView.Items.Count; i++)
            {
                (grdItemInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Item.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_Select]);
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

        #region Grid_Event [Supplier]

        private void SetSelectColumn_Supplier()
        {
            DataSet SQL_MyDataSet_Detail_Information_Supplier = new DataSet();
            SQL_MyDataSet_Detail_Information_Supplier = Session["MM_MSupplier_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdSupplierInformation.MasterTableView.Items.Count; i++)
            {
                (grdSupplierInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_Supplier.Tables[0].Rows[i][pconst_grdSupplierInformation_ColIndex_Select]);
            }
        }

        protected void grdSupplierInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdSupplierInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdSupplierInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdSupplierInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdSupplierInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SupplierInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdSupplierInformation.Items.Count; i++)
                {
                    grdSupplierInformation.Items[i].Edit = true;
                }
                grdSupplierInformation.Rebind();
                SetSelectColumn_Supplier();
                ViewState["SupplierInformation_Edit_Row"] = false;
            }
        }


        #endregion

        #region Grid_Event [ItemWise_OUWise]

        private void SetSelectColumnItemWiseOUWise()
        {
            DataSet SQL_MyDataSet_Detail_InformationItemWiseOUWise = new DataSet();
            SQL_MyDataSet_Detail_InformationItemWiseOUWise = Session["MM_MItem_Detail_DataSet_ItemWise"] as DataSet;
            for (int i = 0; i < grdItemInformationItemWise.MasterTableView.Items.Count; i++)
            {
                (grdItemInformationItemWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_InformationItemWiseOUWise.Tables[0].Rows[i][pconst_grdItemInformation1_ColIndex_Select]);
            }
        }

        protected void grdItemInformationItemWise_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdItemInformationItemWise_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdItemInformationItemWise.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdItemInformationItemWise.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdItemInformationItemWise_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ItemInformation1_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdItemInformationItemWise.Items.Count; i++)
                {
                    grdItemInformationItemWise.Items[i].Edit = true;
                }
                grdItemInformationItemWise.Rebind();
                SetSelectColumnItemWiseOUWise();
                ViewState["ItemInformation1_Edit_Row"] = false;
            }
        }

        private void SetSelectColumn_OrganizationUnit()
        {
            DataSet SQL_MyDataSet_Detail_Information_OrganizationUnit = new DataSet();
            SQL_MyDataSet_Detail_Information_OrganizationUnit = Session["LO_MOrganizationUnit_Detail_DataSet_OUWise"] as DataSet;
            for (int i = 0; i < grdOrganizationUnitInformationOUWise.MasterTableView.Items.Count; i++)
            {
                (grdOrganizationUnitInformationOUWise.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OrganizationUnit.Tables[0].Rows[i][pconst_grdOrganizationUnitInformation_ColIndex_Select]);
            }
        }

        protected void grdOrganizationUnitInformationOUWise_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdOrganizationUnitInformationOUWise_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdOrganizationUnitInformationOUWise.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdOrganizationUnitInformationOUWise.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdOrganizationUnitInformationOUWise_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["OrganizationUnitInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdOrganizationUnitInformationOUWise.Items.Count; i++)
                {
                    grdOrganizationUnitInformationOUWise.Items[i].Edit = true;
                }
                grdOrganizationUnitInformationOUWise.Rebind();
                SetSelectColumn_OrganizationUnit();
                ViewState["OrganizationUnitInformation_Edit_Row"] = false;
            }
        }

        private void SetSelectColumn_OrganizationUnit2()
        {
            DataSet SQL_MyDataSet_Detail_Information_OrganizationUnit2 = new DataSet();
            SQL_MyDataSet_Detail_Information_OrganizationUnit2 = Session["LO_MOrganizationUnit_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdOrganizationUnitInformationOUWise.MasterTableView.Items.Count; i++)
            {
                (grdOrganizationUnitInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OrganizationUnit2.Tables[0].Rows[i][pconst_grdOrganizationUnitInformation_OUWise_ColIndex_Select]);
            }
        }

        protected void grdOrganizationUnitInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdOrganizationUnitInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdOrganizationUnitInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdOrganizationUnitInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        protected void grdOrganizationUnitInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["OrganizationUnitInformation2_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdOrganizationUnitInformation.Items.Count; i++)
                {
                    grdOrganizationUnitInformation.Items[i].Edit = true;
                }
                grdOrganizationUnitInformation.Rebind();
                SetSelectColumn_OrganizationUnit2();
                ViewState["OrganizationUnitInformation2_Edit_Row"] = false;
            }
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

        protected void cmbSelectionOrderType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            SetRefDocComboElements();
        }

        private void SetRefDocComboElements()
        {
            hdfRefDocID.Value = "";
            hdfRefDocReferenceID.Value = "";
            txtRefDocNumber.Text = "";
            if (Convert.ToByte(cmbSelectionOrderType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchase_category.General))
            {
                foreach (RadComboBoxItem itm in cmbRefDocType.Items)
                {
                    if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation).ToString())
                    {
                        itm.Enabled = true;
                    }
                    else if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest).ToString())
                    {
                        itm.Enabled = true;
                    }
                    else if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder).ToString())
                    {
                        itm.Enabled = false;
                    }
                    else if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        itm.Enabled = true;
                    }
                }
            }
            else if (Convert.ToByte(cmbSelectionOrderType.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_purchase_category.Dropship))
            {
                foreach (RadComboBoxItem itm in cmbRefDocType.Items)
                {
                    if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation).ToString())
                    {
                        itm.Enabled = false;
                    }
                    else if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest).ToString())
                    {
                        itm.Enabled = false;
                    }
                    else if (itm.Value == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder).ToString())
                    {
                        itm.Enabled = true;
                    }
                    else if (itm.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        itm.Enabled = true;
                    }
                }

            }
            else
            {
                foreach (RadComboBoxItem itm in cmbRefDocType.Items)
                {
                    itm.Enabled = false;
                }
                txtRefDocNumber.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNumber.Attributes.Remove("onkeydown");
                cmbRefDocType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblReferenceDocNo.Font.Bold = false;
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionOrderType);
        }


        #region SelectionType_SelectedIndexChanged

        protected void cmbSelectionTypeSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeSupplierChange();
        }

        protected void SelectionTypeSupplierChange()
        {
            hdfSupplierID.Value = "";
            txtSupplierCode.Text = "";
            txtSupplier.Text = "";

            ViewState["SupplierCategory"] = 0;
            ViewState["SupplierGroup"] = 0;

            Set_Grid_Value_From_DataSet_Supplier(Convert.ToInt32(ViewState["SupplierCategory"]), Convert.ToInt32(ViewState["SupplierGroup"]), true);

            Set_Control_SelectionTypeSupplier();
        }

        protected void Set_Control_SelectionTypeSupplier()
        {
            if (pnlSupplierInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblSupplier.Font.Bold = true;
                    rqfvSupplier.Enabled = true;
                    txtSupplierCode.ReadOnly = false;
                    imgbtnSupplier.Enabled = true;
                    grdSupplierInformation.Enabled = false;
                    btnGetDetailSupplier.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblSupplier.Font.Bold = false;
                    rqfvSupplier.Enabled = false;
                    txtSupplierCode.ReadOnly = true;
                    imgbtnSupplier.Enabled = false;
                    grdSupplierInformation.Enabled = false;
                    btnGetDetailSupplier.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeSupplier.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblSupplier.Font.Bold = false;
                    rqfvSupplier.Enabled = false;
                    txtSupplierCode.ReadOnly = true;
                    imgbtnSupplier.Enabled = false;
                    grdSupplierInformation.Enabled = true;
                    btnGetDetailSupplier.Enabled = true;
                }
            }
            else
            {
                lblSupplier.Font.Bold = false;
                rqfvSupplier.Enabled = false;
                txtSupplierCode.ReadOnly = false;
                imgbtnSupplier.Enabled = true;
                grdSupplierInformation.Enabled = true;
                btnGetDetailSupplier.Enabled = true;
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
            Set_Grid_Value_From_DataSet_Item(Convert.ToInt32(ViewState["ItemCategory"]), Convert.ToInt32(ViewState["ItemGroup"]), Convert.ToInt32(ViewState["ItemType"]), true);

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
                imgbtnItem.Enabled = true;
                grdItemInformation.Enabled = true;
                btnGetDetailItem.Enabled = true;
            }
        }

        protected void cmbRefDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                //lblReferenceDocNo.Font.Bold = true;
                //rqfvRefDocNo.Enabled = true;
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                //lblReferenceDocNo.Font.Bold = true;
                //rqfvRefDocNo.Enabled = true;
            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                //lblReferenceDocNo.Font.Bold = true;
                //rqfvRefDocNo.Enabled = true;

            }
            else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract, txtRefDocNumber, txtRefDocNumber.ID, imgbtnReferenceDocNo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                //lblReferenceDocNo.Font.Bold = true;
                //rqfvRefDocNo.Enabled = true;

            }
            else
            {
                txtRefDocNumber.Text = "";
                hdfRefDocID.Value = "";
                hdfRefDocReferenceID.Value = "";
                txtRefDocNumber.Attributes.Remove("onkeydown");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                //lblReferenceDocNo.Font.Bold = false;
                //rqfvRefDocNo.Enabled = false;
            }
            ViewState["RefDocType"] = cmbRefDocType.SelectedValue;


        }

        protected void cmbPurRefDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt16(cmbPurRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, txtPurRefDocNumber, txtPurRefDocNumber.ID, imgbtnPurReferenceDocNo.ID, "", 0, "");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurRefDocNumber);
                //lblReferenceDocNo.Font.Bold = true;
                //rqfvRefDocNo.Enabled = true;
            }
            else
            {
                txtPurRefDocNumber.Text = "";
                hdfPurRefDocID.Value = "";
                hdfPurRefDocReferenceID.Value = "";
                txtPurRefDocNumber.Attributes.Remove("onkeydown");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurRefDocType);
                //lblReferenceDocNo.Font.Bold = false;
                //rqfvRefDocNo.Enabled = false;
            }
        }

        protected void cmbSelectionTypeItemWise_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeItemChange1();
            if (Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeItemWise);
            }
            else if (Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeItemWise);
            }
            else if (Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailItemItemWise);
            }
        }

        protected void SelectionTypeItemChange1()
        {
            hdfItemIDItemWise.Value = "";
            txtItemCodeItemWise.Text = "";
            txtItemItemWise.Text = "";

            ViewState["ItemCategory1"] = 0;
            ViewState["ItemGroup1"] = 0;
            ViewState["ItemType1"] = 0;
            Set_Grid_Value_From_DataSet_ItemWise(Convert.ToInt32(ViewState["ItemCategory1"]), Convert.ToInt32(ViewState["ItemGroup1"]), Convert.ToInt32(ViewState["ItemType1"]), true);

            Set_Control_SelectionTypeItem1();
        }

        protected void Set_Control_SelectionTypeItem1()
        {
            if (pnlItemWiseOUWiseInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblItemItemWise.Font.Bold = true;
                    rqfvItem1.Enabled = true;
                    txtItemCodeItemWise.ReadOnly = false;
                    imgbtnItemItemWise.Enabled = true;
                    grdItemInformationItemWise.Enabled = false;
                    btnGetDetailItemItemWise.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblItemItemWise.Font.Bold = false;
                    rqfvItem1.Enabled = false;
                    txtItemCodeItemWise.ReadOnly = true;
                    imgbtnItemItemWise.Enabled = false;
                    grdItemInformationItemWise.Enabled = false;
                    btnGetDetailItemItemWise.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeItemWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblItemItemWise.Font.Bold = false;
                    rqfvItem1.Enabled = false;
                    txtItemCodeItemWise.ReadOnly = true;
                    imgbtnItemItemWise.Enabled = false;
                    grdItemInformationItemWise.Enabled = true;
                    btnGetDetailItemItemWise.Enabled = true;
                }
            }
            else
            {
                lblItemItemWise.Font.Bold = false;
                rqfvItem1.Enabled = false;
                txtItemCodeItemWise.ReadOnly = false;
                imgbtnItemItemWise.Enabled = true;
                grdItemInformationItemWise.Enabled = true;
                btnGetDetailItemItemWise.Enabled = true;
            }
        }

        protected void cmbSelectionTypeOUWise_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeOUChange();
            if (Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
            }
            else if (Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeOUWise);
            }
            else if (Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnitOUWise);
            }
        }

        protected void SelectionTypeOUChange()
        {
            hdfOrganizationUnitIDOUWise.Value = "";
            txtOrganizationUnitCodeOUWise.Text = "";
            txtOrganizationUnitOUWise.Text = "";

            ViewState["OrganizationUnit"] = 0;
            Set_Grid_Value_From_DataSet_OUWise(Convert.ToInt32(ViewState["OrganizationUnit"]), true);

            Set_Control_SelectionTypeOUWise();
        }

        protected void Set_Control_SelectionTypeOUWise()
        {
            if (pnlItemWiseOUWiseInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblOrganizationUnitCodeOUWise.Font.Bold = true;
                    rqfvOrganizationunit.Enabled = true;
                    txtOrganizationUnitCodeOUWise.ReadOnly = false;
                    imgbtnOrganizationUnitOUWise.Enabled = true;
                    grdOrganizationUnitInformationOUWise.Enabled = false;
                    btnGetDetailOrganizationUnitOUWise.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblOrganizationUnitCodeOUWise.Font.Bold = false;
                    rqfvOrganizationunit.Enabled = false;
                    txtOrganizationUnitCodeOUWise.ReadOnly = true;
                    imgbtnOrganizationUnitOUWise.Enabled = false;
                    grdOrganizationUnitInformationOUWise.Enabled = false;
                    btnGetDetailOrganizationUnitOUWise.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeOUWise.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblOrganizationUnitCodeOUWise.Font.Bold = false;
                    rqfvOrganizationunit.Enabled = false;
                    txtOrganizationUnitCodeOUWise.ReadOnly = true;
                    imgbtnOrganizationUnitOUWise.Enabled = false;
                    grdOrganizationUnitInformationOUWise.Enabled = true;
                    btnGetDetailOrganizationUnitOUWise.Enabled = true;
                }
            }
            else
            {
                lblOrganizationUnitCodeOUWise.Font.Bold = false;
                rqfvOrganizationunit.Enabled = false;
                txtOrganizationUnitCodeOUWise.ReadOnly = false;
                imgbtnOrganizationUnitOUWise.Enabled = true;
                grdOrganizationUnitInformationOUWise.Enabled = true;
            }
        }


        protected void cmbSelectionTypeOrganizationUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            SelectionTypeOrganizationUnitChange();
            if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeOrganizationUnit);
            }
            else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailOrganizationUnit);
            }
        }

        protected void SelectionTypeOrganizationUnitChange()
        {
            hdfOrganizationUnitID.Value = "";
            txtOrganizationUnitCode.Text = "";
            txtOrganizationUnit.Text = "";

            ViewState["OrganizationUnit2"] = 0;
            Set_Grid_Value_From_DataSet_OrganziationUnit(Convert.ToInt32(ViewState["OrganizationUnit2"]), true);

            Set_Control_SelectionTypeOrganizationUnit();
        }

        protected void Set_Control_SelectionTypeOrganizationUnit()
        {
            if (pnlOrganizationUnitInformation.Visible == true)
            {
                if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Single))
                {
                    lblOrganizationUnit.Font.Bold = true;
                    rqfvOrganizationunit2.Enabled = true;
                    txtOrganizationUnitCode.ReadOnly = false;
                    imgbtnOrganizationUnitOUWise.Enabled = true;
                    grdOrganizationUnitInformation.Enabled = false;
                    btnGetDetailOrganizationUnit.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.All))
                {
                    lblOrganizationUnit.Font.Bold = false;
                    rqfvOrganizationunit2.Enabled = false;
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                    grdOrganizationUnitInformation.Enabled = false;
                    btnGetDetailOrganizationUnit.Enabled = false;
                }
                else if (Convert.ToByte(cmbSelectionTypeOrganizationUnit.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_mm_selectiontype.Multiple))
                {
                    lblOrganizationUnit.Font.Bold = false;
                    rqfvOrganizationunit2.Enabled = false;
                    txtOrganizationUnitCode.ReadOnly = true;
                    imgbtnOrganizationUnit.Enabled = false;
                    grdOrganizationUnitInformation.Enabled = true;
                    btnGetDetailOrganizationUnit.Enabled = true;
                }
            }
            else
            {
                lblOrganizationUnit.Font.Bold = false;
                rqfvOrganizationunit2.Enabled = false;
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                grdOrganizationUnitInformation.Enabled = true;
            }
        }


        #endregion

        #region NodeClick_Click

        protected void NodeClick_Click(object sender, RadTreeNodeEventArgs e)
        {
            RadTreeNodeCollection nextNode = e.Node.Nodes;
            RadTreeView treeViewNumberingSystem = (RadTreeView)cmbReport.Items[0].FindControl("rdtrvwReport");

            if (nextNode.Count == 0)
            {
                cmbReport.SelectedItem.Text = e.Node.Text;
            }
            else
            {
                cmbReport.SelectedItem.Text = "";
            }
            Clear_Page_Control();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            lblReferenceDocNo.Visible = true;
            txtRefDocNumber.Visible = true;
            imgbtnReferenceDocNo.Visible = true;
            lblRefDocType.Visible = true;
            cmbRefDocType.Visible = true;

            //SupplierWisePurchase & SupplierWisePurchaseReturn & SupplierStatement
            if (
                Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase)
                || Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_SupplierWise_Purchase_Return)
                )
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                PnlCurrency.Visible = true;
                pnlSupplierInformation.Visible = true;
                pnlSupplierInformationGrid.Visible = true;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = false;
                pnlItemInformationGrid.Visible = false;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;

                pnlReportType.Visible = false;
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Statement))
                {
                    pnlIncludeZeroInformation.Visible = true;
                    pnlIndividualPages.Visible = false;
                }
                else
                {
                    pnlIncludeZeroInformation.Visible = false;
                    pnlIndividualPages.Visible = true;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            //Salesmanwise Unbilled Delivery
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Supplier_Wise_Unbilled_Delivery))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                PnlCurrency.Visible = true;
                pnlSupplierInformation.Visible = true;
                pnlSupplierInformationGrid.Visible = true;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = false;
                pnlItemInformationGrid.Visible = false;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlAsOnDate.Visible = true;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;

                pnlReportType.Visible = false;

                txtAsOnDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
                Set_Calendar_Property(txtAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

                cmbDuration.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration_MM.As_On_Date));
                Set_Duration_Default_Value();

                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = true;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);

            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Statement))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                PnlCurrency.Visible = false;
                pnlSupplierInformation.Visible = true;
                pnlSupplierInformationGrid.Visible = true;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = false;
                pnlItemInformationGrid.Visible = false;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;

                pnlReportType.Visible = false;
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Statement))
                {
                    pnlIncludeZeroInformation.Visible = true;
                    pnlIndividualPages.Visible = false;
                }
                else
                {
                    pnlIncludeZeroInformation.Visible = false;
                    pnlIndividualPages.Visible = true;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);

            } // supplier opening balence document
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Supplier_Opening_Balance))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                PnlCurrency.Visible = false;
                pnlSupplierInformation.Visible = true;
                pnlSupplierInformationGrid.Visible = true;
                pnlCompanyReferenceDocument.Visible = true;
                pnlItemInformation.Visible = false;
                pnlItemInformationGrid.Visible = false;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlDuration.Visible = false;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;

                pnlReportType.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = true;
                Set_Company_Default_Value();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);

            }

            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_Purchase)) //Itemwisepurchase
            {
                pnlBr1.Visible = true;
                pnlBr3.Visible = false;
                pnlBr2.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                PnlCurrency.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = true;
                pnlItemInformationGrid.Visible = true;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = true;
                pnlIncludeZeroInformation.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlReportType.Visible = false;
                //pnlIncludePurchase.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Request_Register)
                || Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Request_Register))
            {
                pnlBr1.Visible = true;
                pnlBr3.Visible = false;
                pnlBr2.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;

                PnlCurrency.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = true;
                pnlItemInformationGrid.Visible = true;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = true;
                cmbDocumentstatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

                //pnlIncludeAdhocItem.Visible = true;
                pnlIncludeZeroInformation.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlReportType.Visible = false;
                //pnlIncludePurchase.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;
                PnlOrganizationtextchange.Visible = true;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Request_Register))
                {
                    pnlPreferredSupplier.Visible = false;
                    pnlItem_request.Visible = true;
                }
                else
                {
                    pnlPurchaseRequestRegisterInfo.Visible = true;

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPurRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Request_Register, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Request_Register, objLogin_Information.LoginLanguageID, true);

                    pnlPreferredSupplier.Visible = true;
                    pnlItem_request.Visible = false;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Order_Register))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.LoginLanguageID, true);

                pnlBr1.Visible = true;
                pnlBr3.Visible = false;
                pnlBr2.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = true;
                SetRefDocComboElements();
                pnlPreferredSupplier.Visible = false;
                cmbSelectionOrderType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Purchase_Order_Register, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ordertype);

                pnlPaytermAndSupplier.Visible = true;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                PnlCurrency.Visible = true;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = true;
                pnlItemInformationGrid.Visible = true;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = true;
                cmbDocumentstatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

                pnlDocumentstatus.Visible = true;


                //pnlIncludeAdhocItem.Visible = true;
                pnlIncludeZeroInformation.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlReportType.Visible = false;
                //pnlIncludePurchase.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = true;

                PnlPurchaseorder.Visible = true;
                pnlItem_request.Visible = false;


                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Scheduling_Aggrement))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseOrder, objLogin_Information.LoginLanguageID, true);

                pnlBr1.Visible = true;
                pnlBr3.Visible = false;
                pnlBr2.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = true;
                pnlPurchaseRequestRegisterInfo.Visible = false;

                lblReferenceDocNo.Visible = false;
                txtRefDocNumber.Visible = false;
                imgbtnReferenceDocNo.Visible = false;
                lblRefDocType.Visible = false;
                cmbRefDocType.Visible = false;

                PnlCurrency.Visible = true;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = true;
                pnlItemInformationGrid.Visible = true;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = true;
                cmbDocumentstatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

                //pnlIncludeAdhocItem.Visible = true;
                pnlIncludeZeroInformation.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlReportType.Visible = false;
                //pnlIncludePurchase.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = true;

                PnlPurchaseorder.Visible = true;
                pnlItem_request.Visible = false;



                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Release_Slip))
            {
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbRefDocType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_RefDocType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Release_Slip, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_Release_Slip, objLogin_Information.LoginLanguageID, true);

                pnlBr1.Visible = true;
                pnlBr3.Visible = false;
                pnlBr2.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = true;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                PnlCurrency.Visible = true;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = true;
                pnlItemInformationGrid.Visible = true;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = true;
                cmbDocumentstatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

                //pnlIncludeAdhocItem.Visible = true;
                pnlIncludeZeroInformation.Visible = false;
                pnlAsOnDate.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlReportType.Visible = false;
                //pnlIncludePurchase.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = true;

                PnlPurchaseorder.Visible = true;
                pnlItem_request.Visible = false;



                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
            }


            //ItemwiseOuwisepurchase & ItemWise_OUWise_Purchasereturn
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Wise_OUWise_Purchase))
            {
                pnlBr1.Visible = true;
                pnlBr3.Visible = false;
                pnlBr2.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = true;
                pnlItemWiseOUWiseInformationGrid.Visible = true;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                PnlCurrency.Visible = true;
                pnlItemInformation.Visible = false;
                pnlItemInformationGrid.Visible = false;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = true;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = true;
                pnlAsOnDate.Visible = false;
                //pnlIncludePurchase.Visible = true;


                pnlReportType.Visible = false;
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_OUWise_Purchase_Return))
                {
                    pnlIncludePurchaseReturn.Visible = false;
                    pnlforstockitem.Visible = false;
                    chkDisplayOnlyThosePurchaseWhenStockIsNegative.Visible = false;
                }
                else
                {
                    pnlIncludePurchaseReturn.Visible = true;
                    pnlforstockitem.Visible = false;
                    chkDisplayOnlyThosePurchaseWhenStockIsNegative.Visible = false;
                    PurchaseReturnChackCanged();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeItemWise);
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_OUWise_Purchase_Return))
            {
                pnlBr1.Visible = true;
                pnlBr3.Visible = false;
                pnlBr2.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = true;
                pnlItemWiseOUWiseInformationGrid.Visible = true;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                PnlCurrency.Visible = true;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = false;
                pnlItemInformationGrid.Visible = false;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = true;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = true;
                pnlAsOnDate.Visible = false;
                //pnlIncludePurchase.Visible = true;


                pnlReportType.Visible = false;
                if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_OUWise_Purchase_Return))
                {
                    pnlIncludePurchaseReturn.Visible = false;
                    pnlforstockitem.Visible = false;
                    chkDisplayOnlyThosePurchaseWhenStockIsNegative.Visible = false;
                }
                else
                {
                    pnlIncludePurchaseReturn.Visible = true;
                    pnlforstockitem.Visible = false;
                    chkDisplayOnlyThosePurchaseWhenStockIsNegative.Visible = true;
                    PurchaseReturnChackCanged();
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeItemWise);
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Purchase_Order))
            {
                pnlBr1.Visible = true;
                pnlBr3.Visible = false;
                pnlBr2.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = true;
                pnlItemWiseOUWiseInformationGrid.Visible = true;
                pnlGroupby.Visible = true;
                PnlCurrency.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = false;
                pnlItemInformationGrid.Visible = false;
                pnlPendingPurchaseOrder.Visible = true;
                SetRefDocComboElements();
                pnlPreferredSupplier.Visible = false;
                cmbSelectionOrderType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Purchase_Order, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_ordertype);

                pnlPaytermAndSupplier.Visible = true;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = true;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = true;
                pnlAsOnDate.Visible = true;
                //pnlIncludePurchase.Visible = true;
                pnlReportType.Visible = true;
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Purchase_Order, objLogin_Information.LoginLanguageID, false);
                cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_Pending_Purchase_Order, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                txtAsOnDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
                Set_Calendar_Property(txtAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = true;
                chkDisplayOnlyThosePurchaseWhenStockIsNegative.Visible = true;
                PurchaseReturnChackCanged();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeItemWise);
            }



            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_ItemWise_LastThree_Purchase))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                PnlCurrency.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = true;
                pnlItemInformationGrid.Visible = true;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = true;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlAsOnDate.Visible = false;
                //pnlIncludePurchase.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);

                cmbDuration.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Duration_MM.As_On_Date));
                Set_Duration_Default_Value();

                //cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                pnlReportType.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_OUWise_Purchase))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                PnlCurrency.Visible = true;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                pnlItemInformation.Visible = false;
                pnlItemInformationGrid.Visible = false;
                pnlOrganizationUnitInformation.Visible = true;
                pnlOrganizationUnitInformationGrid.Visible = true;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = true;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = true;
                pnlAsOnDate.Visible = false;
                //pnlIncludePurchase.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                //cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                pnlReportType.Visible = false;
            }
            else if (Convert.ToInt16(e.Node.Value) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.RPT_Item_Reorder_Information))
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = true;
                pnlItemWiseOUWiseInformationGrid.Visible = true;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                PnlCurrency.Visible = false;
                pnlItemInformation.Visible = false;
                pnlItemInformationGrid.Visible = false;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = false;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlAsOnDate.Visible = true;

                txtAsOnDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).ToShortDateString());
                Set_Calendar_Property(txtAsOnDate, BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate));

                //pnlIncludePurchase.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeItemWise);

                //cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                pnlReportType.Visible = false;
            }
            else
            {
                pnlBr1.Visible = true;
                pnlBr2.Visible = false;
                pnlBr3.Visible = false;
                pnlItemWiseOUWiseInformation.Visible = false;
                pnlItemWiseOUWiseInformationGrid.Visible = false;
                pnlGroupby.Visible = false;
                pnlPendingPurchaseOrder.Visible = false;
                pnlPreferredSupplier.Visible = false;
                pnlPaytermAndSupplier.Visible = false;
                pnlPurchaseRequestRegisterInfo.Visible = false;
                pnlSupplierInformation.Visible = false;
                pnlSupplierInformationGrid.Visible = false;
                pnlCompanyReferenceDocument.Visible = false;
                PnlCurrency.Visible = false;
                pnlItemInformation.Visible = false;
                pnlItemInformationGrid.Visible = false;
                pnlOrganizationUnitInformation.Visible = false;
                pnlOrganizationUnitInformationGrid.Visible = false;
                PnlOrganizationtextchange.Visible = false;
                pnlPurchasingOrganisation.Visible = false;
                PnlPurchaseorder.Visible = false;
                pnlItem_request.Visible = false;
                pnlDuration.Visible = false;
                pnlDocumentstatus.Visible = false;
                //pnlIncludeAdhocItem.Visible = false;
                pnlIncludeZeroInformation.Visible = false;
                pnlIndividualPages.Visible = false;
                pnlAsOnDate.Visible = false;
                //pnlIncludePurchase.Visible = false;
                pnlIncludePurchaseReturn.Visible = false;
                pnlforstockitem.Visible = false;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReport);

                //cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReportType);
                pnlReportType.Visible = false;
            }
            Set_Control_SelectionTypeItem();
            Set_Control_SelectionTypeSupplier();
            Set_Control_SelectionTypeItem1();
            Set_Control_SelectionTypeOUWise();
            Set_Control_SelectionTypeOrganizationUnit();

        }

        #endregion

        #region Text_Change [Pending Purchase Order]

        //protected void imgbtnCustomersaleorder_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtCustomersaleorderCode_TextChanged(sender, e);
        //}
        //protected void txtCustomersaleorderCode_TextChanged(object sender, EventArgs e)
        //{
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer,
        //        txtCustomersaleorderCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomersaleorderCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtCustomersaleorderCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.Five);

        //    ViewState["ImageButtonClicked"] = false;

        //    hdfCustomersaleorder.Value = My_DataRow["ID"].ToString();
        //    txtCustomersaleorderCode.Text = My_DataRow["Code"].ToString();
        //    txtCustomersaleorder.Text = My_DataRow["Description"].ToString();

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerInformation);
        //    }
        //    else
        //    {
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomersaleorderCode);
        //    }
        //}

        protected void imgbtnPPOSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPPOSupplierCode_TextChanged(sender, e);
        }
        protected void txtPPOSupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtPPOSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPPOSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtPPOSupplierCode.Text.Trim(), false, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);

            hdfPPOSupplierID.Value = My_DataRow["ID"].ToString();
            txtPPOSupplierCode.Text = My_DataRow["Code"].ToString();
            txtPPOSupplierDescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCustomerInformation);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPPOSupplierCode);
            }
        }

        protected void imgbtnPreferredSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPreferredSupplierCode_TextChanged(sender, e);
        }

        protected void txtPreferredSupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtPreferredSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPreferredSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtPreferredSupplierCode.Text.Trim(), false, true, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.None);

            hdfPreferredSupplierID.Value = My_DataRow["ID"].ToString();
            txtPreferredSupplierCode.Text = My_DataRow["Code"].ToString();
            txtPreferredSupplier.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPreferredSupplierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPreferredSupplierCode);
            }
        }


        protected void imgbtnPaytermsalesorder_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPaytermsalesorderCode_TextChanged(sender, e);
        }
        protected void txtPaytermsalesorderCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPaytermsalesorderCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPaytermsalesorderCode.ID, out My_DataRow,
            //0, 0, txtPaytermsalesorderCode.Text.Trim(), 0, 0, true, false, false, true, BL_Common.Common.Enum_SituationID.None);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, txtPaytermsalesorderCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPaytermsalesorderCode.ID, out My_DataRow);


            ViewState["ImageButtonClicked"] = false;
            hdfPaytermsalesorder.Value = My_DataRow["ID"].ToString();
            txtPaytermsalesorderCode.Text = My_DataRow["Code"].ToString();
            txtPaytermsalesorder.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionOrderType);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermsalesorder);
            }
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermsalesorder);
            //}
        }






        #endregion


        #region Text_Change [Item]

        protected void imgbtnItem_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCode_TextChanged(sender, e);
        }

        protected void imgbtnItemType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }

        protected void imgbtnItemGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCode_TextChanged(sender, e);
        }

        protected void imgbtnItemCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCode_TextChanged(sender, e);
        }

        protected void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Fifteen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCode.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtItemCode.Text.Trim(), false, true, Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), BL_Common.Common.Enum_SituationID.Fifteen);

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

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            ViewState["ItemCategory"] = 0;
            ViewState["ItemGroup"] = 0;
            ViewState["ItemType"] = 0;

            Set_Grid_Value_From_DataSet_Item(Convert.ToInt32(ViewState["ItemCategory"]), Convert.ToInt32(ViewState["ItemGroup"]), Convert.ToInt32(ViewState["ItemType"]), true);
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

        protected void txtItemGroupCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            ViewState["ItemCategory"] = 0;
            ViewState["ItemGroup"] = 0;
            ViewState["ItemType"] = 0;
            Set_Grid_Value_From_DataSet_Item(Convert.ToInt32(ViewState["ItemCategory"]), Convert.ToInt32(ViewState["ItemGroup"]), Convert.ToInt32(ViewState["ItemType"]), true);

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

        protected void txtItemCategoryCode_TextChanged(object sender, EventArgs e)
        {
            hdfItemID.Value = "";
            txtItemCode.Text = "";
            txtItem.Text = "";

            ViewState["ItemCategory"] = 0;
            ViewState["ItemGroup"] = 0;
            ViewState["ItemType"] = 0;

            Set_Grid_Value_From_DataSet_Item(Convert.ToInt32(ViewState["ItemCategory"]), Convert.ToInt32(ViewState["ItemGroup"]), Convert.ToInt32(ViewState["ItemType"]), true);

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

        #endregion

        #region Text_Change [Company]

        protected void imgbtnCompany_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanyCode_TextChanged(sender, e);
        }

        protected void txtCompanyCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanyCode.ID, out My_DataRow);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanyCode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();
            cmbReferenceDocumentTypeCurrency.SelectedValue = My_DataRow["CurrencyID"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfCompanyID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
            }
        }

        #endregion

        protected void txtRefDocNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (cmbRefDocType.SelectedValue != "" && cmbRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (hdfPurchasingOrganisationID.Value != "")
                {
                    DataRow My_DataRow = null;
                    if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, 0, 0, 0, "", txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                            Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), 0, 0, Convert.ToInt32(hdfPurchasingOrganisationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganisationID.Value), 0, objLogin_Information.LoginReferenceID, 0, txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), 0, 0, 0, 0, objLogin_Information.LoginReferenceID, 0, txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    }
                    else if (Convert.ToInt16(cmbRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract))
                    {
                        Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbRefDocType.SelectedValue), txtRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRefDocNumber.ID, out My_DataRow,
                            Convert.ToInt32(hdfPO_CompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPO_CompanyID.Value), Convert.ToInt32(hdfPO_OrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPO_OrganizationUnitID.Value),
                            Convert.ToInt32(hdfPurchasingOrganisationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPurchasingOrganisationID.Value), Convert.ToInt32(hdfRefDocID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocID.Value),
                            Convert.ToInt32(hdfPPOSupplierID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPPOSupplierID.Value), Convert.ToInt32(hdfRefDocReferenceID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfRefDocReferenceID.Value),
                            0, txtRefDocNumber.Text.Trim(), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
                    }
                    ViewState["ImageButtonClicked"] = false;
                    txtRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                    hdfRefDocID.Value = My_DataRow["ID"].ToString();
                    hdfRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganisationCode);
                }
            }
            else
            {
                ajxmngr.Alert((Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
            }
        }

        protected void txtPurRefDocNumber_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (cmbPurRefDocType.SelectedValue != "" && cmbPurRefDocType.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow My_DataRow = null;
                if (Convert.ToInt16(cmbPurRefDocType.SelectedValue) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, Convert.ToInt16(cmbPurRefDocType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbPurRefDocType.SelectedValue), txtPurRefDocNumber.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurRefDocNumber.ID, out My_DataRow,
                        0, Convert.ToInt32(hdfOrgunitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrgunitID.Value), 0, 0, objLogin_Information.LoginReferenceID, 0, txtPurRefDocNumber.Text.Trim(), 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.Five));

                    ViewState["ImageButtonClicked"] = false;
                    txtPurRefDocNumber.Text = My_DataRow["TransactionNumber"].ToString();
                    hdfPurRefDocID.Value = My_DataRow["ID"].ToString();
                    hdfPurRefDocReferenceID.Value = My_DataRow["ReferenceID"].ToString();
                }
            }
            else
            {
                ajxmngr.Alert((Session["RPT_MM_Purchase_Detail_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPurRefDocType);
            }
        }

        protected void imgbtnPurReferenceDocNo_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurRefDocNumber_TextChanged(sender, e);
        }

        #region Text_Change [Supplier]
        protected void imgbtnSupplier_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierCategoryCode_TextChanged(sender, e);
        }

        protected void imgbtnSupplierGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierGroupCode_TextChanged(sender, e);
        }

        protected void txtSupplierCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier, txtSupplierCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, txtSupplierCode.Text.Trim(), false, true, 0, 0, Convert.ToInt32(hdfSupplierCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierCategoryID.Value), Convert.ToInt32(hdfSupplierGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierGroupID.Value), BL_Common.Common.Enum_SituationID.Five);
            ViewState["ImageButtonClicked"] = false;

            hdfSupplierID.Value = My_DataRow["ID"].ToString();
            txtSupplierCode.Text = My_DataRow["Code"].ToString();
            txtSupplier.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
            }
        }

        protected void txtSupplierCategoryCode_TextChanged(object sender, EventArgs e)
        {
            hdfSupplierID.Value = "";
            txtSupplierCode.Text = "";
            txtSupplier.Text = "";

            ViewState["SupplierCategory"] = 0;
            ViewState["SupplierGroup"] = 0;

            Set_Grid_Value_From_DataSet_Supplier(Convert.ToInt32(ViewState["SupplierCategory"]), Convert.ToInt32(ViewState["SupplierGroup"]), true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierCategory, txtSupplierCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierCategoryCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfSupplierCategoryID.Value = My_DataRow["ID"].ToString();
            txtSupplierCategoryCode.Text = My_DataRow["Code"].ToString();
            txtSupplierCategory.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeSupplier);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
        }

        protected void txtSupplierGroupCode_TextChanged(object sender, EventArgs e)
        {
            hdfSupplierID.Value = "";
            txtSupplierCode.Text = "";
            txtSupplier.Text = "";

            ViewState["SupplierCategory"] = 0;
            ViewState["SupplierGroup"] = 0;

            Set_Grid_Value_From_DataSet_Supplier(Convert.ToInt32(ViewState["SupplierCategory"]), Convert.ToInt32(ViewState["SupplierGroup"]), true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup, txtSupplierGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierGroupCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfSupplierGroupID.Value = My_DataRow["ID"].ToString();
            txtSupplierGroupCode.Text = My_DataRow["Code"].ToString();
            txtSupplierGroup.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierGroupCode);
            }
        }

        #endregion

        #region Text_Change [Item Wise OU Wise]

        protected void imgbtnItem1_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCodeItemWise_TextChanged(sender, e);
        }

        protected void imgbtnItemTypeItemWise_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCodeItemWise_TextChanged(sender, e);
        }

        protected void imgbtnItemGroupItemWise_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCodeItemWise_TextChanged(sender, e);
        }
        protected void imgbtnReferenceDocNo_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRefDocNumber_TextChanged(sender, e);
        }
        protected void imgbtnItemCategoryItemWise_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategoryCodeItemWise_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnitOUWise_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCodeOUWise_TextChanged(sender, e);
        }
        protected void imgbtnReceivingOUCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceivingOUCode_TextChanged(sender, e);
        }
        protected void imgbtnReceivingWHCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReceivingWHCode_TextChanged(sender, e);
        }

        protected void txtItemCodeItemWise_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Fifteen, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtItemCodeItemWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCodeItemWise.ID, out My_DataRow,
                objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtItemCodeItemWise.Text.Trim(), false, true, Convert.ToInt32(hdfItemCategoryIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryIDItemWise.Value), Convert.ToInt32(hdfItemGroupIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupIDItemWise.Value), Convert.ToInt32(hdfItemTypeIDItemWise.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeIDItemWise.Value), BL_Common.Common.Enum_SituationID.Fifteen);

            ViewState["ImageButtonClicked"] = false;
            hdfItemIDItemWise.Value = My_DataRow["ID"].ToString();
            txtItemCodeItemWise.Text = My_DataRow["Code"].ToString();
            txtItemItemWise.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeItemWise);
            }
        }

        protected void txtItemTypeCodeItemWise_TextChanged(object sender, EventArgs e)
        {
            hdfItemIDItemWise.Value = "";
            txtItemCodeItemWise.Text = "";
            txtItemItemWise.Text = "";

            ViewState["ItemCategory1"] = 0;
            ViewState["ItemGroup1"] = 0;
            ViewState["ItemType1"] = 0;

            Set_Grid_Value_From_DataSet_ItemWise(Convert.ToInt32(ViewState["ItemCategory1"]), Convert.ToInt32(ViewState["ItemGroup1"]), Convert.ToInt32(ViewState["ItemType1"]), true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCodeItemWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCodeItemWise.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfItemTypeIDItemWise.Value = My_DataRow["ID"].ToString();
            txtItemTypeCodeItemWise.Text = My_DataRow["Code"].ToString();
            txtItemTypeItemWise.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeItemWise);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeItemWise);
            }
        }

        protected void txtItemGroupCodeItemWise_TextChanged(object sender, EventArgs e)
        {
            hdfItemIDItemWise.Value = "";
            txtItemCodeItemWise.Text = "";
            txtItemItemWise.Text = "";

            ViewState["ItemCategory1"] = 0;
            ViewState["ItemGroup1"] = 0;
            ViewState["ItemType1"] = 0;

            Set_Grid_Value_From_DataSet_ItemWise(Convert.ToInt32(ViewState["ItemCategory1"]), Convert.ToInt32(ViewState["ItemGroup1"]), Convert.ToInt32(ViewState["ItemType1"]), true);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCodeItemWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCodeItemWise.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfItemGroupIDItemWise.Value = My_DataRow["ID"].ToString();
            txtItemGroupCodeItemWise.Text = My_DataRow["Code"].ToString();
            txtItemGroupItemWise.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeItemWise);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeItemWise);
            }
        }

        protected void txtItemCategoryCodeItemWise_TextChanged(object sender, EventArgs e)
        {
            hdfItemIDItemWise.Value = "";
            txtItemCodeItemWise.Text = "";
            txtItemItemWise.Text = "";

            ViewState["ItemCategory1"] = 0;
            ViewState["ItemGroup1"] = 0;
            ViewState["ItemType1"] = 0;

            Set_Grid_Value_From_DataSet_ItemWise(Convert.ToInt32(ViewState["ItemCategory1"]), Convert.ToInt32(ViewState["ItemGroup1"]), Convert.ToInt32(ViewState["ItemType1"]), true);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCodeItemWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCodeItemWise.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;
            hdfItemCategoryIDItemWise.Value = My_DataRow["ID"].ToString();
            txtItemCategoryCodeItemWise.Text = My_DataRow["Code"].ToString();
            txtItemCategoryItemWise.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeItemWise);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeItemWise);
            }
        }

        protected void txtOrganizationUnitCodeOUWise_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCodeOUWise.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCodeOUWise.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCodeOUWise.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Two);
            ViewState["ImageButtonClicked"] = false;

            hdfOrganizationUnitIDOUWise.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCodeOUWise.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnitOUWise.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
            }
        }

        protected void txtReceivingOUCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtReceivingOUCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingOUCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfReceivingOUID.Value = My_DataRow["ID"].ToString();
            txtReceivingOUCode.Text = My_DataRow["Code"].ToString();
            txtReceivingOU.Text = My_DataRow["Description"].ToString();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfReceivingWHID.Value = "";
                txtReceivingWHCode.Text = "";
                txtReceivingWHDescription.Text = "";

                txtReceivingWHCode.Enabled = false;
                txtReceivingWHDescription.Enabled = false;
                imgbtnReceivingWHCode.Enabled = false;
            }
            else
            {
                txtReceivingWHCode.Enabled = true;
                txtReceivingWHDescription.Enabled = true;
                imgbtnReceivingWHCode.Enabled = true;
            }
        }


        protected void txtReceivingWHCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtReceivingWHCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReceivingWHCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfReceivingWHID.Value = My_DataRow["ID"].ToString();
            txtReceivingWHCode.Text = My_DataRow["Code"].ToString();
            txtReceivingWHDescription.Text = My_DataRow["Description"].ToString();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingWHCode);

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfReceivingOUID.Value = "";
                txtReceivingOUCode.Text = "";
                txtReceivingOU.Text = "";

                txtReceivingOUCode.Enabled = false;
                txtReceivingOU.Enabled = false;
                imgbtnReceivingOUCode.Enabled = false;
            }
            else
            {
                txtReceivingOUCode.Enabled = true;
                txtReceivingOU.Enabled = true;
                imgbtnReceivingOUCode.Enabled = true;
            }
        }




        #endregion

        #region [OrganizationUnit]

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Two);
            ViewState["ImageButtonClicked"] = false;

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIndividualPages);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        #endregion

        protected void imgbtnOrgunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrgunitcode_TextChanged(sender, e);
        }

        protected void txtOrgunitcode_TextChanged(object sender, EventArgs e)
        {
            hdfPurRefDocID.Value = "";
            hdfPurRefDocReferenceID.Value = "";
            txtPurRefDocNumber.Text = "";

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrgunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrgunitcode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrgunitcode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Two);
            ViewState["ImageButtonClicked"] = false;

            hdfOrgunitID.Value = My_DataRow["ID"].ToString();
            txtOrgunitcode.Text = My_DataRow["Code"].ToString();
            txtOrgunit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIndividualPages);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrgunitcode);
            }
        }

        #region [PurchasingOrganisation]
        protected void imgbtnPurchasingOrganization_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPurchasingOrganisationCode_TextChanged(sender, e);
        }
        protected void txtPurchasingOrganisationCode_TextChanged(object sender, EventArgs e)
        {
            hdfRefDocID.Value = "";
            hdfRefDocReferenceID.Value = "";
            txtRefDocNumber.Text = "";

            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None,
            BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization,
            txtPurchasingOrganisationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPurchasingOrganisationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID,
            0, 0, txtPurchasingOrganisationCode.Text.Trim(), false, true, 0, BL_Common.Common.Enum_SituationID.None);

            hdfPurchasingOrganisationID.Value = My_DataRow["ID"].ToString();
            txtPurchasingOrganisationCode.Text = My_DataRow["Code"].ToString();
            txtPurchasingOrganisationDescription.Text = My_DataRow["Description"].ToString();
            hdfPurchasingOrganizationLevelID.Value = My_DataRow["PurchaseOrganizationTypeID"].ToString();
            hdfPO_CompanyID.Value = My_DataRow["CompanyID"].ToString();
            hdfPO_OrganizationUnitID.Value = My_DataRow["OrganizationUnitID"].ToString();

            //hdfOrganizationUnitID.Value = My_DataRow["OrganizationUnitID"].ToString();

            if (My_DataRow["Code"].ToString() != "")
            {

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganisationCode);
            }
        }
        #endregion
        protected void ChkDspstk_OnCheckedChanged(object sender, EventArgs e)
        {
            if (ChkDspstk.Checked == true)
            {
            }
            else
            {
            }
        }

        protected void chkIncludePurchaseReturn_CheckedChanged(object sender, EventArgs e)
        {
            PurchaseReturnChackCanged();
        }
        protected void PurchaseReturnChackCanged()
        {
            if (chkIncludePurchaseReturn.Checked == true)
            {
                chkDisplayOnlyThosePurchaseWhenStockIsNegative.Checked = false;
                chkDisplayOnlyThosePurchaseWhenStockIsNegative.Enabled = false;
            }
            else
            {
                chkDisplayOnlyThosePurchaseWhenStockIsNegative.Enabled = true;
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        protected void imgbtnRequisitioneremployeeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtRequisitioneremployeeCode_TextChanged(sender, e);
        }

        protected void txtRequisitioneremployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtRequisitioneremployeeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtRequisitioneremployeeCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfRequisitioneremployeeID.Value = My_DataRow["ID"].ToString();
            txtRequisitioneremployeeCode.Text = My_DataRow["Code"].ToString();
            txtRequisitioneremployee.Text = My_DataRow["Description"].ToString();

            if (txtRequisitioneremployeeCode.Text == "")
            {

            }
            else
            {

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.RPT_MM_Purchase);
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
                                #region Case_Item & Case_ItemWise_OUWise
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
                                                //else if (pnlIncludeAdhocItem.Visible == true)
                                                //{
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIncludeAdhocItem);
                                                //}`
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtItemCodeItemWise.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemIDItemWise);
                                            varControlArrayList.Add(txtItemCodeItemWise);
                                            varControlArrayList.Add(txtItemItemWise);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfItemIDItemWise.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeItemWise);
                                            }
                                        }

                                    }
                                    break;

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
                                        else if (varSearchComponent[2].ToString() == txtItemTypeCodeItemWise.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemTypeIDItemWise);
                                            varControlArrayList.Add(txtItemTypeCodeItemWise);
                                            varControlArrayList.Add(txtItemTypeItemWise);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfItemTypeIDItemWise.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCodeItemWise);
                                            }
                                            else
                                            {
                                                hdfItemIDItemWise.Value = "";
                                                txtItemCodeItemWise.Text = "";
                                                txtItemItemWise.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeItemWise);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                    {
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
                                        else if (varSearchComponent[2].ToString() == txtItemGroupCodeItemWise.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemGroupIDItemWise);
                                            varControlArrayList.Add(txtItemGroupCodeItemWise);
                                            varControlArrayList.Add(txtItemGroupItemWise);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemGroupIDItemWise.Value != "")
                                            {
                                                hdfItemIDItemWise.Value = "";
                                                txtItemCodeItemWise.Text = "";
                                                txtItemItemWise.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeItemWise);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCodeItemWise);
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
                                                hdfItemIDItemWise.Value = "";
                                                txtItemCodeItemWise.Text = "";
                                                txtItemItemWise.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtItemCategoryCodeItemWise.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemCategoryIDItemWise);
                                            varControlArrayList.Add(txtItemCategoryCodeItemWise);
                                            varControlArrayList.Add(txtItemCategoryItemWise);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfItemCategoryIDItemWise.Value != "")
                                            {
                                                hdfItemIDItemWise.Value = "";
                                                txtItemCodeItemWise.Text = "";
                                                txtItemItemWise.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCodeItemWise);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCodeItemWise);
                                            }
                                        }
                                    }
                                    break;

                                #endregion

                                #region Case_Supplier

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplier:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierID);
                                            varControlArrayList.Add(txtSupplierCode);
                                            varControlArrayList.Add(txtSupplier);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSupplierID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtPPOSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPPOSupplierID);
                                            varControlArrayList.Add(txtPPOSupplierCode);
                                            varControlArrayList.Add(txtPPOSupplierDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfPPOSupplierID.Value != "")
                                            {
                                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCDCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPPOSupplierCode);
                                            }
                                        }

                                        if (varSearchComponent[2].ToString() == txtPreferredSupplierCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPreferredSupplierID);
                                            varControlArrayList.Add(txtPreferredSupplierCode);
                                            varControlArrayList.Add(txtPreferredSupplier);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);

                                            if (hdfPreferredSupplierID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPreferredSupplierCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPreferredSupplierCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierGroupCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierGroupID);
                                            varControlArrayList.Add(txtSupplierGroupCode);
                                            varControlArrayList.Add(txtSupplierGroup);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSupplierGroupID.Value != "")
                                            {
                                                hdfSupplierID.Value = "";
                                                txtSupplierCode.Text = "";
                                                txtSupplier.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCategoryCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierGroupCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MSupplierCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSupplierCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierCategoryID);
                                            varControlArrayList.Add(txtSupplierCategoryCode);
                                            varControlArrayList.Add(txtSupplierCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSupplierCategoryID.Value != "")
                                            {
                                                hdfSupplierID.Value = "";
                                                txtSupplierCode.Text = "";
                                                txtSupplier.Text = "";

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSelectionTypeSupplier);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCategoryCode);
                                            }
                                        }
                                    }
                                    break;

                                #endregion

                                #region Case_ItemWise_OUWise

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCodeOUWise.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitIDOUWise);
                                            varControlArrayList.Add(txtOrganizationUnitCodeOUWise);
                                            varControlArrayList.Add(txtOrganizationUnitOUWise);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitIDOUWise.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optDuration);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCodeOUWise);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIndividualPages);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtOrgunitcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrgunitID);
                                            varControlArrayList.Add(txtOrgunitcode);
                                            varControlArrayList.Add(txtOrgunit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrgunitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkIndividualPages);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }

                                            hdfPurRefDocID.Value = "";
                                            hdfPurRefDocReferenceID.Value = "";
                                            txtPurRefDocNumber.Text = "";
                                        }
                                        else if (varSearchComponent[2].ToString() == txtReceivingOUCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReceivingOUID);
                                            varControlArrayList.Add(txtReceivingOUCode);
                                            varControlArrayList.Add(txtReceivingOU);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfReceivingOUID.Value != "")
                                            {
                                                hdfReceivingWHID.Value = "";
                                                txtReceivingWHCode.Text = "";
                                                txtReceivingWHDescription.Text = "";

                                                txtReceivingWHCode.Enabled = false;
                                                txtReceivingWHDescription.Enabled = false;
                                                imgbtnReceivingWHCode.Enabled = false;
                                            }
                                            else
                                            {
                                                txtReceivingWHCode.Enabled = true;
                                                txtReceivingWHDescription.Enabled = true;
                                                imgbtnReceivingWHCode.Enabled = true;
                                            }
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
                                        }

                                    }
                                    break;

                                #endregion

                                #region Case_Pending_Purchase_Order
                                //case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                //    {
                                //        if (varSearchComponent[2].ToString() == txtCustomersaleorderCode.ID.ToString())
                                //        {
                                //            varControlArrayList.Add(hdfCustomersaleorder);
                                //            varControlArrayList.Add(txtCustomersaleorderCode);
                                //            varControlArrayList.Add(txtCustomersaleorder);

                                //            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                //            if (hdfCustomersaleorder.Value != "")
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomersaleorder);
                                //            }
                                //            else
                                //            {
                                //                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomersaleorder);
                                //            }
                                //        }
                                //    }
                                //    break;



                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPaytermsalesorderCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPaytermsalesorder);
                                            varControlArrayList.Add(txtPaytermsalesorderCode);
                                            varControlArrayList.Add(txtPaytermsalesorder);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                            if ((txtPaytermsalesorderCode.Text != "") && (txtPaytermsalesorder.Text != ""))
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermsalesorderCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPaytermsalesorderCode);
                                            }
                                        }
                                    }
                                    break;


                                #endregion

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanyCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanyCode);
                                            varControlArrayList.Add(txtCompany);
                                            varControlArrayList.Add(cmbReferenceDocumentTypeCurrency);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if (hdfCompanyID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanyCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2] == txtRequisitioneremployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRequisitioneremployeeID);
                                            varControlArrayList.Add(txtRequisitioneremployeeCode);
                                            varControlArrayList.Add(txtRequisitioneremployee);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MPurchasingOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurchasingOrganisationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurchasingOrganisationID);
                                            varControlArrayList.Add(txtPurchasingOrganisationCode);
                                            varControlArrayList.Add(txtPurchasingOrganisationDescription);
                                            varControlArrayList.Add(hdfPO_CompanyID);
                                            varControlArrayList.Add(hdfPO_OrganizationUnitID);
                                            varControlArrayList.Add(hdfPurchasingOrganizationLevelID);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (hdfPurchasingOrganisationID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbRefDocType);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurchasingOrganisationCode);
                                            }

                                            hdfRefDocID.Value = "";
                                            hdfRefDocReferenceID.Value = "";
                                            txtRefDocNumber.Text = "";
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_TDropshipSaleOrder:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseRequest:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TPurchaseQuotation:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNumber);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                            if (hdfRefDocID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TContract:
                                    {
                                        if (varSearchComponent[2].ToString() == txtRefDocNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfRefDocID);
                                            varControlArrayList.Add(hdfRefDocReferenceID);
                                            varControlArrayList.Add(txtRefDocNumber);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            ViewState["RefDocNo"] = txtRefDocNumber.Text;
                                            if (hdfRefDocID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRefDocNumber);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_TItemRequest:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPurRefDocNumber.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPurRefDocID);
                                            varControlArrayList.Add(hdfPurRefDocReferenceID);
                                            varControlArrayList.Add(txtPurRefDocNumber);
                                            varControlArrayList.Add(null);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfPurRefDocID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurRefDocNumber);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPurRefDocNumber);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtReceivingWHCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReceivingWHID);
                                            varControlArrayList.Add(txtReceivingWHCode);
                                            varControlArrayList.Add(txtReceivingWHDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfReceivingWHID.Value != "")
                                            {
                                                hdfReceivingOUID.Value = "";
                                                txtReceivingOUCode.Text = "";
                                                txtReceivingOU.Text = "";

                                                txtReceivingOUCode.Enabled = false;
                                                txtReceivingOU.Enabled = false;
                                                imgbtnReceivingOUCode.Enabled = false;
                                            }
                                            else
                                            {
                                                txtReceivingOUCode.Enabled = true;
                                                txtReceivingOU.Enabled = true;
                                                imgbtnReceivingOUCode.Enabled = true;
                                            }
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReceivingOUCode);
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
        }

        protected void calStartingDate_SelectionChanged(object sender, EventArgs e)
        {
            pceStartingDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calStartingDate.SelectedDate.ToShortDateString()));
        }

        protected void calEndingDate_SelectionChanged(object sender, EventArgs e)
        {
            pceEndingDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calEndingDate.SelectedDate.ToShortDateString()));
        }

        protected void calAsOnDate_SelectionChanged(object sender, EventArgs e)
        {
            pceAsOnDate.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, calAsOnDate.SelectedDate.ToShortDateString()));
        }

    }
}
