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

namespace DentaSoft.Admin
{
    public partial class pg_Admin_USystemConfiguration : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_Admin_USystemConfiguration = 0;
        const byte pconstDataSet_Table_Systemconfiguration_reminderconfig = 0;

        const string pconst_grdPhaseInformation_Edit = "Edit";
        const string pconst_grdPhaseInformation_Delete = "Delete";
        const string pconst_grdPhaseInformation_PhaseID = "PhaseID";
        const string pconst_grdPhaseInformation_CompanyID = "CompanyID";
        const string pconst_grdPhaseInformation_CompanyCode = "CompanyCode";
        const string pconst_grdPhaseInformation_Fromphase = "Fromphase#";
        const string pconst_grdPhaseInformation_Tophase = "Tophase";
        const string pconst_grdPhaseInformation_CreatedByID = "CreatedbyID";
        const string pconst_grdPhaseInformation_CreatedBy = "CreatedBy";
        const string pconst_grdPhaseInformation_CreationDate = "CreationDate";
        const string pconst_grdPhaseInformation_ModifyByID = "ModifyByID";
        const string pconst_grdPhaseInformation_ModifyBy = "ModifyBy";
        const string pconst_grdPhaseInformation_ModificationDate = "ModificationDate";

        const int pconst_grdPhaseInformation_ColIndex_Edit = 0;
        const int pconst_grdPhaseInformation_ColIndex_Delete = 1;
        const int pconst_grdPhaseInformation_ColIndex_PhaseID = 2;
        const int pconst_grdPhaseInformation_ColIndex_CompanyID = 3;
        const int pconst_grdPhaseInformation_ColIndex_Fromphase = 4;
        const int pconst_grdPhaseInformation_ColIndex_Tophase = 5;
        const int pconst_grdPhaseInformation_ColIndex_CreatedbyID = 6;
        const int pconst_grdPhaseInformation_ColIndex_CreatedBy = 7;
        const int pconst_grdPhaseInformation_ColIndex_CreationDate = 8;
        const int pconst_grdPhaseInformation_ColIndex_ModifyByID = 9;
        const int pconst_grdPhaseInformation_ColIndex_ModifyBy = 10;
        const int pconst_grdPhaseInformation_ColIndex_ModificationDate = 11;

        const string pconst_grdSalesTypeInformation_Select = "Select";
        const string pconst_grdSalesTypeInformation_SoftwareSubComponentID = "SoftwareSubComponentID";
        const string pconst_grdSalesTypeInformation_SoftwareSubComponent = "SoftwareSubComponent";
        const string pconst_grdSalesTypeInformation_SalesTypeID = "SalesTypeID";
        const string pconst_grdSalesTypeInformation_SalesTypeCode = "SalesTypeCode@";
        const string pconst_grdSalesTypeInformation_SalesType = "SalesType$";
        const string pconst_grdSalesTypeInformation_SalesType1 = "SalesType1";
        const string pconst_grdSalesTypeInformation_IsFixed = "IsFixed";

        const int pconst_grdSalesTypeInformation_ColIndex_Select = 0;
        const int pconst_grdSalesTypeInformation_ColIndex_SoftwareSubComponentID = 1;
        const int pconst_grdSalesTypeInformation_ColIndex_SoftwareSubComponent = 2;
        const int pconst_grdSalesTypeInformation_ColIndex_SalesTypeID = 3;
        const int pconst_grdSalesTypeInformation_ColIndex_SalesTypeCode = 4;
        const int pconst_grdSalesTypeInformation_ColIndex_SalesType = 5;
        const int pconst_grdSalesTypeInformation_ColIndex_SalesType1 = 6;
        const int pconst_grdSalesTypeInformation_ColIndex_IsFixed = 7;

        const string pconst_grdSalesTypeInformation_WH_Select = "Select";
        const string pconst_grdSalesTypeInformation_WH_SoftwareSubComponentID = "SoftwareSubComponentID";
        const string pconst_grdSalesTypeInformation_WH_SoftwareSubComponent = "SoftwareSubComponent";
        const string pconst_grdSalesTypeInformation_WH_SalesTypeID = "SalesTypeID";
        const string pconst_grdSalesTypeInformation_WH_SalesTypeCode = "SalesTypeCode@";
        const string pconst_grdSalesTypeInformation_WH_SalesType = "SalesType$";
        const string pconst_grdSalesTypeInformation_WH_SalesType1 = "SalesType1";

        const int pconst_grdSalesTypeInformation_WH_ColIndex_Select = 0;
        const int pconst_grdSalesTypeInformation_WH_ColIndex_SoftwareSubComponentID = 1;
        const int pconst_grdSalesTypeInformation_WH_ColIndex_SoftwareSubComponent = 2;
        const int pconst_grdSalesTypeInformation_WH_ColIndex_SalesTypeID = 3;
        const int pconst_grdSalesTypeInformation_WH_ColIndex_SalesTypeCode = 4;
        const int pconst_grdSalesTypeInformation_WH_ColIndex_SalesType = 5;
        const int pconst_grdSalesTypeInformation_WH_ColIndex_SalesType1 = 6;

        const string pconst_grdAlertInformation_Edit = "Edit";
        const string pconst_grdAlertInformation_Delete = "Delete";
        const string pconst_grdAlertInformation_ReminderConfigID = "ReminderConfigID";
        const string pconst_grdAlertInformation_IdentificationUserDefineTypeID = "IdentificationUserDefineTypeID#";
        const string pconst_grdAlertInformation_IdentificationUserDefineTypeCode = "IdentificationUserDefineTypeCode@";
        const string pconst_grdAlertInformation_IdentificationUserDefineType = "IdentificationUserDefineType$";
        const string pconst_grdAlertInformation_AlertDays = "AlertDays#";
        const string pconst_grdAlertInformation_ConsiderForValidation = "ConsiderForValidation";
        const string pconst_grdAlertInformation_Createdby = "Createdby";
        const string pconst_grdAlertInformation_CreationDate = "CreationDate";
        const string pconst_grdAlertInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAlertInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_PriceListCode = "PriceListCode@";

        const int pconst_grdAlertInformation_ColIndex_Edit = 0;
        const int pconst_grdAlertInformation_ColIndex_Delete = 1;
        const int pconst_grdAlertInformation_ColIndex_ReminderConfigID = 2;
        const int pconst_grdAlertInformation_ColIndex_IdentificationUserDefineTypeID = 3;
        const int pconst_grdAlertInformation_ColIndex_IdentificationUserDefineTypeCode = 4;
        const int pconst_grdAlertInformation_ColIndex_IdentificationUserDefineType = 5;
        const int pconst_grdAlertInformation_ColIndex_AlertDays = 6;
        const int pconst_grdAlertInformation_ColIndex_ConsiderForValidation = 7;
        const int pconst_grdAlertInformation_ColIndex_Createdby = 8;
        const int pconst_grdAlertInformation_ColIndex_CreationDate =9;
        const int pconst_grdAlertInformation_ColIndex_ModifyBy = 10;
        const int pconst_grdAlertInformation_ColIndex_ModificationDate = 11;


