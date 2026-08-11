using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Collections;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_mm_MItem_ReorderConfiguration : System.Web.UI.Page
    {

        #region Varibles_Declaration

        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;

        // OU ... First Grid...
        const string pconst_grdItemInformation_OU_Select1 = "CheckBoxTemplateColumn";
        const string pconst_grdItemInformation_OU_Select = "Select";
        const string pconst_grdItemInformation_OU_OrganizationUnitID = "OrganizationUnitID";
        const string pconst_grdItemInformation_OU_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdItemInformation_OU_OrganizationUnit = "OrganizationUnit";
        const string pconst_grdItemInformation_OU_OrganizationUnit1 = "OrganizationUnit1";
        const string pconst_grdItemInformation_OU_CompanyID = "CompanyID";
        const string pconst_grdItemInformation_OU_CompanyCode = "CompanyCode@";
        const string pconst_grdItemInformation_OU_Company = "Company";
        const string pconst_grdItemInformation_OU_Company1 = "Company1";
        const string pconst_grdItemInformation_OU_ReorderLevel = "ReorderLevel";
        const string pconst_grdItemInformation_OU_ReorderQuantity = "ReorderQuantity";
        const string pconst_grdItemInformation_OU_ReorderPoint = "ReorderPoint";
        const string pconst_grdItemInformation_OU_SafetyStock = "SafetyStock";
        const string pconst_grdItemInformation_OU_Stocks = "Stocks";
        const string pconst_grdItemInformation_OU_Createdby = "Createdby";
        const string pconst_grdItemInformation_OU_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_OU_Modifiedby = "Modifiedby";
        const string pconst_grdItemInformation_OU_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_OU_LeveID = "LevelID";
        const string pconst_grdItemInformation_OU_AverageConsumption = "AverageConsumption";
        const string pconst_grdItemInformation_OU_LeadStock = "LeadStock";


        const int pconst_grdItemInformation_OU_ColIndex_Select = 0;
        const int pconst_grdItemInformation_OU_ColIndex_OrganizationUnitID = 1;
        const int pconst_grdItemInformation_OU_ColIndex_OrganizationUnitCode = 2;
        const int pconst_grdItemInformation_OU_ColIndex_OrganizationUnit = 3;
        const int pconst_grdItemInformation_OU_ColIndex_OrganizationUnit1 = 4;
        const int pconst_grdItemInformation_OU_ColIndex_ReorderLevel = 5;
        const int pconst_grdItemInformation_OU_ColIndex_ReorderQuantity = 6;
        const int pconst_grdItemInformation_OU_ColIndex_CompanyID = 7;
        const int pconst_grdItemInformation_OU_ColIndex_CompanyCode = 8;
        const int pconst_grdItemInformation_OU_ColIndex_Company = 9;
        const int pconst_grdItemInformation_OU_ColIndex_Company1 = 10;
        const int pconst_grdItemInformation_OU_ColIndex_Createdby = 11;
        const int pconst_grdItemInformation_OU_ColIndex_CreationDate = 12;
        const int pconst_grdItemInformation_OU_ColIndex_Modifiedby = 13;
        const int pconst_grdItemInformation_OU_ColIndex_ModificationDate = 14;


        // WH... Second Grid...
        const string pconst_grdItemInformation_WH_Select1 = "CheckBoxTemplateColumn";
        const string pconst_grdItemInformation_WH_Select = "Select";
        const string pconst_grdItemInformation_WH_WarehouseID = "WarehouseID";
        const string pconst_grdItemInformation_WH_WarehouseCode = "WarehouseCode";
        const string pconst_grdItemInformation_WH_Warehouse = "Warehouse";
        const string pconst_grdItemInformation_WH_Warehouse1 = "Warehouse1";
        const string pconst_grdItemInformation_WH_CompanyID = "CompanyID";
        const string pconst_grdItemInformation_WH_CompanyCode = "CompanyCode";
        const string pconst_grdItemInformation_WH_Company = "Company";
        const string pconst_grdItemInformation_WH_Company1 = "Company1";
        const string pconst_grdItemInformation_WH_ReorderLevel = "ReorderLevel";
        const string pconst_grdItemInformation_WH_ReorderQuantity = "ReorderQuantity";
        const string pconst_grdItemInformation_WH_Createdby = "Createdby";
        const string pconst_grdItemInformation_WH_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_WH_Modifiedby = "Modifiedby";
        const string pconst_grdItemInformation_WH_ModificationDate = "ModificationDate";

        const int pconst_grdItemInformation_WH_ColIndex_Select = 0;
        const int pconst_grdItemInformation_WH_ColIndex_WareHouseID = 1;
        const int pconst_grdItemInformation_WH_ColIndex_WareHouseCode = 2;
        const int pconst_grdItemInformation_WH_ColIndex_WareHouse = 3;
        const int pconst_grdItemInformation_WH_ColIndex_WareHouse1 = 4;
        const int pconst_grdItemInformation_WH_ColIndex_ReorderLevel = 5;
        const int pconst_grdItemInformation_WH_ColIndex_ReorderQuantity = 6;
        const int pconst_grdItemInformation_WH_ColIndex_CompanyID = 7;
        const int pconst_grdItemInformation_WH_ColIndex_CompanyCode = 8;
        const int pconst_grdItemInformation_WH_ColIndex_Company = 9;
        const int pconst_grdItemInformation_WH_ColIndex_Company1 = 10;
        const int pconst_grdItemInformation_WH_ColIndex_Createdby = 11;
        const int pconst_grdItemInformation_WH_ColIndex_CreationDate = 12;
        const int pconst_grdItemInformation_WH_ColIndex_Modifiedby = 13;
        const int pconst_grdItemInformation_WH_ColIndex_ModificationDate = 14;

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varItemID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Warehouse = new DataSet();
            try
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MItem_ReorderConfiguration_OU_Search(varItemID, 0, 0);
                //SQL_MyDataSet_Detail_Information_Warehouse = objWS_MaterialManagement.MM_MItem_ReorderConfiguration_WH_Search(varItemID);
                Session["ReorderConfiguration_OU"] = SQL_MyDataSet_Detail_Information;
                //  Session["ReorderConfiguration_WH"] = SQL_MyDataSet_Detail_Information_Warehouse;

                if ((BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["ReorderConfiguration_OU"] as DataSet).Tables[0], pconst_grdItemInformation_OU_Select) == true)
                    // || (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["ReorderConfiguration_WH"] as DataSet).Tables[0], pconst_grdItemInformation_WH_Select) == true)
                    )
                {
                    ViewState["ScreenInEditMode"] = true;
                }
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                }
                Set_Operation_Button();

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

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                if ((Search_Detail_Information(Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"]))) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation_OU.DataSource = (DataSet)Session["ReorderConfiguration_OU"];
                    grdItemInformation_OU.DataBind();

                    // grdItemInformation_WH.DataSource = (DataSet)Session["ReorderConfiguration_WH"];
                    // grdItemInformation_WH.DataBind();

                    ViewState["SalesOrganizationInfo_Edit_Row"] = true;
                    ViewState["SalesOrganizationInfo_Edit_Row_Warehouse"] = true;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                //  BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MItemReorderConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MItemReorderConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton_Top, false);
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["MM_MItemReorderConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["MM_MItemReorderConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCode.ErrorMessage = (Session["MM_MItemReorderConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                ViewState["ItemID"] = "";
                hdfItemID.Value = "";
                txtCode.Text = "";
                txtDescription.Text = "";
                ViewState["ItemID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (Session["ReorderConfiguration_OU"] as DataSet).Tables[0].Rows.Clear();
                // (Session["ReorderConfiguration_WH"] as DataSet).Tables[0].Rows.Clear();
                grdItemInformation_OU.DataSource = Session["ReorderConfiguration_OU"];
                grdItemInformation_OU.DataBind();
                // grdItemInformation_WH.DataSource = Session["ReorderConfiguration_WH"];
                //grdItemInformation_WH.DataBind();
                ViewState["ScreenInEditMode"] = false;
                Set_Operation_Button();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch  
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
            }
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information_OU = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_WH = new DataSet();
            SQL_MyDataSet_Detail_Information_OU = (DataSet)Session["ReorderConfiguration_OU"];
            SQL_MyDataSet_Detail_Information_WH = (DataSet)Session["ReorderConfiguration_WH"];
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataTable Sql_MYDatatable = new DataTable();
            try
            {
                if ((BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["ReorderConfiguration_OU"] as DataSet).Tables[0], pconst_grdItemInformation_OU_Select) == false)
                    // && (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["ReorderConfiguration_WH"] as DataSet).Tables[0], pconst_grdItemInformation_WH_Select) == false)
                    )
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation_OU);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < grdItemInformation_OU.Items.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_Select]) == true)
                    {
                        // if (
                        //        (Convert.ToDecimal(SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_ReorderLevel] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_ReorderLevel]) == 0)
                        //    )
                        //{
                        //    ajxmngr.Alert((Session["MM_MItemReorderConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_OU, i, pconst_grdItemInformation_OU_ReorderLevel, false);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        if (
                                (Convert.ToDecimal(SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_LeveID]) == 0)
                            )
                        {
                            ajxmngr.Alert("Please Select Lead Time");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_OU, i, pconst_grdItemInformation_OU_LeveID, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                        if(
                           (Convert.ToDecimal(Convert.ToString(SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_SafetyStock]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information_OU.Tables[0].Rows[i][pconst_grdItemInformation_OU_SafetyStock]) == 0)
                        )
                        {
                            ajxmngr.Alert("Please Provide Safety Stock in Days.");
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_OU, i, pconst_grdItemInformation_OU_ReorderLevel, false);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }

                //for (int i = 0; i < grdItemInformation_WH.Items.Count; i++)
                //{
                //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_Select]) == true)
                //    {
                //        //if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderLevel] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderLevel]) == 0)
                //        //    && (Convert.ToDecimal(SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderQuantity] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderQuantity]) == 0))
                //        if ((Convert.ToDecimal(SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderLevel] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderLevel]) == 0))
                //        {
                //            ajxmngr.Alert((Session["MM_MItemReorderConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                //            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_WH, i, pconst_grdItemInformation_WH_ReorderLevel, false);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //        //if (Convert.ToDecimal(SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderQuantity] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : SQL_MyDataSet_Detail_Information_WH.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderQuantity]) == 0)
                //        //{
                //        //    ajxmngr.Alert((Session["MM_MItemReorderConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                //        //    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation_WH, i, pconst_grdItemInformation_WH_ReorderLevel, false);
                //        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        //}
                //    }
                //}

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #region Update_Into_Detail_DataSet_OU

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_OU()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_Warehouse = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["ReorderConfiguration_OU"];
                SQL_MyDataSet_Detail_Information_Warehouse = (DataSet)Session["ReorderConfiguration_WH"];

                for (int i = 0; i < grdItemInformation_OU.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_Select] = (grdItemInformation_OU.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_ReorderLevel] = (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_ReorderLevel].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_LeveID] = (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_LeveID].Controls[0] as RadComboBox).SelectedValue;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_ReorderQuantity] = ((grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_ReorderQuantity].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_ReorderQuantity].Controls[0] as TextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_ReorderPoint] = ((grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_ReorderPoint].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_ReorderPoint].Controls[0] as RadNumericTextBox).Text);
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_AverageConsumption] = (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_AverageConsumption].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_AverageConsumption].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_SafetyStock] = (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_SafetyStock].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_SafetyStock].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_Stocks] = (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_Stocks].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_Stocks].Controls[0] as RadNumericTextBox).Text;
                }

                //for (int i = 0; i < grdItemInformation_WH.Items.Count; i++)
                //{
                //    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_Select] = (grdItemInformation_WH.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                //    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderLevel] = (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_ReorderLevel].Controls[0] as TextBox).Text;
                //    SQL_MyDataSet_Detail_Information_Warehouse.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderQuantity] = ((grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_ReorderQuantity].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_ReorderQuantity].Controls[0] as TextBox).Text);
                //}

                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["ReorderConfiguration_OU"] = SQL_MyDataSet_Detail_Information;
                Session["ReorderConfiguration_WH"] = SQL_MyDataSet_Detail_Information_Warehouse;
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

        private void SetSelectColumn1()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["ReorderConfiguration_WH"] as DataSet;
            //for (int i = 0; i < grdItemInformation_WH.MasterTableView.Items.Count; i++)
            //{
            //    (grdItemInformation_WH.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WH_Select]);
            //    (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_ReorderLevel].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderLevel].ToString();
            //    (grdItemInformation_WH.Items[i][pconst_grdItemInformation_WH_ReorderQuantity].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_WH_ReorderQuantity].ToString();
            //}
        }

        private void SetSelectColumn()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["ReorderConfiguration_OU"] as DataSet;
            for (int i = 0; i < grdItemInformation_OU.MasterTableView.Items.Count; i++)
            {
                (grdItemInformation_OU.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_Select]);
                (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_ReorderLevel].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_ReorderLevel].ToString();
                (grdItemInformation_OU.Items[i][pconst_grdItemInformation_OU_ReorderQuantity].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_OU_ReorderQuantity].ToString();
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_MaterialManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemReorderConfiguration);
                    Session["MM_MItemReorderConfiguration_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;



                    txtCode.Text = Server.UrlDecode(Request.QueryString["Code"].ToString());
                    txtDescription.Text = Server.UrlDecode(Request.QueryString["Description"].ToString());

                    if (Request.QueryString["ItemID"] != null)
                    {
                        ViewState["ItemID"] = Request.QueryString["ItemID"];
                        hdfItemID.Value = Request.QueryString["ItemID"].ToString();
                        Search_Detail_Information(Convert.ToInt32(ViewState["ItemID"]));
                    }
                    else
                    {
                        ViewState["ItemID"] = 0;
                        hdfItemID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        ViewState["ItemID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                        (Session["ReorderConfiguration_OU"] as DataSet).Tables[0].Rows.Clear();
                        (Session["ReorderConfiguration_WH"] as DataSet).Tables[0].Rows.Clear();
                        grdItemInformation_OU.DataSource = Session["ReorderConfiguration_OU"];
                        grdItemInformation_OU.DataBind();
                        //  grdItemInformation_WH.DataSource = Session["ReorderConfiguration_WH"];
                        // grdItemInformation_WH.DataBind();
                        ViewState["ScreenInEditMode"] = false;
                        Set_Operation_Button();
                    }

                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ScreenInEditMode"] = false;

                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Validator_Error_Message();
                    Set_Control_Value_From_DataSet();

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Seven, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtCode.Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Seven);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Five, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, txtCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, 0, txtCode.Text.Trim(), false, false, 0, 0, 0, BL_Common.Common.Enum_SituationID.Five);
            hdfItemID.Value = My_DataRow["ID"].ToString();
            ViewState["ItemID"] = My_DataRow["ID"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (ViewState["ItemID"].ToString() != "")
            {
                Set_Control_Value_From_DataSet();
            }
            else
            {
                hdfItemID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["ItemID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                (Session["ReorderConfiguration_OU"] as DataSet).Tables[0].Rows.Clear();
                //   (Session["ReorderConfiguration_WH"] as DataSet).Tables[0].Rows.Clear();
                grdItemInformation_OU.DataSource = Session["ReorderConfiguration_OU"];
                grdItemInformation_OU.DataBind();
                //grdItemInformation_WH.DataSource = Session["ReorderConfiguration_WH"];
                //grdItemInformation_WH.DataBind();
                ViewState["ScreenInEditMode"] = false;
                Set_Operation_Button();
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
        }


        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        #region Operation Butons Click....

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Update_Into_Detail_DataSet_OU() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                        string varSalesOrganizationIDCode = "";
                        int varError_Number = 0;
                        try
                        {
                            varError_Number = objWS_MaterialManagement.MM_MItem_ReorderConfiguration_OU_Save(Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"]), (DataSet)Session["ReorderConfiguration_OU"], null);
                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Search_Detail_Information(Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"]));
                                Set_Control_Value_From_DataSet();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString() + " " + varSalesOrganizationIDCode;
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
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        catch
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                        finally
                        {
                            objWS_MaterialManagement = null;
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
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

                try
                {
                    //$$$ If delete from dataset is successful
                    varError_Number = objWS_MaterialManagement.MM_MItem_ReorderConfiguration_Delete(Convert.ToInt32(ViewState["ItemID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ItemID"]));

                    if (varError_Number == 0)
                    {
                        Set_Control_Value_From_DataSet();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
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
            try
            {
                Set_Control_Value_From_DataSet();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
        }

        #endregion

        #region Grid Events......

        protected void grd_OU_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }
        protected void grd_OU_ToggleSelectedState(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["DisableSelectAll_UserMappingInfo"]) == false)
            {
                if ((sender as CheckBox).Checked)
                {
                    foreach (GridDataItem dataItem in grdItemInformation_OU.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                        dataItem.Selected = true;
                    }
                }
                else
                {
                    foreach (GridDataItem dataItem in grdItemInformation_OU.MasterTableView.Items)
                    {
                        (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                        dataItem.Selected = false;
                    }
                }
            }
        }

        protected void grd_WH_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }
        protected void grd_WH_ToggleSelectedState(object sender, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["DisableSelectAll_UserMappingInfo"]) == false)
            //{
            //    if ((sender as CheckBox).Checked)
            //    {
            //        foreach (GridDataItem dataItem in grdItemInformation_WH.MasterTableView.Items)
            //        {
            //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
            //            dataItem.Selected = true;
            //        }
            //    }
            //    else
            //    {
            //        foreach (GridDataItem dataItem in grdItemInformation_WH.MasterTableView.Items)
            //        {
            //            (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
            //            dataItem.Selected = false;
            //        }
            //    }
            //}
        }

        protected void grdItemInformation_OU_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["SalesOrganizationInfo_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdItemInformation_OU.Items.Count; i++)
                {
                    if (i < grdItemInformation_OU.Items.Count)
                    {
                        grdItemInformation_OU.Items[i].Edit = true;
                    }
                }
                grdItemInformation_OU.Rebind();
                SetSelectColumn();
                ViewState["SalesOrganizationInfo_Edit_Row"] = false;
            }
            //BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, null, grdItemInformation_OU, pconst_grdItemInformation_OU_ReorderLevel, pconst_grdItemInformation_OU_ReorderQuantity);
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, null, grdItemInformation_OU, pconst_grdItemInformation_OU_ReorderLevel, pconst_grdItemInformation_OU_ReorderQuantity, pconst_grdItemInformation_OU_CreationDate, pconst_grdItemInformation_OU_ModificationDate);

        }

        protected void grdItemInformation_WH_PreRender(object source, EventArgs e)
        {
            // if (Convert.ToBoolean(ViewState["SalesOrganizationInfo_Edit_Row_Warehouse"]) == true)
            // {
            //     for (int i = 0; i < grdItemInformation_WH.Items.Count; i++)
            //     {
            //         if (i < grdItemInformation_WH.Items.Count)
            //         {
            //             grdItemInformation_WH.Items[i].Edit = true;
            //         }
            //     }
            //     grdItemInformation_WH.Rebind();
            //     SetSelectColumn1();
            //     ViewState["SalesOrganizationInfo_Edit_Row_Warehouse"] = false;
            // }
            //// BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, null, grdItemInformation_WH, pconst_grdItemInformation_WH_ReorderLevel, pconst_grdItemInformation_WH_ReorderQuantity);
            // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation_WH, pconst_grdItemInformation_WH_ReorderLevel, pconst_grdItemInformation_WH_ReorderQuantity, pconst_grdItemInformation_WH_CreationDate, pconst_grdItemInformation_WH_ModificationDate);

        }

        protected void grdItemInformation_OU_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_LeveID].Controls[0] as RadComboBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdItemInformation_OU_LeveID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbLevel_SelectedIndexChanged);

                //  BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation_OU, pconst_grdItemInformation_OU_ReorderLevel, pconst_grdItemInformation_OU_ReorderQuantity);
            }
        }

        protected void grdItemInformation_WH_ItemCreated(object sender, GridItemEventArgs e)
        {
            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{

            //    BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdItemInformation_WH, pconst_grdItemInformation_WH_ReorderLevel, pconst_grdItemInformation_WH_ReorderQuantity);
            //}
        }


        protected void grdItemInformation_OU_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation_OU, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation_OU, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                //  (item[pconst_grdItemInformation_OU_LeadTime].Controls[0] as RadNumericTextBox).MinValue =1;
                // (item[pconst_grdItemInformation_OU_LeadTime].Controls[0] as RadNumericTextBox).MaxValue = 365;
                //(item[pconst_grdItemInformation_OU_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdItemInformation_OU_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdItemInformation_OU_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdItemInformation_OU_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdItemInformation_OU_AverageConsumption].Controls[0] as RadNumericTextBox).ReadOnly = true;
               // (item[pconst_grdItemInformation_OU_SafetyStock].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_OU_ReorderQuantity].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdItemInformation_OU_LeadStock].Controls[0] as RadNumericTextBox).ReadOnly = true;

                (item[pconst_grdItemInformation_OU_AverageConsumption].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
              //  (item[pconst_grdItemInformation_OU_SafetyStock].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_OU_ReorderQuantity].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdItemInformation_OU_LeadStock].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;

               // BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdItemInformation_OU, pconst_grdItemInformation_OU_ReorderLevel, pconst_grdItemInformation_OU_ReorderQuantity, pconst_grdItemInformation_OU_CreationDate, pconst_grdItemInformation_OU_ModificationDate);
            }
        }
        protected void grdItemInformation_WH_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation_WH, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation_WH, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);

            //if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //{
            //    GridEditableItem item = (GridEditableItem)e.Item;
            //    //((item[pconst_grdItemInformation_WH_ReorderLevel]).Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.4207;
            //    //((item[pconst_grdItemInformation_WH_ReorderLevel]).Controls[0] as RadNumericTextBox).MinValue = 0;
            //    //((item[pconst_grdItemInformation_WH_ReorderLevel]).Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;

            //    //((item[pconst_grdItemInformation_WH_ReorderQuantity]).Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.4207;
            //    //((item[pconst_grdItemInformation_WH_ReorderQuantity]).Controls[0] as RadNumericTextBox).MinValue = 0;
            //    //((item[pconst_grdItemInformation_WH_ReorderQuantity]).Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;

            //    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_WH_ReorderLevel, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);
            //    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdItemInformation_WH_ReorderQuantity, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

            //    (item[pconst_grdItemInformation_WH_CreationDate].Controls[0] as TextBox).ReadOnly = true;
            //    (item[pconst_grdItemInformation_WH_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

            //    (item[pconst_grdItemInformation_WH_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
            //    (item[pconst_grdItemInformation_WH_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

            //    BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemInformation_WH, pconst_grdItemInformation_WH_ReorderLevel, pconst_grdItemInformation_WH_ReorderQuantity, pconst_grdItemInformation_WH_CreationDate, pconst_grdItemInformation_WH_ModificationDate);

            //}
        }

        #endregion


        #region btnSearchComponent & btnrdwinClose....

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemReorderConfiguration);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfItemID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            if (hdfItemID.Value != "")
                                            {
                                                ViewState["ItemID"] = hdfItemID.Value;
                                                Set_Control_Value_From_DataSet();
                                            }
                                            else
                                            {
                                                hdfItemID.Value = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                                ViewState["ItemID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                                (Session["ReorderConfiguration_OU"] as DataSet).Tables[0].Rows.Clear();
                                                (Session["ReorderConfiguration_WH"] as DataSet).Tables[0].Rows.Clear();
                                                grdItemInformation_OU.DataSource = Session["ReorderConfiguration_OU"];
                                                grdItemInformation_OU.DataBind();
                                                // grdItemInformation_WH.DataSource = Session["ReorderConfiguration_WH"];
                                                //  grdItemInformation_WH.DataBind();
                                                ViewState["ScreenInEditMode"] = false;
                                                Set_Operation_Button();
                                            }
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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

        #endregion

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void dsLevel_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsLevel, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_MM_ReorderLevel);
        }

        protected void cmbLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            if ((sender as RadComboBox).SelectedValue != "0")
            {
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                SQL_MyDataSet_Detail_Information = objWS_MaterialManagement.MM_MItem_ReorderConfiguration_OU_Search(Convert.ToInt32(ViewState["ItemID"]), 1, Convert.ToInt32((sender as RadComboBox).SelectedValue));
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    (varGridEditableItem[pconst_grdItemInformation_OU_AverageConsumption].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["AverageConsumption"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_OU_LeadStock].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["LeadStock"].ToString();
                   
                  //  (varGridEditableItem[pconst_grdItemInformation_OU_SafetyStock].Controls[0] as RadNumericTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["SafetyStock"].ToString();
                    (varGridEditableItem[pconst_grdItemInformation_OU_ReorderQuantity].Controls[0] as TextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["ReorderQuantity"].ToString();

                }
            }
            else
            {
                (varGridEditableItem[pconst_grdItemInformation_OU_AverageConsumption].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_OU_SafetyStock].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_OU_ReorderQuantity].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_OU_LeadStock].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdItemInformation_OU_Stocks].Controls[0] as RadNumericTextBox).Text = "";


            }
        }

    }
}
