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
using System.Collections;
using System.Threading;
using AjaxControlToolkit;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_MSaleType : System.Web.UI.Page
    {
        //*** Replace SD_MSalesType With the your table name
        //*** Replace WS_SalesDistribution With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD_MSalesType = 0;
        const byte pconstDataSet_Table_SD_MSalesTypeDetail = 0;
        //*** Changes required if module is different
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        BL_Common.Login_Information objLogin_Information;
        int pvarDataSet_RowCounter;

        const string pconst_grdSaleTypeInformation_Edit = "Edit";
        const string pconst_grdSaleTypeInformation_Delete = "Delete";
        const string pconst_grdSaleTypeInformation_SalesTypeDetailID = "SalesTypeDetailID";
        const string pconst_grdSaleTypeInformation_SalesTypeID = "SalesTypeID";
        const string pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponentID = "SalesCategorySoftwareSubComponentID#";
        const string pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponent = "SalesCategorySoftwareSubComponent";
        const string pconst_grdSaleTypeInformation_CostAsBenchMark = "CostAsBenchMark";
        const string pconst_grdSaleTypeInformation_PriceListAsBenchMark = "PriceListAsBenchMark";
        const string pconst_grdSaleTypeInformation_ParentPriceListID = "ParentPriceListID#";
        const string pconst_grdSaleTypeInformation_ParentPriceListID_Not_compulsory = "ParentPriceListID";
        const string pconst_grdSaleTypeInformation_ParentPriceListCode = "ParentPriceListCode@";
        const string pconst_grdSaleTypeInformation_ParentPriceList = "ParentPriceList";
        const string pconst_grdSaleTypeInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdSaleTypeInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdSaleTypeInformation_AuthorizationGroupID = "AuthorizationGroupID";
        const string pconst_grdSaleTypeInformation_AuthorizationGroupCode = "AuthorizationGroupCode";
        const string pconst_grdSaleTypeInformation_AuthorizationGroup = "AuthorizationGroup$$";
        const string pconst_grdSaleTypeInformation_CompanyID = "CompanyID#";
        const string pconst_grdSaleTypeInformation_CompanyCode = "CompanyCode@";
        const string pconst_grdSaleTypeInformation_Company = "Company$$";
        const string pconst_grdSaleTypeInformation_OrganizationUnitID = "OrganizationUnitID";
        //const string pconst_grdSaleTypeInformation_OrganizationUnitIDComp = "OrganizationUnitID#";
        const string pconst_grdSaleTypeInformation_OrganizationUnitCode = "OrganizationUnitCode@";
        const string pconst_grdSaleTypeInformation_OrganizationUnit = "OrganizationUnit$$";
        const string pconst_grdSaleTypeInformation_WarehouseID = "WarehouseID";
        ////const string pconst_grdSaleTypeInformation_WarehouseIDComp = "WarehouseID#";
        //const string pconst_grdSaleTypeInformation_WarehouseCode = "WarehouseCode@";
        //const string pconst_grdSaleTypeInformation_Warehouse = "Warehouse$$";
        const string pconst_grdSaleTypeInformation_Remark = "Remark";
        const string pconst_grdSaleTypeInformation_Remark1 = "Remark1";
        const string pconst_grdSaleTypeInformation_Language = "Language";
        const string pconst_grdSaleTypeInformation_Createdby = "Createdby";
        const string pconst_grdSaleTypeInformation_CreationDate = "CreationDate";
        const string pconst_grdSaleTypeInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSaleTypeInformation_ModificationDate = "ModificationDate";

        const string pconst_grdSaleTypeInformation_EffectiveFrom_TextBoxID = "txtEffectiveFrom";
        const string pconst_grdSaleTypeInformation_EffectiveFrom_CalenderID = "calEffectiveFrom";

        const string pconst_grdSaleTypeInformation_EffectiveTo_TextBoxID = "txtEffectiveTo";
        const string pconst_grdSaleTypeInformation_EffectiveTo_CalenderID = "calEffectiveTo";

        const int pconst_grdSaleTypeInformation_ColIndex_Edit = 0;
        const int pconst_grdSaleTypeInformation_ColIndex_Delete = 1;
        const int pconst_grdSaleTypeInformation_ColIndex_SalesTypeDetailID = 2;
        const int pconst_grdSaleTypeInformation_ColIndex_SalesTypeID = 3;
        const int pconst_grdSaleTypeInformation_ColIndex_SalesCategorySoftwareSubComponentID = 4;
        const int pconst_grdSaleTypeInformation_ColIndex_SalesCategorySoftwareSubComponent = 5;
        const int pconst_grdSaleTypeInformation_ColIndex_CostAsBenchMark = 6;
        const int pconst_grdSaleTypeInformation_ColIndex_PriceListAsBenchMark = 7;
        const int pconst_grdSaleTypeInformation_ColIndex_ParentPriceListID = 8;
        const int pconst_grdSaleTypeInformation_ColIndex_ParentPriceListCode = 9;
        const int pconst_grdSaleTypeInformation_ColIndex_ParentPriceList = 10;
        const int pconst_grdSaleTypeInformation_ColIndex_EffectiveFrom = 11;
        const int pconst_grdSaleTypeInformation_ColIndex_EffectiveTo = 12;
        const int pconst_grdSaleTypeInformation_ColIndex_AuthorizationGroupID = 13;
        const int pconst_grdSaleTypeInformation_ColIndex_AuthorizationGroupCode = 14;
        const int pconst_grdSaleTypeInformation_ColIndex_AuthorizationGroup = 15;
        const int pconst_grdSaleTypeInformation_ColIndex_CompanyID = 16;
        const int pconst_grdSaleTypeInformation_ColIndex_CompanyCode = 17;
        const int pconst_grdSaleTypeInformation_ColIndex_Company = 18;
        const int pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID = 19;
        const int pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitCode = 20;
        const int pconst_grdSaleTypeInformation_ColIndex_OrganizationUnit = 21;
        const int pconst_grdSaleTypeInformation_ColIndex_WarehouseID = 22;
        //       const int pconst_grdSaleTypeInformation_ColIndex_WarehouseCode = 23;
        //   const int pconst_grdSaleTypeInformation_ColIndex_Warehouse = 24;
        const int pconst_grdSaleTypeInformation_ColIndex_Remark = 23;
        const int pconst_grdSaleTypeInformation_ColIndex_Remark1 = 24;
        const int pconst_grdSaleTypeInformation_ColIndex_Language = 25;
        const int pconst_grdSaleTypeInformation_ColIndex_Createdby = 26;
        const int pconst_grdSaleTypeInformation_ColIndex_CreationDate = 27;
        const int pconst_grdSaleTypeInformation_ColIndex_ModifyBy = 28;
        const int pconst_grdSaleTypeInformation_ColIndex_ModificationDate = 29;

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["SD_MSalesType_DataSet"] == null ? null : (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
                //BL_Common.Form_Common_Method.Set_Navigate_Button((ViewState["SD_MSalesType_DataSet"] == null ? null : (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton_Top);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);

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
            try
            {
                pvarDataSet_RowCounter = (int)(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["SalesTypeID"] = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["SalesTypeID"].ToString();
                txtCode.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                hdfDefaultPriceListID.Value = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["ParentPriceListID"].ToString();
                txtDefaultPriceListCode.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["ParentPriceListCode"].ToString();
                txtDefaultPriceListDescription.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["ParentPriceList"].ToString();
                //hdfAuthorizationGroupID.Value = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["AuthorizationGroupID"].ToString();
                //txtAuthorizationGroupCode.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["AuthorizationGroupCode"].ToString();
                //txtAuthorizationGroupDescription.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["AuthorizationGroup"].ToString();
                //*** Screen wise changes

                lblCreatedBy.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                ViewState["Set_Edit_Delete_Column"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["SalesTypeID"]), false);
                Session[BL_Common.Common.Const_Languagewise_Data_Session] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType) + Convert.ToByte(BL_Common.Common.Enum_SituationID.None)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType)] = null;

                txtRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (pvarDataSet_RowCounter + 1).ToString());
                lblRecord.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows.Count.ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                //txtRecord_Top.Text = (pvarDataSet_RowCounter + 1).ToString();
                //lblRecord_Top.Text = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtDefaultPriceListCode, txtDefaultPriceListCode.ID, imgbtnDefaultPriceListCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, txtDefaultPriceListCode, txtDefaultPriceListCode.ID, imgbtnDefaultPriceListCode.ID, "", 0, "");


            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtAuthorizationGroupCode, txtAuthorizationGroupCode.ID, imgbtnAuthorizationGroupCode.ID, "", 0, "");
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProductStructure, txtProductStructureCode, txtProductStructureCode.ID, imgbtnPSCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Material_Management, BL_Common.Common.Enum_SoftwareSubComponent.SD_MItem, txtItemCode, txtItemCode.ID, imgbtnItemCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Userdefinetype, txtReasonTypeCode, txtReasonTypeCode.ID, imgbtnReasonType.ID, "", 0, "");
        }
        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (ViewState["SD_MSalesType_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["ParentPriceListID"] = Convert.ToInt32(hdfDefaultPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultPriceListID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["ParentPriceListCode"] = txtDefaultPriceListCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["ParentPriceList"] = txtDefaultPriceListDescription.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["AuthorizationGroupID"] = Convert.ToInt32(hdfAuthorizationGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAuthorizationGroupID.Value);
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["AuthorizationGroupCode"] = txtAuthorizationGroupCode.Text.Trim();
                //Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["AuthorizationGroup"] = txtAuthorizationGroupDescription.Text.Trim();




                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["SD_MSalesType_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                ViewState["SalesTypeID"] = 0;
                ViewState["LanguageID"] = 0;
                txtCode.Text = "";
                txtDescription.Text = "";
                hdfDefaultPriceListID.Value = "";
                txtDefaultPriceListCode.Text = "";
                txtDefaultPriceListDescription.Text = "";
                //hdfAuthorizationGroupID.Value = "";
                //txtAuthorizationGroupCode.Text = "";
                //txtAuthorizationGroupDescription.Text = "";
                //*** Screen wise changes

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";
                //lblRecord_Top.Text = "";
                //txtRecord_Top.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["Set_Edit_Delete_Column"] = true;

                Session["SD_MSalesType_DataAdapter"] = null;
                ViewState["SD_MSalesType_DataSet"] = null;
                hdfSoftwareSubComponentID.Value = "";
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                BL_Common.Grid_Common_Function.Clear_Grid(grdSaleTypeInformation);
                Set_Grid_Value_From_DataSet((int)ViewState["SalesTypeID"], true);

                Session[BL_Common.Common.Const_Languagewise_Data_Session] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType)] = null;
                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType) + Convert.ToByte(BL_Common.Common.Enum_SituationID.None)] = null;


                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSalesTypeID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdSaleTypeInformation);
                if (varFromClearScreen == true)
                {

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSaleTypeInformation);

                    ViewState["SD_MSaleType_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["SD_MSaleType_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_MSaleType_Search_Detail_Information(0, varSalesTypeID);



                    ViewState["SD_MSaleType_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["SD_MSaleType_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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


        #region Set_Grid_Value_From_DataSet
        //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varSalesTypeID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varSalesTypeID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSaleTypeInformation.DataSource = (DataSet)ViewState["SD_MSaleType_Detail"];
                    grdSaleTypeInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion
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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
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
                varMoveToRecordCounter = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, txtRecord.Text)) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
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


        protected void btnCancel_Click(object sender, EventArgs e)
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

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                //rqfvDefaultPriceListCode.ErrorMessage = (ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }


        #endregion


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid_Value_From_DataSet_FirstTime()
        {
            DataSet SQL_My_DataSet;
            try
            {
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSaleTypeInformation);
                ViewState["SD_MSaleType_Detail"] = SQL_My_DataSet;
                grdSaleTypeInformation.DataSource = (DataSet)ViewState["SD_MSaleType_Detail"];

                grdSaleTypeInformation.DataBind();
            }
            catch 
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_My_DataSet = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #region Set_Default_Value_In_Controls
        protected void Set_Default_Value_In_Controls()
        {
            //BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //if (objLogin_Information.RoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            //{
            //    txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
            //    txtOrganizationUnitDescription.Text = objLogin_Information.LoginOrganizationUnit;
            //    hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
            //    hdfOUCalendarStartingDate.Value = objLogin_Information.LoginOUCalenderStartingDate.ToString();

            //    txtOrganizationUnitCode.ReadOnly = true;
            //    imgbtnOrganizationUnitCode.Enabled = false;

            //    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingSystem, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_ParentNumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.MM_MSaleType, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), 0, 0, 0, true, true);
            //    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            //    {
            //        Set_Numbering_System_ViewState();
            //        txtNumberingSystem.Text = (cmbNumberingSystem.Items[cmbNumberingSystem.SelectedIndex].FindControl("lblDescription") as Label).Text;
            //    }
            //    else
            //    {
            //        txtNumberingSystem.Text = "";
            //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbNumberingSystem);
            //    }

            //}
            //else
            {
                txtCode.Text = "";
                txtDescription.Text = "";
                hdfSalesTypeID.Value = "";
                hdfDefaultPriceListID.Value = "";
                //hdfAuthorizationGroupID.Value = ""; ;
                imgbtnCode.Enabled = true;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }
        #endregion

        #region Set_MultiLanguage_Attribute

        //protected void Set_MultiLanguage_Attribute()
        //{

        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType) + ",'" + ViewState["SalesTypeID"].ToString() + "',0,0,true,0)");
        //    //btnLanguage_Top.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSaleType) + ",'" + ViewState["ItemRequestID"].ToString() + "','" + ViewState["ModuleReferenceID"] + "',0,true,0)");
        //}

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType) + ",'" + ViewState["SalesTypeID"].ToString() + "',0,0,true,0)", true);
        }

        #endregion



        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();


            try
            {
                DataSet Sql_MyDataSet = (ViewState["SD_MSaleType_Detail"] as DataSet);
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSaleTypeInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["SD_MSaleType_Detail"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesTypeDetail], pconst_grdSaleTypeInformation_EffectiveFrom, pconst_grdSaleTypeInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleTypeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    if (
                        (Convert.ToInt32((Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_OrganizationUnitID]).ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_OrganizationUnitID]))) == 0
                        && (Convert.ToInt32((Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_WarehouseID]).ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_WarehouseID]))) == 0
                        )
                    {
                        ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, i, pconst_grdSaleTypeInformation_OrganizationUnitCode, true);
                        }
                        else
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, i, pconst_grdSaleTypeInformation_OrganizationUnit, true);
                        }
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdSaleTypeInformation, (ViewState["SD_MSaleType_Detail"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesTypeDetail], pconst_grdSaleTypeInformation_ColIndex_EffectiveFrom, pconst_grdSaleTypeInformation_EffectiveFrom, pconst_grdSaleTypeInformation_ColIndex_EffectiveTo, pconst_grdSaleTypeInformation_EffectiveTo, pconst_grdSaleTypeInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSaleTypeInformation_ColIndex_SalesCategorySoftwareSubComponentID, pconst_grdSaleTypeInformation_ColIndex_CompanyID, pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID, pconst_grdSaleTypeInformation_ColIndex_WarehouseID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleTypeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdSaleTypeInformation, (ViewState["SD_MSaleType_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdSaleTypeInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSaleTypeInformation_ColIndex_SalesCategorySoftwareSubComponentID, pconst_grdSaleTypeInformation_ColIndex_CostAsBenchMark, pconst_grdSaleTypeInformation_ColIndex_PriceListAsBenchMark, pconst_grdSaleTypeInformation_ColIndex_ParentPriceListID, pconst_grdSaleTypeInformation_ColIndex_EffectiveFrom, pconst_grdSaleTypeInformation_ColIndex_CompanyID, pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID, pconst_grdSaleTypeInformation_ColIndex_WarehouseID, pconst_grdSaleTypeInformation_ColIndex_CostAsBenchMark, pconst_grdSaleTypeInformation_ColIndex_PriceListAsBenchMark) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleTypeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (objWS_SalesDistribution.SD_MSaleType_SavingValidations(Convert.ToInt32(hdfDefaultPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultPriceListID.Value), 0) == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultPriceListCode);
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_Delete]) == false)
                    {
                        if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_CostAsBenchMark]) == false && Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_PriceListAsBenchMark]) == false)
                        {
                            ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, i, pconst_grdSaleTypeInformation_CostAsBenchMark, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                        else if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_CostAsBenchMark]) == true && Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_PriceListAsBenchMark]) == true)
                        {
                            ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, i, pconst_grdSaleTypeInformation_CostAsBenchMark, true);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_Delete]) == false)
                    {
                        if (objWS_SalesDistribution.SD_MSaleType_SavingValidations(Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdSaleTypeInformation_ParentPriceListID.Remove(pconst_grdSaleTypeInformation_ParentPriceListID.IndexOf("#"))]), 0) == true)
                        {
                            if (objLogin_Information.MultiLanguageSupported == true)
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, i, pconst_grdSaleTypeInformation_ParentPriceListCode, true);
                            }
                            else
                            {
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, i, pconst_grdSaleTypeInformation_ParentPriceList, true);

                            }

                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Price_List]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                        }


                    }
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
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
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType)] as DataSet);
            if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType), Convert.ToInt32(ViewState["SalesTypeID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType)] = SQL_MyDataSet_MultiLanguage_Information;

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion


        protected void Page_Load(object sender, EventArgs e)
        {
            //BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_MSaleType_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmSaleType, 3050, 2, "Ar", "Metacube", "Common_i18N");

                    BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmSaleType);
                    Set_Validator_Error_Message();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SalesTypeID"] = 0;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Set_Default_Value_In_Controls();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Grid_Value_From_DataSet_FirstTime();
                    Set_Operation_Button();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSaleTypeInformation, null);

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }



                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        {
                            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_Language].Visible = true;
                            //grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListCode].Visible = true;
                            //grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceList].HeaderStyle.Font.Italic = true;
                            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_Remark1].Visible = false;
                            //grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceList].Visible = true;

                        }
                        else
                        {
                            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_Language].Visible = false;
                            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_Remark1].Visible = true;
                        }
                    }
                    else
                    {
                        grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_Language].Visible = false;
                        grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_Remark1].Visible = false;
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    string varSalesTypeCode;
                    int varError_Number = 0;

                    try
                    {
                        if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {

                            //$$$ If Screen is in edit mode then update record
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                DataSet Sql_MyDataSet = new DataSet();
                                Sql_MyDataSet = (DataSet)ViewState["SD_MSalesType_DataSet"];

                                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                                //*** Screen wise changes for parameters
                                varError_Number = objWS_SalesDistribution.SD_MSaleType_Update(
                                    (int)Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[pvarDataSet_RowCounter]["SalesTypeID"],
                                    txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(hdfDefaultPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultPriceListID.Value),
                                    (bool)ViewState["AutomaticNumberingSystem"],
                                    ViewState["SD_MSaleType_Detail"] as DataSet,
                                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType)] as DataSet).Copy()),
                                     ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType) + Convert.ToByte(BL_Common.Common.Enum_SituationID.None)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType) + Convert.ToByte(BL_Common.Common.Enum_SituationID.None)] as DataSet).Copy()));

                                Sql_MyDataSet = null;

                                //$$$ If update into database is sucessful
                                if (varError_Number == 0)
                                {
                                    //$$$ If insert into dataset is sucessful
                                    if (Update_Into_DataSet())
                                    {
                                        Set_Control_Value_From_DataSet();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                    }
                                    //$$$ If update into dataset is not sucessful
                                    else
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
                                }
                            }
                            //$$$ If Screen is in insert mode then inseert record
                            else
                            {
                                //*** Screen wise changes for parameters
                                varError_Number = objWS_SalesDistribution.SD_MSaleType_Insert(
                                    txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(hdfDefaultPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultPriceListID.Value),
                                    (bool)ViewState["AutomaticNumberingSystem"],
                                    ViewState["SD_MSaleType_Detail"] as DataSet,
                                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType)] as DataSet).Copy()),
                                    ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType) + Convert.ToByte(BL_Common.Common.Enum_SituationID.None)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType) + Convert.ToByte(BL_Common.Common.Enum_SituationID.None)] as DataSet).Copy()),
                                    out varSalesTypeCode);

                                //$$$ If insert into database is sucessful
                                if (varError_Number == 0)
                                {
                                    Clear_Page_Control();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varSalesTypeCode;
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
                        objWS_SalesDistribution = null;

                    }
                }
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_SalesDistribution.SD_MSaleType_Search(txtCode.Text.Trim(), "", 0, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_SalesDistribution.SD_MSaleType_Search(
                        txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(hdfDefaultPriceListID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultPriceListID.Value), out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["SD_MSalesType_DataSet"] = Sql_MyDataSet;
                    Session["SD_MSalesType_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesTypeDetail].Rows.Count.ToString()) + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
                objWS_SalesDistribution = null;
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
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
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    if (objWS_SalesDistribution.Check_Sd_MSalestype_Exists(Convert.ToInt32(ViewState["SalesTypeID"])) == true)
                    {
                        ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                        return;

                    }
                    else
                    {
                        Sql_MyDataSet = (ViewState["SD_MSalesType_DataSet"] as DataSet);
                        int varTotalCount = (ViewState["SD_MSalesType_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesType].Rows.Count;
                        int varDeletedSalesTypeID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[(int)ViewState["DataSet_RowCounter"]]["SalesTypeID"]);
                        //int varDeletedReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows[(int)ViewState["DataSet_RowCounter"]]["ReferenceID"]);
                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_SalesDistribution.SD_MSaleType_Delete(varDeletedSalesTypeID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["SD_MSalesType_DataSet"] = Sql_MyDataSet;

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
                                    Set_Operation_Button();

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
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    Sql_MyDataSet.RejectChanges();
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    Sql_MyDataSet = null;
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

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTypeInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAuthorizationGroup_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroupCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAuthorizationGroup_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroup].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTypeInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtPriceList_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtPriceList_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTypeInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_CompanyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTypeInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtOrganizationUnit_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox), e);
                    }
                }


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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_MSalesType_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["SD_MSalesType_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_SD_MSalesType].Rows.Count)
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Grid Sale Type Information

        protected void grdSaleTypeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSaleTypeInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSaleTypeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                int varModuleDetailID;
                GridEditableItem item = (GridEditableItem)e.Item;

                varModuleDetailID = Convert.ToInt32((item[pconst_grdSaleTypeInformation_SalesTypeDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdSaleTypeInformation_SalesTypeDetailID].Controls[0] as RadNumericTextBox).Text);
                //ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdSaleTypeInformation_Language].FindControl("imgbtnLanguage");
                if (Convert.ToInt32(varModuleDetailID) != 0)
                {
                    ViewState["grdAssetTagDetail_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                }
                else
                {
                    ViewState["grdAssetTagDetail_ItemsCount"] = grdSaleTypeInformation.Items.Count;
                }
                //imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + (byte)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType) + ",'" + varModuleDetailID + "'," + 0 + ", " + grdSaleTypeInformation.Items.Count + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SituationID.None) + ")");
                (item[pconst_grdSaleTypeInformation_CompanyID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyID.ToString();
                (item[pconst_grdSaleTypeInformation_CompanyCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyCode.ToString();
                (item[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox).Text = objLogin_Information.LoginCompany.ToString();

             

                if ((item[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text == string.Empty)
                {
                    (item[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginOrganizationUnitID.ToString();
                    (item[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = objLogin_Information.LoginOrganizationUnitCode.ToString();
                    (item[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).Text = objLogin_Information.LoginOrganizationUnit.ToString();
                }


                if (
                    ((item[pconst_grdSaleTypeInformation_SalesTypeID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    && ((item[pconst_grdSaleTypeInformation_SalesTypeID].Controls[0] as RadNumericTextBox).Text != "")
                    )
                {
                    (item[pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponentID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdSaleTypeInformation_CostAsBenchMark].Controls[0] as CheckBox).Enabled = false;
                    (item[pconst_grdSaleTypeInformation_PriceListAsBenchMark].Controls[0] as CheckBox).Enabled = false;

                    //if (objLogin_Information.MultiLanguageSupported == true)
                    //{
                    //    (item[pconst_grdSaleTypeInformation_CompanyCode].Controls[0] as TextBox).ReadOnly = true;
                    //    (item[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
                    //    (item[pconst_grdSaleTypeInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
                    //}
                    //else
                    {
                        (item[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
                    }
                }
                else
                {
                    (item[pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponentID].Controls[0] as RadComboBox).Enabled = true;
                    (item[pconst_grdSaleTypeInformation_CostAsBenchMark].Controls[0] as CheckBox).Enabled = true;
                    (item[pconst_grdSaleTypeInformation_PriceListAsBenchMark].Controls[0] as CheckBox).Enabled = true;

                    //if (objLogin_Information.MultiLanguageSupported == true)
                    //{
                    //    (item[pconst_grdSaleTypeInformation_CompanyCode].Controls[0] as TextBox).ReadOnly = false;
                    //    (item[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
                    //    (item[pconst_grdSaleTypeInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
                    //}
                    //else
                    {
                        (item[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox).ReadOnly = false;
                        (item[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
                    }
                }

                if ((item[pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType || (item[pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue == "")
                {
                    (item[pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponentID].Controls[0] as RadComboBox).SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_softwaresubcomponent_refdoctype);
                }

                if ((item[pconst_grdSaleTypeInformation_PriceListAsBenchMark].Controls[0] as CheckBox).Checked == true)
                {
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListID].UniqueName = pconst_grdSaleTypeInformation_ParentPriceListID;
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceList].HeaderStyle.Font.Italic = true;
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListCode].HeaderStyle.Font.Bold = true;

                    //if (objLogin_Information.MultiLanguageSupported == true)
                    //{
                    //    (item[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).ReadOnly = false;
                    //}
                    //else
                    {
                        (item[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).ReadOnly = false;
                    }
                    

                }
                else
                {
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListID].UniqueName = pconst_grdSaleTypeInformation_ParentPriceListID_Not_compulsory;
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceList].HeaderStyle.Font.Italic = true;
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListCode].HeaderStyle.Font.Bold = false;


                    (item[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).Text = txtDefaultPriceListCode.Text;
                    (item[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).Text = txtDefaultPriceListDescription.Text;
                    (item[pconst_grdSaleTypeInformation_ParentPriceListID_Not_compulsory].Controls[0] as RadNumericTextBox).Text = hdfDefaultPriceListID.Value.ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDefaultPriceListID.Value.ToString();
                    //if (objLogin_Information.MultiLanguageSupported == true)
                    //{
                    //    (item[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).ReadOnly = true;
                    //}
                    //else
                    {
                        (item[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).ReadOnly = true;
                    }

                }

                //ItemType_Changed();


                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    (item[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).ReadOnly = true;
                //    (item[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //}
                //else
                {
                    (item[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).BorderStyle = BorderStyle.Solid;
                }

                //(item[pconst_grdSaleTypeInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSaleTypeInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdSaleTypeInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdSaleTypeInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //     BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdSaleTypeInformation, pconst_grdSaleTypeInformation_EffectiveFrom, pconst_grdSaleTypeInformation_EffectiveFrom_TextBoxID, pconst_grdSaleTypeInformation_EffectiveFrom_CalenderID);
                //     BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdSaleTypeInformation, pconst_grdSaleTypeInformation_EffectiveTo, pconst_grdSaleTypeInformation_EffectiveTo_TextBoxID, pconst_grdSaleTypeInformation_EffectiveTo_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, false, (e.Item as GridEditableItem), grdSaleTypeInformation,
                    pconst_grdSaleTypeInformation_CreationDate,
                    pconst_grdSaleTypeInformation_ModificationDate);

                //if (objLogin_Information.MultiLanguageSupported == true)
                //{
                //    if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSaleTypeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdSaleTypeInformation_CostAsBenchMark].Controls[0] as CheckBox), (item[pconst_grdSaleTypeInformation_Remark].Controls[0] as TextBox));
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSaleTypeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdSaleTypeInformation_CostAsBenchMark].Controls[0] as CheckBox), (item[pconst_grdSaleTypeInformation_Remark1].Controls[0] as TextBox));
                //    }
                //}
                //else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSaleTypeInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdSaleTypeInformation_CostAsBenchMark].Controls[0] as CheckBox), (item[pconst_grdSaleTypeInformation_Remark].Controls[0] as TextBox));
                }

                //int varModuleDetailID = Convert.ToInt32((item[pconst_grdSaleTypeInformation_SalesTypeDetailID].Controls[0] as RadNumericTextBox).Text == "" ? 0.ToString() : (item[pconst_grdSaleTypeInformation_SalesTypeDetailID].Controls[0] as RadNumericTextBox).Text);
                //varModuleReferenceID = Convert.ToInt32((item[pconst_grdSaleTypeInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text == "" ? 0.ToString() : (item[pconst_grdSaleTypeInformation_ReferenceID].Controls[0] as RadNumericTextBox).Text);
                //LinkButton lnkbtnAttribute = (LinkButton)item[pconst_grdSaleTypeInformation_ItemAttribute].FindControl("lnkbtnAttribute");
                //LinkButton lnkbtnLanguage = (LinkButton)item[pconst_grdSaleTypeInformation_ItemAttribute].FindControl("lnkbtnLanguage");

                //ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdSaleTypeInformation_Language].FindControl("imgbtnLanguage");
                //imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType) + ",'" + varModuleDetailID + "'," + 0 + ", " + 0 + ", false, " + 0 + ")");
                //if (Convert.ToInt32(varModuleDetailID) != 0)
                //{
                //    ViewState["ItemRequest_Detail_SerialNo"] = 0.ToString();
                //}
                //lnkbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window_Detail(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MSaleType) + ",'" + varModuleDetailID + "'," + varModuleReferenceID + ", " + ViewState["ItemRequest_Detail_SerialNo"].ToString() + ")");

            }

            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponentID + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdSaleTypeInformation_PreRender(object source, EventArgs e)
        {

            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdSaleTypeInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSaleTypeInformation, (ViewState["SD_MSaleType_Detail"] as DataSet).Tables[pconstDataSet_Table_SD_MSalesTypeDetail], pconst_grdSaleTypeInformation_Edit, pconst_grdSaleTypeInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

        }

        protected void grdSaleTypeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSaleTypeInformation.DataSource = (DataSet)ViewState["SD_MSaleType_Detail"];
            }
        }

        protected void grdSaleTypeInformation_ItemCreated(object sender, GridItemEventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSaleTypeInformation_Row"] = e;


                //((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).AutoPostBack = true;
                //((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_ParentPriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTypeInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_PriceListAsBenchMark].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_PriceListAsBenchMark].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkPriceListAsBenchMark_Checked);

                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_CostAsBenchMark].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_CostAsBenchMark].Controls[0] as CheckBox).CheckedChanged += new EventHandler(chkCostAsBenchMark_Checked);



                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).TextChanged += new EventHandler(txtPriceList_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_ParentPriceListCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTypeInformation.ID);


                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).TextChanged += new EventHandler(txtOrganizationUnit_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_OrganizationUnitCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTypeInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTypeInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroup].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroup].Controls[0] as TextBox).TextChanged += new EventHandler(txtAuthorizationGroup_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, ((e.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroup].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_AuthorizationGroupCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSaleTypeInformation.ID);



            }
        }

        protected void grdSaleTypeInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            DataSet SQL_MyDataSet = new DataSet();
            SQL_MyDataSet = (DataSet)ViewState["SD_MSalesType_DataSet"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                ViewState["Set_Edit_Delete_Column"] = true;
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["SD_MSaleType_Detail"] = null;
                ViewState["SD_MSaleType_Detail"] = (ViewState["SD_MSaleType_Detail_Original"] as DataSet).Copy();
                ViewState["ItemRequest_Detail_SerialNo"] = 0;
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
                    if ((grdSaleTypeInformation.EditItems.Count != 0) || (grdSaleTypeInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    //if (Convert.ToBoolean(ViewState["ProductStructure_GetDetail"]) == true)
                    //{
                    //    ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentySix]["Description"].ToString());
                    //    e.Canceled = true;                        
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetContstituent);
                    //}
                    //if (txtCode.Text == "")
                    //{
                    //    ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    //    e.Canceled = true;
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    //}
                }

            }

            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Set_Edit_Delete_Column"] = true;
            }

        }

        #endregion

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varColumnUniqueName == pconst_grdSaleTypeInformation_ParentPriceListID)
                {
                    ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_ParentPriceListCode, false);
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_ParentPriceListCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_ParentPriceList, false);
                    }
                }
                if (varColumnUniqueName == pconst_grdSaleTypeInformation_EffectiveFrom)
                {
                    ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_EffectiveFrom, false);
                }
                if (varColumnUniqueName == pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponentID)
                {
                    ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponent, false);
                }

                if (varColumnUniqueName == pconst_grdSaleTypeInformation_CompanyID)
                {
                    ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_CompanyCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_Company, false);
                    }
                }
                //if (varColumnUniqueName == pconst_grdSaleTypeInformation_OrganizationUnitIDComp)
                //{
                //    ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());

                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_OrganizationUnitCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_OrganizationUnit, false);
                //    }
                //}
                //if (varColumnUniqueName == pconst_grdSaleTypeInformation_WarehouseIDComp)
                //{
                //    ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());

                //    if (objLogin_Information.MultiLanguageSupported == true)
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_WarehouseCode, false);
                //    }
                //    else
                //    {
                //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdSaleTypeInformation, varItemIndex, pconst_grdSaleTypeInformation_Warehouse, false);
                //    }
                //}

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SD_MSaleType_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MSalesTypeDetail].NewRow();
                    }
                    else
                    {
                        // DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MSaleTypeDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdSaleTypeInformation_Delete] = false;
                                // DataSet_Row[pconst_grdSaleTypeInformation_ItemRequestDetailID] = 0;
                                // DataSet_Row[pconst_grdSaleTypeInformation_SerialNo] = grdSaleTypeInformation.Items.Count + 1;
                                // ViewState["ItemRequest_Detail_SerialNo"] = grdSaleTypeInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MSalesTypeDetail].Rows.Add(DataSet_Row);

                                ViewState["SD_MSaleType_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdSaleTypeInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MSalesTypeDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdSaleTypeInformation_Edit] = true;
                                ViewState["SD_MSaleType_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdSaleTypeInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SD_MSaleType_Detail"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MSalesTypeDetail].Rows[e.Item.ItemIndex][pconst_grdSaleTypeInformation_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MSalesTypeDetail].Rows[e.Item.ItemIndex][pconst_grdSaleTypeInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MSalesTypeDetail].Rows[e.Item.ItemIndex][pconst_grdSaleTypeInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MSalesTypeDetail].Rows[e.Item.ItemIndex][pconst_grdSaleTypeInformation_Delete].ToString()));
                    ViewState["SD_MSaleType_Detail"] = SQL_MyDataSet_Detail_Information;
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

        //protected void Set_Grid_Columns(GridEditableItem varGridEditableItem, bool varFromOU)
        //{
        //    //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

        //    if (varFromOU == true)
        //    {
        //        if (
        //            ((varGridEditableItem[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text != "")
        //            && ((varGridEditableItem[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //            )
        //        {
        //            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName = pconst_grdSaleTypeInformation_OrganizationUnitIDComp;
        //            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_WarehouseID].UniqueName = pconst_grdSaleTypeInformation_WarehouseID;

        //            (varGridEditableItem[pconst_grdSaleTypeInformation_WarehouseID].Controls[0] as RadNumericTextBox).Text = "";
        //            (varGridEditableItem[pconst_grdSaleTypeInformation_WarehouseCode].Controls[0] as TextBox).Text = "";
        //            (varGridEditableItem[pconst_grdSaleTypeInformation_Warehouse].Controls[0] as TextBox).Text = "";

        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                (varGridEditableItem[pconst_grdSaleTypeInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = true;
        //            }
        //            else
        //            {
        //                (varGridEditableItem[pconst_grdSaleTypeInformation_Warehouse].Controls[0] as TextBox).ReadOnly = true;
        //            }
        //        }
        //        else
        //        {
        //            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName = pconst_grdSaleTypeInformation_OrganizationUnitIDComp;
        //            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_WarehouseID].UniqueName = pconst_grdSaleTypeInformation_WarehouseIDComp;

        //            (varGridEditableItem[pconst_grdSaleTypeInformation_WarehouseIDComp].Controls[0] as RadNumericTextBox).Text = "";
        //            (varGridEditableItem[pconst_grdSaleTypeInformation_WarehouseCode].Controls[0] as TextBox).Text = "";
        //            (varGridEditableItem[pconst_grdSaleTypeInformation_Warehouse].Controls[0] as TextBox).Text = "";

        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                (varGridEditableItem[pconst_grdSaleTypeInformation_WarehouseCode].Controls[0] as TextBox).ReadOnly = false;
        //            }
        //            else
        //            {
        //                (varGridEditableItem[pconst_grdSaleTypeInformation_Warehouse].Controls[0] as TextBox).ReadOnly = false;
        //            }
        //        }
        //    }
        //    else
        //    {
        //        if (
        //            ((varGridEditableItem[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_WarehouseID].UniqueName].Controls[0] as RadNumericTextBox).Text != "")
        //            && ((varGridEditableItem[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_WarehouseID].UniqueName].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
        //            )
        //        {
        //            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_WarehouseID].UniqueName = pconst_grdSaleTypeInformation_WarehouseIDComp;
        //            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName = pconst_grdSaleTypeInformation_OrganizationUnitID;

        //            (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text = "";
        //            (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
        //            (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).Text = "";

        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = true;
        //            }
        //            else
        //            {
        //                (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = true;
        //            }
        //        }
        //        else
        //        {
        //            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_WarehouseID].UniqueName = pconst_grdSaleTypeInformation_WarehouseIDComp;
        //            grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName = pconst_grdSaleTypeInformation_OrganizationUnitIDComp;

        //            (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitIDComp].Controls[0] as RadNumericTextBox).Text = "";
        //            (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
        //            (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).Text = "";

        //            if (objLogin_Information.MultiLanguageSupported == true)
        //            {
        //                (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).ReadOnly = false;
        //            }
        //            else
        //            {
        //                (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).ReadOnly = false;
        //            }
        //        }
        //    }
        //}

        protected void chkPriceListAsBenchMark_Checked(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdSaleTypeInformation_PriceListAsBenchMark].Controls[0] as CheckBox).Checked == true)
            {
                grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListID].UniqueName = pconst_grdSaleTypeInformation_ParentPriceListID;
                grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListCode].HeaderStyle.Font.Bold = true;

                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceList].HeaderStyle.Font.Bold = true;
                }

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).ReadOnly = false;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox));
            }
            else
            {
                grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListID].UniqueName = pconst_grdSaleTypeInformation_ParentPriceListID_Not_compulsory;
                grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListCode].HeaderStyle.Font.Bold = false;
                if (objLogin_Information.MultiLanguageSupported == false)
                {
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceList].HeaderStyle.Font.Bold = false;
                }
                (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListID_Not_compulsory].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).Text = "";

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).ReadOnly = true;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_PriceListAsBenchMark].Controls[0] as CheckBox));
            }
        }

        protected void chkCostAsBenchMark_Checked(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdSaleTypeInformation_CostAsBenchMark].Controls[0] as CheckBox).Checked == true)
            {
                grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListID].UniqueName = pconst_grdSaleTypeInformation_ParentPriceListID_Not_compulsory;

                (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListID_Not_compulsory].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).Text = "";

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListCode].HeaderStyle.Font.Bold = false;
                    (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).ReadOnly = true;
                }
                else
                {
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceList].HeaderStyle.Font.Bold = false;
                    (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).ReadOnly = true;
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceListCode].HeaderStyle.Font.Bold = false;
                    (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).ReadOnly = false;
                }
                else
                {
                    grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_ParentPriceList].HeaderStyle.Font.Bold = false;
                    (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).ReadOnly = false;
                }
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_CostAsBenchMark].Controls[0] as CheckBox));
        }


        protected void txtAuthorizationGroup_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_AuthorizationGroupCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdSaleTypeInformation_AuthorizationGroupID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSaleTypeInformation_AuthorizationGroupCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSaleTypeInformation_AuthorizationGroup].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";

            if ((varGridEditableItem[pconst_grdSaleTypeInformation_AuthorizationGroupID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_CompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_AuthorizationGroupCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_AuthorizationGroup].Controls[0] as TextBox));
                }
            }

            ViewState["SearchComponentButtonClicked"] = false;
        }


        protected void txtOrganizationUnit_TextChanged(object sender, EventArgs e)
        {

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            if (Convert.ToInt32((varGridEditableItem[pconst_grdSaleTypeInformation_CompanyID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdSaleTypeInformation_CompanyID].Controls[0] as RadNumericTextBox).Text) != 0)
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                DataRow My_DataRow;

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_OrganizationUnitCode.ToString()), out My_DataRow);

                //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_OrganizationUnitCode.ToString()), out My_DataRow, Convert.ToInt32((varGridEditableItem[pconst_grdSaleTypeInformation_CompanyID].Controls[0] as RadNumericTextBox).Text), 0, (sender as TextBox).Text.ToString().Trim(), false, false, BL_Common.Common.Enum_SituationID.Two);

                (varGridEditableItem[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                //(varGridEditableItem[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginOrganizationUnitID.ToString();
                //(varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = objLogin_Information.LoginOrganizationUnitCode.ToString();
                //(varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).Text = objLogin_Information.LoginOrganizationUnit.ToString();
                //hdfSearchComponent.Value = "";

                //Set_Grid_Columns(varGridEditableItem, true);

                if ((varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_Remark].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_MSaleType_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_CompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox));
                }
            }

            ViewState["SearchComponentButtonClicked"] = false;

        }


        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            //DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany,
            //    (sender as TextBox).Text.ToString().Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_CompanyCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), false, true, 0, 0, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString().Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_CompanyCode.ToString()),out My_DataRow);

            (varGridEditableItem[pconst_grdSaleTypeInformation_CompanyID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyID.ToString();
            (varGridEditableItem[pconst_grdSaleTypeInformation_CompanyCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyCode.ToString();
            (varGridEditableItem[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox).Text = objLogin_Information.LoginCompany.ToString();
            hdfSearchComponent.Value = "";

            if ((varGridEditableItem[pconst_grdSaleTypeInformation_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (
                    (varGridEditableItem[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text != ""
                    && (varGridEditableItem[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType
                    )
                {
                    (varGridEditableItem[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).Text = "";

                    //Set_Grid_Columns(varGridEditableItem, true);
                }
                else
                {
                    //Set_Grid_Columns(varGridEditableItem, false);
                }

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }

            ViewState["SearchComponentButtonClicked"] = false;
        }


        protected void txtPriceList_TextChanged(object sender, EventArgs e)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, 
            //    BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, (sender as TextBox).Text.ToString(), false, 
            //    Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_ParentPriceListCode.ToString()), out My_DataRow,
            //    0, 0, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, 0, 0, 0, BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, 0, false, true, BL_Common.Common.Enum_SituationID.Two);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                     (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, (sender as TextBox).Text.ToString(), false,
                     Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSaleTypeInformation_ParentPriceListCode.ToString()), out My_DataRow,
                     BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, (sender as TextBox).Text.ToString(), objLogin_Information.LocalCurrencyID, objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Sales);

            string pricelistHeader = "";
            if ((varGridEditableItem[pconst_grdSaleTypeInformation_PriceListAsBenchMark].Controls[0] as CheckBox).Checked == true)
            {
                pricelistHeader = pconst_grdSaleTypeInformation_ParentPriceListID;
            }
            else
            {
                pricelistHeader = pconst_grdSaleTypeInformation_ParentPriceListID_Not_compulsory;
            }
            (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ParentPriceListID"].ToString();
            (varGridEditableItem[pricelistHeader].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            
            if ((varGridEditableItem[pricelistHeader].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox));
                }
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSaleTypeInformation_EffectiveFrom].Controls[0] as RadDateTimePicker));
            }


            ViewState["SearchComponentButtonClicked"] = false;
            //hdfSearchComponent.Value = "";
        }

        protected void dsSalesCategorySoftwareSubComponentID_Init(object sender, EventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsSalesCategorySoftwareSubComponentID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SoftwareSubcomponent_usage, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_Auto_softwaresubcomponent_usage.SalesType_SalesCategory, false, true);
        }

        //imgbtnAuthorizationGroupCode_Click
        //imgbtnCode
        //imgbtnDefaultPriceListCode

        #region Image Button // Component Search
        //protected void imgbtnAuthorizationGroupCode_Click(object sender, EventArgs e)
        //{
        //    ViewState["ImageButtonClicked"] = true;
        //    txtAuthorizationGroupCode_TextChanged(sender, e);
        //    //txtTransactionnumber_TextChange(sender, e);
        //}
        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            //ViewState["ImageButtonClicked"] = true;
            //txtSaleTypeCode_TextChanged(sender, e);

            ViewState["ImageButtonClicked"] = true;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void imgbtnDefaultPriceListCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDefaultPriceListCode_TextChanged(sender, e);
        }
        #endregion

        protected void txtSaleTypeCode_TextChanged(object sender, EventArgs e)
        {


        }

        protected void txtDefaultPriceListCode_TextChanged(object sender, EventArgs e)
        {


            //txtOrganizationUnitCode_TextChanged(sender, e);
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MPriceList, txtDefaultPriceListCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultPriceListCode.ID, out My_DataRow,
            //    0, 0, txtDefaultPriceListCode.Text.ToString(), objLogin_Information.NullDate, 0, 0, 0, BL_Common.Common.Enum_Auto_sd_pricelist_type.Sales, 0, false, true, BL_Common.Common.Enum_SituationID.Two);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning,
                     (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch, txtDefaultPriceListCode.Text.Trim(), false,
                     Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDefaultPriceListCode.ID, out My_DataRow,
                     BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, txtDefaultPriceListCode.Text.Trim(), objLogin_Information.LocalCurrencyID, objLogin_Information.NullDate, 0, 0, BL_Common.Common.Enum_Auto_PP_PriceListType.Sales);


            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["ID"].ToString() != "")
            {
                hdfParentPriceListID.Value = My_DataRow["ParentPriceListID"].ToString();
                hdfDefaultPriceListID.Value = My_DataRow["ID"].ToString();
                txtDefaultPriceListCode.Text = My_DataRow["Code"].ToString();
                txtDefaultPriceListDescription.Text = My_DataRow["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleTypeInformation);
            }
            else
            {
                hdfDefaultPriceListID.Value = "";
                txtDefaultPriceListCode.Text = "";
                txtDefaultPriceListDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultPriceListCode);
            }
        }
        //protected void txtAuthorizationGroupCode_TextChanged(object sender, EventArgs e)
        //{
        //    //txtOrganizationUnitCode_TextChanged(sender, e);
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
        //    DataRow My_DataRow;
        //    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup, txtAuthorizationGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAuthorizationGroupCode.ID, out My_DataRow);

        //    ViewState["ImageButtonClicked"] = false;

        //    if (My_DataRow["ID"].ToString() != "")
        //    {
        //        hdfAuthorizationGroupID.Value = My_DataRow["ID"].ToString();
        //        txtAuthorizationGroupCode.Text = My_DataRow["Code"].ToString();
        //        txtAuthorizationGroupDescription.Text = My_DataRow["Description"].ToString();
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleTypeInformation);
        //    }
        //    else
        //    {
        //        hdfAuthorizationGroupID.Value = "";
        //        txtAuthorizationGroupCode.Text = "";
        //        txtAuthorizationGroupDescription.Text = "";
        //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAuthorizationGroupCode);
        //    }


        //}

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType);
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
                                        if (varSearchComponent_Grid.Length > 1)
                                        {
                                            if (varSearchComponent_Grid[2] == grdSaleTypeInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTypeInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSaleTypeInformation_CompanyCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_CompanyID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_CompanyCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (
                                                            ((e1.Item as GridEditableItem)[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text != ""
                                                            && ((e1.Item as GridEditableItem)[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType
                                                            )
                                                        {
                                                            ((e1.Item as GridEditableItem)[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox).Text = "";

                                                            //Set_Grid_Columns((e1.Item as GridEditableItem), true);
                                                        }
                                                        else
                                                        {
                                                            //Set_Grid_Columns((e1.Item as GridEditableItem), false);
                                                        }

                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_CompanyCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {
                                        if (varSearchComponent_Grid.Length > 1)
                                        {
                                            if (varSearchComponent_Grid[2] == grdSaleTypeInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTypeInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSaleTypeInformation_OrganizationUnitCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_OrganizationUnitID].UniqueName].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    //Set_Grid_Columns((e1.Item as GridEditableItem), true);

                                                    if (((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnitID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_Remark].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_Remark].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnitCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_OrganizationUnit].Controls[0] as TextBox));
                                                        }
                                                    }

                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdSaleTypeInformation_Row"] = null;

                                            }
                                            hdfSearchComponent.Value = "";
                                        }
                                    }
                                    break;



                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MPriceList_QuickSearch://SD_MPriceList:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDefaultPriceListCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDefaultPriceListID);
                                            varControlArrayList.Add(txtDefaultPriceListCode);
                                            varControlArrayList.Add(txtDefaultPriceListDescription);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (txtDefaultPriceListCode.Text == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDefaultPriceListCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSaleTypeInformation);
                                            }


                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSaleTypeInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTypeInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSaleTypeInformation_ParentPriceListCode)
                                                {
                                                    string pricelistHeader = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_PriceListAsBenchMark].Controls[0] as CheckBox).Checked == true)
                                                    {
                                                        pricelistHeader = pconst_grdSaleTypeInformation_ParentPriceListID;
                                                    }
                                                    else
                                                    {
                                                        pricelistHeader = pconst_grdSaleTypeInformation_ParentPriceListID_Not_compulsory;
                                                    }
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pricelistHeader].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox);

                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";


                                                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_EffectiveFrom].Controls[0] as RadDateTimePicker));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceListCode].Controls[0] as TextBox).Text == "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_ParentPriceList].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_EffectiveFrom].Controls[0] as RadDateTimePicker));
                                                        }

                                                    }
                                                    // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_SalesCategorySoftwareSubComponent].Controls[0] as TextBox));

                                                }
                                                Session["grdSaleTypeInformation_Row"] = null;
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MAuthorizationGroup:
                                    {
                                        if (varSearchComponent_Grid[2] == grdSaleTypeInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSaleTypeInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdSaleTypeInformation_AuthorizationGroupCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroupID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroupCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroup].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                if (((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroupID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_CompanyCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_Company].Controls[0] as TextBox));
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroupCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSaleTypeInformation_AuthorizationGroup].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                        }

                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSaleType:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(null);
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

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>



        protected void calEffectiveFrom_SelectionChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem itm = (sender as Calendar).NamingContainer as GridEditableItem;
            PopupControlExtender pceEffectiveFrom = (PopupControlExtender)(sender as Calendar).Parent.FindControl("pceEffectiveFrom");
            pceEffectiveFrom.Commit(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session, true, (sender as Calendar).SelectedDate.ToShortDateString()));

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (itm[grdSaleTypeInformation.Columns[pconst_grdSaleTypeInformation_ColIndex_EffectiveTo].UniqueName].FindControl("txtEffectiveTo") as TextBox));

        }
    }
}