        //*** Changes required if module is different
        WS_DentaSoft.WS_Admin objWS_Admin;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCompany.ErrorMessage = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button
     
        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                // Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                throw ex;
            }
        }

        #endregion

        //#region Set_Navigate_Button

        //protected void Set_Navigate_Button()
        //{
        //    try
        //    {
        //        BL_Common.Form_Common_Method.Set_Navigate_Button((Session["Admin_USystemConfiguration_DataSet_Company"] == null ? null : (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
        //    }
        //    catch (Exception ex)
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
        //        throw ex;
        //    }
        //}

        //#endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();

                //Grid New MinimumQuantity
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_USystemConfiguration_Search_Detail_Information();
                Session["Admin_USystemConfiguration_Phase_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["Admin_USystemConfiguration_Phase_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Alert_Information()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();

                //Grid New MinimumQuantity
                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_Admin.Admin_USystemConfiguration_Search_Detail_Alert_Information(0);
                Session["Admin_USystemConfiguration_Alert_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["Admin_USystemConfiguration_Alert_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_OU_SSC_SaleType(int varOrganizationUnitID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter returnDataAdapter = new SqlDataAdapter();

            try
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                //Grid New MinimumQuantity
                //*** Screen wise changes for parameter
                SearchResult = objWS_Admin.Admin_USystemConfiguration_SystemConfiguration_OUWise_SSCSalesType_Search(0, varOrganizationUnitID, out SQL_MyDataSet_Detail_Information, out returnDataAdapter);
                Session["Admin_USystemConfiguration_OU_SSC_SaleType"] = SQL_MyDataSet_Detail_Information;
                Session["Admin_USystemConfiguration_OU_SSC_SaleType_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_WH_SSC_SaleType(int varWarehouseID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter returnDataAdapter = new SqlDataAdapter();

            try
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                //Grid New MinimumQuantity
                //*** Screen wise changes for parameter
                SearchResult = objWS_Admin.Admin_USystemConfiguration_SystemConfiguration_WHWise_SSCSalesType_Search(0, varWarehouseID, out SQL_MyDataSet_Detail_Information, out returnDataAdapter);
                Session["Admin_USystemConfiguration_WH_SSC_SaleType"] = SQL_MyDataSet_Detail_Information;
                Session["Admin_USystemConfiguration_WH_SSC_SaleType_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet()
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdPhaseinfo);
                if (Search_Detail_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPhaseinfo.DataSource = (DataSet)Session["Admin_USystemConfiguration_Phase_DataSet"];
                    grdPhaseinfo.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_Alert_Information

        private void Set_Grid_Value_From_DataSet_Alert_Information()
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdAlertInformation);
                if (Search_Detail_Alert_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdAlertInformation.DataSource = (DataSet)Session["Admin_USystemConfiguration_Alert_DataSet"];
                    grdAlertInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion


        #region Set_Grid_Value_From_DataSet_OU_SSC_SaleType

        private void Set_Grid_Value_From_DataSet_OU_SSC_SaleType(int varOrganizationUnitID)
        {
            try
            {
                if (Search_Detail_Information_OU_SSC_SaleType(varOrganizationUnitID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSalesTypeInformation.DataSource = (DataSet)Session["Admin_USystemConfiguration_OU_SSC_SaleType"];
                    grdSalesTypeInformation.DataBind();
                    ViewState["SetReadOnlyColumn_SalesTypeInformation"] = true;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet_WH_SSC_SaleType

        private void Set_Grid_Value_From_DataSet_WH_SSC_SaleType(int varWarehouseID)
        {
            try
            {
                if (Search_Detail_Information_WH_SSC_SaleType(varWarehouseID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSalesTypeInformation_WH.DataSource = (DataSet)Session["Admin_USystemConfiguration_WH_SSC_SaleType"];
                    grdSalesTypeInformation_WH.DataBind();
                    ViewState["SetReadOnlyColumn_SalesTypeInformation_WH"] = true;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region
        protected void Update_Into_Login_Information_Session()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objLogin_Information.PrintReportHeaderOnEachPage = Chkprptheader.Checked;
            objLogin_Information.PrintCompanyInformationOnEachPage = Chkprptcompany.Checked;
            objLogin_Information.DefaultZoomPercentage = Convert.ToInt32(txtZoomlevel.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtZoomlevel.Text);
            //objLogin_Information.IncludeDeactiveInformationInReport = chkIncludeDeactiveInfoInReport.Checked;

        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_Detail_DataSet()
        {
            try
            {
                if (pnlSDConfigurationOU.Visible == true)
                {
                    DataSet Sql_MyDataSet_OU_SSC_SaleType = new DataSet();
                    Sql_MyDataSet_OU_SSC_SaleType = (DataSet)Session["Admin_USystemConfiguration_OU_SSC_SaleType"];

                    for (int i = 0; i < grdSalesTypeInformation.Items.Count; i++)
                    {
                        if (Sql_MyDataSet_OU_SSC_SaleType != null)
                        {
                            Sql_MyDataSet_OU_SSC_SaleType.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[i][pconst_grdSalesTypeInformation_Select] = (grdSalesTypeInformation.Items[i][pconst_grdSalesTypeInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;
                            Sql_MyDataSet_OU_SSC_SaleType.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[i][pconst_grdSalesTypeInformation_SalesTypeID] = Convert.ToInt32((grdSalesTypeInformation.Items[i][pconst_grdSalesTypeInformation_SalesTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalesTypeInformation.Items[i][pconst_grdSalesTypeInformation_SalesTypeID].Controls[0] as RadNumericTextBox).Text);
                            Sql_MyDataSet_OU_SSC_SaleType.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[i][pconst_grdSalesTypeInformation_SalesTypeCode.Remove(pconst_grdSalesTypeInformation_SalesTypeCode.IndexOf("@"))] = (grdSalesTypeInformation.Items[i][pconst_grdSalesTypeInformation_SalesTypeCode].Controls[0] as TextBox).Text;
                            Sql_MyDataSet_OU_SSC_SaleType.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[i][pconst_grdSalesTypeInformation_SalesType.Remove(pconst_grdSalesTypeInformation_SalesType.IndexOf("$"))] = (grdSalesTypeInformation.Items[i][pconst_grdSalesTypeInformation_SalesType].Controls[0] as TextBox).Text;
                            Sql_MyDataSet_OU_SSC_SaleType.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[i][pconst_grdSalesTypeInformation_IsFixed] = (grdSalesTypeInformation.Items[i][pconst_grdSalesTypeInformation_IsFixed].Controls[0] as CheckBox).Checked;

                            Sql_MyDataSet_OU_SSC_SaleType.AcceptChanges();
                        }
                    }
                    Session["Admin_USystemConfiguration_OU_SSC_SaleType"] = Sql_MyDataSet_OU_SSC_SaleType;
                }

                if (pnlSDConfigurationWH.Visible == true)
                {
                    DataSet Sql_MyDataSet_WH_SSC_SaleType = new DataSet();
                    Sql_MyDataSet_WH_SSC_SaleType = (DataSet)Session["Admin_USystemConfiguration_WH_SSC_SaleType"];

                    for (int i = 0; i < grdSalesTypeInformation_WH.Items.Count; i++)
                    {
                        if (Sql_MyDataSet_WH_SSC_SaleType != null)
                        {
                            Sql_MyDataSet_WH_SSC_SaleType.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[i][pconst_grdSalesTypeInformation_WH_Select] = (grdSalesTypeInformation_WH.Items[i][pconst_grdSalesTypeInformation_WH_Select].FindControl("chkSelectAll") as CheckBox).Checked;
                            Sql_MyDataSet_WH_SSC_SaleType.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[i][pconst_grdSalesTypeInformation_WH_SalesTypeID] = Convert.ToInt32((grdSalesTypeInformation_WH.Items[i][pconst_grdSalesTypeInformation_WH_SalesTypeID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdSalesTypeInformation_WH.Items[i][pconst_grdSalesTypeInformation_WH_SalesTypeID].Controls[0] as RadNumericTextBox).Text);
                            Sql_MyDataSet_WH_SSC_SaleType.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[i][pconst_grdSalesTypeInformation_WH_SalesTypeCode.Remove(pconst_grdSalesTypeInformation_WH_SalesTypeCode.IndexOf("@"))] = (grdSalesTypeInformation_WH.Items[i][pconst_grdSalesTypeInformation_WH_SalesTypeCode].Controls[0] as TextBox).Text;
                            Sql_MyDataSet_WH_SSC_SaleType.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[i][pconst_grdSalesTypeInformation_WH_SalesType.Remove(pconst_grdSalesTypeInformation_WH_SalesType.IndexOf("$"))] = (grdSalesTypeInformation_WH.Items[i][pconst_grdSalesTypeInformation_WH_SalesType].Controls[0] as TextBox).Text;

                            Sql_MyDataSet_WH_SSC_SaleType.AcceptChanges();
                        }
                    }

                    Session["Admin_USystemConfiguration_WH_SSC_SaleType"] = Sql_MyDataSet_WH_SSC_SaleType;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet_Company = new DataSet();
            DataSet Sql_MyDataSet_OU = new DataSet();
            DataSet Sql_MyDataSet_WH = new DataSet();
            DataSet Sql_MyDataSet_Sysconfig = new DataSet();


            try
            {
                Sql_MyDataSet_Company = (DataSet)Session["Admin_USystemConfiguration_DataSet_Company"];
                Sql_MyDataSet_OU = (DataSet)Session["Admin_USystemConfiguration_DataSet_OU"];
                Sql_MyDataSet_WH = (DataSet)Session["Admin_USystemConfiguration_DataSet_WH"];
                Sql_MyDataSet_Sysconfig = (DataSet)Session["Admin_USystemConfiguration"];


                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];



                if (Sql_MyDataSet_Company != null)
                {
                    //*** Screen wise changes                
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"] = Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PaymentReceiptInstrumentExpireInMonth"] = txtPaymentreceiptinstrumentexp.Text.Trim();
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NoOfDaysForCollecton"] = txtCollectiondays.Text.Trim();
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AdhocItemCommissionPercentage"] = txtADHOCItemCommission.Text.Trim();
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PrintReportHeaderOnEachPage"] = Chkprptheader.Checked;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PrintCompanyInformationOnEachPage"] = Chkprptcompany.Checked;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ZoomLevel"] = Convert.ToInt32(txtZoomlevel.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtZoomlevel.Text);

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DeductionRate"] = Convert.ToDecimal(txtDeductionRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDeductionRate.Text);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OvertimeRate"] = Convert.ToDecimal(txtOverTimeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOverTimeRate.Text);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AbsentDeduction"] = Convert.ToDecimal(txtAbsentDeduction.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAbsentDeduction.Text);

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Ignorezerocreditlimit"] = chkIgnoreZeroCreditLimit.Checked;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["IncludeDeactiveInformationInReport"] = chkIncludeDeactiveInfoInReport.Checked;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DeductPenaltyOnSaleReturn"] = chkDeductPenaltyOnSaleReturn.Checked;


                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ResidentAttributeID"] = Convert.ToUInt32(hdfTelephoneResID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTelephoneResID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ResidentAttributeCode"] = txtTelephoneResCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ResidentAttribute"] = txtTelephoneRes.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OfficeAttributeID"] = Convert.ToUInt32(hdfTelephoneOffID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTelephoneOffID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OfficeAttributeCode"] = txtTelephoneOffCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OfficeAttribute"] = txtTelephoneOff.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["FaxAttributeID"] = Convert.ToInt32(hdfFaxID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfFaxID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["FaxAttributeCode"] = txtFaxCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["FaxAttribute"] = txtFax.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AddressTemplateID"] = Convert.ToInt32(cmbWorkAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWorkAddress.SelectedValue);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AddressTemplate"] = txtWorkAddress.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ContactTemplateID"] = Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ContactTemplate"] = txtWorkContact.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"] = Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"] = txtSaleOrganizationCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SalesOrganization"] = txtSaleOrganization.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DistributionChannelID"] = Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"] = txtDistributionChannelCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DistributionChannel"] = txtDistributionChannel.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultWholeSalePriceListID"] = Convert.ToInt32(hdfDefaultWholeSalePriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultWholeSalePriceListID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultWholeSalePriceListCode"] = txtDefaultWholeSalePriceListCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultWholeSalePriceList"] = txtDefaultWholeSalePriceList.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultRetailPriceListID"] = Convert.ToInt32(hdfDefaultRetailPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultRetailPriceListID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultRetailPriceListCode"] = txtDefaultRetailPriceListCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultRetailPriceList"] = txtDefaultRetailPriceList.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowPurchaseReturnWithouReference"] = chkAllowPurchaseReturnWithoutReference.Checked;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowSaleReturnWithouReference"] = chkAllowSaleReturnWithoutReference.Checked;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowSaleReturnInDifferentOU"] = chkAllowSaleReturnInDifferentOU.Checked;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["TransactionPhaseID"] = Convert.ToInt32(hdfCMPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCMPhaseID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["TransactionPhaseCode"] = txtCMPhaseCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["TransactionPhasePhase"] = txtCMPhase.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseID"] = Convert.ToInt32(hdfCustomerPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerPhaseID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseCode"] = txtCustomerPhaseCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CustomerStatementPhase"] = txtCustomerPhase.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["EmployeeStatementPhaseID"] = Convert.ToInt32(hdfEmployeePhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeePhaseID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["EmployeeStatementPhaseCode"] = txtEmployeePhaseCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["EmployeeStatementPhase"] = txtEmployeePhase.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SupplierStatementPhaseID"] = Convert.ToInt32(hdfSupplierPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierPhaseID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SupplierStatementPhaseCode"] = txtSupplierPhaseCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SupplierStatementPhase"] = txtSupplierPhase.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ItemRelatedRemark"] = txtItemRelatedRemark.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipSignatureAuthorityEmployeeID"] = Convert.ToInt32(hdfPackslipSignatureAuthorityID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPackslipSignatureAuthorityID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipSignatureAuthorityEmployeeCode"] = txtPackslipSignatureAuthorityCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipSignatureAuthorityEmployee"] = txtPackslipSignatureAuthority.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipShowWeightUOMID"] = Convert.ToInt32(hdfWeightUOMID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWeightUOMID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipShowWeightUOMCode"] = txtWeightUOMCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipShowWeightUOM"] = txtWeightUOM.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["InvoicePrint"] = txtInvoicePrint.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ConsiderMonthsSaleInformation"] = Convert.ToInt32(txtConsiderMonthsSaleInformation.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConsiderMonthsSaleInformation.Text);

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ShowDateInArabicFormat"] = chkShowDateInOtherLanguage.Checked;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["FaxAttributeID"] = Convert.ToInt32(hdfFaxID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfFaxID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["FaxAttributeCode"] = txtFaxCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["FaxAttribute"] = txtFax.Text;

                    //========================================================================================================================

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowPositiveStockAdjustmentByUnits"] = chkAllowPositiveStockAdjustmentUnit.Checked;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByUnitsAuthorizationGroupID"] = Convert.ToInt32(hdfPositiveStockAdjustmentUnitAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositiveStockAdjustmentUnitAuthorizationGroupID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByUnitsAuthorizationGroupCode"] = txtPositiveStockAdjustmentUnitAuthorizationGroupCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByUnitsAuthorizationGroup"] = txtPositiveStockAdjustmentUnitAuthorizationGroupDescription.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowNegativeStockAdjustmentByUnits"] = chkAllowNegativeStockAdjustmentUnit.Checked;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByUnitsAuthorizationGroupID"] = Convert.ToInt32(hdfNegativeStockAdjustmentUnitAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNegativeStockAdjustmentUnitAuthorizationGroupID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByUnitsAuthorizationGroupCode"] = txtNegativeStockAdjustmentUnitAuthorizationGroupCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByUnitsAuthorizationGroup"] = txtNegativeStockAdjustmentUnitAuthorizationGroupDescription.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowPositiveStockAdjustmentByValue"] = chkAllowPositiveStockAdjustmentValue.Checked;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByValueAuthorizationGroupID"] = Convert.ToInt32(hdfPositiveStockAdjustmentValueAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositiveStockAdjustmentValueAuthorizationGroupID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByValueAuthorizationGroupCode"] = txtPositiveStockAdjustmentValueAuthorizationGroupCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByValueAuthorizationGroup"] = txtPositiveStockAdjustmentValueAuthorizationGroupDescription.Text;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowNegativeStockAdjustmentByValue"] = chkAllowNegativeStockAdjustmentValue.Checked;

                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByValueAuthorizationGroupID"] = Convert.ToInt32(hdfNegativeStockAdjustmentValueAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNegativeStockAdjustmentValueAuthorizationGroupID.Value);
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByValueAuthorizationGroupCode"] = txtNegativeStockAdjustmentValueAuthorizationGroupCode.Text;
                    Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByValueAuthorizationGroup"] = txtNegativeStockAdjustmentValueAuthorizationGroupDescription.Text;

                    Sql_MyDataSet_Company.AcceptChanges();
                }

                if (Sql_MyDataSet_OU != null)
                {
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationunitcode.Text;
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationunit.Text;

                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ReceiptTypeID"] = Convert.ToByte(cmbReceipttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceipttype.SelectedValue);
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ReceiptModeID"] = Convert.ToByte(cmbReceiptmode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptmode.SelectedValue);

                    if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank))
                    {
                        Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankDetailID"] = Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value);
                        Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetailCode"] = txtBankcashcode.Text;
                        Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetail"] = txtBankcash.Text;
                    }
                    else if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash))
                    {
                        Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CashDetailID"] = Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value);
                        Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetailCode"] = txtBankcashcode.Text;
                        Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetail"] = txtBankcash.Text;
                    }
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCD_OUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCD_OUID.Value);
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCD_OU.Text;
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD_OUDescription.Text;

                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PriceListID"] = Convert.ToInt32(hdfPricelist_OU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPricelist_OU.Value);
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PriceListCode"] = txtPricelist_OU.Text;
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PriceList"] = txtPricelist_OUDesc.Text;
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Isfixed"] = chkIsFixed_OU.Checked;

                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSaleGroupTCDID"] = Convert.ToInt32(hdfCreditSaleGroupTCD_OUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditSaleGroupTCD_OUID.Value);
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSaleGroupTCDCode"] = txtCreditSaleGroupTCD_OU.Text;
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSaleGroupTCD"] = txtCreditSaleGroupTCD_OUDescription.Text;

                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSalePriceListID"] = Convert.ToInt32(hdfCreditSalePricelist_OU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditSalePricelist_OU.Value);
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSalePriceListCode"] = txtCreditSalePricelist_OU.Text;
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSalePriceList"] = txtCreditSalePricelist_OUDesc.Text;
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowZeroValuePurchase"] = chkAllowZeroValuePurchase.Checked;
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowZeroValueSale"] = chkAllowZeroValueSale.Checked;

                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroupID"] = Convert.ToInt32(hdfOUSaleAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUSaleAuthorizationGroupID.Value);
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroupCode"] = txtOUSaleAuthorizationGroupCode.Text;
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroup"] = txtOUSaleAuthorizationGroupDescription.Text;

                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroupID"] = Convert.ToInt32(hdfOUPurchaseAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUPurchaseAuthorizationGroupID.Value);
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroupCode"] = txtOUPurchaseAuthorizationGroupCode.Text;
                    Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroup"] = txtOUPurchaseAuthorizationGroupDescription.Text;

                    Sql_MyDataSet_OU.AcceptChanges();
                }

                if (Sql_MyDataSet_WH != null)
                {
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["WarehouseID"] = Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value);
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["WarehouseCode"] = txtWarehousecode.Text;
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Warehouse"] = txtWarehouse.Text;

                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ReceiptTypeID"] = Convert.ToByte(cmbWHReceipttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWHReceipttype.SelectedValue);
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ReceiptModeID"] = Convert.ToByte(cmbWHReceiptmode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWHReceiptmode.SelectedValue);

                    if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank))
                    {
                        Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankDetailID"] = Convert.ToInt32(hdfWHBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWHBankID.Value);
                        Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetailCode"] = txtWHBankcashcode.Text;
                        Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetail"] = txtWHBankcash.Text;
                    }
                    else if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash))
                    {
                        Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CashDetailID"] = Convert.ToInt32(hdfWHCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWHCashID.Value);
                        Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetailCode"] = txtWHBankcashcode.Text;
                        Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetail"] = txtWHBankcash.Text;
                    }
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCDID"] = Convert.ToInt32(hdfGroupTCD_WHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCD_WHID.Value);
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCDCode"] = txtGroupTCD_WH.Text;
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCD"] = txtGroupTCD_WHDescription.Text;

                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PriceListID"] = Convert.ToInt32(hdfPricelist_WH.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPricelist_WH.Value);
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PriceListCode"] = txtPricelist_WH.Text;
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PriceList"] = txtPricelist_WHDesc.Text;
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Isfixed"] = chkIsFixed_WH.Checked;

                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowZeroValueSale"] = chkAllowZeroValueSale_WH.Checked;
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowZeroValuePurchase"] = chkAllowZeroValuePurchase_WH.Checked;

                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroupID"] = Convert.ToInt32(hdfWHSaleAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWHSaleAuthorizationGroupID.Value);
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroupCode"] = txtWHSaleAuthorizationGroupCode.Text;
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroup"] = txtWHSaleAuthorizationGroupDescription.Text;

                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroupID"] = Convert.ToInt32(hdfWHPurchaseAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWHPurchaseAuthorizationGroupID.Value);
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroupCode"] = txtWHPurchaseAuthorizationGroupCode.Text;
                    Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroup"] = txtWHPurchaseAuthorizationGroupDescription.Text;

                    Sql_MyDataSet_WH.AcceptChanges();
                }
                if (Sql_MyDataSet_Sysconfig != null)
                {
                    Sql_MyDataSet_Sysconfig.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupInfoLevel"] = Convert.ToInt32(txtGroupinfolevel.Text);
                    Sql_MyDataSet_Sysconfig.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["StampValidDuration"] = Convert.ToInt32(txtStampvalidduration.Text==""?BL_Common.Common.Const_Zero_Value_In_String_DataType:txtStampvalidduration.Text);
                    Sql_MyDataSet_Sysconfig.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashAccountInJV"] = chkBankcashinjv.Checked;
                    Sql_MyDataSet_Sysconfig.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CustomerName"] = txtCustomername.Text;
                    Sql_MyDataSet_Sysconfig.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PhaseID"] = Convert.ToInt32(hdfPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPhaseID.Value);
                    Sql_MyDataSet_Sysconfig.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PhaseCode"] = txtPhaseCode.Text;
                    Sql_MyDataSet_Sysconfig.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Phase"] = txtPhase.Text;

                    Sql_MyDataSet_Sysconfig.AcceptChanges();
                }

                //*** Screen wise changes

                Session["Admin_USystemConfiguration_DataSet_Company"] = Sql_MyDataSet_Company;
                Session["Admin_USystemConfiguration_DataSet_OU"] = Sql_MyDataSet_OU;
                Session["Admin_USystemConfiguration_DataSet_WH"] = Sql_MyDataSet_WH;
                Session["Admin_USystemConfiguration"] = Sql_MyDataSet_Sysconfig;

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet_Company = null;
                Sql_MyDataSet_OU = null;
            }

            return varReturnVal;
        }

        #endregion

        private void Set_Link_For_OrganizationUnit()
        {
            if (hdfOrganizationUnitID.Value != "")
            {
                lnkbtnAccountConfigurationOU.Enabled = true;
                lnkbtnMMConfigurationOU.Enabled = true;
                lnkbtnSDConfigurationOU.Enabled = true;
            }
            else
            {
                lnkbtnAccountConfigurationOU.Enabled = false;
                lnkbtnMMConfigurationOU.Enabled = false;
                lnkbtnSDConfigurationOU.Enabled = false;

                pnlOULinkDetail.Visible = false;
                pnlMMConfigurationOU.Visible = false;
                pnlSDConfigurationOU.Visible = false;
                pnlAccountConfigurationOU.Visible = false;
            }
        }

        private void Set_Link_For_Company()
        {
            if (hdfCompanyID.Value != "")
            {
                lnkbtnMMConfigurationCM.Enabled = true;
                lnkbtnREConfigurationCM.Enabled = true;
                lnkbtnReportConfigurationCM.Enabled = true;
                lnkbtnSDConfigurationCM.Enabled = true;
                lnkbtnHRConfigurationCM.Enabled = true;
            }
            else
            {
                lnkbtnMMConfigurationCM.Enabled = false;
                lnkbtnREConfigurationCM.Enabled = false;
                lnkbtnReportConfigurationCM.Enabled = false;
                lnkbtnSDConfigurationCM.Enabled = false;
                lnkbtnHRConfigurationCM.Enabled = false;

                pnlCompanyLinkDetail.Visible = false;
                pnlMMConfigurationCM.Visible = false;
                pnlCompanyPhaseInformation.Visible = false;
                pnlSDConfigurationCM.Visible = false;
                pnlREConfigurationCM.Visible = false;
                pnlReportConfigurationCM.Visible = false;
                pnlHRConfigurationCM.Visible = false;
            }
        }

        private void Set_Link_For_Warehouse()
        {
            if (hdfWarehouseID.Value != "")
            {
                lnkbtnAccountConfigurationWH.Enabled = true;
                lnkbtnMMConfigurationWH.Enabled = true;
                lnkbtnSDConfigurationWH.Enabled = true;
            }
            else
            {
                lnkbtnAccountConfigurationWH.Enabled = false;
                lnkbtnMMConfigurationWH.Enabled = false;
                lnkbtnSDConfigurationWH.Enabled = false;

                pnlWarehouseLinkDetail.Visible = false;
                pnlMMConfigurationWH.Visible = false;
                pnlSDConfigurationWH.Visible = false;
                pnlAccountConfigurationWH.Visible = false;
            }
        }

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {

                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                //*** Screen wise changes
                if (rdMulPageSystemConfiguration.SelectedIndex == 1)
                {
                    hdfCompanyID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CompanyID"].ToString();
                    txtPaymentreceiptinstrumentexp.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PaymentReceiptInstrumentExpireInMonth"].ToString();
                     txtCollectiondays.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NoOfDaysForCollecton"].ToString();
                    txtADHOCItemCommission.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AdhocItemCommissionPercentage"].ToString();
                    Chkprptheader.Checked = Convert.ToBoolean((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PrintReportHeaderOnEachPage"]);
                    Chkprptcompany.Checked = Convert.ToBoolean((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PrintCompanyInformationOnEachPage"]);
                    txtZoomlevel.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ZoomLevel"].ToString());

                    txtDeductionRate.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DeductionRate"].ToString());
                    txtOverTimeRate.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OvertimeRate"].ToString());
                    txtAbsentDeduction.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AbsentDeduction"].ToString());
                    chkIgnoreZeroCreditLimit.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Ignorezerocreditlimit"]));
                    chkDeductPenaltyOnSaleReturn.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DeductPenaltyOnSaleReturn"]));
                    chkIncludeDeactiveInfoInReport.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["IncludeDeactiveInformationInReport"]));

                    hdfTelephoneResID.Value = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ResidentAttributeID"].ToString());
                    txtTelephoneResCode.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ResidentAttributeCode"].ToString());
                    txtTelephoneRes.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ResidentAttribute"].ToString());

                    hdfTelephoneOffID.Value = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OfficeAttributeID"].ToString());
                    txtTelephoneOffCode.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OfficeAttributeCode"].ToString());
                    txtTelephoneOff.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OfficeAttribute"].ToString());

                    hdfFaxID.Value = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["FaxAttributeID"].ToString());
                    txtFaxCode.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["FaxAttributeCode"].ToString());
                    txtFax.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["FaxAttribute"].ToString());

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWorkAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, 0, objLogin_Information.LoginReferenceID, false, true, false, true);

                    cmbWorkAddress.SelectedValue = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AddressTemplateID"].ToString());
                    txtWorkAddress.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AddressTemplate"].ToString());

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContacttemplate, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, 0, objLogin_Information.LoginReferenceID, false, true, false, true);

                    cmbContacttemplate.SelectedValue = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ContactTemplateID"].ToString());
                    txtWorkContact.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ContactTemplate"].ToString());

                    txtAbsentDeduction.Text = ((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AbsentDeduction"].ToString());

                    hdfSaleOrganizationID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SalesOrganizationID"].ToString();
                    txtSaleOrganizationCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SalesOrganizationCode"].ToString();
                    txtSaleOrganization.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SalesOrganization"].ToString();

                    hdfDistributionChannel.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DistributionChannelID"].ToString();
                    txtDistributionChannelCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DistributionChannelCode"].ToString();
                    txtDistributionChannel.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DistributionChannel"].ToString();

                    hdfDefaultWholeSalePriceListID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultWholeSalePriceListID"].ToString();
                    txtDefaultWholeSalePriceListCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultWholeSalePriceListCode"].ToString();
                    txtDefaultWholeSalePriceList.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultWholeSalePriceList"].ToString();

                    hdfDefaultRetailPriceListID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultRetailPriceListID"].ToString();
                    txtDefaultRetailPriceListCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultRetailPriceListCode"].ToString();
                    txtDefaultRetailPriceList.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["DefaultRetailPriceList"].ToString();

                    hdfPackslipSignatureAuthorityID.Value= (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipSignatureAuthorityEmployeeID"].ToString();
                    txtPackslipSignatureAuthorityCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipSignatureAuthorityEmployeeCode"].ToString();
                    txtPackslipSignatureAuthority.Text= (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipSignatureAuthorityEmployee"].ToString();

                    hdfWeightUOMID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipShowWeightUOMID"].ToString();
                    txtWeightUOMCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipShowWeightUOMCode"].ToString();
                    txtWeightUOM.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PackSlipShowWeightUOM"].ToString();

                    txtItemRelatedRemark.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ItemRelatedRemark"].ToString();

                    chkAllowPurchaseReturnWithoutReference.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowPurchaseReturnWithouReference"]));
                    chkAllowSaleReturnWithoutReference.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowSaleReturnWithouReference"]));
                    chkAllowSaleReturnInDifferentOU.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowSaleReturnInDifferentOU"]));

                    chkShowDateInOtherLanguage.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ShowDateInArabicFormat"]));

                    ViewState["NatureOfBusinessID"] = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NatureOfBusinessID"].ToString();
                    if (Convert.ToByte(ViewState["NatureOfBusinessID"]) == Convert.ToByte(BL_Common.Common.Auto_FI_NatureOfBusiness.RealEstate))
                    {
                        chkShowDateInOtherLanguage.Enabled = true;
                    }
                    else
                    {
                        chkShowDateInOtherLanguage.Enabled = false;
                    }

                    txtInvoicePrint.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["InvoicePrint"].ToString();

                    txtConsiderMonthsSaleInformation.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ConsiderMonthsSaleInformation"].ToString();

                    hdfCMPhaseID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["TransactionPhaseID"].ToString();
                    txtCMPhaseCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["TransactionPhaseCode"].ToString();
                    txtCMPhase.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["TransactionPhasePhase"].ToString();

                    hdfCustomerPhaseID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseID"].ToString();
                    txtCustomerPhaseCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CustomerStatementPhaseCode"].ToString();
                    txtCustomerPhase.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CustomerStatementPhase"].ToString();

                    hdfEmployeePhaseID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["EmployeeStatementPhaseID"].ToString();
                    txtEmployeePhaseCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["EmployeeStatementPhaseCode"].ToString();
                    txtEmployeePhase.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["EmployeeStatementPhase"].ToString();

                    hdfSupplierPhaseID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SupplierStatementPhaseID"].ToString();
                    txtSupplierPhaseCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SupplierStatementPhaseCode"].ToString();
                    txtSupplierPhase.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SupplierStatementPhase"].ToString();

                    //===============================================

                    chkAllowPositiveStockAdjustmentUnit.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowPositiveStockAdjustmentByUnits"]));

                    hdfPositiveStockAdjustmentUnitAuthorizationGroupID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByUnitsAuthorizationGroupID"].ToString();
                    txtPositiveStockAdjustmentUnitAuthorizationGroupCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByUnitsAuthorizationGroupCode"].ToString();
                    txtPositiveStockAdjustmentUnitAuthorizationGroupDescription.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByUnitsAuthorizationGroup"].ToString();

                    chkAllowNegativeStockAdjustmentUnit.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowNegativeStockAdjustmentByUnits"]));

                    hdfNegativeStockAdjustmentUnitAuthorizationGroupID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByUnitsAuthorizationGroupID"].ToString();
                    txtNegativeStockAdjustmentUnitAuthorizationGroupCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByUnitsAuthorizationGroupCode"].ToString();
                    txtNegativeStockAdjustmentUnitAuthorizationGroupDescription.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByUnitsAuthorizationGroup"].ToString();

                    chkAllowPositiveStockAdjustmentValue.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowPositiveStockAdjustmentByValue"]));

                    hdfPositiveStockAdjustmentValueAuthorizationGroupID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByValueAuthorizationGroupID"].ToString();
                    txtPositiveStockAdjustmentValueAuthorizationGroupCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByValueAuthorizationGroupCode"].ToString();
                    txtPositiveStockAdjustmentValueAuthorizationGroupDescription.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PositiveStockAdjustmentByValueAuthorizationGroup"].ToString();

                    chkAllowNegativeStockAdjustmentValue.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowNegativeStockAdjustmentByValue"]));

                    hdfNegativeStockAdjustmentValueAuthorizationGroupID.Value = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByValueAuthorizationGroupID"].ToString();
                    txtNegativeStockAdjustmentValueAuthorizationGroupCode.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByValueAuthorizationGroupCode"].ToString();
                    txtNegativeStockAdjustmentValueAuthorizationGroupDescription.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["NegativeStockAdjustmentByValueAuthorizationGroup"].ToString();

                    Set_AuthorizationGroup_For_PositiveStockAdjustmentUnit();
                    Set_AuthorizationGroup_For_NegativeStockAdjustmentUnit();
                    Set_AuthorizationGroup_For_PositiveStockAdjustmentValue();
                    Set_AuthorizationGroup_For_NegativeStockAdjustmentValue();
                }
                if (Session["Admin_USystemConfiguration_DataSet_OU"] != null)
                {
                    if (rdMulPageSystemConfiguration.SelectedIndex == 2)
                    {
                        hdfOrganizationUnitID.Value = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                        txtOrganizationunitcode.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                        txtOrganizationunit.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                        cmbReceiptmode.SelectedValue = ((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ReceiptModeID"].ToString());


                        if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank))
                        {
                            hdfBankID.Value = ((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString());
                            txtBankcashcode.Text = ((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetailCode"].ToString());
                            txtBankcash.Text = ((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetail"].ToString());
                        }
                        else if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash))
                        {
                            hdfCashID.Value = ((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString());
                            txtBankcashcode.Text = ((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetailCode"].ToString());
                            txtBankcash.Text = ((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetail"].ToString());
                        }

                        if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank))
                        {
                            cmbReceipttype.Items.Clear();
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbReceiptmode.SelectedValue), objLogin_Information.LoginLanguageID, true);
                            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankcashcode, txtBankcashcode.ID, imgbtnBankcash.ID, "", 0, "");
                        }
                        else if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash))
                        {
                            cmbReceipttype.Items.Clear();
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbReceiptmode.SelectedValue), objLogin_Information.LoginLanguageID, true);
                            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankcashcode, txtBankcashcode.ID, imgbtnBankcash.ID, "", 0, "");
                        }
                        else if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Voucher))
                        {
                            cmbReceipttype.Items.Clear();
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbReceiptmode.SelectedValue), objLogin_Information.LoginLanguageID, true);
                        }
                        else if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Card))
                        {
                            cmbReceipttype.Items.Clear();
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbReceiptmode.SelectedValue), objLogin_Information.LoginLanguageID, true);
                        }

                        cmbReceipttype.SelectedValue = ((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ReceiptTypeID"].ToString());

                        hdfGroupTCD_OUID.Value = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                        txtGroupTCD_OU.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                        txtGroupTCD_OUDescription.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                        hdfPricelist_OU.Value = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PricelistID"].ToString();
                        txtPricelist_OU.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PricelistCode"].ToString();
                        txtPricelist_OUDesc.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Pricelist"].ToString();
                        chkIsFixed_OU.Checked = Convert.ToBoolean((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Isfixed"].ToString());

                        hdfCreditSaleGroupTCD_OUID.Value = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSaleGroupTCDID"].ToString();
                        txtCreditSaleGroupTCD_OU.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSaleGroupTCDCode"].ToString();
                        txtCreditSaleGroupTCD_OUDescription.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSaleGroupTCD"].ToString();

                        hdfCreditSalePricelist_OU.Value = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSalePricelistID"].ToString();
                        txtCreditSalePricelist_OU.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSalePricelistCode"].ToString();
                        txtCreditSalePricelist_OUDesc.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreditSalePricelist"].ToString();

                        chkAllowZeroValuePurchase.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowZeroValuePurchase"]));

                        hdfOUPurchaseAuthorizationGroupID.Value = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroupID"].ToString();
                        txtOUPurchaseAuthorizationGroupCode.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroupCode"].ToString();
                        txtOUPurchaseAuthorizationGroupDescription.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroup"].ToString();

                        chkAllowZeroValueSale.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowZeroValueSale"]));

                        hdfOUSaleAuthorizationGroupID.Value = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroupID"].ToString();
                        txtOUSaleAuthorizationGroupCode.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroupCode"].ToString();
                        txtOUSaleAuthorizationGroupDescription.Text = (Session["Admin_USystemConfiguration_DataSet_OU"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroup"].ToString();

                        Set_AuthorizationGroup_For_OU_Purchase();
                        Set_AuthorizationGroup_For_OU_Sale();
                    }
                }

                Set_Grid_Value_From_DataSet();
                Set_Grid_Value_From_DataSet_Alert_Information();
                //*** Screen wise changes                
                //lblCreatedBy.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                //lblModifyBy.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                //lblCreationDate.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                //lblModificationDate.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                //txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                //lblRecord.Text = (Session["Admin_USystemConfiguration_DataSet_Company"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows.Count.ToString();

                //Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom)] = null;
                //Set_MultiLanguage_Attribute();


                if (Session["Admin_USystemConfiguration_DataSet_WH"] != null)
                {
                    if (rdMulPageSystemConfiguration.SelectedIndex == 3)
                    {
                        hdfWarehouseID.Value = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["WarehouseID"].ToString();
                        txtWarehousecode.Text = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["WarehouseCode"].ToString();
                        txtWarehouse.Text = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Warehouse"].ToString();

                        cmbWHReceiptmode.SelectedValue = ((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ReceiptModeID"].ToString());


                        if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank))
                        {
                            hdfWHBankID.Value = ((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankDetailID"].ToString());
                            txtWHBankcashcode.Text = ((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetailCode"].ToString());
                            txtWHBankcash.Text = ((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetail"].ToString());
                        }
                        else if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash))
                        {
                            hdfWHCashID.Value = ((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["CashDetailID"].ToString());
                            txtWHBankcashcode.Text = ((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetailCode"].ToString());
                            txtWHBankcash.Text = ((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashDetail"].ToString());
                        }

                        if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank))
                        {
                            cmbWHReceipttype.Items.Clear();
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWHReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbWHReceiptmode.SelectedValue), objLogin_Information.LoginLanguageID, true);
                            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankcashcode, txtBankcashcode.ID, imgbtnBankcash.ID, "", 0, "");
                        }
                        else if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash))
                        {
                            cmbWHReceipttype.Items.Clear();
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWHReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbWHReceiptmode.SelectedValue), objLogin_Information.LoginLanguageID, true);
                            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankcashcode, txtBankcashcode.ID, imgbtnBankcash.ID, "", 0, "");
                        }
                        else if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Voucher))
                        {
                            cmbWHReceipttype.Items.Clear();
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWHReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbWHReceiptmode.SelectedValue), objLogin_Information.LoginLanguageID, true);
                        }
                        else if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Card))
                        {
                            cmbWHReceipttype.Items.Clear();
                            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWHReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToByte(cmbWHReceiptmode.SelectedValue), objLogin_Information.LoginLanguageID, true);
                        }

                        cmbWHReceipttype.SelectedValue = ((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["ReceiptTypeID"].ToString());

                        hdfGroupTCD_WHID.Value = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCDID"].ToString();
                        txtGroupTCD_WH.Text = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCDCode"].ToString();
                        txtGroupTCD_WHDescription.Text = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["GroupTCD"].ToString();

                        hdfPricelist_WH.Value = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PricelistID"].ToString();
                        txtPricelist_WH.Text = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PricelistCode"].ToString();
                        txtPricelist_WHDesc.Text = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Pricelist"].ToString();
                        chkIsFixed_WH.Checked = Convert.ToBoolean((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Isfixed"].ToString());

                        chkAllowZeroValueSale_WH.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowZeroValueSale"]));

                        hdfWHSaleAuthorizationGroupID.Value = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroupID"].ToString();
                        txtWHSaleAuthorizationGroupCode.Text = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroupCode"].ToString();
                        txtWHSaleAuthorizationGroupDescription.Text = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["SaleAuthorizationGroup"].ToString();

                        chkAllowZeroValuePurchase_WH.Checked = Convert.ToBoolean(((Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["AllowZeroValuePurchase"]));

                        hdfWHPurchaseAuthorizationGroupID.Value = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroupID"].ToString();
                        txtWHPurchaseAuthorizationGroupCode.Text = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroupCode"].ToString();
                        txtWHPurchaseAuthorizationGroupDescription.Text = (Session["Admin_USystemConfiguration_DataSet_WH"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PurchaseAuthorizationGroup"].ToString();

                        Set_AuthorizationGroup_For_WH_Purchase();
                        Set_AuthorizationGroup_For_WH_Sale();
                    }
                }

                Set_Link_For_Warehouse();
                Set_Link_For_Company();
                Set_Link_For_OrganizationUnit();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                throw ex;
            }
        }

        #endregion

        #region Search_Criteria_OU
        protected void Search_Criteria_OU()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SqlDataAdapter SQL_MyDataAdapter_OU = new SqlDataAdapter();
            DataSet Sql_MyDataSet_OU = new DataSet();

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                SearchResult = objWS_Admin.Admin_USystemConfiguration_OU_Search(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                    out Sql_MyDataSet_OU, out SQL_MyDataAdapter_OU);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Admin_USystemConfiguration_DataSet_OU"] = Sql_MyDataSet_OU;
                    Session["Admin_USystemConfiguration_DataAdapter_OU"] = SQL_MyDataAdapter_OU;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    btnSave.Enabled = true;
                    lblMessage.Text = Sql_MyDataSet_OU.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();

                }
                else
                {
                    cmbReceiptmode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbReceipttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtBankcashcode.Text = "";
                    txtBankcash.Text = "";
                    hdfBankID.Value = "";
                    hdfCashID.Value = "";
                    chkAllowZeroValuePurchase.Checked = false;
                    chkAllowZeroValueSale.Checked = false;
                }
                Set_Grid_Value_From_DataSet_OU_SSC_SaleType(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            }
            finally
            {
                objWS_Admin = null;
                Sql_MyDataSet_OU = null;
                SQL_MyDataAdapter_OU = null;
            }
        }
        #endregion

        #region Search_Criteria_Company
        protected void Search_Criteria_Company()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SqlDataAdapter SQL_MyDataAdapter_Company = new SqlDataAdapter();
            DataSet Sql_MyDataSet_Company = new DataSet();


            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                //*** Screen wise changes for parameter
                //Search_Component
                //if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                //{
                //    SearchResult = objWS_Admin.Admin_USystemConfiguration_Search(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                //    out Sql_MyDataSet, out SQL_MyDataAdapter);
                //    ViewState["Search_From_TextChange"] = false;
                //}
                ////Search_Component
                //else
                //{
                SearchResult = objWS_Admin.Admin_USystemConfiguration_Search(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                out Sql_MyDataSet_Company, out SQL_MyDataAdapter_Company);
                //  }



                //$$$ If in search system found records

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Admin_USystemConfiguration_DataSet_Company"] = Sql_MyDataSet_Company;
                    Session["Admin_USystemConfiguration_DataAdapter_Company"] = SQL_MyDataAdapter_Company;



                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    btnSave.Enabled = true;
                    lblMessage.Text = Sql_MyDataSet_Company.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                    btnSave.Enabled = true;
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            finally
            {
                objWS_Admin = null;
                Sql_MyDataSet_Company = null;
                SQL_MyDataAdapter_Company = null;
            }
        }
        #endregion

        #region Search_Criteria_WH
        protected void Search_Criteria_WH()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();
            SqlDataAdapter SQL_MyDataAdapter_WH = new SqlDataAdapter();
            DataSet Sql_MyDataSet_WH = new DataSet();

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                SearchResult = objWS_Admin.Admin_USystemConfiguration_warehouse_Search(Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                    out Sql_MyDataSet_WH, out SQL_MyDataAdapter_WH);

                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Admin_USystemConfiguration_DataSet_WH"] = Sql_MyDataSet_WH;
                    Session["Admin_USystemConfiguration_DataAdapter_WH"] = SQL_MyDataAdapter_WH;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();
                    btnSave.Enabled = true;
                    lblMessage.Text = Sql_MyDataSet_WH.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    cmbWHReceiptmode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    cmbWHReceipttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    txtWHBankcashcode.Text = "";
                    txtWHBankcash.Text = "";
                    hdfWHBankID.Value = "";
                    hdfWHCashID.Value = "";
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehousecode);
            }
            finally
            {
                objWS_Admin = null;
                Sql_MyDataSet_WH = null;
                SQL_MyDataAdapter_WH = null;
            }
        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_USystemConfiguration_Phase_DataSet"];

            DataSet SQL_MyDataSet_Detail_Information_Alert_Days = new DataSet();
            SQL_MyDataSet_Detail_Information_Alert_Days = (DataSet)Session["Admin_USystemConfiguration_Alert_DataSet"];

            DataSet SQL_MyDataSet_Detail_Information_OU_SSC_SaleType = new DataSet();
            SQL_MyDataSet_Detail_Information_OU_SSC_SaleType = (DataSet)Session["Admin_USystemConfiguration_OU_SSC_SaleType"];

            DataSet SQL_MyDataSet_Detail_Information_WH_SSC_SaleType = new DataSet();
            SQL_MyDataSet_Detail_Information_WH_SSC_SaleType = (DataSet)Session["Admin_USystemConfiguration_WH_SSC_SaleType"];

            if (hdfCompanyID.Value == "" || hdfCompanyID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (((hdfTelephoneResID.Value != "") && (hdfTelephoneResID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)) && ((hdfTelephoneOffID.Value != "") && (hdfTelephoneOffID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType)))
            {
                if (Convert.ToInt32(hdfTelephoneResID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTelephoneResID.Value) ==
                    Convert.ToInt32(hdfTelephoneOffID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTelephoneOffID.Value))
                {
                    ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTelephoneResCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            if (chkIsFixed_OU.Checked == true)
            {
                if (Convert.ToByte(cmbReceiptmode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptmode.SelectedValue) == 0 &&
                    Convert.ToByte(cmbReceipttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceipttype.SelectedValue) == 0
                    && txtBankcashcode.Text == "")
                {
                    ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString() + " \n " + lblReceiptmode.Text + "\n " + lblReceipttype.Text + "\n " + lblBankcash.Text);
                    // rdTabSystemConfiguration.SelectedIndex = 2;
                    rdMulPageSystemConfiguration.SelectedIndex = 2;
                    rdTabSystemConfiguration.SelectedIndex = 2;
                    //pgvOrganizationUnit.Selected = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptmode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            if (chkIsFixed_WH.Checked == true)
            {
                if (Convert.ToByte(cmbWHReceiptmode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWHReceiptmode.SelectedValue) == 0 &&
                     Convert.ToByte(cmbWHReceipttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWHReceipttype.SelectedValue) == 0
                     && txtWHBankcashcode.Text == "")
                {
                    ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString() + " \n " + lblReceiptmode_Warehouse.Text + "\n " + lblReceipttype_Warehouse.Text + "\n " + lblBankcash_Warehouse.Text);
                    //rdTabSystemConfiguration.SelectedIndex = 3;
                    rdMulPageSystemConfiguration.SelectedIndex = 3;
                    rdTabSystemConfiguration.SelectedIndex = 3;
                    //pgvWarehouse.Selected = true; 
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWHReceiptmode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }

            //bool varflage = true;
            //int varstart = 0;
            //for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            //{    
            //    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Delete]) != true)
            //    {
            //        if( i==0)
            //        {
            //        varstart = 0;
            //        }
            //        else
            //        {
            //            varstart=varstart+1;
            //        }

            //        if (i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count)
            //        {
            //            if ((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Tophase]) == "" && (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i + 1][pconst_grdPhaseInformation_Fromphase]) != "")
            //            {
            //                ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
            //                BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr,grdPhaseinfo,i + 1, pconst_grdPhaseInformation_Tophase, true);
            //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //            }
            //        }

            //        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Fromphase.Remove(pconst_grdPhaseInformation_Fromphase.Length - 1)]) > Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Tophase]))
            //        {
            //            ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
            //            BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdPhaseinfo, i, pconst_grdPhaseInformation_Tophase, true);
            //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            //        }

            //        if (varflage)
            //        {
            //            if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Fromphase.Remove(pconst_grdPhaseInformation_Fromphase.Length - 1)]) > 1 || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Fromphase.Remove(pconst_grdPhaseInformation_Fromphase.Length - 1)]) < 1)
            //            {
            //                ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
            //                BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdPhaseinfo, i, pconst_grdPhaseInformation_Fromphase, true);
            //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

            //            }
            //            varflage = false;
            //        }
            //        if (i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - 1)
            //        {
            //            if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i + 1][pconst_grdPhaseInformation_Fromphase.Remove(pconst_grdPhaseInformation_Fromphase.Length - 1)]) <= Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Tophase])) || Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i + 1][pconst_grdPhaseInformation_Fromphase.Remove(pconst_grdPhaseInformation_Fromphase.Length - 1)]) > (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Tophase]) + 1))
            //            {
            //                ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
            //                BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdPhaseinfo, i + 1, pconst_grdPhaseInformation_Fromphase, true);
            //                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            //            }
            //        }

            //    }
            //}

            if (Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) != 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information_OU_SSC_SaleType.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_OU_SSC_SaleType.Tables[0].Rows[i][pconst_grdSalesTypeInformation_Select]) == true)
                    {
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information_OU_SSC_SaleType.Tables[0].Rows[i][pconst_grdSalesTypeInformation_SalesTypeID]) == 0)
                        {
                            rdMulPageSystemConfiguration.SelectedIndex = 2;
                            rdTabSystemConfiguration.SelectedIndex = 2;
                            ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesTypeInformation, i, pconst_grdSalesTypeInformation_SalesTypeCode, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }

            if (Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) != 0)
            {
                for (int i = 0; i < SQL_MyDataSet_Detail_Information_WH_SSC_SaleType.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_WH_SSC_SaleType.Tables[0].Rows[i][pconst_grdSalesTypeInformation_WH_Select]) == true)
                    {
                        if (Convert.ToInt32(SQL_MyDataSet_Detail_Information_WH_SSC_SaleType.Tables[0].Rows[i][pconst_grdSalesTypeInformation_WH_SalesTypeID]) == 0)
                        {
                            rdMulPageSystemConfiguration.SelectedIndex = 3;
                            rdTabSystemConfiguration.SelectedIndex = 3;
                            ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSalesTypeInformation_WH, i, pconst_grdSalesTypeInformation_WH_SalesTypeCode, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdAlertInformation, SQL_MyDataSet_Detail_Information_Alert_Days.Tables[pconstDataSet_Table_Systemconfiguration_reminderconfig], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAlertInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAlertInformation_ColIndex_IdentificationUserDefineTypeID) == false)
            {
                rdTabSystemConfiguration.SelectedIndex = 0;
                rdMulPageSystemConfiguration.SelectedIndex = 0;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAlertInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {

                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Delete]) != true)
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count != 5)
                    {
                        ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPhaseinfo, i, pconst_grdPhaseInformation_Fromphase, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    }
                    if (i == 0)
                    {
                        if (Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Fromphase.Remove(pconst_grdPhaseInformation_Fromphase.Length - 1)])) != 1)
                        {
                            ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPhaseinfo, i, pconst_grdPhaseInformation_Fromphase, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                    }

                    if (i != 0)
                    {
                        if (Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Fromphase.Remove(pconst_grdPhaseInformation_Fromphase.Length - 1)])) < Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i - 1][pconst_grdPhaseInformation_Fromphase.Remove(pconst_grdPhaseInformation_Fromphase.Length - 1)]))
                            //  || Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Fromphase.Remove(pconst_grdPhaseInformation_Fromphase.Length - 1)])) > Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i - 1][pconst_grdPhaseInformation_Tophase])) + 1
                            )
                        {
                            ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPhaseinfo, i, pconst_grdPhaseInformation_Fromphase, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }
                    }
                    //if (Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Fromphase.Remove(pconst_grdPhaseInformation_Fromphase.Length - 1)])) > Convert.ToInt32((SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPhaseInformation_Tophase])))
                    //{
                    //    ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdPhaseinfo, i, pconst_grdPhaseInformation_Fromphase, true);
                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                    //}
                }

                //int pconst_error_row; int pcont_error_field; string pconst_unique_name;
                //if (BL_Common.Grid_Common_Function.CheckForGridValue((DataSet)Session["Admin_USystemConfiguration_Phase_DataSet"], ((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages]), pconst_grdPhaseInformation_ColIndex_Fromphase, pconst_grdPhaseInformation_ColIndex_Tophase, false, false, out pconst_error_row, out pcont_error_field) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                //{
                //    ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());

                //    pconst_unique_name = grdPhaseinfo.Columns[pcont_error_field].UniqueName; //MasterTableView.;
                //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdPhaseinfo, pconst_error_row, pconst_unique_name, true);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                //}
            }




            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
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
                if (hdfCompanyID.Value == "")
                {
                    txtCompanycode.Text = "";
                    txtCompany.Text = "";
                    hdfCompanyID.Value = "";
                }

                chkAllowPurchaseReturnWithoutReference.Checked = false;
                chkAllowSaleReturnInDifferentOU.Checked = false;

                Set_AuthorizationGroup_For_OU_Purchase();
                Set_AuthorizationGroup_For_OU_Sale();
                Set_AuthorizationGroup_For_WH_Purchase();
                Set_AuthorizationGroup_For_WH_Sale();


                Set_AuthorizationGroup_For_PositiveStockAdjustmentUnit();
                Set_AuthorizationGroup_For_NegativeStockAdjustmentUnit();
                Set_AuthorizationGroup_For_PositiveStockAdjustmentValue();
                Set_AuthorizationGroup_For_NegativeStockAdjustmentValue();

                txtPaymentreceiptinstrumentexp.Text = "";
                chkAllowSaleReturnWithoutReference.Checked = false;
                txtInvoicePrint.Text = "";
                txtCollectiondays.Text = "";
                txtDeductionRate.Text = "";
                txtOverTimeRate.Text = "";
                txtAbsentDeduction.Text = "";
                cmbContacttemplate.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtWorkContact.Text = "";
                txtTelephoneResCode.Text = "";
                txtTelephoneRes.Text = "";
                hdfTelephoneResID.Value = "";
                hdfFaxID.Value = "";
                txtFaxCode.Text = "";
                txtFax.Text = "";
                cmbWorkAddress.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                txtWorkAddress.Text = "";
                txtTelephoneOffCode.Text = "";
                txtTelephoneOff.Text = "";
                hdfTelephoneOffID.Value = "";
                chkIgnoreZeroCreditLimit.Checked = false;
                chkDeductPenaltyOnSaleReturn.Checked = false;
                txtADHOCItemCommission.Text = "";
                Chkprptheader.Checked = false;
                Chkprptcompany.Checked = false;
                chkIncludeDeactiveInfoInReport.Checked = false;
                txtZoomlevel.Text = "";
                txtSaleOrganizationCode.Text = "";
                txtSaleOrganization.Text = "";
                hdfSaleOrganizationID.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                hdfDistributionChannel.Value = "";
                txtDefaultWholeSalePriceListCode.Text = "";
                hdfDefaultWholeSalePriceListID.Value = "";
                txtDefaultWholeSalePriceList.Text = "";

                txtCMPhaseCode.Text = "";
                txtCMPhase.Text = "";
                hdfCMPhaseID.Value = "";

                txtSupplierPhaseCode.Text = "";
                txtSupplierPhase.Text = "";
                hdfSupplierPhaseID.Value = "";

                txtCustomerPhaseCode.Text = "";
                txtCustomerPhase.Text = "";
                hdfCustomerPhaseID.Value = "";

                txtEmployeePhaseCode.Text = "";
                txtEmployeePhase.Text = "";
                hdfEmployeePhaseID.Value = "";

                txtConsiderMonthsSaleInformation.Text = "";

                txtPaymentreceiptinstrumentexp.Text = "";
                txtADHOCItemCommission.Text = "";
                txtZoomlevel.Text = "";

                txtDeductionRate.Text = "";
                txtOverTimeRate.Text = "";
                txtAbsentDeduction.Text = "";

                chkIgnoreZeroCreditLimit.Checked = false;
                chkDeductPenaltyOnSaleReturn.Checked = false;
                chkIncludeDeactiveInfoInReport.Checked = false;

                hdfTelephoneOffID.Value = "";
                txtTelephoneOffCode.Text = "";
                txtTelephoneOff.Text = "";

                hdfTelephoneResID.Value = "";
                txtTelephoneResCode.Text = "";
                txtTelephoneRes.Text = "";

                txtPackslipSignatureAuthorityCode.Text = "";
                txtPackslipSignatureAuthority.Text = "";
                hdfPackslipSignatureAuthorityID.Value = "";

                hdfWeightUOMID.Value = "";
                txtWeightUOMCode.Text = "";
                txtWeightUOM.Text = "";

                txtItemRelatedRemark.Text = "";

                hdfSaleOrganizationID.Value = "";
                txtSaleOrganizationCode.Text = "";
                txtSaleOrganization.Text = "";
                hdfDistributionChannel.Value = "";
                txtDistributionChannelCode.Text = "";
                txtDistributionChannel.Text = "";
                hdfDefaultRetailPriceListID.Value = "";
                txtDefaultRetailPriceListCode.Text = "";
                txtDefaultRetailPriceList.Text = "";
                hdfDefaultWholeSalePriceListID.Value = "";
                txtDefaultWholeSalePriceListCode.Text = "";
                txtDefaultWholeSalePriceList.Text = "";
                txtGroupinfolevel.Text = "";
                chkShowDateInOtherLanguage.Checked = false;
                //hdfOrganizationUnitID.Value = "";
                //txtOrganizationunitcode.Text = "";
                //txtOrganizationunit.Text = "";
                //txtBankcashcode.Text = "";
                //txtBankcash.Text = "";
                //hdfCashID.Value = "";
                //hdfBankID.Value = "";

                //cmbReceipttype.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //cmbReceiptmode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["Admin_USystemConfiguration_DataAdapter_Company"] = null;
                Session["Admin_USystemConfiguration_DataSet_Company"] = null;

                //lblHeader_Head1.Text = "";
                //lblHeader_Head2.Text = "";
                //lblHeader_Head3.Text = "";
                //lblHeader_Head4.Text = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                Set_Grid_Value_From_DataSet();
                Set_Grid_Value_From_DataSet_Alert_Information();

                //lblRecord.Text = "";
                //txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                //Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom)] = null;
                //Set_MultiLanguage_Attribute();

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.                
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                throw ex;
            }
        }

        #endregion


        #region set_Focus_To_Next_Control

        protected void Set_Focus_To_Next_Control(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtTelephoneResCode || sender == imgbtnTelephoneRes)
            {
                if (txtTelephoneResCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTelephoneResCode);
                }
                else if (Convert.ToInt32(cmbWorkAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWorkAddress.SelectedValue) == 0)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWorkAddress);

                }
                else if (txtTelephoneOffCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTelephoneOffCode);

                }
                else if (txtFaxCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFaxCode);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Chkprptheader);

                }

            }
            else if (sender == txtFaxCode || sender == imgbtnFax)
            {
                if (txtFaxCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFaxCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, Chkprptheader);

                }

            }
            else if (sender == txtTelephoneOffCode || sender == imgbtnTelephoneOff)
            {
                if (txtTelephoneOffCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTelephoneOffCode);

                }
                else
                {
                    Set_Focus_To_Next_Control(txtFaxCode);

                }
            }
            else if (sender == txtSaleOrganizationCode || sender == imgbtnSaleOrganization)
            {
                if (txtSaleOrganizationCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);

                }
                else if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);

                }
                else if (txtDefaultWholeSalePriceListCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultWholeSalePriceListCode);

                }
                else if (txtDefaultRetailPriceListCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultRetailPriceListCode);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtDistributionChannelCode || sender == imgbtnDistributionChannel)
            {

                if (txtDistributionChannelCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);

                }
                else if (txtDefaultWholeSalePriceListCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultWholeSalePriceListCode);

                }
                else if (txtDefaultRetailPriceListCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultRetailPriceListCode);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtDefaultWholeSalePriceListCode || sender == imgbtnDefaultWholeSalePriceList)
            {
                if (txtDefaultWholeSalePriceListCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultWholeSalePriceListCode);

                }
                else if (txtDefaultRetailPriceListCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultRetailPriceListCode);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtDefaultRetailPriceListCode || sender == imgbtnDefaultRetailPriceList)
            {
                if (txtDefaultRetailPriceListCode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultRetailPriceListCode);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }

        }

        #endregion


        #region set_Focus_To_Next_Control_OU

        protected void Set_Focus_To_Next_Control_OU(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtBankcashcode || sender == imgbtnBankcash)
            {
                if (txtBankcashcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankcashcode);
                }
                else if (txtGroupTCD_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_OU);

                }
                else if (txtPricelist_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_OU);

                }
                else if (txtCreditSaleGroupTCD_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditSaleGroupTCD_OU);

                }
                else if (txtCreditSalePricelist_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditSalePricelist_OU);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }

            }
            else if (sender == txtGroupTCD_OU || sender == imgbtnGroupTCD_OU)
            {
                if (txtGroupTCD_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_OU);

                }
                else if (txtPricelist_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_OU);

                }
                else if (txtCreditSaleGroupTCD_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditSaleGroupTCD_OU);

                }
                else if (txtCreditSalePricelist_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditSalePricelist_OU);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtPricelist_OU || sender == imgbtnPricelist_OU)
            {
                if (txtPricelist_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_OU);

                }
                else if (txtCreditSaleGroupTCD_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditSaleGroupTCD_OU);

                }
                else if (txtCreditSalePricelist_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditSalePricelist_OU);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtCreditSaleGroupTCD_OU || sender == imgbtnCreditSaleGroupTCD_OU)
            {
                if (txtCreditSaleGroupTCD_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditSaleGroupTCD_OU);

                }
                else if (txtCreditSalePricelist_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditSalePricelist_OU);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtCreditSalePricelist_OU || sender == imgbtnCreditSalePricelist_OU)
            {
                if (txtCreditSalePricelist_OU.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCreditSalePricelist_OU);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }

        }

        #endregion

        #region set_Focus_To_Next_Control_WH

        protected void Set_Focus_To_Next_Control_WH(object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (sender == txtWHBankcashcode || sender == imgbtnWHBankcash)
            {
                if (txtWHBankcashcode.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWHBankcashcode);
                }
                else if (txtGroupTCD_WH.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_WH);

                }
                else if (txtPricelist_WH.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_WH);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }

            }
            else if (sender == txtGroupTCD_WH || sender == imgbtnGroupTCD_WH)
            {
                if (txtGroupTCD_WH.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_WH);

                }
                else if (txtPricelist_WH.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_WH);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }
            else if (sender == txtPricelist_WH || sender == imgbtnPricelist_WH)
            {
                if (txtPricelist_WH.Text == "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_WH);

                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
            }

        }

        #endregion

        #region TextChanged

        protected void imgbtnDistributionChannel_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDistributionChannel_TextChanged(sender, e);
        }

        protected void imgbtnSaleOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSaleOrganization_TextChanged(sender, e);
        }

        protected void imgbtnDefaultWholeSalePriceList_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDefaultWholeSalePriceListCode_TextChanged(sender, e);
        }

        protected void imgbtnDefaultRetailPriceList_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDefaultRetailPriceListCode_TextChanged(sender, e);
        }

        protected void txtDistributionChannel_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value) != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDistributionChannelCode.ID, out My_DataRow, txtDistributionChannelCode.Text.Trim(), 0, Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value), BL_Common.Common.Enum_SituationID.None);
                hdfDistributionChannel.Value = My_DataRow["ID"].ToString();
                txtDistributionChannelCode.Text = My_DataRow["Code"].ToString();
                txtDistributionChannel.Text = My_DataRow["Description"].ToString();
                //if (hdfDistributionChannel.Value != "")
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultWholeSalePriceListCode);
                //}
                //else
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);

                //}
                Set_Focus_To_Next_Control(sender as Control);
            }
            else
            {
                ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtSaleOrganization_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSaleOrganizationCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, txtSaleOrganizationCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            hdfSaleOrganizationID.Value = My_DataRow["ID"].ToString();
            txtSaleOrganizationCode.Text = My_DataRow["Code"].ToString();
            txtSaleOrganization.Text = My_DataRow["Description"].ToString();
            hdfDistributionChannel.Value = My_DataRow["DistributionChannelID"].ToString();
            txtDistributionChannelCode.Text = My_DataRow["DistributionChannelCode"].ToString();
            txtDistributionChannel.Text = My_DataRow["DistributionChannel"].ToString();
            ViewState["ImageButtonClicked"] = false;
            //if (hdfSaleOrganizationID.Value != "")
            //{
            //    if (hdfDistributionChannel.Value != "")
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultWholeSalePriceListCode);
            //    }
            //    else
            //    {
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);

            //    }
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
            //}
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtDefaultWholeSalePriceListCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtDefaultWholeSalePriceListCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultWholeSalePriceListCode.ID, out My_DataRow, 0, 0, txtDefaultWholeSalePriceListCode.Text.Trim(), Convert.ToDateTime(objLogin_Information.ServerDate), 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, 0, false, true, BL_Common.Common.Enum_SituationID.Two);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                     (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, txtDefaultWholeSalePriceListCode.Text.ToString(), false,
                     Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultWholeSalePriceListCode.ID, out My_DataRow,
                     BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtDefaultWholeSalePriceListCode.Text.ToString(), objLogin_Information.LocalCurrencyID, objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Sales);

            hdfDefaultWholeSalePriceListID.Value = My_DataRow["ID"].ToString();
            txtDefaultWholeSalePriceListCode.Text = My_DataRow["Code"].ToString();
            txtDefaultWholeSalePriceList.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            //if (hdfDefaultWholeSalePriceListID.Value != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultRetailPriceListCode);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultWholeSalePriceListCode);
            //}

            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void txtDefaultRetailPriceListCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtDefaultRetailPriceListCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultRetailPriceListCode.ID, out My_DataRow, 0, 0, txtDefaultRetailPriceListCode.Text.Trim(), Convert.ToDateTime(objLogin_Information.ServerDate), 0, 0, Convert.ToByte(objLogin_Information.LocalCurrencyID), BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, 0, false, true, BL_Common.Common.Enum_SituationID.Two);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                     (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, txtDefaultRetailPriceListCode.Text.ToString(), false,
                     Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultRetailPriceListCode.ID, out My_DataRow,
                     BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtDefaultRetailPriceListCode.Text.ToString(), objLogin_Information.LocalCurrencyID, objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Sales);
            hdfDefaultRetailPriceListID.Value = My_DataRow["ID"].ToString();
            txtDefaultRetailPriceListCode.Text = My_DataRow["Code"].ToString();
            txtDefaultRetailPriceList.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            //if (hdfDefaultRetailPriceListID.Value != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultRetailPriceListCode);
            //}
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void imgbtnPackslipSignatureAuthority_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPackslipSignatureAuthority_TextChanged(sender, e);
        }

        protected void txtPackslipSignatureAuthority_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee,
                txtPackslipSignatureAuthorityCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPackslipSignatureAuthorityCode.ID, out My_DataRow,
                objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID,
                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                0, 0, txtPackslipSignatureAuthorityCode.Text.Trim(), 0, 0, objLogin_Information.NullDate,
                BL_Common.Common.Enum_SituationID.None);

            hdfPackslipSignatureAuthorityID.Value = My_DataRow["ID"].ToString();
            txtPackslipSignatureAuthorityCode.Text = My_DataRow["Code"].ToString();
            txtPackslipSignatureAuthority.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (txtPackslipSignatureAuthorityCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackslipSignatureAuthorityCode);
            }
            else if (txtWeightUOMCode.Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeightUOMCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemRelatedRemark);
            }
        }

        protected void imgbtnGroupTCD_OU_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCD_OU_TextChanged(sender, e);
        }

        protected void imgbtnGroupTCD_WH_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGroupTCD_WH_TextChanged(sender, e);
        }

        protected void imgbtnPricelist_OU_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPricelist_OU_TextChanged(sender, e);
        }

        protected void imgbtnPricelist_WH_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPricelist_WH_TextChanged(sender, e);
        }

        protected void txtPricelist_OU_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPricelist_OU.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPricelist_OU.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                  (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, txtPricelist_OU.Text.ToString(), false,
                  Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPricelist_OU.ID, out My_DataRow,
                  BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtPricelist_OU.Text.ToString(), objLogin_Information.LocalCurrencyID, objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales);
            hdfPricelist_OU.Value = My_DataRow["ID"].ToString();
            txtPricelist_OU.Text = My_DataRow["Code"].ToString();
            txtPricelist_OUDesc.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            //if (hdfPricelist_OU.Value != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_OU);
            //}
            Set_Focus_To_Next_Control_OU(txtPricelist_OU);
        }

        protected void txtGroupTCD_OU_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD_OU.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCD_OU.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD_OU.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCD_OU.ID, out My_DataRow);
            hdfGroupTCD_OUID.Value = My_DataRow["ID"].ToString();
            txtGroupTCD_OU.Text = My_DataRow["Code"].ToString();
            txtGroupTCD_OUDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            //if (hdfGroupTCD_OUID.Value != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr,txtPricelist_OU);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_OU);
            //}
            Set_Focus_To_Next_Control_OU(txtGroupTCD_OU);
        }

        protected void txtPricelist_WH_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtPricelist_WH.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPricelist_WH.ID, out My_DataRow);
            hdfPricelist_WH.Value = My_DataRow["ID"].ToString();
            txtPricelist_WH.Text = My_DataRow["Code"].ToString();
            txtPricelist_WHDesc.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            //if (hdfPricelist_WH.Value != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_WH);
            //}
            Set_Focus_To_Next_Control_WH(txtPricelist_WH);
        }

        protected void txtGroupTCD_WH_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD_WH.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGroupTCD_WH.ID, out My_DataRow);
            hdfGroupTCD_WHID.Value = My_DataRow["ID"].ToString();
            txtGroupTCD_WH.Text = My_DataRow["Code"].ToString();
            txtGroupTCD_WHDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            //if (hdfGroupTCD_WHID.Value != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_WH);
            //}
            //else
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_WH);
            //}
            Set_Focus_To_Next_Control_WH(txtGroupTCD_WH);
        }

        protected void txtCreditSaleGroupTCD_OU_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtCreditSaleGroupTCD_OU.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCreditSaleGroupTCD_OU.ID, out My_DataRow);
            hdfCreditSaleGroupTCD_OUID.Value = My_DataRow["ID"].ToString();
            txtCreditSaleGroupTCD_OU.Text = My_DataRow["Code"].ToString();
            txtCreditSaleGroupTCD_OUDescription.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control_OU(sender as Control);
        }


        protected void txtCreditSalePricelist_OU_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtCreditSalePricelist_OU.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCreditSalePricelist_OU.ID, out My_DataRow);
            hdfCreditSalePricelist_OU.Value = My_DataRow["ID"].ToString();
            txtCreditSalePricelist_OU.Text = My_DataRow["Code"].ToString();
            txtCreditSalePricelist_OUDesc.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            Set_Focus_To_Next_Control_OU(sender as Control);
        }


        protected void imgbtnCreditSalePricelist_OU_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCreditSalePricelist_OU_TextChanged(sender, e);
        }
        protected void imgbtnCreditSaleGroupTCD_OU_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCreditSaleGroupTCD_OU_TextChanged(sender, e);
        }


        #endregion


        protected void cmbReceiptmode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankcashcode, txtBankcashcode.ID, imgbtnBankcash.ID, "", 0, "");
            }
            else if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankcashcode, txtBankcashcode.ID, imgbtnBankcash.ID, "", 0, "");
            }
            else if (cmbReceiptmode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                cmbReceipttype.Items.Clear();
            }
            Receipt_Type_Change(Convert.ToByte(cmbReceiptmode.SelectedValue));

            txtBankcashcode.Text = "";
            txtBankcash.Text = "";
            hdfBankID.Value = "";
            hdfCashID.Value = "";
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceipttype);
        }


        private void Receipt_Type_Change(byte varReceiptPaymentModeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (varReceiptPaymentModeID != Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                cmbReceipttype.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, varReceiptPaymentModeID, true);
            }

            if (varReceiptPaymentModeID == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank))
            {
                cmbReceipttype.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varReceiptPaymentModeID, objLogin_Information.LoginLanguageID, true);
                cmbReceipttype.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
            }
            else if (varReceiptPaymentModeID == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash))
            {
                cmbReceipttype.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varReceiptPaymentModeID, objLogin_Information.LoginLanguageID, true);
                cmbReceipttype.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
            }
            else if (varReceiptPaymentModeID == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Voucher))
            {
                cmbReceipttype.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_RM_ReceiptPaymentType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, varReceiptPaymentModeID, true);
            }
            else if (varReceiptPaymentModeID == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Card))
            {
                cmbReceipttype.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_RM_ReceiptPaymentType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, varReceiptPaymentModeID, true);
            }
        }

        protected void cmbWHReceiptmode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtWHBankcashcode, txtWHBankcashcode.ID, imgbtnWHBankcash.ID, "", 0, "");
            }
            else if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtWHBankcashcode, txtWHBankcashcode.ID, imgbtnWHBankcash.ID, "", 0, "");
            }
            else if (cmbWHReceiptmode.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                cmbWHReceipttype.Items.Clear();
            }
            Receipt_Type_Change_WH(Convert.ToByte(cmbWHReceiptmode.SelectedValue));

            txtWHBankcashcode.Text = "";
            txtWHBankcash.Text = "";
            hdfWHBankID.Value = "";
            hdfWHCashID.Value = "";
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWHReceipttype);
        }


        private void Receipt_Type_Change_WH(byte varReceiptPaymentModeID)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            if (varReceiptPaymentModeID != Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType))
            {
                cmbWHReceipttype.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWHReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varReceiptPaymentModeID, objLogin_Information.LoginLanguageID, true);
            }

            if (varReceiptPaymentModeID == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Bank))
            {
                cmbWHReceipttype.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWHReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varReceiptPaymentModeID, objLogin_Information.LoginLanguageID, true);
                cmbWHReceipttype.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cheque));
            }
            else if (varReceiptPaymentModeID == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Cash))
            {
                cmbWHReceipttype.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWHReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varReceiptPaymentModeID, objLogin_Information.LoginLanguageID, true);
                cmbWHReceipttype.SelectedValue = Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptmode.Cash));
            }
            else if (varReceiptPaymentModeID == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Voucher))
            {
                cmbWHReceipttype.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWHReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varReceiptPaymentModeID, objLogin_Information.LoginLanguageID, true);
            }
            else if (varReceiptPaymentModeID == Convert.ToByte(BL_Common.Common.Enum_Auto_RM_ReceiptPaymentMode.Card))
            {
                cmbWHReceipttype.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWHReceipttype, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptmode, BL_Common.Common.Enum_ComboListType.Clt_Boundid, varReceiptPaymentModeID, objLogin_Information.LoginLanguageID, true);
            }
        }


        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationunitcode, txtOrganizationunitcode.ID, imgbtnOrganizationunit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode, txtCompanycode.ID, imgbtnCompany.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, txtTelephoneResCode, txtTelephoneResCode.ID, imgbtnTelephoneRes.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, txtTelephoneOffCode, txtTelephoneOffCode.ID, imgbtnTelephoneOff.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, txtFaxCode, txtFaxCode.ID, imgbtnFax.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehousecode, txtWarehousecode.ID, imgbtnWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, txtSaleOrganizationCode, txtSaleOrganizationCode.ID, imgbtnSaleOrganization.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, txtDistributionChannelCode, txtDistributionChannelCode.ID, imgbtnDistributionChannel.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtDefaultWholeSalePriceListCode, txtDefaultWholeSalePriceListCode.ID, imgbtnDefaultWholeSalePriceList.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtDefaultRetailPriceListCode, txtDefaultRetailPriceListCode.ID, imgbtnDefaultRetailPriceList.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPricelist_OU, txtPricelist_OU.ID, imgbtnPricelist_OU.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD_OU, txtGroupTCD_OU.ID, imgbtnGroupTCD_OU.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtPricelist_WH, txtPricelist_WH.ID, imgbtnPricelist_WH.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtGroupTCD_WH, txtGroupTCD_WH.ID, imgbtnGroupTCD_WH.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtPackslipSignatureAuthorityCode, txtPackslipSignatureAuthorityCode.ID, imgbtnPackslipSignatureAuthority.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtCreditSalePricelist_OU, txtCreditSalePricelist_OU.ID, imgbtnCreditSalePricelist_OU.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, txtCreditSaleGroupTCD_OU, txtCreditSaleGroupTCD_OU.ID, imgbtnCreditSaleGroupTCD_OU.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtOUPurchaseAuthorizationGroupCode, txtOUPurchaseAuthorizationGroupCode.ID, imgbtnOUPurchaseAuthorizationGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtOUSaleAuthorizationGroupCode, txtOUSaleAuthorizationGroupCode.ID, imgbtnOUSaleAuthorizationGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtWHPurchaseAuthorizationGroupCode, txtWHPurchaseAuthorizationGroupCode.ID, imgbtnWHPurchaseAuthorizationGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtWHSaleAuthorizationGroupCode, txtWHSaleAuthorizationGroupCode.ID, imgbtnWHSaleAuthorizationGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtPositiveStockAdjustmentUnitAuthorizationGroupCode, txtPositiveStockAdjustmentUnitAuthorizationGroupCode.ID, imgbtnPositiveStockAdjustmentUnitAuthorizationGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtNegativeStockAdjustmentUnitAuthorizationGroupCode, txtNegativeStockAdjustmentUnitAuthorizationGroupCode.ID, imgbtnNegativeStockAdjustmentUnitAuthorizationGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtPositiveStockAdjustmentValueAuthorizationGroupCode, txtPositiveStockAdjustmentValueAuthorizationGroupCode.ID, imgbtnPositiveStockAdjustmentValueAuthorizationGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtNegativeStockAdjustmentValueAuthorizationGroupCode, txtNegativeStockAdjustmentValueAuthorizationGroupCode.ID, imgbtnNegativeStockAdjustmentValueAuthorizationGroupCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtPhaseCode, txtPhaseCode.ID, imgbtnPhase.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtCMPhaseCode, txtCMPhaseCode.ID, imgbtnCMPhase.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtCustomerPhaseCode, txtCustomerPhaseCode.ID, imgbtnCustomerPhase.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtEmployeePhaseCode, txtEmployeePhaseCode.ID, imgbtnEmployeePhase.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtSupplierPhaseCode, txtSupplierPhaseCode.ID, imgbtnSupplierPhase.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom, txtWeightUOMCode, txtWeightUOMCode.ID, imgbtnWeightUOM.ID, "", 0, "");

            if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtWHBankcashcode, txtWHBankcashcode.ID, imgbtnWHBankcash.ID, "", 0, "");
            }
            else if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtWHBankcashcode, txtWHBankcashcode.ID, imgbtnWHBankcash.ID, "", 0, "");
            }

            if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankcashcode, txtBankcashcode.ID, imgbtnBankcash.ID, "", 0, "");
            }
            else if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
            {
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankcashcode, txtBankcashcode.ID, imgbtnBankcash.ID, "", 0, "");
            }
        }

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_System_Configuration) + ",'" + ViewState["CompanyID"].ToString() + "',0,0,true,0)");
        //}

        //private void SetButtonsAttributes()
        //{
        //    lnkbtnReportConfigurationORG.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.Report_Configuration_Organization) + "," + 0 + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MOrganizationInformation) + ")");
        //    lnkbtnSalesDistributionConfigurationORG.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.SD_Configuration_Organization) + "," + 0 + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MOrganizationInformation) + ")");
        //    lnkbtnHRConfigurationORG.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.HR_Configuration_Organization) + "," + 0 + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MOrganizationInformation) + ")");
        //    lnkbtnAccountConfigurationORG.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.Account_Configuration_Organization) + "," + 0 + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MOrganizationInformation) + ")");

        //    lnkbtnMMConfigurationCM.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.MM_Configuration_Company) + "," + Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany) + ")");
        //    lnkbtnSDConfigurationCM.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.SD_Configuration_Company) + "," + Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany) + ")");
        //    lnkbtnREConfigurationCM.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.RE_Configuration_Company) + "," + Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany) + ")");
        //    lnkbtnReportConfigurationCM.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.Report_Configuration_Company) + "," + Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany) + ")");
        //    lnkbtnHRConfigurationCM.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.HR_Configuration_Company) + "," + Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany) + ")");

        //    lnkbtnMMConfigurationOU.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.MM_Configuration_OrganizationUnit) + "," + Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit) + ")");
        //    lnkbtnSDConfigurationOU.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.SD_Configuration_OrganizationUnit) + "," + Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit) + ")");
        //    lnkbtnAccountConfigurationOU.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.Account_Configuration_OrganizationUnit) + "," + Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit) + ")");

        //    lnkbtnMMConfigurationWH.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.MM_Configuration_Warehouse) + "," + Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse) + ")");
        //    lnkbtnSDConfigurationWH.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.SD_Configuration_Warehouse) + "," + Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse) + ")");
        //    lnkbtnAccountConfigurationWH.Attributes.Add("OnClick", "Open_System_Configuration_SettingWindow(" + Convert.ToByte(BL_Common.Common.Enum_Auto_Admin_SystemConfiguration_Type.Account_Configuration_Warehouse) + "," + Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse) + ")");
        //}

        private void Set_Default_Panel()
        {
            if (hdfOrganizationUnitID.Value == "" || hdfOrganizationUnitID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                pnlOULinkDetail.Visible = false;
                pnlMMConfigurationOU.Visible = false;
                pnlSDConfigurationOU.Visible = false;
                pnlAccountConfigurationOU.Visible = false;
            }

            if (hdfWarehouseID.Value == "" || hdfWarehouseID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                pnlWarehouseLinkDetail.Visible = false;
                pnlMMConfigurationWH.Visible = false;
                pnlSDConfigurationWH.Visible = false;
                pnlAccountConfigurationWH.Visible = false;
            }

            if (hdfCompanyID.Value == "" || hdfCompanyID.Value == BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                pnlCompanyLinkDetail.Visible = false;
                pnlMMConfigurationCM.Visible = false;
                pnlCompanyPhaseInformation.Visible = false;
                pnlSDConfigurationCM.Visible = false;
                pnlREConfigurationCM.Visible = false;
                pnlReportConfigurationCM.Visible = false;
                pnlHRConfigurationCM.Visible = false;
            }

        }

        private void Set_Default_Panel_On_PageLoad()
        {
            pnlOrganizationLinkDetail.Visible = false;
            pnlOULinkDetail.Visible = false;
            pnlMMConfigurationOU.Visible = false;
            pnlSDConfigurationOU.Visible = false;
            pnlAccountConfigurationOU.Visible = false;

            pnlWarehouseLinkDetail.Visible = false;
            pnlMMConfigurationWH.Visible = false;
            pnlSDConfigurationWH.Visible = false;
            pnlAccountConfigurationWH.Visible = false;

            pnlCompanyLinkDetail.Visible = false;
            pnlMMConfigurationCM.Visible = false;
            pnlCompanyPhaseInformation.Visible = false;
            pnlSDConfigurationCM.Visible = false;
            pnlREConfigurationCM.Visible = false;
            pnlReportConfigurationCM.Visible = false;
            pnlHRConfigurationCM.Visible = false;
        }


        protected void Page_Load(object sender, EventArgs e)
        
        {
            if (!Page.IsPostBack)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Admin.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_System_Configuration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

  
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_System_Configuration, hlnkHelp);
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    SetRelatedButtonsAttributes();

                    //ViewState["CompanyID"] = 0;

                    //{
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmUSystemConfiguration);
                    //}

                    pnlOrganizationLinkDetail.Visible = false;
                    pnlReportConfigurationORG.Visible = false;
                    pnlSDConfigurationORG.Visible = false;
                    pnlHRConfigurationORG.Visible = false;
                    pnlAccountConfigurationORG.Visible = false;

                    //if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    //{
                    //    if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                    //    {
                    //        ViewState["AutomaticNumberingSystem"] = true;
                    //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                    //    }
                    //    else
                    //    {
                    //        ViewState["AutomaticNumberingSystem"] = false;
                    //        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    //    }
                    //}
                    //SetButtonsAttributes();
                    
                    Set_Validator_Error_Message();
                    //sudhir
                    Set_Operation_Button();
                    btnSave.Enabled = true;
                    Fill_Combo();
                    Set_Address_Description();
                    set_Contact_Description();
                    Set_Grid_Value_From_DataSet();
                    Set_Grid_Value_From_DataSet_Alert_Information();

                    hdfCompanyID.Value = objLogin_Information.LoginCompanyID.ToString();
                    //  ViewState["CompanyID"] = hdfCompanyID.Value;
                    txtCompanycode.Text = objLogin_Information.LoginCompanyCode;
                    txtCompany.Text = objLogin_Information.LoginCompany;
                    // Set_Grid_Value_From_DataSet( Convert.ToInt32(ViewState["CompanyID"]));
                    Search_Record();
                    Search_Criteria_Company();

                    Set_Default_Panel_On_PageLoad();

                    //Search_Criteria_OU();
                    //Search_Criteria_WH();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalesTypeInformation, null);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalesTypeInformation_WH, null);

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdSalesTypeInformation.Columns[pconst_grdSalesTypeInformation_ColIndex_SalesType1].Visible = true;
                        }
                        else
                        {
                            grdSalesTypeInformation.Columns[pconst_grdSalesTypeInformation_ColIndex_SalesType1].Visible = false;
                        }
                        grdSalesTypeInformation.Columns[pconst_grdSalesTypeInformation_ColIndex_SalesTypeCode].Visible = true;
                    }
                    else
                    {
                        grdSalesTypeInformation.Columns[pconst_grdSalesTypeInformation_ColIndex_SalesType1].Visible = false;
                        grdSalesTypeInformation.Columns[pconst_grdSalesTypeInformation_ColIndex_SalesTypeCode].Visible = false;
                    }

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                        {
                            grdSalesTypeInformation_WH.Columns[pconst_grdSalesTypeInformation_WH_ColIndex_SalesType1].Visible = true;
                        }
                        else
                        {
                            grdSalesTypeInformation_WH.Columns[pconst_grdSalesTypeInformation_WH_ColIndex_SalesType1].Visible = false;
                        }
                        grdSalesTypeInformation_WH.Columns[pconst_grdSalesTypeInformation_WH_ColIndex_SalesTypeCode].Visible = true;
                    }
                    else
                    {
                        grdSalesTypeInformation_WH.Columns[pconst_grdSalesTypeInformation_WH_ColIndex_SalesType1].Visible = false;
                        grdSalesTypeInformation_WH.Columns[pconst_grdSalesTypeInformation_WH_ColIndex_SalesTypeCode].Visible = false;
                    }
                    Set_Grid_Value_From_DataSet_OU_SSC_SaleType(0);
                    Set_Grid_Value_From_DataSet_WH_SSC_SaleType(0);
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_AuthorizationGroup_For_OU_Purchase();
                    Set_AuthorizationGroup_For_OU_Sale();
                    Set_AuthorizationGroup_For_WH_Purchase();
                    Set_AuthorizationGroup_For_WH_Sale();
                    lnkSDConfiguration.Attributes.Add("OnClick", "Open_SysConfig_SalesAndDistribution('" + hdfCompanyID.Value + "')");
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                }
                finally
                {
                    objWS_Admin = null;
                }

            }
        }
        #region Set_Control_Value_From_DataSet_SysConfig

        private void Set_Control_Value_From_DataSet_SysConfig()
        {
            try
            {

                //*** Screen wise changes
                txtGroupinfolevel.Text = (Session["Admin_MUSystemConfiguration"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[0]["GroupInfoLevel"].ToString();
                txtCustomername.Text = (Session["Admin_MUSystemConfiguration"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[0]["CustomerName"].ToString();
                txtStampvalidduration.Text = (Session["Admin_MUSystemConfiguration"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[0]["Stampvalidduration"].ToString();
                chkBankcashinjv.Checked = Convert.ToBoolean((Session["Admin_MUSystemConfiguration"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["BankCashAccountInJV"]);

                hdfPhaseID.Value = (Session["Admin_MUSystemConfiguration"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PhaseID"].ToString();
                txtPhaseCode.Text = (Session["Admin_MUSystemConfiguration"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["PhaseCode"].ToString();
                txtPhase.Text = (Session["Admin_MUSystemConfiguration"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows[pvarDataSet_RowCounter]["Phase"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupinfolevel);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion
        protected void Search_Record()
        {
            objWS_Admin = new WS_DentaSoft.WS_Admin();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = objWS_Admin.Admin_USystemConfiguration_HRConfig_Search(out Sql_MyDataSet, out SQL_MyDataAdapter);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Admin_MUSystemConfiguration"] = Sql_MyDataSet;
                    Session["Admin_MUSystemConfiguration_Adapter"] = SQL_MyDataAdapter;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet_SysConfig();
                    //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_USystemConfiguration_HRConfig].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupinfolevel);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupinfolevel);
            }
            finally
            {
                objWS_Admin = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void lnkbtnMMConfigurationOU_Click(object sender, EventArgs e)
        {
            pnlOULinkDetail.Visible = true;
            lblHeader_Head3.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFive]["Description"].ToString(); //"OU Wise MM Configuration";
            pnlMMConfigurationOU.Visible = true;
            pnlSDConfigurationOU.Visible = false;
            pnlAccountConfigurationOU.Visible = false;
        }

        protected void lnkbtnSDConfigurationOU_Click(object sender, EventArgs e)
        {
            pnlOULinkDetail.Visible = true;
            lblHeader_Head3.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString(); //"OU Wise SD Configuration";
            pnlMMConfigurationOU.Visible = false;
            pnlSDConfigurationOU.Visible = true;
            pnlAccountConfigurationOU.Visible = false;
        }

        protected void lnkbtnAccountConfigurationOU_Click(object sender, EventArgs e)
        {
            pnlOULinkDetail.Visible = true;
            lblHeader_Head3.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySeven]["Description"].ToString(); //"OU Wise Account Configuration";
            pnlMMConfigurationOU.Visible = false;
            pnlSDConfigurationOU.Visible = false;
            pnlAccountConfigurationOU.Visible = true;
        }


        protected void lnkbtnMMConfigurationWH_Click(object sender, EventArgs e)
        {
            pnlWarehouseLinkDetail.Visible = true;
            lblHeader_Head4.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString(); //"Warehouse Wise MM Configuration";
            pnlMMConfigurationWH.Visible = true;
            pnlSDConfigurationWH.Visible = false;
            pnlAccountConfigurationWH.Visible = false;
        }

        protected void lnkbtnSDConfigurationWH_Click(object sender, EventArgs e)
        {
            pnlWarehouseLinkDetail.Visible = true;
            lblHeader_Head4.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyNine]["Description"].ToString(); //"Warehouse Wise SD Configuration";
            pnlMMConfigurationWH.Visible = false;
            pnlSDConfigurationWH.Visible = true;
            pnlAccountConfigurationWH.Visible = false;
        }

        protected void lnkbtnAccountConfigurationWH_Click(object sender, EventArgs e)
        {
            pnlWarehouseLinkDetail.Visible = true;
            lblHeader_Head4.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirty]["Description"].ToString(); //"Warehouse Wise Account Configuration";
            pnlMMConfigurationWH.Visible = false;
            pnlSDConfigurationWH.Visible = false;
            pnlAccountConfigurationWH.Visible = true;
        }

        protected void lnkbtnReportConfigurationORG_Click(object sender, EventArgs e)
        {
            pnlOrganizationLinkDetail.Visible = true;
            lblHeader_Head1.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString();//"Organization Wise Report Configuration"
            pnlReportConfigurationORG.Visible = true;
            pnlSDConfigurationORG.Visible = false;
            pnlHRConfigurationORG.Visible = false;
            pnlAccountConfigurationORG.Visible = false;
        }

        protected void lnkbtnSalesDistributionConfigurationORG_Click(object sender, EventArgs e)
        {
            pnlOrganizationLinkDetail.Visible = true;
            lblHeader_Head1.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString(); //"Organization Wise SD Configuration";
            pnlReportConfigurationORG.Visible = false;
            pnlSDConfigurationORG.Visible = true;
            pnlHRConfigurationORG.Visible = false;
            pnlAccountConfigurationORG.Visible = false;
        }

        protected void lnkbtnHRConfigurationORG_Click(object sender, EventArgs e)
        {
            pnlOrganizationLinkDetail.Visible = true;
            lblHeader_Head1.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString(); //"Organization Wise HR Configuration";
            pnlReportConfigurationORG.Visible = false;
            pnlSDConfigurationORG.Visible = false;
            pnlHRConfigurationORG.Visible = true;
            pnlAccountConfigurationORG.Visible = false;
        }

        protected void lnkbtnAccountConfigurationORG_Click(object sender, EventArgs e)
        {
            pnlOrganizationLinkDetail.Visible = true;
            lblHeader_Head1.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString(); //"Organization Wise Account Configuration";
            pnlReportConfigurationORG.Visible = false;
            pnlSDConfigurationORG.Visible = false;
            pnlHRConfigurationORG.Visible = false;
            pnlAccountConfigurationORG.Visible = true;
        }


        protected void lnkbtnMMConfigurationCM_Click(object sender, EventArgs e)
        {
            pnlCompanyLinkDetail.Visible = true;
            lblHeader_Head2.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString(); //"Company Wise MM Configuration";
            pnlCompanyPhaseInformation.Visible = true;
            pnlMMConfigurationCM.Visible = true;
            pnlSDConfigurationCM.Visible = false;
            pnlREConfigurationCM.Visible = false;
            pnlReportConfigurationCM.Visible = false;
            pnlHRConfigurationCM.Visible = false;
        }

        protected void lnkbtnSDConfigurationCM_Click(object sender, EventArgs e)
        {
            pnlCompanyLinkDetail.Visible = true;
            lblHeader_Head2.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString(); //"Company Wise SD Configuration";
            pnlCompanyPhaseInformation.Visible = true;
            pnlMMConfigurationCM.Visible = false;
            pnlSDConfigurationCM.Visible = true;
            pnlREConfigurationCM.Visible = false;
            pnlReportConfigurationCM.Visible = false;
            pnlHRConfigurationCM.Visible = false;
        }

        protected void lnkbtnREConfigurationCM_Click(object sender, EventArgs e)
        {
            pnlCompanyLinkDetail.Visible = true;
            lblHeader_Head2.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString(); //"Company Wise RE Configuration";
            pnlCompanyPhaseInformation.Visible = true;
            pnlMMConfigurationCM.Visible = false;
            pnlSDConfigurationCM.Visible = false;
            pnlREConfigurationCM.Visible = true;
            pnlReportConfigurationCM.Visible = false;
            pnlHRConfigurationCM.Visible = false;
        }

        protected void lnkbtnReportConfigurationCM_Click(object sender, EventArgs e)
        {
            pnlCompanyLinkDetail.Visible = true;
            lblHeader_Head2.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString(); //"Company Wise Report Configuration";
            pnlCompanyPhaseInformation.Visible = true;
            pnlMMConfigurationCM.Visible = false;
            pnlSDConfigurationCM.Visible = false;
            pnlREConfigurationCM.Visible = false;
            pnlReportConfigurationCM.Visible = true;
            pnlHRConfigurationCM.Visible = false;
        }

        protected void lnkbtnHRConfigurationCM_Click(object sender, EventArgs e)
        {
            pnlCompanyLinkDetail.Visible = true;
            lblHeader_Head2.Text = (Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyFour]["Description"].ToString(); //"Company Wise HR Configuration";
            pnlCompanyPhaseInformation.Visible = true;
            pnlMMConfigurationCM.Visible = false;
            pnlSDConfigurationCM.Visible = false;
            pnlREConfigurationCM.Visible = false;
            pnlReportConfigurationCM.Visible = false;
            pnlHRConfigurationCM.Visible = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                objWS_Admin = new WS_DentaSoft.WS_Admin();

                //string varUOMCode;
                int varError_Number = 0;

                if (Update_Into_Detail_DataSet() == true)
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        try
                        {
                            //$$$ If Screen is in edit mode then update record
                            //if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                DataSet Sql_MyDataSet_Company = new DataSet();
                                Sql_MyDataSet_Company = (DataSet)Session["Admin_USystemConfiguration_DataSet_Company"];

                                DataSet Sql_MyDataSet_OU = new DataSet();
                                Sql_MyDataSet_OU = (DataSet)Session["Admin_USystemConfiguration_DataSet_OU"];

                                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                                //*** Screen wise changes for parameters

                                //varError_Number = objWS_Admin.Admin_USystemConfiguration_Save_Detail_Information(Session, Convert.ToInt32(hdfCompanyID.Value == "" ? "" : hdfCompanyID.Value), Session["Admin_USystemConfiguration_Phase_DataSet"] as DataSet);

                                varError_Number = objWS_Admin.Admin_USystemConfiguration_Update(Convert.ToInt32(hdfCompanyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCompanyID.Value),
                                    Convert.ToByte(txtPaymentreceiptinstrumentexp.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtPaymentreceiptinstrumentexp.Text), Convert.ToByte(txtCollectiondays.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtCollectiondays.Text),
                                    Convert.ToDecimal(txtADHOCItemCommission.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtADHOCItemCommission.Text),
                                    Convert.ToBoolean(Chkprptheader.Checked),
                                    Convert.ToBoolean(Chkprptcompany.Checked),
                                    Convert.ToDecimal(txtZoomlevel.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtZoomlevel.Text),
                                    Convert.ToDecimal(txtDeductionRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtDeductionRate.Text),
                                    Convert.ToDecimal(txtOverTimeRate.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtOverTimeRate.Text),
                                    Convert.ToDecimal(txtAbsentDeduction.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtAbsentDeduction.Text),
                                    Convert.ToBoolean(chkIgnoreZeroCreditLimit.Checked),
                                    Convert.ToBoolean(chkIncludeDeactiveInfoInReport.Checked),
                                    Convert.ToInt32(hdfTelephoneResID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTelephoneResID.Value),
                                    Convert.ToInt32(hdfTelephoneOffID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfTelephoneOffID.Value),
                                    Convert.ToBoolean(chkDeductPenaltyOnSaleReturn.Checked),
                                    Convert.ToInt32(cmbWorkAddress.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWorkAddress.SelectedValue),
                                    Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue),
                                    Convert.ToInt32(hdfFaxID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfFaxID.Value),
                                    Convert.ToInt32(hdfSaleOrganizationID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSaleOrganizationID.Value),
                                    Convert.ToInt32(hdfDistributionChannel.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDistributionChannel.Value),
                                    Convert.ToInt32(hdfDefaultWholeSalePriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultWholeSalePriceListID.Value),
                                    Convert.ToInt32(hdfDefaultRetailPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultRetailPriceListID.Value),
                                    chkAllowPurchaseReturnWithoutReference.Checked, chkAllowSaleReturnWithoutReference.Checked, chkAllowSaleReturnInDifferentOU.Checked, false, false, txtInvoicePrint.Text.Trim(), chkShowDateInOtherLanguage.Checked,
                                    Convert.ToInt32(hdfCMPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCMPhaseID.Value),
                                    Convert.ToInt32(hdfSupplierPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSupplierPhaseID.Value),
                                    Convert.ToInt32(hdfCustomerPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerPhaseID.Value),
                                    Convert.ToInt32(hdfEmployeePhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeePhaseID.Value),
                                    Convert.ToInt32(txtConsiderMonthsSaleInformation.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtConsiderMonthsSaleInformation.Text),
                                    Convert.ToInt32(hdfPositiveStockAdjustmentValueAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositiveStockAdjustmentValueAuthorizationGroupID.Value),
                                    Convert.ToInt32(hdfNegativeStockAdjustmentValueAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNegativeStockAdjustmentValueAuthorizationGroupID.Value),
                                    Convert.ToInt32(hdfPositiveStockAdjustmentUnitAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositiveStockAdjustmentUnitAuthorizationGroupID.Value),
                                    Convert.ToInt32(hdfNegativeStockAdjustmentUnitAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfNegativeStockAdjustmentUnitAuthorizationGroupID.Value),
                                    chkAllowPositiveStockAdjustmentValue.Checked, chkAllowNegativeStockAdjustmentValue.Checked, chkAllowPositiveStockAdjustmentUnit.Checked, chkAllowNegativeStockAdjustmentUnit.Checked,
                                    txtItemRelatedRemark.Text.Trim(),Convert.ToInt32(hdfPackslipSignatureAuthorityID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfPackslipSignatureAuthorityID.Value),
                                    Convert.ToInt32(hdfWeightUOMID.Value  == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType:hdfWeightUOMID.Value),
                                    (Session["Admin_USystemConfiguration_Phase_DataSet"] as DataSet),
                                   (Session["Admin_USystemConfiguration_Alert_DataSet"] as DataSet));
                                //Sql_MyDataSet = null;

                                varError_Number = objWS_Admin.SystemConfiguration_OU_Update(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                Convert.ToByte(cmbReceipttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceipttype.SelectedValue),
                                Convert.ToByte(cmbReceiptmode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptmode.SelectedValue),
                                Convert.ToInt32(hdfBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfBankID.Value),
                                Convert.ToInt32(hdfCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCashID.Value),
                                Convert.ToInt32(hdfPricelist_OU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPricelist_OU.Value),
                                Convert.ToInt32(hdfGroupTCD_OUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCD_OUID.Value),
                                Convert.ToBoolean(chkIsFixed_OU.Checked),
                                Convert.ToInt32(hdfCreditSalePricelist_OU.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditSalePricelist_OU.Value),
                                Convert.ToInt32(hdfCreditSaleGroupTCD_OUID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCreditSaleGroupTCD_OUID.Value),
                                chkAllowZeroValuePurchase.Checked, chkAllowZeroValueSale.Checked,
                                Convert.ToInt32(hdfOUPurchaseAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUPurchaseAuthorizationGroupID.Value),
                                Convert.ToInt32(hdfOUSaleAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOUSaleAuthorizationGroupID.Value),
                                (Session["Admin_USystemConfiguration_OU_SSC_SaleType"] as DataSet)
                                );

                                //varError_Number = objWS_Admin.SystemConfiguration_warehouse_Update(Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value),
                                //Convert.ToByte(cmbWHReceipttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWHReceipttype.SelectedValue),
                                //Convert.ToByte(cmbWHReceiptmode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbWHReceiptmode.SelectedValue),
                                //Convert.ToInt32(hdfWHBankID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWHBankID.Value),
                                //Convert.ToInt32(hdfWHCashID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWHCashID.Value),
                                //Convert.ToInt32(hdfPricelist_WH.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPricelist_WH.Value),
                                //Convert.ToInt32(hdfGroupTCD_WHID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupTCD_WHID.Value),
                                //Convert.ToBoolean(chkIsFixed_WH.Checked), chkAllowZeroValuePurchase_WH.Checked, chkAllowZeroValueSale_WH.Checked,
                                //Convert.ToInt32(hdfWHPurchaseAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWHPurchaseAuthorizationGroupID.Value),
                                //Convert.ToInt32(hdfWHSaleAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWHSaleAuthorizationGroupID.Value),
                                //(Session["Admin_USystemConfiguration_WH_SSC_SaleType"] as DataSet)
                                //);
                                // sys config insert
                                varError_Number = objWS_Admin.Admin_USystemConfiguration_HRConfig_Update(false, 25, Convert.ToInt32(txtGroupinfolevel.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtGroupinfolevel.Text), txtCustomername.Text,
                                    Convert.ToInt32(hdfPhaseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPhaseID.Value), Convert.ToInt32(txtStampvalidduration.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtStampvalidduration.Text), chkBankcashinjv.Checked);

                                //Sql_MyDataSet = null;

                                //$$$ If update into database is sucessful

                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet() == true)
                                    {
                                        Update_Into_Login_Information_Session();
                                        Set_Control_Value_From_DataSet();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        btnSave.Enabled = true;
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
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
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                }
                            }
                            //$$$ If Screen is in insert mode then inseert record
                            //else
                            //{

                            //    varError_Number = objWS_Admin.Admin_USystemConfiguration_Insert(Convert.ToInt32(hdfOrganizationUnitID.Value==""? BL_Common.Common.Const_Zero_Value_In_String_DataType :hdfOrganizationUnitID.Value),
                            //        Convert.ToByte(cmbReceipttype.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceipttype.SelectedValue),
                            //        Convert.ToByte(cmbReceiptmode.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbReceiptmode.SelectedValue));

                            //    //$$$ If insert into database is sucessful
                            //    if (varError_Number == 0)
                            //    {
                            //        Clear_Page_Control();
                            //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString(); //+ " " + varUOMCode;
                            //    }
                            //    //$$$ If insert into database is not sucessful
                            //    else
                            //    {
                            //        //$$$ If Unique Key Violation 
                            //        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            //        }
                            //        //$$$ If Other than Unique Key Violation 
                            //        else
                            //        {
                            //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            //        }
                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                            //    }
                            //}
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                        }
                        finally
                        {
                            objWS_Admin = null;
                        }
                    }
                }
            }
        }

        //protected void lnkbtnNext_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
        //        Set_Control_Value_From_DataSet();
        //        Set_Navigate_Button();

        //        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
        //    }
        //}

        //protected void lnkbtnGo_Click(object sender, EventArgs e)
        //{
        //    int varMoveToRecordCounter;
        //    DataSet Sql_MyDataSet = new DataSet();
        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["Admin_USystemConfiguration_DataSet_Company"];
        //        varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

        //        //$$$ If provided record count information valid.
        //        if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_Admin_USystemConfiguration].Rows.Count) && ((varMoveToRecordCounter) >= 0))
        //        {
        //            ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
        //            Set_Control_Value_From_DataSet();
        //            Set_Navigate_Button();

        //            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
        //        }
        //        //$$$ If provided record count information is not valid.
        //        else
        //        {
        //            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
        //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
        //        }
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
        //    }
        //    finally
        //    {
        //        Sql_MyDataSet = null;
        //    }
        //}

        #region Text Change

        protected void imgbtnPositiveStockAdjustmentUnitAuthorizationGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPositiveStockAdjustmentUnitAuthorizationGroupCode_TextChanged(sender, e);
        }

        protected void txtPositiveStockAdjustmentUnitAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtPositiveStockAdjustmentUnitAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositiveStockAdjustmentUnitAuthorizationGroupCode.ID, out My_DataRow, txtPositiveStockAdjustmentUnitAuthorizationGroupCode.Text, BL_Common.Common.Enum_SituationID.Two);

            ViewState["ImageButtonClicked"] = false;

            hdfPositiveStockAdjustmentUnitAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtPositiveStockAdjustmentUnitAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtPositiveStockAdjustmentUnitAuthorizationGroupDescription.Text = My_DataRow["Description"].ToString();

            if (hdfPositiveStockAdjustmentUnitAuthorizationGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValueSale);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositiveStockAdjustmentUnitAuthorizationGroupCode);
            }
        }

        protected void imgbtnNegativeStockAdjustmentUnitAuthorizationGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtNegativeStockAdjustmentUnitAuthorizationGroupCode_TextChanged(sender, e);
        }

        protected void txtNegativeStockAdjustmentUnitAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtNegativeStockAdjustmentUnitAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtNegativeStockAdjustmentUnitAuthorizationGroupCode.ID, out My_DataRow, txtNegativeStockAdjustmentUnitAuthorizationGroupCode.Text, BL_Common.Common.Enum_SituationID.Two);

            ViewState["ImageButtonClicked"] = false;

            hdfNegativeStockAdjustmentUnitAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtNegativeStockAdjustmentUnitAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtNegativeStockAdjustmentUnitAuthorizationGroupDescription.Text = My_DataRow["Description"].ToString();

            if (hdfNegativeStockAdjustmentUnitAuthorizationGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValueSale);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNegativeStockAdjustmentUnitAuthorizationGroupCode);
            }
        }

        protected void imgbtnPositiveStockAdjustmentValueAuthorizationGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPositiveStockAdjustmentValueAuthorizationGroupCode_TextChanged(sender, e);
        }

        protected void txtPositiveStockAdjustmentValueAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtPositiveStockAdjustmentValueAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositiveStockAdjustmentValueAuthorizationGroupCode.ID, out My_DataRow, txtPositiveStockAdjustmentValueAuthorizationGroupCode.Text, BL_Common.Common.Enum_SituationID.Two);

            ViewState["ImageButtonClicked"] = false;

            hdfPositiveStockAdjustmentValueAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtPositiveStockAdjustmentValueAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtPositiveStockAdjustmentValueAuthorizationGroupDescription.Text = My_DataRow["Description"].ToString();

            if (hdfPositiveStockAdjustmentValueAuthorizationGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValueSale);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositiveStockAdjustmentValueAuthorizationGroupCode);
            }
        }

        protected void imgbtnNegativeStockAdjustmentValueAuthorizationGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtNegativeStockAdjustmentValueAuthorizationGroupCode_TextChanged(sender, e);
        }

        protected void txtNegativeStockAdjustmentValueAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtNegativeStockAdjustmentValueAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtNegativeStockAdjustmentValueAuthorizationGroupCode.ID, out My_DataRow, txtNegativeStockAdjustmentValueAuthorizationGroupCode.Text, BL_Common.Common.Enum_SituationID.Two);

            ViewState["ImageButtonClicked"] = false;

            hdfNegativeStockAdjustmentValueAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtNegativeStockAdjustmentValueAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtNegativeStockAdjustmentValueAuthorizationGroupDescription.Text = My_DataRow["Description"].ToString();

            if (hdfNegativeStockAdjustmentValueAuthorizationGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValueSale);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNegativeStockAdjustmentValueAuthorizationGroupCode);
            }
        }



        protected void imgbtnOUPurchaseAuthorizationGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOUPurchaseAuthorizationGroupCode_TextChanged(sender, e);
        }

        protected void txtOUPurchaseAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtOUPurchaseAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOUPurchaseAuthorizationGroupCode.ID, out My_DataRow, txtOUPurchaseAuthorizationGroupCode.Text, BL_Common.Common.Enum_SituationID.Two);

            ViewState["ImageButtonClicked"] = false;

            hdfOUPurchaseAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtOUPurchaseAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtOUPurchaseAuthorizationGroupDescription.Text = My_DataRow["Description"].ToString();

            if (hdfOUPurchaseAuthorizationGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValueSale);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUPurchaseAuthorizationGroupCode);
            }
        }

        protected void imgbtnOUSaleAuthorizationGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOUSaleAuthorizationGroupCode_TextChanged(sender, e);
        }

        protected void txtOUSaleAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //sudhir
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtOUSaleAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOUSaleAuthorizationGroupCode.ID, out My_DataRow, txtOUSaleAuthorizationGroupCode.Text, BL_Common.Common.Enum_SituationID.Two);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOUSaleAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOUSaleAuthorizationGroupCode.ID, out My_DataRow);
            
            ViewState["ImageButtonClicked"] = false;

            hdfOUSaleAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtOUSaleAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtOUSaleAuthorizationGroupDescription.Text = My_DataRow["Description"].ToString();

            if (hdfOUSaleAuthorizationGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptmode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUSaleAuthorizationGroupCode);
            }
        }

        protected void imgbtnWHPurchaseAuthorizationGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWHPurchaseAuthorizationGroupCode_TextChanged(sender, e);
        }

        protected void txtWHPurchaseAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtWHPurchaseAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWHPurchaseAuthorizationGroupCode.ID, out My_DataRow, txtWHPurchaseAuthorizationGroupCode.Text, BL_Common.Common.Enum_SituationID.Two);

            ViewState["ImageButtonClicked"] = false;

            hdfWHPurchaseAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtWHPurchaseAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtWHPurchaseAuthorizationGroupDescription.Text = My_DataRow["Description"].ToString();

            if (hdfWHPurchaseAuthorizationGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValueSale_WH);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWHPurchaseAuthorizationGroupCode);
            }
        }

        protected void imgbtnWHSaleAuthorizationGroupCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWHSaleAuthorizationGroupCode_TextChanged(sender, e);
        }

        protected void txtWHSaleAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtWHSaleAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWHSaleAuthorizationGroupCode.ID, out My_DataRow, txtWHSaleAuthorizationGroupCode.Text, BL_Common.Common.Enum_SituationID.Two);

            ViewState["ImageButtonClicked"] = false;

            hdfWHSaleAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
            txtWHSaleAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
            txtWHSaleAuthorizationGroupDescription.Text = My_DataRow["Description"].ToString();

            if (hdfWHSaleAuthorizationGroupID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWHReceiptmode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWHSaleAuthorizationGroupCode);
            }
        }

        protected void imgbtnWarehouseCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCode_TextChanged(sender, e);
        }

        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehousecode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWarehousecode.ID, out My_DataRow, 0, 0, txtWarehousecode.Text, 0, true, true, false, true, BL_Common.Common.Enum_SituationID.Two);

            ViewState["ImageButtonClicked"] = false;

            hdfWarehouseID.Value = My_DataRow["ID"].ToString();
            txtWarehousecode.Text = My_DataRow["Code"].ToString();
            txtWarehouse.Text = My_DataRow["Description"].ToString();

            if (hdfWarehouseID.Value != "")
            {
                Search_Criteria_WH();
                Set_Grid_Value_From_DataSet_WH_SSC_SaleType(Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnMMConfigurationWH);
            }
            else
            {
                Set_Grid_Value_From_DataSet_WH_SSC_SaleType(0);
                hdfWarehouseID.Value = "";
                txtWarehousecode.Text = "";
                txtWarehouse.Text = "";
                txtWHBankcashcode.Text = "";
                txtWHBankcash.Text = "";
                hdfWHCashID.Value = "";
                hdfWHBankID.Value = "";

                cmbWHReceipttype.Items.Clear();
                cmbWHReceiptmode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfGroupTCD_WHID.Value = "";
                txtGroupTCD_WH.Text = "";
                txtGroupTCD_WHDescription.Text = "";
                hdfPricelist_WH.Value = "";
                txtPricelist_WH.Text = "";
                txtPricelist_WHDesc.Text = "";
                chkIsFixed_WH.Checked = false;
                chkAllowZeroValueSale_WH.Checked = false;
                chkAllowZeroValuePurchase_WH.Checked = false;

                hdfWHPurchaseAuthorizationGroupID.Value = "";
                txtWHPurchaseAuthorizationGroupCode.Text = "";
                txtWHPurchaseAuthorizationGroupDescription.Text = "";

                hdfWHSaleAuthorizationGroupID.Value = "";
                txtWHSaleAuthorizationGroupCode.Text = "";
                txtWHSaleAuthorizationGroupDescription.Text = "";

                Set_AuthorizationGroup_For_WH_Sale();
                Set_AuthorizationGroup_For_WH_Purchase();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehousecode);
            }
            Set_Link_For_Warehouse();
        }

        protected void txtCompanycode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out My_DataRow);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, txtCompanycode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCompanycode.ID, out My_DataRow);

            hdfCompanyID.Value = My_DataRow["ID"].ToString();
            txtCompanycode.Text = My_DataRow["Code"].ToString();
            txtCompany.Text = My_DataRow["Description"].ToString();
            //hdfNatureOfBusinessID.Value = My_DataRow["NatureOfBusinessID"].ToString();
            //ViewState["NatureOfBusinessID"] = hdfNatureOfBusinessID.Value;
            //  ViewState["CompanyID"] = hdfCompanyID.Value;
            if (hdfNatureOfBusinessID.Value != "")
            {
                if (Convert.ToByte(ViewState["NatureOfBusinessID"]) == Convert.ToByte(BL_Common.Common.Auto_FI_NatureOfBusiness.RealEstate))
                {
                    chkShowDateInOtherLanguage.Enabled = true;
                }
                else
                {
                    chkShowDateInOtherLanguage.Enabled = false;
                }
            }
            else
            {
                chkShowDateInOtherLanguage.Enabled = false;
            }

            ViewState["ImageButtonClicked"] = false;
            if (hdfCompanyID.Value != "")
            {
                Search_Criteria_Company();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnMMConfigurationCM);
            }
            else
            {
                Clear_Page_Control();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
            }

            Set_Link_For_Company();
        }

        protected void imgbtnCompany_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCompanycode_TextChanged(sender, e);
        }

        protected void txtTelephoneOffCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange,
                txtTelephoneOffCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTelephoneOffCode.ID,
                out My_DataRow,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue),0,
                txtTelephoneOffCode.Text, BL_Common.Common.Enum_Auto_admin_infotype.Contact, objLogin_Information.NullDate);
                //Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue),
                //BL_Common.Common.Enum_Auto_admin_infotype.Contact, txtTelephoneOffCode.Text, false, false,
                //BL_Common.Common.Enum_SituationID.Three);

            hdfTelephoneOffID.Value = My_DataRow["ID"].ToString();
            txtTelephoneOffCode.Text = My_DataRow["Code"].ToString();
            txtTelephoneOff.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTelephoneResCode);
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void imgbtnTelephoneOff_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTelephoneOffCode_TextChanged(sender, e);
        }

        protected void txtFaxCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange,
                txtFaxCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtFaxCode.ID, out My_DataRow,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue), 0,
                txtFaxCode.Text, BL_Common.Common.Enum_Auto_admin_infotype.Contact, objLogin_Information.NullDate
                //Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue),
                //BL_Common.Common.Enum_Auto_admin_infotype.Contact, txtFaxCode.Text, false, false, BL_Common.Common.Enum_SituationID.Three
                );
            hdfFaxID.Value = My_DataRow["ID"].ToString();
            txtFaxCode.Text = My_DataRow["Code"].ToString();
            txtFax.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTelephoneResCode);
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void imgbtnFax_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtFaxCode_TextChanged(sender, e);
        }


        protected void txtTelephoneResCode_TextChanged(object sender, EventArgs e)
        {

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages]
                , ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Three, false,
                (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange,
                txtTelephoneResCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtTelephoneResCode.ID, out My_DataRow,
                (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue), 0,
                txtTelephoneResCode.Text, BL_Common.Common.Enum_Auto_admin_infotype.Contact, objLogin_Information.NullDate);
                //Convert.ToInt32(cmbContacttemplate.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbContacttemplate.SelectedValue),
                //BL_Common.Common.Enum_Auto_admin_infotype.Contact, txtTelephoneResCode.Text, false, false, BL_Common.Common.Enum_SituationID.Three);
            hdfTelephoneResID.Value = My_DataRow["ID"].ToString();
            txtTelephoneResCode.Text = My_DataRow["Code"].ToString();
            txtTelephoneRes.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTelephoneResCode);
            Set_Focus_To_Next_Control(sender as Control);
        }

        protected void imgbtnTelephoneRes_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtTelephoneResCode_TextChanged(sender, e);
        }
        protected void txtWeightUOM_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], 
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, 
                (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom,
                txtWeightUOMCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]),
                txtWeightUOMCode.ID, out My_DataRow, txtWeightUOMCode.Text.Trim(), 0, false, true, BL_Common.Common.Enum_SituationID.None);
            
            hdfWeightUOMID.Value = My_DataRow["ID"].ToString();
            txtWeightUOMCode.Text = My_DataRow["Code"].ToString();
            txtWeightUOM.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (txtWeightUOMCode.Text.Trim() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeightUOMCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
            }
        }

        protected void imgbtnWeightUOM_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWeightUOM_TextChanged(sender, e);
        }
        protected void txtOrganizationunitcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationunitcode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationunitcode.ID, out My_DataRow);
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationunitcode.Text = My_DataRow["Code"].ToString();
            txtOrganizationunit.Text = My_DataRow["Description"].ToString();
            //  ViewState["CompanyID"] = hdfCompanyID.Value;
            ViewState["ImageButtonClicked"] = false;
            if (hdfOrganizationUnitID.Value != "")
            {
                Set_Default_Panel();
                Search_Criteria_OU();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnMMConfigurationOU);
            }
            else
            {
                hdfOrganizationUnitID.Value = "";
                txtOrganizationunitcode.Text = "";
                txtOrganizationunit.Text = "";
                txtBankcashcode.Text = "";
                txtBankcash.Text = "";
                hdfCashID.Value = "";
                hdfBankID.Value = "";
                cmbReceipttype.Items.Clear();
                cmbReceiptmode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfGroupTCD_OUID.Value = "";
                txtGroupTCD_OU.Text = "";
                txtGroupTCD_OUDescription.Text = "";
                hdfPricelist_OU.Value = "";
                txtPricelist_OU.Text = "";
                txtPricelist_OUDesc.Text = "";
                chkIsFixed_OU.Checked = false;
                hdfCreditSaleGroupTCD_OUID.Value = "";
                txtCreditSaleGroupTCD_OU.Text = "";
                txtCreditSaleGroupTCD_OUDescription.Text = "";
                hdfCreditSalePricelist_OU.Value = "";
                txtCreditSalePricelist_OU.Text = "";
                txtCreditSalePricelist_OUDesc.Text = "";

                Set_Grid_Value_From_DataSet_OU_SSC_SaleType(0);
                chkAllowZeroValueSale.Checked = false;
                chkAllowZeroValuePurchase.Checked = false;

                hdfOUPurchaseAuthorizationGroupID.Value = "";
                txtOUPurchaseAuthorizationGroupCode.Text = "";
                txtOUPurchaseAuthorizationGroupDescription.Text = "";

                hdfOUSaleAuthorizationGroupID.Value = "";
                txtOUSaleAuthorizationGroupCode.Text = "";
                txtOUSaleAuthorizationGroupDescription.Text = "";

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            }
            Set_Link_For_OrganizationUnit();
        }

        protected void imgbtnPhase_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPhaseCode_TextChanged(sender, e);
        }

        protected void txtPhaseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtPhaseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPhaseCode.ID, out My_DataRow,
                    0, txtPhaseCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfPhaseID.Value = My_DataRow["ID"].ToString();
            txtPhaseCode.Text = My_DataRow["Code"].ToString();
            txtPhase.Text = My_DataRow["Description"].ToString();

            if (hdfPhaseID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhaseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAlertInformation);
            }
        }

        protected void imgbtnCMPhase_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCMPhaseCode_TextChanged(sender, e);
        }

        protected void txtCMPhaseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtCMPhaseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCMPhaseCode.ID, out My_DataRow,
                    0, txtCMPhaseCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfCMPhaseID.Value = My_DataRow["ID"].ToString();
            txtCMPhaseCode.Text = My_DataRow["Code"].ToString();
            txtCMPhase.Text = My_DataRow["Description"].ToString();

            if (hdfCMPhaseID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCMPhaseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerPhaseCode);
            }
        }

        protected void imgbtnSupplierPhase_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtSupplierPhaseCode_TextChanged(sender, e);
        }

        protected void txtSupplierPhaseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtSupplierPhaseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSupplierPhaseCode.ID, out My_DataRow,
                    0, txtSupplierPhaseCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfSupplierPhaseID.Value = My_DataRow["ID"].ToString();
            txtSupplierPhaseCode.Text = My_DataRow["Code"].ToString();
            txtSupplierPhase.Text = My_DataRow["Description"].ToString();

            if (hdfSupplierPhaseID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierPhaseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCollectiondays);
            }
        }

        protected void imgbtnCustomerPhase_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerPhaseCode_TextChanged(sender, e);
        }

        protected void txtCustomerPhaseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtCustomerPhaseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerPhaseCode.ID, out My_DataRow,
                    0, txtCustomerPhaseCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfCustomerPhaseID.Value = My_DataRow["ID"].ToString();
            txtCustomerPhaseCode.Text = My_DataRow["Code"].ToString();
            txtCustomerPhase.Text = My_DataRow["Description"].ToString();

            if (hdfCustomerPhaseID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerPhaseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierPhaseCode);
            }
        }

        protected void imgbtnEmployeePhase_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeePhaseCode_TextChanged(sender, e);
        }

        protected void txtEmployeePhaseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase, txtEmployeePhaseCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeePhaseCode.ID, out My_DataRow,
                    0, txtEmployeePhaseCode.Text.Trim(), BL_Common.Common.Enum_SituationID.None);

            ViewState["ImageButtonClicked"] = false;

            hdfEmployeePhaseID.Value = My_DataRow["ID"].ToString();
            txtEmployeePhaseCode.Text = My_DataRow["Code"].ToString();
            txtEmployeePhase.Text = My_DataRow["Description"].ToString();

            if (hdfEmployeePhaseID.Value == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeePhaseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionRate);
            }
        }

        protected void imgbtnOrganizationunit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationunitcode_TextChanged(sender, e);
        }


        protected void txtBankcashcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Logistic, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationunitcode.ID, out My_DataRow);
            //hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            //txtOrganizationunitcode.Text = My_DataRow["Code"].ToString();
            //txtOrganizationunit.Text = My_DataRow["Description"].ToString();
            ////  ViewState["CompanyID"] = hdfCompanyID.Value;
            //ViewState["ImageButtonClicked"] = false;
            //if (hdfOrganizationUnitID.Value != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptmode);
            //}
            //else
            //{
            //    Clear_Page_Control();
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            //}
            if (cmbReceiptmode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtBankcashcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankcashcode.ID, out My_DataRow, 0, 0, txtBankcashcode.Text.Trim(), false, false, 0, BL_Common.Common.Enum_SituationID.None);
                    hdfBankID.Value = My_DataRow["ID"].ToString();
                    txtBankcashcode.Text = My_DataRow["Code"].ToString();
                    txtBankcash.Text = My_DataRow["Description"].ToString();
                }
                else if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtBankcashcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtBankcashcode.ID, out My_DataRow, 0, txtBankcashcode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
                    hdfCashID.Value = My_DataRow["ID"].ToString();
                    txtBankcashcode.Text = My_DataRow["Code"].ToString();
                    txtBankcash.Text = My_DataRow["Description"].ToString();
                }
                if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    if (hdfBankID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_OU);
                    }
                }
                else if (Convert.ToByte(cmbReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    if (hdfCashID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_OU);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                ViewState["ImageButtonClicked"] = false;
                Set_Focus_To_Next_Control_OU(sender as Control);
            }
            else
            {
                ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                txtBankcashcode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptmode);
            }
        }

        protected void imgbtnBankcash_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtBankcashcode_TextChanged(sender, e);
        }


        protected void txtWHBankcashcode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Logistic, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationunitcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationunitcode.ID, out My_DataRow);
            //hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            //txtOrganizationunitcode.Text = My_DataRow["Code"].ToString();
            //txtOrganizationunit.Text = My_DataRow["Description"].ToString();
            ////  ViewState["CompanyID"] = hdfCompanyID.Value;
            //ViewState["ImageButtonClicked"] = false;
            //if (hdfOrganizationUnitID.Value != "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWHReceiptmode);
            //}
            //else
            //{
            //    Clear_Page_Control();
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
            //}
            if (cmbWHReceiptmode.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails, txtWHBankcashcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWHBankcashcode.ID, out My_DataRow, 0, 0, txtWHBankcashcode.Text.Trim(), false, false, 0, BL_Common.Common.Enum_SituationID.None);
                    hdfWHBankID.Value = My_DataRow["ID"].ToString();
                    txtWHBankcashcode.Text = My_DataRow["Code"].ToString();
                    txtWHBankcash.Text = My_DataRow["Description"].ToString();
                }
                else if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail, txtWHBankcashcode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtWHBankcashcode.ID, out My_DataRow, 0, txtWHBankcashcode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
                    hdfWHCashID.Value = My_DataRow["ID"].ToString();
                    txtWHBankcashcode.Text = My_DataRow["Code"].ToString();
                    txtWHBankcash.Text = My_DataRow["Description"].ToString();
                }
                if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Bank))
                {
                    if (hdfWHBankID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_WH);
                    }
                }
                else if (Convert.ToByte(cmbWHReceiptmode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_acc_paymentreceiptroute.Cash))
                {
                    if (hdfWHCashID.Value != "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_WH);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
                ViewState["ImageButtonClicked"] = false;
                Set_Focus_To_Next_Control_WH(sender as Control);
            }
            else
            {
                ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                txtWHBankcashcode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWHReceiptmode);

            }
        }

        protected void imgbtnWHBankcash_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWHBankcashcode_TextChanged(sender, e);
        }

        #endregion

        protected void Set_AuthorizationGroup_For_OU_Purchase()
        {
            if (chkAllowZeroValuePurchase.Checked == true)
            {
                txtOUPurchaseAuthorizationGroupCode.ReadOnly = false;
                imgbtnOUPurchaseAuthorizationGroupCode.Enabled = true;
            }
            else
            {
                hdfOUPurchaseAuthorizationGroupID.Value = "";
                txtOUPurchaseAuthorizationGroupCode.Text = "";
                txtOUPurchaseAuthorizationGroupDescription.Text = "";

                txtOUPurchaseAuthorizationGroupCode.ReadOnly = true;
                imgbtnOUPurchaseAuthorizationGroupCode.Enabled = false;
            }
        }

        protected void Set_AuthorizationGroup_For_OU_Sale()
        {
            if (chkAllowZeroValueSale.Checked == true)
            {
                txtOUSaleAuthorizationGroupCode.ReadOnly = false;
                imgbtnOUSaleAuthorizationGroupCode.Enabled = true;
            }
            else
            {
                hdfOUSaleAuthorizationGroupID.Value = "";
                txtOUSaleAuthorizationGroupCode.Text = "";
                txtOUSaleAuthorizationGroupDescription.Text = "";

                txtOUSaleAuthorizationGroupCode.ReadOnly = true;
                imgbtnOUSaleAuthorizationGroupCode.Enabled = false;
            }
        }

        protected void Set_AuthorizationGroup_For_WH_Purchase()
        {
            if (chkAllowZeroValuePurchase_WH.Checked == true)
            {
                txtWHPurchaseAuthorizationGroupCode.ReadOnly = false;
                imgbtnWHPurchaseAuthorizationGroupCode.Enabled = true;
            }
            else
            {
                hdfWHPurchaseAuthorizationGroupID.Value = "";
                txtWHPurchaseAuthorizationGroupCode.Text = "";
                txtWHPurchaseAuthorizationGroupDescription.Text = "";

                txtWHPurchaseAuthorizationGroupCode.ReadOnly = true;
                imgbtnWHPurchaseAuthorizationGroupCode.Enabled = false;
            }
        }

        protected void Set_AuthorizationGroup_For_WH_Sale()
        {
            if (chkAllowZeroValueSale_WH.Checked == true)
            {
                txtWHSaleAuthorizationGroupCode.ReadOnly = false;
                imgbtnWHSaleAuthorizationGroupCode.Enabled = true;
            }
            else
            {
                hdfWHSaleAuthorizationGroupID.Value = "";
                txtWHSaleAuthorizationGroupCode.Text = "";
                txtWHSaleAuthorizationGroupDescription.Text = "";

                txtWHSaleAuthorizationGroupCode.ReadOnly = true;
                imgbtnWHSaleAuthorizationGroupCode.Enabled = false;
            }
        }
        protected void chkAllowZeroValuePurchase_CheckedChanged(object sender, EventArgs e)
        {
            Set_AuthorizationGroup_For_OU_Purchase();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValuePurchase);
        }

        protected void chkAllowZeroValueSale_CheckedChanged(object sender, EventArgs e)
        {
            Set_AuthorizationGroup_For_OU_Sale();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValueSale);
        }

        protected void chkAllowZeroValuePurchase_WH_CheckedChanged(object sender, EventArgs e)
        {
            Set_AuthorizationGroup_For_WH_Purchase();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValuePurchase);
        }

        protected void chkAllowZeroValueSale_WH_CheckedChanged(object sender, EventArgs e)
        {
            Set_AuthorizationGroup_For_WH_Sale();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValueSale);
        }


        protected void Set_AuthorizationGroup_For_PositiveStockAdjustmentUnit()
        {
            if (chkAllowPositiveStockAdjustmentUnit.Checked == true)
            {
                txtPositiveStockAdjustmentUnitAuthorizationGroupCode.ReadOnly = false;
                imgbtnPositiveStockAdjustmentUnitAuthorizationGroupCode.Enabled = true;
            }
            else
            {
                hdfPositiveStockAdjustmentUnitAuthorizationGroupID.Value = "";
                txtPositiveStockAdjustmentUnitAuthorizationGroupCode.Text = "";
                txtPositiveStockAdjustmentUnitAuthorizationGroupDescription.Text = "";

                txtPositiveStockAdjustmentUnitAuthorizationGroupCode.ReadOnly = true;
                imgbtnPositiveStockAdjustmentUnitAuthorizationGroupCode.Enabled = false;
            }
        }

        protected void chkAllowPositiveStockAdjustmentUnit_CheckedChanged(object sender, EventArgs e)
        {
            Set_AuthorizationGroup_For_PositiveStockAdjustmentUnit();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowPositiveStockAdjustmentUnit);
        }

        protected void Set_AuthorizationGroup_For_NegativeStockAdjustmentUnit()
        {
            if (chkAllowNegativeStockAdjustmentUnit.Checked == true)
            {
                txtNegativeStockAdjustmentUnitAuthorizationGroupCode.ReadOnly = false;
                imgbtnNegativeStockAdjustmentUnitAuthorizationGroupCode.Enabled = true;
            }
            else
            {
                hdfNegativeStockAdjustmentUnitAuthorizationGroupID.Value = "";
                txtNegativeStockAdjustmentUnitAuthorizationGroupCode.Text = "";
                txtNegativeStockAdjustmentUnitAuthorizationGroupDescription.Text = "";

                txtNegativeStockAdjustmentUnitAuthorizationGroupCode.ReadOnly = true;
                imgbtnNegativeStockAdjustmentUnitAuthorizationGroupCode.Enabled = false;
            }
        }

        protected void chkAllowNegativeStockAdjustmentUnit_CheckedChanged(object sender, EventArgs e)
        {
            Set_AuthorizationGroup_For_NegativeStockAdjustmentUnit();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowNegativeStockAdjustmentUnit);
        }




        protected void Set_AuthorizationGroup_For_PositiveStockAdjustmentValue()
        {
            if (chkAllowPositiveStockAdjustmentValue.Checked == true)
            {
                txtPositiveStockAdjustmentValueAuthorizationGroupCode.ReadOnly = false;
                imgbtnPositiveStockAdjustmentValueAuthorizationGroupCode.Enabled = true;
            }
            else
            {
                hdfPositiveStockAdjustmentValueAuthorizationGroupID.Value = "";
                txtPositiveStockAdjustmentValueAuthorizationGroupCode.Text = "";
                txtPositiveStockAdjustmentValueAuthorizationGroupDescription.Text = "";

                txtPositiveStockAdjustmentValueAuthorizationGroupCode.ReadOnly = true;
                imgbtnPositiveStockAdjustmentValueAuthorizationGroupCode.Enabled = false;
            }
        }

        protected void chkAllowPositiveStockAdjustmentValue_CheckedChanged(object sender, EventArgs e)
        {
            Set_AuthorizationGroup_For_PositiveStockAdjustmentValue();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowPositiveStockAdjustmentValue);
        }

        protected void Set_AuthorizationGroup_For_NegativeStockAdjustmentValue()
        {
            if (chkAllowNegativeStockAdjustmentValue.Checked == true)
            {
                txtNegativeStockAdjustmentValueAuthorizationGroupCode.ReadOnly = false;
                imgbtnNegativeStockAdjustmentValueAuthorizationGroupCode.Enabled = true;
            }
            else
            {
                hdfNegativeStockAdjustmentValueAuthorizationGroupID.Value = "";
                txtNegativeStockAdjustmentValueAuthorizationGroupCode.Text = "";
                txtNegativeStockAdjustmentValueAuthorizationGroupDescription.Text = "";

                txtNegativeStockAdjustmentValueAuthorizationGroupCode.ReadOnly = true;
                imgbtnNegativeStockAdjustmentValueAuthorizationGroupCode.Enabled = false;
            }
        }

        protected void chkAllowNegativeStockAdjustmentValue_CheckedChanged(object sender, EventArgs e)
        {
            Set_AuthorizationGroup_For_NegativeStockAdjustmentValue();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowNegativeStockAdjustmentValue);
        }






        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_USystemConfiguration_Phase_DataSet"];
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
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdPhaseInformation_Delete] = false;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["Admin_USystemConfiguration_Phase_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdPhaseInformation_ColIndex_Edit] = true;
                                Session["Admin_USystemConfiguration_Phase_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdPhaseinfo.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_USystemConfiguration_Phase_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPhaseInformation_ColIndex_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPhaseInformation_ColIndex_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPhaseInformation_ColIndex_Delete].ToString()));
                    Session["Admin_USystemConfiguration_Phase_DataSet"] = SQL_MyDataSet_Detail_Information;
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


        private void Update_Single_Row_In_Dataset_Alert_Information(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_USystemConfiguration_Alert_DataSet"];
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
                        Display_Message_For_Compulsary_Column_AlertInformation(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdPhaseInformation_Delete] = false;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["Admin_USystemConfiguration_Alert_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdPhaseInformation_ColIndex_Edit] = true;
                                Session["Admin_USystemConfiguration_Alert_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdPhaseinfo.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_USystemConfiguration_Alert_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPhaseInformation_ColIndex_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPhaseInformation_ColIndex_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPhaseInformation_ColIndex_Delete].ToString()));
                    Session["Admin_USystemConfiguration_Alert_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        #region Sale Type Grid

        protected void grdSalesTypeInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_SalesTypeInformation"] == true)
            {
                for (int i = 0; i < grdSalesTypeInformation.Items.Count; i++)
                {
                    grdSalesTypeInformation.Items[i].Edit = true;
                }
                grdSalesTypeInformation.Rebind();
                SetSelectColumn_grdSalesTypeInformation();
                ViewState["SetReadOnlyColumn_SalesTypeInformation"] = false;
            }
        }

        private void SetSelectColumn_grdSalesTypeInformation()
        {
            for (int i = 0; i < grdSalesTypeInformation.Items.Count; i++)
            {
                (grdSalesTypeInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean((Session["Admin_USystemConfiguration_OU_SSC_SaleType"] as DataSet).Tables[0].Rows[i][pconst_grdSalesTypeInformation_Select]);
            }
            //CheckChanged();
        }

        protected void grdSalesTypeInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSalesTypeInformation_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_SalesTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_SalesTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_SalesTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalesTypeInformation_SalesTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalesTypeInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_SalesType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_SalesType].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_SalesType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalesTypeInformation_SalesTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalesTypeInformation.ID);
                }
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType))
                {
                    if (varGridSearchComponent[2] == grdSalesTypeInformation.ClientID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalesTypeInformation_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtSalesTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalesTypeInformation_SalesTypeCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtSalesTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalesTypeInformation_SalesType].Controls[0] as TextBox), e);
                        }
                    }

                    if (varGridSearchComponent[2] == grdSalesTypeInformation_WH.ClientID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalesTypeInformation_WH_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtSalesTypeCode_WH_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalesTypeInformation_WH_SalesTypeCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtSalesTypeCode_WH_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalesTypeInformation_WH_SalesType].Controls[0] as TextBox), e);
                        }
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype))
                {
                    if (varGridSearchComponent[2] == grdAlertInformation.ClientID)
                    {
                        ViewState["SearchComponentButtonClicked"] = true;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdIdentification_Row"];
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtIdentificationUserDefineTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineTypeCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtIdentificationUserDefineTypeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineType].Controls[0] as TextBox), e);
                        }
                    }
                }
            }
        }

        protected void txtSalesTypeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalesTypeInformation_SalesTypeCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), 0, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType));
            ViewState["ImageButtonClicked"] = false;

            (grdSalesTypeInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_SalesTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdSalesTypeInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_SalesTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdSalesTypeInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_SalesType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdSalesTypeInformation_SalesTypeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSalesTypeInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_IsFixed].Controls[0] as CheckBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSalesTypeInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_SalesTypeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSalesTypeInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_SalesType].Controls[0] as TextBox));
                }
            }
        }

        protected void grdSalesTypeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalesTypeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalesTypeInformation, e);
            }
        }

        protected void grdSalesTypeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalesTypeInformation.DataSource = (Session["Admin_USystemConfiguration_OU_SSC_SaleType"] as DataSet);
            }
        }

        protected void grdSalesTypeInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as CheckBox).Checked == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSalesTypeInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdSalesTypeInformation_SalesTypeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSalesTypeInformation.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdSalesTypeInformation_SalesType].Controls[0] as TextBox));
                }
            }

            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdSalesTypeInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdSalesTypeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (dataItem[pconst_grdSalesTypeInformation_SalesTypeCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (dataItem[pconst_grdSalesTypeInformation_SalesType].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdSalesTypeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (dataItem.FindControl("chkSelectAll") as CheckBox));
                }

            }
        }

        protected void grdSalesTypeInformation_WH_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_SalesTypeInformation_WH"] == true)
            {
                for (int i = 0; i < grdSalesTypeInformation_WH.Items.Count; i++)
                {
                    grdSalesTypeInformation_WH.Items[i].Edit = true;
                }
                grdSalesTypeInformation_WH.Rebind();
                SetSelectColumn_grdSalesTypeInformation_WH();
                ViewState["SetReadOnlyColumn_SalesTypeInformation_WH"] = false;
            }
        }

        private void SetSelectColumn_grdSalesTypeInformation_WH()
        {
            for (int i = 0; i < grdSalesTypeInformation_WH.Items.Count; i++)
            {
                (grdSalesTypeInformation_WH.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean((Session["Admin_USystemConfiguration_WH_SSC_SaleType"] as DataSet).Tables[0].Rows[i][pconst_grdSalesTypeInformation_WH_Select]);
            }
            //CheckChanged();
        }


        protected void grdSalesTypeInformation_WH_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSalesTypeInformation_WH_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_WH_SalesTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_WH_SalesTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesTypeCode_WH_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_WH_SalesTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalesTypeInformation_WH_SalesTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalesTypeInformation_WH.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_WH_SalesType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_WH_SalesType].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesTypeCode_WH_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, ((e.Item as GridEditableItem)[pconst_grdSalesTypeInformation_WH_SalesType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalesTypeInformation_WH_SalesTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalesTypeInformation_WH.ID);
                }
            }
        }

        protected void txtSalesTypeCode_WH_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalesTypeInformation_WH_SalesTypeCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), 0, 0, 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType));
            ViewState["ImageButtonClicked"] = false;

            (grdSalesTypeInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_WH_SalesTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (grdSalesTypeInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_WH_SalesTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (grdSalesTypeInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_WH_SalesType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();


            if (objLogin_Information.MultiLanguageSupported == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSalesTypeInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_WH_SalesTypeCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSalesTypeInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_WH_SalesType].Controls[0] as TextBox));
            }

        }

        protected void grdSalesTypeInformation_WH_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalesTypeInformation_WH, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalesTypeInformation_WH, e);
            }
        }

        protected void grdSalesTypeInformation_WH_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalesTypeInformation_WH.DataSource = (Session["Admin_USystemConfiguration_WH_SSC_SaleType"] as DataSet);
            }
        }

        protected void grdSalesTypeInformation_WH_ToggleRowSelection(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as CheckBox).Checked == false)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as CheckBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSalesTypeInformation_WH.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdSalesTypeInformation_WH_SalesTypeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdSalesTypeInformation_WH.MasterTableView.Items[((sender as CheckBox).Parent.Parent as GridItem).ItemIndex][pconst_grdSalesTypeInformation_WH_SalesType].Controls[0] as TextBox));
                }
            }

            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdSalesTypeInformation_WH_ToggleSelectedState(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdSalesTypeInformation_WH.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (dataItem[pconst_grdSalesTypeInformation_WH_SalesTypeCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (dataItem[pconst_grdSalesTypeInformation_WH_SalesType].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdSalesTypeInformation_WH.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (dataItem.FindControl("chkSelectAll") as CheckBox));
                }

            }
        }

        #endregion

        # region gridregion_Code

        protected void grdPhaseInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdPhaseinfo.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPhaseinfo, (Session["Admin_USystemConfiguration_Phase_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration], pconst_grdPhaseInformation_Edit, pconst_grdPhaseInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

        }

        protected void grdPhaseInformation_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPhaseinfo.DataSource = (DataSet)Session["Admin_USystemConfiguration_Phase_DataSet"];
            }
        }

        protected void grdPhaseInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPhaseinfo, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPhaseinfo, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdPhaseinfo);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdPhaseInformation_Fromphase].Controls[0] as RadNumericTextBox).MinValue = 1;
                (item[pconst_grdPhaseInformation_Fromphase].Controls[0] as RadNumericTextBox).MaxValue = 32767;
                (item[pconst_grdPhaseInformation_Fromphase].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                (item[pconst_grdPhaseInformation_Fromphase].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                (item[pconst_grdPhaseInformation_Fromphase].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
                (item[pconst_grdPhaseInformation_Fromphase].Controls[0] as RadNumericTextBox).NumberFormat.KeepNotRoundedValue = true;
                (item[pconst_grdPhaseInformation_Fromphase].Controls[0] as RadNumericTextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                (item[pconst_grdPhaseInformation_Fromphase].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdPhaseInformation_Fromphase].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdPhaseInformation_Tophase].Controls[0] as RadNumericTextBox).MinValue = 1;
                (item[pconst_grdPhaseInformation_Tophase].Controls[0] as RadNumericTextBox).MaxValue = 32767;
                (item[pconst_grdPhaseInformation_Tophase].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                (item[pconst_grdPhaseInformation_Tophase].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                (item[pconst_grdPhaseInformation_Tophase].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
                (item[pconst_grdPhaseInformation_Tophase].Controls[0] as RadNumericTextBox).NumberFormat.KeepNotRoundedValue = true;
                (item[pconst_grdPhaseInformation_Tophase].Controls[0] as RadNumericTextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                (item[pconst_grdPhaseInformation_Tophase].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdPhaseInformation_Tophase].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;


                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPhaseinfo, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (item[pconst_grdPhaseInformation_Fromphase].Controls[0] as RadNumericTextBox), (item[pconst_grdPhaseInformation_Tophase].Controls[0] as RadNumericTextBox));


            }
            //if (e.Item is GridCommandItem)
            //{
            //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //    if (objLogin_Information.MultiLanguageSupported == true)
            //    {
            //       // hdfFixedColumnText1.Value = pconst_grdTCDDetail_TCDCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    }
            //    else
            //    {
            //       // hdfFixedColumnText1.Value = pconst_grdTCDDetail_TCD + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //    }
            //}

        }

        protected void grdPhaseInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSupplierDirectInvoice_Row"] = e;
                GridEditableItem item = (GridEditableItem)e.Item;


            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdPhaseInformation_Fromphase)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPhaseinfo, varItemIndex, pconst_grdPhaseInformation_Fromphase, false);
                    ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());

                }
                if (varColumnUniqueName == pconst_grdPhaseInformation_Tophase)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPhaseinfo, varItemIndex, pconst_grdPhaseInformation_Tophase, false);
                    ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        protected void grdPhaseInformation_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (grdPhaseinfo.MasterTableView.IsItemInserted == true && (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["Set_Edit_Delete_Column"] = false;
                e.Canceled = true;
                return;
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
                Session["Admin_USystemConfiguration_Phase_DataSet"] = null;
                Session["Admin_USystemConfiguration_Phase_DataSet"] = (Session["Admin_USystemConfiguration_Phase_DataSet_Original"] as DataSet).Copy();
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

                if ((e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (grdPhaseinfo.EditItems.Count != 0 || (grdPhaseinfo.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        #endregion

        private void SetRelatedButtonsAttributes()
        {
            lnkSDConfiguration.Attributes.Add("OnClick", "Open_SysConfig_SalesAndDistribution()");

        }

        #region Fill_Combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReceiptmode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            cmbReceiptmode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWHReceiptmode, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_acc_paymentreceiptroute, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
            cmbWHReceiptmode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbWorkAddress, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Address, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, 0, objLogin_Information.LoginReferenceID, false, true, false, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbContacttemplate, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_Auto_admin_infotype.Contact, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, 0, objLogin_Information.LoginReferenceID, false, true, false, true);
        }
        #endregion

        protected void cmbContacttemplate_SelectedIndexChanged(object sender, EventArgs e)
        {
            set_Contact_Description();
        }

        protected void set_Contact_Description()
        {
            if (cmbContacttemplate.SelectedValue != "")
            {
                txtWorkContact.Text = (cmbContacttemplate.Items[cmbContacttemplate.SelectedIndex].FindControl("lblContactDescription") as Label).Text;
            }
        }

        protected void cmbWorkAddress_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Address_Description();
        }

        protected void Set_Address_Description()
        {
            if (cmbWorkAddress.SelectedValue != "")
            {
                txtWorkAddress.Text = (cmbWorkAddress.Items[cmbWorkAddress.SelectedIndex].FindControl("lblDescription") as Label).Text;
            }
        }


        # region gridReminder_Code

        protected void grdAlertInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdAlertInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAlertInformation, (Session["Admin_USystemConfiguration_Alert_DataSet"] as DataSet).Tables[pconstDataSet_Table_Admin_USystemConfiguration], pconst_grdAlertInformation_Edit, pconst_grdAlertInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

        }

        protected void grdAlertInformation_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAlertInformation.DataSource = (DataSet)Session["Admin_USystemConfiguration_Alert_DataSet"];
            }
        }

        protected void grdAlertInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAlertInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAlertInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox).MaxValue = 365;
                (item[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                (item[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                (item[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox).NumberFormat.DecimalSeparator = " ";
                (item[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox).NumberFormat.KeepNotRoundedValue = true;
                (item[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox).NumberFormat.KeepTrailingZerosOnFocus = true;
                (item[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAlertInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (item[pconst_grdAlertInformation_IdentificationUserDefineTypeCode].Controls[0] as TextBox), (item[pconst_grdAlertInformation_ConsiderForValidation].Controls[0] as CheckBox));
            }
        }

        protected void grdAlertInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdIdentification_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineTypeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineTypeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtIdentificationUserDefineTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineTypeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAlertInformation_IdentificationUserDefineTypeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAlertInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineType].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineType].Controls[0] as TextBox).TextChanged += new EventHandler(txtIdentificationUserDefineTypeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, ((e.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineType].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAlertInformation_IdentificationUserDefineType.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAlertInformation.ID, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification);
                }

            }
        }


        protected void txtIdentificationUserDefineTypeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAlertInformation_IdentificationUserDefineTypeCode.ToString()), out My_DataRow, 0, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_Identification, (sender as TextBox).Text.Trim(), false, false, BL_Common.Common.Enum_SituationID.None);
            (varGridEditableItem[pconst_grdAlertInformation_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAlertInformation_IdentificationUserDefineTypeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAlertInformation_IdentificationUserDefineType].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (((varGridEditableItem[pconst_grdAlertInformation_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text) != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;
        }


        private void Display_Message_For_Compulsary_Column_AlertInformation(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAlertInformation_AlertDays)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAlertInformation, varItemIndex, pconst_grdAlertInformation_AlertDays, false);
                    ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());

                }
                if (varColumnUniqueName == pconst_grdAlertInformation_IdentificationUserDefineTypeID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAlertInformation, varItemIndex, pconst_grdAlertInformation_IdentificationUserDefineTypeCode, false);
                    ajxmngr.Alert((Session["Admin_USystemConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        protected void grdAlertInformation_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (grdAlertInformation.MasterTableView.IsItemInserted == true && (e.CommandName == RadGrid.InitInsertCommandName))
            {
                ViewState["Set_Edit_Delete_Column"] = false;
                e.Canceled = true;
                return;
            }
            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_Alert_Information(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["Admin_USystemConfiguration_Alert_DataSet"] = null;
                Session["Admin_USystemConfiguration_Alert_DataSet"] = (Session["Admin_USystemConfiguration_Alert_DataSet_Original"] as DataSet).Copy();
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

                if ((e.CommandName == RadGrid.InitInsertCommandName))
                {
                    if (grdAlertInformation.EditItems.Count != 0 || (grdAlertInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        #endregion




        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                //Exit
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_System_Configuration);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCompanycode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfCompanyID);
                                            varControlArrayList.Add(txtCompanycode);
                                            varControlArrayList.Add(txtCompany);
                                            varControlArrayList.Add(hdfNatureOfBusinessID);

                                            //   ViewState["CompanyID"] = hdfCompanyID.Value;
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                            ViewState["NatureOfBusinessID"] = hdfNatureOfBusinessID.Value;

                                            if (hdfNatureOfBusinessID.Value != "")
                                            {
                                                if (Convert.ToByte(ViewState["NatureOfBusinessID"]) == Convert.ToByte(BL_Common.Common.Auto_FI_NatureOfBusiness.RealEstate))
                                                {
                                                    chkShowDateInOtherLanguage.Enabled = true;
                                                }
                                                else
                                                {
                                                    chkShowDateInOtherLanguage.Enabled = false;
                                                }
                                            }
                                            else
                                            {
                                                chkShowDateInOtherLanguage.Enabled = false;
                                            }

                                            if (hdfCompanyID.Value != "")
                                            {
                                                Search_Criteria_Company();
                                                //Set_Control_Value_From_DataSet();
                                                //  Search_Criteria();
                                                // ViewState["Search_From_TextChange"] = true;
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnMMConfigurationCM);
                                            }
                                            else
                                            {
                                                Clear_Page_Control();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCompanycode);
                                            }

                                            Set_Link_For_Company();
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPackslipSignatureAuthorityCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPackslipSignatureAuthorityID);
                                            varControlArrayList.Add(txtPackslipSignatureAuthorityCode);
                                            varControlArrayList.Add(txtPackslipSignatureAuthority);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //Set_Focus_To_Next_Control(txtDirectorOfSalesCode);
                                            if (txtPackslipSignatureAuthorityCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPackslipSignatureAuthorityCode);
                                            }
                                            else if (txtWeightUOMCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeightUOMCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemRelatedRemark);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                    {
                                        if (varSearchComponent[2].ToString() == txtSaleOrganizationCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSaleOrganizationID);
                                            varControlArrayList.Add(txtSaleOrganizationCode);
                                            varControlArrayList.Add(txtSaleOrganization);
                                            varControlArrayList.Add(hdfDistributionChannel);
                                            varControlArrayList.Add(txtDistributionChannelCode);
                                            varControlArrayList.Add(txtDistributionChannel);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtSaleOrganizationCode);
                                            //if (hdfSaleOrganizationID.Value != "")
                                            //{
                                            //    if (hdfDistributionChannel.Value != "")
                                            //    {
                                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultWholeSalePriceListCode);
                                            //    }
                                            //    else
                                            //    {
                                            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);

                                            //    }
                                            //}
                                            //else
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSaleOrganizationCode);
                                            //}
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_UPhase:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPhaseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPhaseID);
                                            varControlArrayList.Add(txtPhaseCode);
                                            varControlArrayList.Add(txtPhase);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfPhaseID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPhaseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAlertInformation);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtCMPhaseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCMPhaseID);
                                            varControlArrayList.Add(txtCMPhaseCode);
                                            varControlArrayList.Add(txtCMPhase);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCMPhaseID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCMPhaseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerPhaseCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtCustomerPhaseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerPhaseID);
                                            varControlArrayList.Add(txtCustomerPhaseCode);
                                            varControlArrayList.Add(txtCustomerPhase);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfCustomerPhaseID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerPhaseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierPhaseCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtEmployeePhaseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeePhaseID);
                                            varControlArrayList.Add(txtEmployeePhaseCode);
                                            varControlArrayList.Add(txtEmployeePhase);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfEmployeePhaseID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeePhaseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDeductionRate);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtSupplierPhaseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfSupplierPhaseID);
                                            varControlArrayList.Add(txtSupplierPhaseCode);
                                            varControlArrayList.Add(txtSupplierPhase);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfSupplierPhaseID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSupplierPhaseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCollectiondays);
                                            }
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDistributionChannelCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDistributionChannel);
                                            varControlArrayList.Add(txtDistributionChannelCode);
                                            varControlArrayList.Add(txtDistributionChannel);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control(txtDistributionChannelCode);
                                            //if (hdfDistributionChannel.Value != "")
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultWholeSalePriceListCode);
                                            //}
                                            //else
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDistributionChannelCode);

                                            //}
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_Muom:
                                    {
                                       if (varSearchComponent[2].ToString() == txtWeightUOMCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWeightUOMID);
                                            varControlArrayList.Add(txtWeightUOMCode);
                                            varControlArrayList.Add(txtWeightUOM);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (txtWeightUOMCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWeightUOMCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype:
                                    {
                                        if (varSearchComponent_Grid[2] == grdAlertInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdIdentification_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdAlertInformation_IdentificationUserDefineTypeCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineTypeCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineType].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineTypeID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAlertInformation_AlertDays].Controls[0] as RadNumericTextBox));
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineTypeCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAlertInformation_IdentificationUserDefineType].Controls[0] as TextBox));
                                                    }
                                                }

                                                hdfSearchComponent.Value = "";
                                            }
                                            Session["grdIdentification_Row"] = null;
                                        }
                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                    {

                                        if (varSearchComponent[2].ToString() == txtGroupTCD_OU.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGroupTCD_OUID);
                                            varControlArrayList.Add(txtGroupTCD_OU);
                                            varControlArrayList.Add(txtGroupTCD_OUDescription);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);         
                                            //if (hdfGroupTCD_OUID.Value != "")
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_OU);
                                            //}
                                            //else
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_OU);

                                            //}
                                            Set_Focus_To_Next_Control_OU(txtGroupTCD_OU);
                                        }

                                        if (varSearchComponent[2].ToString() == txtGroupTCD_WH.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGroupTCD_WHID);
                                            varControlArrayList.Add(txtGroupTCD_WH);
                                            varControlArrayList.Add(txtGroupTCD_WHDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //if (hdfGroupTCD_WHID.Value != "")
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_WH);
                                            //}
                                            //else
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_WH);

                                            //}
                                            Set_Focus_To_Next_Control_WH(txtGroupTCD_WH);
                                        }

                                        if (varSearchComponent[2].ToString() == txtCreditSaleGroupTCD_OU.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCreditSaleGroupTCD_OUID);
                                            varControlArrayList.Add(txtCreditSaleGroupTCD_OU);
                                            varControlArrayList.Add(txtCreditSaleGroupTCD_OUDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control_OU(txtCreditSaleGroupTCD_OU);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSalesTypeInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalesTypeInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSalesTypeInformation_SalesTypeCode)
                                                {
                                                    varControlArrayList.Add(grdSalesTypeInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_SalesTypeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdSalesTypeInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_SalesTypeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdSalesTypeInformation.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_SalesType].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["grdSalesTypeInformation_Row"] = null;
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdSalesTypeInformation_Row"] = null;

                                            }

                                            if (varSearchComponent_Grid[2] == grdSalesTypeInformation_WH.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalesTypeInformation_WH_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSalesTypeInformation_WH_SalesTypeCode)
                                                {
                                                    varControlArrayList.Add(grdSalesTypeInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_WH_SalesTypeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdSalesTypeInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_WH_SalesTypeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdSalesTypeInformation_WH.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdSalesTypeInformation_WH_SalesType].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["grdSalesTypeInformation_WH_Row"] = null;
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdSalesTypeInformation_WH_Row"] = null;

                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch:
                                    {

                                        if (varSearchComponent[2].ToString() == txtPricelist_OU.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPricelist_OU);
                                            varControlArrayList.Add(txtPricelist_OU);
                                            varControlArrayList.Add(txtPricelist_OUDesc);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //if (hdfPricelist_OU.Value != "")
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            //}
                                            //else
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_OU);
                                            //}
                                            Set_Focus_To_Next_Control_OU(txtPricelist_OU);
                                        }
                                        if (varSearchComponent[2].ToString() == txtPricelist_WH.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPricelist_WH);
                                            varControlArrayList.Add(txtPricelist_WH);
                                            varControlArrayList.Add(txtPricelist_WHDesc);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            //if (hdfPricelist_WH.Value != "")
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            //}
                                            //else
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPricelist_WH);
                                            //}

                                            Set_Focus_To_Next_Control_WH(txtPricelist_WH);
                                        }
                                        if (varSearchComponent[2].ToString() == txtCreditSalePricelist_OU.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCreditSalePricelist_OU);
                                            varControlArrayList.Add(txtCreditSalePricelist_OU);
                                            varControlArrayList.Add(txtCreditSalePricelist_OUDesc);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            Set_Focus_To_Next_Control_OU(txtCreditSalePricelist_OU);
                                        }

                                        if (varSearchComponent[2].ToString() == txtDefaultWholeSalePriceListCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDefaultWholeSalePriceListID);
                                            varControlArrayList.Add(txtDefaultWholeSalePriceListCode);
                                            varControlArrayList.Add(txtDefaultWholeSalePriceList);
    
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            //if (hdfDefaultWholeSalePriceListID.Value != "")
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultRetailPriceListCode);
                                            //}
                                            //else
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultWholeSalePriceListCode);

                                            //}
                                            Set_Focus_To_Next_Control(txtDefaultWholeSalePriceListCode);
                                        }
                                        if (varSearchComponent[2].ToString() == txtDefaultRetailPriceListCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDefaultRetailPriceListID);
                                            varControlArrayList.Add(txtDefaultRetailPriceListCode);
                                            varControlArrayList.Add(txtDefaultRetailPriceList);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            //if (hdfDefaultRetailPriceListID.Value != "")
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            //}
                                            //else
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultRetailPriceListCode);

                                            //}
                                            Set_Focus_To_Next_Control(txtDefaultRetailPriceListCode);
                                        }

                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MBankDetails:
                                    {
                                        if (varSearchComponent[2] == txtBankcashcode.ID)
                                        {
                                            if (varSearchComponent[2].ToString() == txtBankcashcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfBankID);
                                                varControlArrayList.Add(txtBankcashcode);
                                                varControlArrayList.Add(txtBankcash);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                //if (hdfBankID.Value == "")
                                                //{
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankcashcode);
                                                //}
                                                //else
                                                //{
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_OU);
                                                //}
                                                Set_Focus_To_Next_Control_OU(txtBankcashcode);
                                            }
                                        }
                                        else if (varSearchComponent[2] == txtWHBankcashcode.ID)
                                        {
                                            if (varSearchComponent[2].ToString() == txtWHBankcashcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfWHBankID);
                                                varControlArrayList.Add(txtWHBankcashcode);
                                                varControlArrayList.Add(txtWHBankcash);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                //if (hdfWHBankID.Value == "")
                                                //{
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWHBankcashcode);
                                                //}
                                                //else
                                                //{
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGroupTCD_WH);
                                                //}
                                                Set_Focus_To_Next_Control_WH(txtWHBankcashcode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtWarehousecode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseID);
                                            varControlArrayList.Add(txtWarehousecode);
                                            varControlArrayList.Add(txtWarehouse);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfWarehouseID.Value != "")
                                            {
                                                Search_Criteria_WH();
                                                Set_Grid_Value_From_DataSet_WH_SSC_SaleType(Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value));
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnMMConfigurationWH);
                                            }
                                            else
                                            {
                                                Set_Grid_Value_From_DataSet_WH_SSC_SaleType(0);
                                                hdfWarehouseID.Value = "";
                                                txtWarehousecode.Text = "";
                                                txtWarehouse.Text = "";
                                                txtWHBankcashcode.Text = "";
                                                txtWHBankcash.Text = "";
                                                hdfWHCashID.Value = "";
                                                hdfWHBankID.Value = "";

                                                cmbWHReceipttype.Items.Clear();
                                                cmbWHReceiptmode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                                hdfGroupTCD_WHID.Value = "";
                                                txtGroupTCD_WH.Text = "";
                                                txtGroupTCD_WHDescription.Text = "";
                                                hdfPricelist_WH.Value = "";
                                                txtPricelist_WH.Text = "";
                                                txtPricelist_WHDesc.Text = "";
                                                chkIsFixed_WH.Checked = false;
                                                chkAllowZeroValueSale_WH.Checked = false;
                                                chkAllowZeroValuePurchase_WH.Checked = false;

                                                hdfWHPurchaseAuthorizationGroupID.Value = "";
                                                txtWHPurchaseAuthorizationGroupCode.Text = "";
                                                txtWHPurchaseAuthorizationGroupDescription.Text = "";

                                                hdfWHSaleAuthorizationGroupID.Value = "";
                                                txtWHSaleAuthorizationGroupCode.Text = "";
                                                txtWHSaleAuthorizationGroupDescription.Text = "";

                                                Set_AuthorizationGroup_For_WH_Sale();
                                                Set_AuthorizationGroup_For_WH_Purchase();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehousecode);
                                            }

                                            Set_Link_For_Warehouse();
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MCashDetail:
                                    {
                                        if (varSearchComponent[2] == txtBankcashcode.ID)
                                        {
                                            if (varSearchComponent[2].ToString() == txtBankcashcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCashID);
                                                varControlArrayList.Add(txtBankcashcode);
                                                varControlArrayList.Add(txtBankcash);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                Set_Focus_To_Next_Control_OU(txtBankcashcode);
                                                //if (hdfCashID.Value == "")
                                                //{
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBankcashcode);
                                                //}
                                                //else
                                                //{
                                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                                //}

                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtWHBankcashcode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWHCashID);
                                            varControlArrayList.Add(txtWHBankcashcode);
                                            varControlArrayList.Add(txtWHBankcash);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            hdfSearchComponent.Value = "";

                                            //if (hdfWHCashID.Value == "")
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWHBankcashcode);
                                            //}
                                            //else
                                            //{
                                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            //}
                                            Set_Focus_To_Next_Control_WH(txtWHBankcashcode);
                                        }

                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationunitcode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationunitcode);
                                            varControlArrayList.Add(txtOrganizationunit);

                                            //   ViewState["CompanyID"] = hdfCompanyID.Value;
                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);


                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                Search_Criteria_OU();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnMMConfigurationOU);
                                            }
                                            else
                                            {
                                                hdfOrganizationUnitID.Value = "";
                                                txtOrganizationunitcode.Text = "";
                                                txtOrganizationunit.Text = "";
                                                txtBankcashcode.Text = "";
                                                txtBankcash.Text = "";
                                                hdfCashID.Value = "";
                                                hdfBankID.Value = "";
                                                cmbReceipttype.Items.Clear();
                                                cmbReceiptmode.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                                                hdfGroupTCD_OUID.Value = "";
                                                txtGroupTCD_OU.Text = "";
                                                txtGroupTCD_OUDescription.Text = "";
                                                hdfPricelist_OU.Value = "";
                                                txtPricelist_OU.Text = "";
                                                txtPricelist_OUDesc.Text = "";
                                                chkIsFixed_OU.Checked = false;
                                                hdfCreditSaleGroupTCD_OUID.Value = "";
                                                txtCreditSaleGroupTCD_OU.Text = "";
                                                txtCreditSaleGroupTCD_OUDescription.Text = "";
                                                hdfCreditSalePricelist_OU.Value = "";
                                                txtCreditSalePricelist_OU.Text = "";
                                                txtCreditSalePricelist_OUDesc.Text = "";
                                                Set_Grid_Value_From_DataSet_OU_SSC_SaleType(0);
                                                chkAllowZeroValueSale.Checked = false;
                                                chkAllowZeroValuePurchase.Checked = false;

                                                hdfOUPurchaseAuthorizationGroupID.Value = "";
                                                txtOUPurchaseAuthorizationGroupCode.Text = "";
                                                txtOUPurchaseAuthorizationGroupDescription.Text = "";

                                                hdfOUSaleAuthorizationGroupID.Value = "";
                                                txtOUSaleAuthorizationGroupCode.Text = "";
                                                txtOUSaleAuthorizationGroupDescription.Text = "";
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationunitcode);
                                            }

                                            Set_Link_For_OrganizationUnit();
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOUPurchaseAuthorizationGroupCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfOUPurchaseAuthorizationGroupID);
                                            varControlArrayList.Add(txtOUPurchaseAuthorizationGroupCode);
                                            varControlArrayList.Add(txtOUPurchaseAuthorizationGroupDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOUPurchaseAuthorizationGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValueSale);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUPurchaseAuthorizationGroupCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtOUSaleAuthorizationGroupCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfOUSaleAuthorizationGroupID);
                                            varControlArrayList.Add(txtOUSaleAuthorizationGroupCode);
                                            varControlArrayList.Add(txtOUSaleAuthorizationGroupDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOUSaleAuthorizationGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptmode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOUSaleAuthorizationGroupCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtWHPurchaseAuthorizationGroupCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfWHPurchaseAuthorizationGroupID);
                                            varControlArrayList.Add(txtWHPurchaseAuthorizationGroupCode);
                                            varControlArrayList.Add(txtWHPurchaseAuthorizationGroupDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfWHPurchaseAuthorizationGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkAllowZeroValueSale_WH);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWHPurchaseAuthorizationGroupCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtWHSaleAuthorizationGroupCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfWHSaleAuthorizationGroupID);
                                            varControlArrayList.Add(txtWHSaleAuthorizationGroupCode);
                                            varControlArrayList.Add(txtWHSaleAuthorizationGroupDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfWHSaleAuthorizationGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbWHReceiptmode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWHSaleAuthorizationGroupCode);
                                            }
                                        }





                                        else if (varSearchComponent[2].ToString() == txtPositiveStockAdjustmentUnitAuthorizationGroupCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfPositiveStockAdjustmentUnitAuthorizationGroupID);
                                            varControlArrayList.Add(txtPositiveStockAdjustmentUnitAuthorizationGroupCode);
                                            varControlArrayList.Add(txtPositiveStockAdjustmentUnitAuthorizationGroupDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfPositiveStockAdjustmentUnitAuthorizationGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptmode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositiveStockAdjustmentUnitAuthorizationGroupCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtNegativeStockAdjustmentUnitAuthorizationGroupCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfNegativeStockAdjustmentUnitAuthorizationGroupID);
                                            varControlArrayList.Add(txtNegativeStockAdjustmentUnitAuthorizationGroupCode);
                                            varControlArrayList.Add(txtNegativeStockAdjustmentUnitAuthorizationGroupDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfNegativeStockAdjustmentUnitAuthorizationGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptmode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNegativeStockAdjustmentUnitAuthorizationGroupCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtPositiveStockAdjustmentValueAuthorizationGroupCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfPositiveStockAdjustmentValueAuthorizationGroupID);
                                            varControlArrayList.Add(txtPositiveStockAdjustmentValueAuthorizationGroupCode);
                                            varControlArrayList.Add(txtPositiveStockAdjustmentValueAuthorizationGroupDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfPositiveStockAdjustmentValueAuthorizationGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptmode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositiveStockAdjustmentValueAuthorizationGroupCode);
                                            }
                                        }
                                        else if (varSearchComponent[2].ToString() == txtNegativeStockAdjustmentValueAuthorizationGroupCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfNegativeStockAdjustmentValueAuthorizationGroupID);
                                            varControlArrayList.Add(txtNegativeStockAdjustmentValueAuthorizationGroupCode);
                                            varControlArrayList.Add(txtNegativeStockAdjustmentValueAuthorizationGroupDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfNegativeStockAdjustmentValueAuthorizationGroupID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReceiptmode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNegativeStockAdjustmentValueAuthorizationGroupCode);
                                            }
                                        }


                                    }
                                    break;


                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAttributeValidrange:
                                    {
                                        if (varSearchComponent[2].ToString() == txtTelephoneResCode.ID.ToString())
                                        {

                                            varControlArrayList.Add(hdfTelephoneResID);
                                            varControlArrayList.Add(txtTelephoneResCode);
                                            varControlArrayList.Add(txtTelephoneRes);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtTelephoneResCode);
                                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTelephoneOffCode);
                                        }
                                        else if (varSearchComponent[2].ToString() == txtTelephoneOffCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfTelephoneOffID);
                                            varControlArrayList.Add(txtTelephoneOffCode);
                                            varControlArrayList.Add(txtTelephoneOff);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtTelephoneOffCode);
                                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTelephoneResCode);

                                        }
                                        else if (varSearchComponent[2].ToString() == txtFaxCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfFaxID);
                                            varControlArrayList.Add(txtFaxCode);
                                            varControlArrayList.Add(txtFax);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            Set_Focus_To_Next_Control(txtFaxCode);
                                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtTelephoneResCode);

                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_System_Configuration:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdPhaseinfo.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCompany_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdPhaseInformation_CompanyCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPhaseInformation_Fromphase].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPhaseInformation_Tophase].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPhaseInformation_CreatedBy].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPhaseInformation_CreationDate].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPhaseInformation_ModifyBy].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPhaseInformation_ModificationDate].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_4, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                }
                                            }
                                            Session["grdCompany_Row"] = null;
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
    }

}




