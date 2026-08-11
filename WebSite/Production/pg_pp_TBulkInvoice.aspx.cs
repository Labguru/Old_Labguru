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
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TBulkInvoice : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_Finance objWS_Finance;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        const byte pconstDataSet_Table_PP_TBulkInvoice = 0;
        const byte pconstDataSet_Table_PP_MPriceList = 1;
        const byte pconstDataSet_Table_PP_MAlloy = 2;
        const string pconst_grdbulkInvoice_Select = "Select";
        const string pconst_grdbulkInvoice_JobEntryID = "JobEntryID";
        const string pconst_grdbulkInvoice_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdbulkInvoice_JobEntryNo = "JobEntryNo";
        const string pconst_grdbulkInvoice_JobEntryDate = "JobEntryDate";
        const string pconst_grdbulkInvoice_JobEntryReferenceEntryNo = "JobEntryReferenceEntryNo";
        const string pconst_grdbulkInvoice_CustomerID = "CustomerID";
        const string pconst_grdbulkInvoice_CustomerCode = "CustomerCode@";
        const string pconst_grdbulkInvoice_Customer = "Customer$";
        const string pconst_grdbulkInvoice_Customer1 = "Customer";
        const string pconst_grdbulkInvoice_Patient = "Patient";
        const string pconst_grdbulkInvoice_ReferenceCustomerID = "ReferenceCustomerID";
        const string pconst_grdbulkInvoice_ReferenceCustomerCode = "ReferenceCustomerCode@";
        const string pconst_grdbulkInvoice_ReferenceCustomer = "ReferenceCustomer";
        const string pconst_grdbulkInvoice_ProductID = "ProductID";
        const string pconst_grdbulkInvoice_ProductCode = "ProductCode@";
        const string pconst_grdbulkInvoice_Product = "Product$";
        const string pconst_grdbulkInvoice_BillBranchID = "CustomerBranchID";
        const string pconst_grdbulkInvoice_BillBranchCode = "CustomerBranchCode";
        const string pconst_grdbulkInvoice_BillBranch = "CustomerBranch";
        const string pconst_grdbulkInvoice_PaytermID = "PaytermID";
        const string pconst_grdbulkInvoice_PaytermCode = "PaytermCode@";
        const string pconst_grdbulkInvoice_Payterm = "Payterm$";
        const string pconst_grdbulkInvoice_GroupTCDID = "GroupTCDID";
        const string pconst_grdbulkInvoice_GroupTCDCode = "GroupTCDCode";
        const string pconst_grdbulkInvoice_GroupTCD = "GroupTCD";
        const string pconst_grdbulkInvoice_ExchangeRate = "ExchangeRate";
        const string pconst_grdbulkInvoice_CurrencyID = "CurrencyID";
        const string pconst_grdbulkInvoice_Currency = "Currency";
        const string pconst_grdbulkInvoice_Tooth = "Tooth";
        const string pconst_grdbulkInvoice_Unit = "Unit";
        const string pconst_grdbulkInvoice_UnitRate = "UnitRate";
        const string pconst_grdbulkInvoice_AlloyWeight = "Weight";
        const string pconst_grdbulkInvoice_AlloyRate = "AlloyRate";
        const string pconst_grdbulkInvoice_TotalPrice = "TotalPrice";
        const string pconst_grdbulkInvoice_Remark = "Remark";
        const string pconst_grdbulkInvoice_TCD = "TCD";
        const string pconst_grdbulkInvoice_Remark1 = "Remark1";
        const string pconst_grdbulkInvoice_Createdby = "Createdby";
        const string pconst_grdbulkInvoice_CreationDate = "CreationDate";
        const string pconst_grdbulkInvoice_ModifyBy = "ModifyBy";
        const string pconst_grdbulkInvoice_ModificationDate = "ModificationDate";
        const string pconst_grdbulkInvoice_SaleTypeID = "SaleTypeID";
        const string pconst_grdbulkInvoice_SaleTypeGroupID = "SaleTypeGroupID";

        const string pconstDataSet_Table_PP_MPriceList_PriceListID = "PriceListID";
        const string pconstDataSet_Table_PP_MPriceList_JobEntryID = "JobEntryID";
        const string pconstDataSet_Table_PP_MPriceList_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconstDataSet_Table_PP_MPriceList_ProductID = "ProductID";
        const string pconstDataSet_Table_PP_MPriceList_PriceListEffectiveFrom = "PriceListEffectiveFrom";
        const string pconstDataSet_Table_PP_MPriceList_PriceListEffectiveTo = "PriceListEffectiveTo";
        const string pconstDataSet_Table_PP_MPriceList_UnitRate = "UnitRate";
        const string pconstDataSet_Table_PP_MPriceList_PricingFactor = "PricingFactor";
        const string pconstDataSet_Table_PP_MPriceList_RoundTypeID = "RoundTypeID";
        const string pconstDataSet_Table_PP_MPriceList_ActualRate = "ActualRate";
        const string pconstDataSet_Table_PP_MPriceList_FixedRate = "FixedRate";
        const string pconstDataSet_Table_PP_MPriceList_MinimumRate = "MinimumRate";
        const string pconstDataSet_Table_PP_MPriceList_MaximumRate = "MaximumRate";


        const int pconst_grdbulkInvoice_ColIndex_Select = 0;
        const int pconst_grdbulkInvoice_ColIndex_JobEntryID = 1;
        const int pconst_grdbulkInvoice_ColIndex_JobEntryReferenceID = 2;
        const int pconst_grdbulkInvoice_ColIndex_JobEntryNo = 3;
        const int pconst_grdbulkInvoice_ColIndex_JobEntryReferenceEntryNo = 4;
        const int pconst_grdbulkInvoice_ColIndex_CustomerID = 5;
        const int pconst_grdbulkInvoice_ColIndex_CustomerCode = 6;
        const int pconst_grdbulkInvoice_ColIndex_Customer = 7;
        const int pconst_grdbulkInvoice_ColIndex_ReferenceCustomerID = 8;
        const int pconst_grdbulkInvoice_ColIndex_ReferenceCustomerCode = 9;
        const int pconst_grdbulkInvoice_ColIndex_ReferenceCustomer = 10;
        const int pconst_grdbulkInvoice_ColIndex_CurrencyID = 11;
        const int pconst_grdbulkInvoice_ColIndex_Currency = 12;
        const int pconst_grdbulkInvoice_ColIndex_ExchangeRate = 13;
        const int pconst_grdbulkInvoice_ColIndex_ProductID = 14;
        const int pconst_grdbulkInvoice_ColIndex_ProductCode = 15;
        const int pconst_grdbulkInvoice_ColIndex_Product = 16;
        const int pconst_grdbulkInvoice_ColIndex_Tooth = 17;
        const int pconst_grdbulkInvoice_ColIndex_Unit = 18;
        const int pconst_grdbulkInvoice_ColIndex_UnitRate = 19;
        const int pconst_grdbulkInvoice_ColIndex_AlloyWeight = 20;
        const int pconst_grdbulkInvoice_ColIndex_AlloyRate = 21;
        const int pconst_grdbulkInvoice_ColIndex_TotalPrice = 22;
        const int pconst_grdbulkInvoice_ColIndex_BillBranchID = 23;
        const int pconst_grdbulkInvoice_ColIndex_BillBranchCode = 24;
        const int pconst_grdbulkInvoice_ColIndex_BillBranch = 25;
        const int pconst_grdbulkInvoice_ColIndex_PaytermID = 26;
        const int pconst_grdbulkInvoice_ColIndex_PaytermCode = 27;
        const int pconst_grdbulkInvoice_ColIndex_Payterm = 28;
        const int pconst_grdbulkInvoice_ColIndex_GroupTCDID = 29;
        const int pconst_grdbulkInvoice_ColIndex_GroupTCDCode = 30;
        const int pconst_grdbulkInvoice_ColIndex_GroupTCD = 31;
        // const int pconst_grdbulkInvoice_ColIndex_TCD = 32;
        const int pconst_grdbulkInvoice_ColIndex_Remark = 32;
        const int pconst_grdbulkInvoice_ColIndex_Remark1 = 33;
        const int pconst_grdbulkInvoice_ColIndex_Createdby = 34;
        const int pconst_grdbulkInvoice_ColIndex_CreationDate = 35;
        const int pconst_grdbulkInvoice_ColIndex_ModifyBy = 36;
        const int pconst_grdbulkInvoice_ColIndex_ModificationDate = 37;
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TBulkInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TBulkInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, true, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(bool varFromPageLoad, string selectedEmployees)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            DataSet SQL_MyDataSet_Detail_Information_New = new DataSet();
            SqlDataAdapter SQL_MyDataSet_Detail_Adapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdbulkInvoice);
                    Session["BulkInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["BulkInvoice_Detail_Original"] = (Session["BulkInvoice_Detail"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information_New = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerInformation);
                    grdCustomerInformation.DataSource = SQL_MyDataSet_Detail_Information_New;
                    grdCustomerInformation.DataBind();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    if (Update_Into_Detail_DataSet_New() == true)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Bulk_Invoice_Search((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToInt32(hdfCustomerAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAreaID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate.Date : dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate.Date : dtpEndingDate.SelectedDate), (Session["BulkInvoice_Detail"] as DataSet), selectedEmployees, chkIs3Shape.Checked,
                            Convert.ToInt32(cmbParentCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbParentCustomer.SelectedValue),
                            chkExludePendingCase.Checked);

                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Bulk_Invoice_Search((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginReferenceID, Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToInt32(hdfCustomerAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAreaID.Value), Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate.Date : dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate.Date : dtpEndingDate.SelectedDate), null, selectedEmployees, chkIs3Shape.Checked,
                            Convert.ToInt32(cmbParentCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbParentCustomer.SelectedValue),
                            chkExludePendingCase.Checked);
                    }
                    Session["BulkInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }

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

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(bool varFromPageLoad, string selectedEmployees)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                if (Search_Detail_Information(varFromPageLoad, selectedEmployees) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdbulkInvoice.DataSource = (DataSet)Session["BulkInvoice_Detail"];
                    grdbulkInvoice.DataBind();

                    if (varFromPageLoad == false)
                    {
                        //DataTable dt = new DataTable();
                        //string[] arr = new string[5];

                        //arr[0] = pconst_grdbulkInvoice_Select;
                        //arr[1] = "CustomerID";
                        //arr[2] = "ReferenceCustomerID";
                        //arr[3] = "ReferenceCustomerCode";
                        //arr[4] = "ReferenceCustomer";

                        //dt = (Session["BulkInvoice_Detail"] as DataSet).Tables[0].DefaultView.ToTable(true, arr);
                        //dt.TableName = "Table1";
                        //dt.Rows.Cast<DataRow>().ToList().ForEach(r => r.SetField("Select", false));
                        //(Session["BulkInvoice_Detail"] as DataSet).Tables.Add(dt);

                        grdCustomerInformation.DataSource = (Session["BulkInvoice_Detail"] as DataSet).Tables[1];
                        grdCustomerInformation.DataBind();
                        Session["BulkInvoice_Detail"] = (Session["BulkInvoice_Detail"] as DataSet);
                    }


                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfOrg.ErrorMessage = (ViewState["PP_TBulkInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvdtpInvoiceDate.ErrorMessage = (ViewState["PP_TBulkInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerAreacode, txtCustomerAreacode.ID, imgbtnCustomerAreacode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice, hlnkHelp);
        }

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbReportType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_invoicetype, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false);
            cmbReportType.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_invoicetype);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbParentCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerGroup, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbShowMultipalCity, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCity, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }

        #endregion

        #region Savingvalidation

        protected BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)(Session["BulkInvoice_Detail"]);
            try
            {
                #region Common Validation
                //if (cmbReportType.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                //{
                //    ajxmngr.Alert((ViewState["PP_TBulkInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbReportType);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (Convert.ToDateTime(dtpInvoiceDate.SelectedDate) > (objLogin_Information.ServerDate.Date))
                {
                    ajxmngr.Alert("Transaction Date Cannot be greater than Server Date.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if(Convert.ToDateTime(dtpEntryDate.SelectedDate) > (objLogin_Information.ServerDate.Date))
                //{
                //    ajxmngr.Alert("Entry Date Cannot be greater than Server Date.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (dtpEntryDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide Entry Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["BulkInvoice_Detail"] as DataSet).Tables[0], pconst_grdbulkInvoice_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdbulkInvoice);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                #endregion

                #region Customer Account Validation
                DataTable dt;

                string[] arr = new string[4];

                arr[0] = pconst_grdbulkInvoice_Select;
                arr[1] = pconst_grdbulkInvoice_CustomerID;
                arr[2] = pconst_grdbulkInvoice_Customer1;
                arr[3] = pconst_grdbulkInvoice_CurrencyID;

                dt = (Session["BulkInvoice_Detail"] as DataSet).Tables[0].DefaultView.ToTable(true, arr);
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    bool varOrderBlock, varDeliveryBlock, varBillingBlock, varAccountDefined;
                    if (Convert.ToBoolean(dt.Rows[i][pconst_grdbulkInvoice_Select]) == true)
                    {
                        objWS_ProductionPlanning.PP_Check_Customer_Account_Block(Convert.ToInt32(dt.Rows[i][pconst_grdbulkInvoice_CustomerID].ToString()), objLogin_Information.LoginCompanyID,
                          Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), out varOrderBlock, out varDeliveryBlock, out varBillingBlock, out varAccountDefined);
                        if (varAccountDefined == false)
                        {
                            ajxmngr.Alert((ViewState["PP_TBulkInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString() + dt.Rows[i][pconst_grdbulkInvoice_Customer1].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdbulkInvoice);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }


                        objWS_Finance = new WS_DentaSoft.WS_Finance();
                        if (objWS_Finance.Check_Accountdefination_GL(Convert.ToInt32(objLogin_Information.LoginReferenceID),
                            Convert.ToByte(dt.Rows[i][pconst_grdbulkInvoice_CurrencyID].ToString()),
                            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
                            Convert.ToByte(BL_Common.Common.Enum_Auto_Common_Onetimeregular.Regular),
                            Convert.ToInt32(dt.Rows[i][pconst_grdbulkInvoice_CustomerID].ToString()),
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == false)
                        {
                            ajxmngr.Alert("System will not allow to save record as customer account is not defined for " + dt.Rows[i][pconst_grdbulkInvoice_Customer1]);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }

                }
                #endregion

                #region Product wise GST Setup Checking
                string[] vargstProductWiseEffectDate = Convert.ToString(ViewState["GSTEffectiveDate_CustomerInvoice"]).Split('-').ToArray();
                DateTime gstProductWiseEffectDate = new DateTime(Convert.ToInt32(vargstProductWiseEffectDate[0]), Convert.ToInt32(vargstProductWiseEffectDate[1]), Convert.ToInt32(vargstProductWiseEffectDate[2]));

                if (Convert.ToDateTime(dtpInvoiceDate.SelectedDate).Date >= gstProductWiseEffectDate.Date)
                {
                    DataTable dtProduct;
                    string[] arrproduct = new string[7];
                    arrproduct[0] = pconst_grdbulkInvoice_Select;
                    arrproduct[1] = pconst_grdbulkInvoice_CustomerID;
                    arrproduct[2] = pconst_grdbulkInvoice_Customer1;
                    arrproduct[3] = pconst_grdbulkInvoice_CurrencyID;
                    arrproduct[4] = pconst_grdbulkInvoice_JobEntryReferenceID;
                    arrproduct[5] = pconst_grdbulkInvoice_ProductID;
                    arrproduct[6] = "Product";

                    dtProduct = (Session["BulkInvoice_Detail"] as DataSet).Tables[0].DefaultView.ToTable(true, arrproduct);
                    try
                    {
                        for (int k = 0; k < dtProduct.Rows.Count; k++)
                        {
                            if (Convert.ToBoolean(dtProduct.Rows[k][pconst_grdbulkInvoice_Select]) == true)
                            {
                                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                                DataSet dspp_BulkInvoice_GetProductGSTRate = new BL_Common.Form_Common_Method().Get_PurchaseOrSaleTypeGSTRate(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice),
                                   Convert.ToInt32(dtProduct.Rows[k][pconst_grdbulkInvoice_ProductID].ToString()),
                                    Convert.ToInt32(dtProduct.Rows[k][pconst_grdbulkInvoice_CustomerID].ToString()),
                                    Convert.ToInt32(dtProduct.Rows[k][pconst_grdbulkInvoice_CurrencyID].ToString()), 0
                                     , Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value));

                                if (dspp_BulkInvoice_GetProductGSTRate != null && dspp_BulkInvoice_GetProductGSTRate.Tables[1].Rows.Count > 0)
                                {
                                    for (int j = 0; j < dspp_BulkInvoice_GetProductGSTRate.Tables[1].Rows.Count; j++)
                                    {
                                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType), Convert.ToInt32(dspp_BulkInvoice_GetProductGSTRate.Tables[1].Rows[j]["TypeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dspp_BulkInvoice_GetProductGSTRate.Tables[1].Rows[j]["TypeID"].ToString()),
                                         Convert.ToInt32(dtProduct.Rows[k][pconst_grdbulkInvoice_JobEntryReferenceID].ToString()), 0, 0, 0, 0, Convert.ToInt32(dtProduct.Rows[k][pconst_grdbulkInvoice_CurrencyID].ToString()), 0,
                                         Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                          Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                        {
                                            ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dspp_BulkInvoice_GetProductGSTRate.Tables[1].Rows[j]["TypeCode"].ToString() + "\n" +
                                                 "Customer : " + dtProduct.Rows[k][pconst_grdbulkInvoice_Customer1].ToString() + "\n"
                                               + "Product  : " + dtProduct.Rows[k]["Product"].ToString()
                                                );
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }

                                        if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(dspp_BulkInvoice_GetProductGSTRate.Tables[1].Rows[j]["TCDID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : dspp_BulkInvoice_GetProductGSTRate.Tables[1].Rows[j]["TCDID"].ToString()),
                                        Convert.ToInt32(dtProduct.Rows[k][pconst_grdbulkInvoice_JobEntryReferenceID].ToString()), 0, 0, 0, 0, Convert.ToInt32(dtProduct.Rows[k][pconst_grdbulkInvoice_CurrencyID].ToString()), 0,
                                        Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales,
                                        (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                        Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                                        {

                                            ajxmngr.Alert("Applied General Ledger Account is not proper for : " + dspp_BulkInvoice_GetProductGSTRate.Tables[1].Rows[j]["TypeCode"].ToString() + "\n" +
                                                    "Customer : " + dtProduct.Rows[k][pconst_grdbulkInvoice_Customer1].ToString() + "\n"
                                                  + "Product  : " + dtProduct.Rows[k]["Product"].ToString()
                                                   );
                                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                        }
                                    }
                                }
                                ViewState["StateID"] = dspp_BulkInvoice_GetProductGSTRate.Tables[0].Rows[0]["StateID"];

                                if (Convert.ToInt32(ViewState["StateID"]) == 3)//OU State Not Found
                                {

                                    ajxmngr.Alert("Organization Unit State not found. Kindly Contact to Administrator.");
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                                if (Convert.ToInt32(ViewState["StateID"]) == 2)//State Not Found for customer or supplier
                                {

                                    ajxmngr.Alert("Provided Customer State not found :" + (dtProduct.Rows[k]["Customer"].ToString()));
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }


                                if (dspp_BulkInvoice_GetProductGSTRate.Tables[1].Rows.Count == 0)
                                {

                                    ajxmngr.Alert("Product Tax not mapped for Code : " + (dtProduct.Rows[k]["Product"].ToString()));
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        throw;
                    }
                }
                #endregion


                #region Group TCD Validation
                DataTable dt_New = new DataTable();

                DataView dv = new DataView((Session["BulkInvoice_Detail"] as DataSet).Tables[0], "GroupTCDID<>0", "", DataViewRowState.OriginalRows);

                dt_New = dv.ToTable();

                DataTable dt_Final;
                string[] arr1 = new string[2];
                objWS_General = new WS_DentaSoft.WS_General();
                arr1[0] = pconst_grdbulkInvoice_GroupTCD;
                arr1[1] = pconst_grdbulkInvoice_GroupTCDID;
                dt_Final = dt_New.DefaultView.ToTable(true, arr1);


                if (dt_Final != null)
                {
                    for (int i = 0; i < dt_Final.Rows.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information = objWS_General.Common_TCD_Detail_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice, 0, objLogin_Information.LoginReferenceID,
                            Convert.ToInt32(dt_Final.Rows[i]["GroupTCDID"].ToString() == "" ? "0" : dt_Final.Rows[i]["GroupTCDID"]),
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDlevel_metacube.INVOICELEVEL), Convert.ToByte(BL_Common.Common.Enum_Auto_FI_acc_TCDtype_metacube.REGULAR), 0);

                        for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                        {
                            if (
                               //Srinivas- 20/09/2017...Discount effect not checking and subtracting from base amount on account effecting. 
                               Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[j]["TCDTypeID"]) != (byte)BL_Common.Common.Enum_Auto_FI_acc_tcdtype.Discount &&
                                BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MTCDAccountDefination), Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[j]["TCDID"]),
                            objLogin_Information.LoginReferenceID, 0, 0, 0, 0, objLogin_Information.LocalCurrencyID, 0,
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Sales, (byte)BL_Common.Common.Enum_DebitCredit.Credit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            {
                                ajxmngr.Alert("Applied TCD Account is not available for Group TCD: " + dt_Final.Rows[i][pconst_grdbulkInvoice_GroupTCD].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }


                    }
                }
                #endregion

                #region GST Setup Checking 
                DateTime gstEffectDate = new DateTime(2017, 7, 1);
                if (Convert.ToDateTime(dtpInvoiceDate.SelectedDate).Date < gstEffectDate.Date)//GST Effect From 01st July, 2017
                {
                    DataTable dt_New_st = new DataTable();
                    DataView dv_st = new DataView((Session["BulkInvoice_Detail"] as DataSet).Tables[0], "SaleTypeID<>0", "", DataViewRowState.OriginalRows);

                    dt_New_st = dv_st.ToTable();

                    DataTable dt_Final_st;
                    string[] arr2 = new string[2];
                    arr2[0] = pconst_grdbulkInvoice_SaleTypeID;
                    arr2[1] = pconst_grdbulkInvoice_CurrencyID;
                    dt_Final_st = dt_New_st.DefaultView.ToTable(true, arr2);


                    if (dt_Final_st != null)
                    {
                        for (int i = 0; i < dt_Final_st.Rows.Count; i++)
                        {
                            if (BL_Common.Form_Common_Method.Check_Accountdefination_GL(Session, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MSaleType), Convert.ToInt32(dt_Final_st.Rows[i]["SaleTypeID"]),
                                objLogin_Information.LoginReferenceID, 0, 0, 0, 0, Convert.ToInt32(dt_Final_st.Rows[i]["CurrencyID"]), 0,
                                Convert.ToDateTime(dtpInvoiceDate.SelectedDate), (byte)BL_Common.Common.Enum_Auto_FI_accountdefinationusagetype.Purchase, (byte)BL_Common.Common.Enum_DebitCredit.Debit, Convert.ToByte(BL_Common.Common.Enum_SituationID.None),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)) == Convert.ToByte(BL_Common.Common.Enum_SituationID.One))
                            {
                                ajxmngr.Alert("Applied General Ledger Account is not proper for Customer's Sale Type");
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                else
                {
                    DataTable dt_New_stg = new DataTable();
                    DataView dv_stg = new DataView((Session["BulkInvoice_Detail"] as DataSet).Tables[0], "SaleTypeGroupID<>0", "", DataViewRowState.OriginalRows);

                    dt_New_stg = dv_stg.ToTable();

                    DataTable dt_Final_stg;
                    string[] arr2 = new string[2];
                    arr2[0] = pconst_grdbulkInvoice_SaleTypeGroupID;
                    arr2[1] = pconst_grdbulkInvoice_CurrencyID;
                    dt_Final_stg = dt_New_stg.DefaultView.ToTable(true, arr2);


                    if (dt_Final_stg != null)
                    {
                        for (int i = 0; i < dt_Final_stg.Rows.Count; i++)
                        {
                            if (new BL_Common.Form_Common_Method().Check_TCDPurchaseSale(Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToInt32(dt_Final_stg.Rows[i]["CurrencyID"]), Convert.ToInt32(dt_Final_stg.Rows[i]["SaleTypeGroupID"]),
                                objLogin_Information.LoginCompanyChartOfAccountID, objLogin_Information.LoginCompanyID, Convert.ToByte(BL_Common.Common.Enum_SituationID.One),
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value)))
                            {
                                ajxmngr.Alert("Applied General Ledger Account is not proper for Customer's Sale Type Group or Tax Type : " + Convert.ToString(dt_Final_stg.Rows[i]["SaleTypeGroupID"]));
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }

                        }
                    }
                }

                #endregion 

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

        }


        #endregion

        #region Component Search

        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode__TextChanged(sender, e);
        }
        protected void imgbtnCustomerAreacode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerAreacode_TextChanged(sender, e);
        }
        #endregion

        #region Text Change
        protected void txtCustomerAreacode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea, txtCustomerAreacode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerAreacode.ID, out My_DataRow);
            hdfCustomerAreaID.Value = My_DataRow["ID"].ToString();
            txtCustomerAreacode.Text = My_DataRow["Code"].ToString();
            txtCustomerAreadescription.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreacode);
            }
            else
            {

            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void txtOrganizationUnitCode__TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Description"].ToString() != "")
            {
                bool varIsApplicableform = false;
                varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));
                if (varIsApplicableform)
                {
                    ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                    hdfOrganizationUnitID.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    return;
                }
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                  objLogin_Information.LoginOrganizationUnitID, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtTransactionnumber.Text = BL_Common.Form_Common_Method.Get_LastTransactionNumber(Session, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice)).ToString();

                }
                else
                {

                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoicesfix);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void txtBillBranch_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdbulkInvoice_BillBranchCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32((grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_CustomerID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_CustomerID].Controls[0] as RadNumericTextBox).Text), 0, "", (sender as TextBox).Text, 0, false, 0, true);
                ViewState["SearchComponentButtonClicked"] = false;
                (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_BillBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_BillBranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_BillBranch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_BillBranchID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_PaytermCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_Payterm].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
        }

        protected void txtPaytermCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {

                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdbulkInvoice_PaytermCode.ToString()), out My_DataRow);
                ViewState["SearchComponentButtonClicked"] = false;
                (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_PaytermID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_PaytermCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_Payterm].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                if ((grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_PaytermID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_GroupTCDCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_GroupTCD].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
        }

        protected void txtGrouptcdCode_TextChanged(object sender, EventArgs e)
        {
            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            //LinkButton lnkbtnItemTCD = new LinkButton();
            string[] varItemIndex = hdfSearchComponent.Value.Split(',');
            if (hdfSearchComponent.Value != "")
            {
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdbulkInvoice_GroupTCDCode.ToString()), out My_DataRow);
                ViewState["SearchComponentButtonClicked"] = false;
                (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_GroupTCDID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_GroupTCDCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_GroupTCD].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
                if ((grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_GroupTCDID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varItemIndex[0])][pconst_grdbulkInvoice_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
                }
            }
        }

        #endregion

        #region Auto_Fill

        protected void Auto_Fill(int Rowindex, bool varselect)
        {
            //if ((grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked == varselect)
            //{
            //    if (Convert.ToByte(cmbDeliverymode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.Courier) && (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked == true)
            //    {
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_CourierID].Controls[0] as RadNumericTextBox).Text = hdfDefaultcourier.Value;
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_CourierCode].Controls[0] as TextBox).Text = txtDefaultcourierCode.Text;
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_Courier].Controls[0] as TextBox).Text = txtDefaultcourierdiscription.Text;
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_TrackingNo].Controls[0] as TextBox).Text = txtdefaulttrack.Text;
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.Courier).ToString();
            //    }
            //    else if (Convert.ToByte(cmbDeliverymode.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.DeliveryBoy) && (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked == true)
            //    {
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = hdfdeliveryboyID.Value;
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = txtDeliverBoyCode.Text;
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).Text = txtDeliveryboy.Text;
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_TrackingNo].Controls[0] as TextBox).Text = txtdefaulttrack.Text;
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue = Convert.ToByte(BL_Common.Common.Enum_Auto_IssuingReceivingMode.DeliveryBoy).ToString();
            //    }
            //    else
            //    {
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_CourierID].Controls[0] as RadNumericTextBox).Text = "";
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_CourierCode].Controls[0] as TextBox).Text = "";
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_Courier].Controls[0] as TextBox).Text = "";
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = "";
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = "";
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).Text = "";
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_TrackingNo].Controls[0] as TextBox).Text = "";
            //        (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue = "";

            //    }
            //}
            //else
            //{
            //    (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_CourierID].Controls[0] as RadNumericTextBox).Text = "";
            //    (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_CourierCode].Controls[0] as TextBox).Text = "";
            //    (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_Courier].Controls[0] as TextBox).Text = "";
            //    (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryBoyEmployeeID].Controls[0] as RadNumericTextBox).Text = "";
            //    (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryBoyEmployeeCode].Controls[0] as TextBox).Text = "";
            //    (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryBoyEmployee].Controls[0] as TextBox).Text = "";
            //    (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_TrackingNo].Controls[0] as TextBox).Text = "";
            //    (grdbulkInvoice.Items[Rowindex][pconst_grdbulkInvoice_DeliveryModeID].Controls[0] as RadComboBox).SelectedValue = "";
            //}
        }

        #endregion

        private void SetSelectColumn1()
        {
            //DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            //SQL_MyDataSet_Detail_Information = Session["BulkInvoice_Detail"] as DataSet;
            //for (int i = 0; i < grdbulkInvoice.MasterTableView.Items.Count; i++)
            //{
            //    (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdbulkInvoice_Select]);
            //}

        }

        protected void grdbulkInvoice_PreRender(object source, EventArgs e)
        {
            //if (Convert.ToBoolean(ViewState["BulkInvoice_Edit_Row_Warehouse"]) == true)
            //{
            //    for (int i = 0; i < grdbulkInvoice.Items.Count; i++)
            //    {
            //        if (i < grdbulkInvoice.Items.Count)
            //        {
            //            grdbulkInvoice.Items[i].Edit = true;
            //        }
            //    }
            //    grdbulkInvoice.Rebind();
            //   // SetSelectColumn1();
            //    ViewState["BulkInvoice_Edit_Row_Warehouse"] = false;
            //}
        }

        protected void grdCustomerInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["BulkInvoice_Edit_Row_Warehouse"]) == true)
            {
                for (int i = 0; i < grdCustomerInformation.Items.Count; i++)
                {
                    if (i < grdCustomerInformation.Items.Count)
                    {
                        grdCustomerInformation.Items[i].Edit = true;
                    }
                }
                grdCustomerInformation.Rebind();
                ViewState["BulkInvoice_Edit_Row_Warehouse"] = false;
            }
        }
        protected void grdCustomerInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCustomerInformation.DataSource = (Session["BulkInvoice_Detail"] as DataSet).Tables[1];
            }
        }

        protected void grdFCCustomerInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["BulkInvoice_Edit_Row_Warehouse_FC"]) == true)
            {
                for (int i = 0; i < grdFCCustomerInformation.Items.Count; i++)
                {
                    if (i < grdFCCustomerInformation.Items.Count)
                    {
                        grdFCCustomerInformation.Items[i].Edit = true;
                    }
                }
                grdFCCustomerInformation.Rebind();
                ViewState["BulkInvoice_Edit_Row_Warehouse_FC"] = false;
            }
        }
        protected void grdFCCustomerInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdFCCustomerInformation.DataSource = (Session["BulkInvoice_Detail_FC"] as DataSet).Tables[0];
            }
        }

        #region Numbering_Type_Defined

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Numbering_Type_Defined()
        {
            if (cmbNumberingType.Items.Count == 0)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NumberingSystemNotExists]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }

        #endregion

        protected void Set_login_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            dtpInvoiceDate.SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnitID.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnitCode.Enabled = false;

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                  objLogin_Information.LoginOrganizationUnitID, true);
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    txtTransactionnumber.Text = BL_Common.Form_Common_Method.Get_LastTransactionNumber(Session, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice)).ToString();

                }
                else
                {

                }
            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnitCode.Enabled = true;
            }

        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                bool varIsApplicableform = false;
                try
                {
                    if (objLogin_Information.LoginOrganizationUnitID != 0)
                    {
                        varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID));
                        if (varIsApplicableform)
                        {
                            ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                            btnGetDetail.Visible = false;
                            hdfOrganizationUnitID.Value = "";
                            txtOrganizationUnitCode.Text = "";
                            txtOrganizationUnit.Text = "";
                            return;
                        }
                    }
                    if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    {
                        ViewState["Set_Edit_Delete_Column"] = true;
                        ajxmngr.Alert("Bulk Invoice is available only for 'Organization Unit' Login");
                        lblMessage.Text = "Bulk Invoice is available only for 'Organization Unit' Login";
                        btnGetDetail.Visible = false;
                        return;
                    }

                    if (objLogin_Information.LoginCompanyID == 4)
                    {
                        btnGetDetailFC.Visible = true;
                    }
                    else
                    {
                        btnGetDetailFC.Visible = false;
                    }

                    //if(objLogin_Information.LoginCompanyID == 8) 
                    //{
                    //    chkIsPatientwise.Visible = true;
                    //}
                    //else
                    //{
                    //    chkIsPatientwise.Visible = false;
                    //}

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TBulkInvoice_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_login_Control();

                    Set_Validator_Error_Message();
                    ViewState["BulkInvoice_Edit_Row_Warehouse"] = true;
                    ViewState["BulkInvoice_Edit_Row_Warehouse_FC"] = true;
                    Set_Grid_Value_From_DataSet(true, "");
                    Search_Detail_Information_FC(true,"");
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["btnGetinvailJobEntry"] = false;
                    DateTime dt = new BL_Common.Form_Common_Method().GSTEffectiveDate_CustomerInvoice();
                    ViewState["GSTEffectiveDate_CustomerInvoice"] = dt.ToString("yyyy-MM-dd");

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                    if (Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["IsFrench"]) == true)
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmBulkInvoice);

                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmBulkInvoice , 3113, 4, "", "labguru", "Common_I18N_New", 0);

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    Page_Locking_Setup();
                    CheckUsageGeleralLedgerAccountExists();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
        }



        protected void btnGetDetail_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string varSelectedCityList = ""; int varSelectedCityListCount = 0;


            if (dtpEntryDate.SelectedDate == null)
            {
                ajxmngr.Alert("Please Provide Entry Date");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                return;
            }

            if (Convert.ToBoolean(ViewState["btnGetinvailJobEntry"]))
            {
                if ((hdfOrganizationUnitID.Value != "") && (hdfOrganizationUnitID.Value != BL_Common.Common.Const_Zero_Value_In_String_DataType))
                {
                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        for (int i = 1; i < cmbShowMultipalCity.Items.Count; i++)
                        {
                            if ((cmbShowMultipalCity.Items[i].FindControl("chkShowMultipalCity") as CheckBox).Checked == true)
                            {
                                varSelectedCityList = varSelectedCityList + "," + (cmbShowMultipalCity.Items[i].FindControl("lblShowMultipaleCityID") as Label).Text;
                                varSelectedCityListCount++;
                            }
                        }
                        if (varSelectedCityListCount != 0)
                        {
                            varSelectedCityList.Substring(1);
                        }
                        ViewState["BulkInvoice_Edit_Row_Warehouse"] = true;
                        if (dtpInvoiceDate.SelectedDate != null)
                        {
                            Set_Grid_Value_From_DataSet(false, varSelectedCityList);
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                        }
                        else
                        {
                            ajxmngr.Alert("Please select Transaction date");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((ViewState["PP_TBulkInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
            else
            {
                ajxmngr.Alert("Please Check Whether JobEntry Invalid or not !!!");
            }
        }
        //private Hashtable groupHeadersText;
        private Hashtable GroupHeadersText
        {
            get
            {
                if (ViewState["groups"] == null)
                {
                    ViewState["groups"] = new Hashtable();
                }
                return (Hashtable)ViewState["groups"];
            }
            set
            {
                ViewState["groups"] = value;
            }
        }

        private void CreateHeaderControls(GridItemEventArgs e)
        {
            if (e.Item is GridGroupHeaderItem)
            {
                GridGroupHeaderItem item = e.Item as GridGroupHeaderItem;

                GridGroupByExpression gbx = new GridGroupByExpression();
                CheckBox check = new CheckBox();
                Label lbl = new Label();
                Label lbl1 = new Label();
                // TextBox txt = new TextBox();
                check.ID = "CheckAll";
                lbl.ID = "lbltest";
                lbl1.ID = "lblDataValue";
                // txt.ID = "TCD";
                if (item.DataCell.Text != "&nbsp;")
                {
                    if (GroupHeadersText.ContainsKey(item.GroupIndex))
                    {
                        GroupHeadersText[item.GroupIndex] = item.DataCell.Text;
                    }
                    else
                    {
                        GroupHeadersText.Add(item.GroupIndex, item.DataCell.Text);
                    }
                }
                if (GroupHeadersText.ContainsKey(item.GroupIndex))
                {
                    check.Text = "";
                    lbl1.Text = " " + GroupHeadersText[item.GroupIndex].ToString();
                    //if (e.Item.DataItem != null)
                    //{
                    //    lbl.Text = "          my text" + " this is text : " + (String)DataBinder.Eval(e.Item.DataItem, "CategoryID").ToString();
                    //}
                }
                check.AutoPostBack = true;
                check.CheckedChanged += new EventHandler(check_CheckedChanged);
                item.DataCell.Controls.Add(check);
                item.DataCell.Controls.Add(lbl);
                item.DataCell.Controls.Add(lbl1);
                //item.DataCell.Controls.Add(txt);

            }
        }

        private void check_CheckedChanged(object sender, EventArgs e)
        {
            GridItem[] groupHeaders = grdbulkInvoice.MasterTableView.GetItems(GridItemType.GroupHeader);
            foreach (GridGroupHeaderItem item in groupHeaders)
            {
                GridItem[] dataItems = item.GetChildItems();
                CheckBox check = item.FindControl("CheckAll") as CheckBox;
                for (int i = 0; i < dataItems.Length; i++)
                {
                    if (check.Checked == true)
                    {
                        (grdbulkInvoice.Items[dataItems[i].ItemIndex][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked = check.Checked;

                    }
                    else
                    {
                        (grdbulkInvoice.Items[dataItems[i].ItemIndex][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked = check.Checked;
                    }
                }

            }
        }

        protected void grdbulkInvoice_ToggleRowSelection(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked == false)
            {
                GridItem[] groupHeaders = grdbulkInvoice.MasterTableView.GetItems(GridItemType.GroupHeader);
                foreach (GridGroupHeaderItem item in groupHeaders)
                {
                    GridItem[] dataItems = item.GetChildItems();
                    CheckBox check = item.FindControl("CheckAll") as CheckBox;

                    for (int i = 0; i < dataItems.Length; i++)
                    {
                        if ((grdbulkInvoice.Items[dataItems[i].ItemIndex][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked == false)
                        {
                            check.Checked = false;
                            //  Auto_Fill(dataItems[i].ItemIndex, (sender as CheckBox).Checked);
                        }
                    }

                }
            }
            else
            {
                GridItem[] groupHeaders = grdbulkInvoice.MasterTableView.GetItems(GridItemType.GroupHeader);
                foreach (GridGroupHeaderItem item in groupHeaders)
                {
                    GridItem[] dataItems = item.GetChildItems();
                    CheckBox check = item.FindControl("CheckAll") as CheckBox;

                    for (int i = 0; i < dataItems.Length; i++)
                    {
                        if ((grdbulkInvoice.Items[dataItems[i].ItemIndex][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked == true)
                        {
                            //Auto_Fill(dataItems[i].ItemIndex, (sender as CheckBox).Checked);
                        }
                    }

                }
            }
        }

        private void Clear_Page_Control()
        {
            txtInvoice.Text = "";
            txtCustomerAreacode.Text = "";
            txtCustomerAreadescription.Text = "";
            hdfCustomerAreaID.Value = "";
            dtpEndingDate.SelectedDate = null;
            dtpStartingDate.SelectedDate = null;
            txtTransactionnumber.Text = BL_Common.Form_Common_Method.Get_LastTransactionNumber(Session, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice)).ToString();


            txtCustomerCode.Text = "";
            txtCustomerDescription.Text = "";
            hdfCustomerID.Value = "";

            chkIsPatientwise.Checked = false;

            //Set_Grid_Value_From_DataSet(true);

            //btnProcess.Enabled = true;
            //btnProcess_New.Enabled = true;

            (Session["BulkInvoice_Detail"] as DataSet).Tables[0].Rows.Clear();
            (Session["BulkInvoice_Detail"] as DataSet).AcceptChanges();
            grdbulkInvoice.DataSource = (Session["BulkInvoice_Detail"] as DataSet).Tables[0];
            grdbulkInvoice.DataBind();
            ViewState["btnGetinvailJobEntry"] = false;
            if ((Session["BulkInvoice_Detail"] as DataSet).Tables.Count > 1)
            {
                (Session["BulkInvoice_Detail"] as DataSet).Tables[1].Rows.Clear();
                grdCustomerInformation.DataSource = (Session["BulkInvoice_Detail"] as DataSet).Tables[1];
                grdCustomerInformation.DataBind();
            }
            hdfSearchComponent.Value = "";
            if (txtOrganizationUnitCode.Enabled == true)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceprifx);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
                CheckUsageGeleralLedgerAccountExists();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                if (txtOrganizationUnitCode.Enabled == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoiceprifx);
                }
            }
        }

        #region Update_Into_Detail_DataSet
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["BulkInvoice_Detail"];

                for (int i = 0; i < grdbulkInvoice.Items.Count; i++)
                {
                    if ((grdbulkInvoice.Items[i][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked == false)
                    {
                        for (int j = 0; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                        {
                            if (
                                (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_CustomerID].Controls[0] as RadNumericTextBox).Text == SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdbulkInvoice_CustomerID].ToString()
                                && (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_JobEntryNo].Controls[0] as TextBox).Text == SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdbulkInvoice_JobEntryNo].ToString()
                                && (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_ProductID].Controls[0] as RadNumericTextBox).Text == SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdbulkInvoice_ProductID].ToString()
                            )
                            {
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[j][pconst_grdbulkInvoice_Select] = (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[j][pconst_grdbulkInvoice_Remark] = (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_Remark].Controls[0] as TextBox).Text;
                            }
                        }
                    }
                }
                Session["BulkInvoice_Detail"] = SQL_MyDataSet_Detail_Information;

                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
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





        protected void btnSelect_Click(object sender, EventArgs e)
        {
            GridItem[] groupHeaders = grdbulkInvoice.MasterTableView.GetItems(GridItemType.GroupHeader);
            foreach (GridGroupHeaderItem item in groupHeaders)
            {
                GridItem[] dataItems = item.GetChildItems();
                CheckBox check = item.FindControl("CheckAll") as CheckBox;
                check.Checked = true;
                for (int i = 0; i < dataItems.Length; i++)
                {
                    (grdbulkInvoice.Items[dataItems[i].ItemIndex][pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).Checked = true;
                    //  Auto_Fill(dataItems[i].ItemIndex, true);
                }
            }
        }


        protected void btnGetInvalidJobEntry_Click(object sender, EventArgs e)////AdDeD bY vIVeK
        {
            DataSet SQL_MyDataSet_Detail_Information1 = new DataSet();
            if (dtpStartingDate.SelectedDate != null && dtpEndingDate.SelectedDate != null)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                SQL_MyDataSet_Detail_Information1 = objWS_ProductionPlanning.Bulk_Invoice_Get_InvalidJobEntry(objLogin_Information.LoginOrganizationUnitID, Convert.ToDateTime(dtpStartingDate.SelectedDate), Convert.ToDateTime(dtpEndingDate.SelectedDate),
                   Convert.ToInt32(cmbParentCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbParentCustomer.SelectedValue));
                grdAddressInformation_New.DataSource = SQL_MyDataSet_Detail_Information1;
                grdAddressInformation_New.DataBind();
                tltpDataOffice1.Visible = true;
                tltpDataOffice1.Show();
                ViewState["btnGetinvailJobEntry"] = true;
            }

            else
            {
                ajxmngr.Alert("Please select Starting Date and Ending Date to View the Invalid Job Entry");
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
        }


        protected void btnProcess_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Page.IsValid)
            {
                //if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                //{
                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if ((Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                        int varError_Number = 0;
                        try
                        {
                            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Bulk_Invoice_Insert(
                                Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                txtInvoiceprifx.Text.Trim(),
                                txtInvoicesfix.Text.Trim(),
                                Convert.ToInt32(0),
                                Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate),
                                Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue),
                                Convert.ToString(((DataSet)Session["BulkInvoice_Detail"]).DataSetName), Convert.ToString(((DataSet)Session["BulkInvoice_Detail"]).Tables[0].TableName), ((DataSet)Session["BulkInvoice_Detail"]), objLogin_Information.NatureOfBusinessID, out varError_Number, chkIs3Shape.Checked,
                                Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate),
                                chkIsPatientwise.Checked);
                            //$$$ If insert into database is sucessful



                            //if((SQL_MyDataSet_Detail_Information.Tables.Count) > 1)
                            //{
                            //   // for(int i= 0; i<SQL_MyDataSet_Detail_Information.Tables.Count)
                            //   SQL_MyDataSet_Detail_Information.Tables.RemoveAt(0);
                            //}
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                                ajxmngr.Alert("Record Saved Successfully.");

                                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);

                                //try
                                //{
                                //    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                                //    ReportDocument myReportDocument = new ReportDocument();

                                //    if (objLogin_Information.NatureOfBusinessID == Convert.ToByte(BL_Common.Common.Enum_Auto_FI_NatureOfBusiness.Manufacturing))
                                //    {
                                //        switch (Convert.ToByte(cmbReportType.SelectedValue))
                                //        {
                                //            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithAlternativeJobNo:
                                //                {

                                //                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithAltNo.rpt"));
                                //                }
                                //                break;
                                //            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.Standard:
                                //                {
                                //                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoice_Bulk.rpt"));
                                //                }
                                //                break;
                                //            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithOrderNo:
                                //                {
                                //                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOrderNo.rpt"));
                                //                }
                                //                break;
                                //            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithoutPatientName:
                                //                {
                                //                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithOutPatientName.rpt"));
                                //                }
                                //                break;

                                //            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithPatientName:
                                //                {
                                //                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithPatientName.rpt"));
                                //                }
                                //                break;
                                //            case (byte)BL_Common.Common.Enum_Auto_Invoice_Type.InvoiceWithSubDoctorandModelNo:
                                //                {
                                //                    myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceWithSubDr.rpt"));
                                //                }
                                //                break;
                                //        }
                                //    }
                                //    else
                                //    {
                                //        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_CustomerInvoiceStatement_Bulk.rpt"));
                                //    }

                                //    if (objWS_ProductionPlanning.Show_RPT_PP_CustomerInvoice_Bulk(Session, this, myReportDocument,
                                //        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice,
                                //        objLogin_Information.OrganizationLanguageID,
                                //        objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID,
                                //        Convert.ToInt32(hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0,
                                //        objLogin_Information.LoginCompanyID, 0, Convert.ToString(SQL_MyDataSet_Detail_Information.DataSetName), Convert.ToString(SQL_MyDataSet_Detail_Information.Tables[0].TableName), SQL_MyDataSet_Detail_Information, Convert.ToByte(cmbReportType.SelectedValue)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                                //    {
                                //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                //        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                //        return;
                                //    }
                                //    Clear_Page_Control();
                                //    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                //}
                                //catch
                                //{
                                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                //}
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                            //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString() + "Error -: " + ex.Message);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
                        }
                        finally
                        {
                            objWS_ProductionPlanning.Dispose();
                        }
                    }
                }
                else
                {

                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
            }

            //}

        }

        protected void dsDeliveryMode_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

        }
        protected void grdbulkInvoice_GroupsChanging(object sender, GridGroupsChangingEventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "err_msg", "alert('" + "in" + "');", true);
        }

        protected void txtWeightGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;
            decimal varUnitRate = Convert.ToDecimal((varGridEditableItem[pconst_grdbulkInvoice_UnitRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdbulkInvoice_UnitRate].Controls[0] as RadNumericTextBox).Text) * Convert.ToDecimal((Session["BulkInvoice_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdbulkInvoice_Unit]);
            (varGridEditableItem[pconst_grdbulkInvoice_TotalPrice].Controls[0] as RadNumericTextBox).Text = Convert.ToString((Convert.ToDecimal(Convert.ToDecimal((sender as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadNumericTextBox).Text) * Convert.ToDecimal((Session["BulkInvoice_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdbulkInvoice_AlloyRate]))) + varUnitRate);
            Update_Into_Detail_DataSet_Unit_price();
        }
        protected void txtUnitGrid_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as RadNumericTextBox).NamingContainer as GridEditableItem;

            decimal varAlloyRate = Convert.ToDecimal((Session["BulkInvoice_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdbulkInvoice_AlloyRate]) * Convert.ToDecimal((varGridEditableItem[pconst_grdbulkInvoice_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdbulkInvoice_AlloyWeight].Controls[0] as RadNumericTextBox).Text);
            (varGridEditableItem[pconst_grdbulkInvoice_TotalPrice].Controls[0] as RadNumericTextBox).Text = Convert.ToString((Convert.ToDecimal(Convert.ToDecimal((sender as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (sender as RadNumericTextBox).Text) * Convert.ToDecimal((varGridEditableItem[pconst_grdbulkInvoice_Unit].Controls[0] as RadNumericTextBox).Text))) + varAlloyRate);
            (Session["BulkInvoice_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[varGridEditableItem.ItemIndex][pconstDataSet_Table_PP_MPriceList_UnitRate] = (sender as RadNumericTextBox).Text;
            (Session["BulkInvoice_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[varGridEditableItem.ItemIndex][pconst_grdbulkInvoice_AlloyWeight] = (varGridEditableItem[pconst_grdbulkInvoice_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdbulkInvoice_AlloyWeight].Controls[0] as RadNumericTextBox).Text;
            Update_Into_Detail_DataSet_Unit_price();
        }


        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_Unit_price()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (Session["BulkInvoice_Detail"] as DataSet);
                for (int i = 0; i < grdbulkInvoice.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[i][pconst_grdbulkInvoice_UnitRate] = (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_UnitRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_UnitRate].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[i][pconst_grdbulkInvoice_AlloyWeight] = (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_AlloyWeight].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_AlloyWeight].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[i][pconst_grdbulkInvoice_AlloyRate] = (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_AlloyRate].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_AlloyRate].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[i][pconst_grdbulkInvoice_TotalPrice] = (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_TotalPrice].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_TotalPrice].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TBulkInvoice].Rows[i][pconst_grdbulkInvoice_Remark] = (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_Remark].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (grdbulkInvoice.Items[i][pconst_grdbulkInvoice_Remark].Controls[0] as TextBox).Text;
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["BulkInvoice_Detail"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        #endregion
        protected void grdbulkInvoice_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdbulkInvoice, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            //  BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //  objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            ////  CreateHeaderControls(e);
            //  if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //  {
            //      GridEditableItem item = (GridEditableItem)e.Item;

            //  }
        }
        protected void grdbulkInvoice_ItemCreated(object sender, GridItemEventArgs e)
        {
            //  BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            //  objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            ////  CreateHeaderControls(e);
            //  if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            //  {
            //      GridEditableItem item = (GridEditableItem)e.Item;
            //     // Session["ItemInformationCommon"] = e;

            //      //((e.Item as GridEditableItem)[pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).AutoPostBack = true;
            //      //((e.Item as GridEditableItem)[pconst_grdbulkInvoice_Select].Controls[0] as CheckBox).CheckedChanged += new EventHandler(grdbulkInvoice_ToggleRowSelection);
            //  }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {

                switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                        {
                            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice));
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                        {
                                            if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfOrganizationUnitID);
                                                varControlArrayList.Add(txtOrganizationUnitCode);
                                                varControlArrayList.Add(txtOrganizationUnit);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfOrganizationUnitID.Value != "")
                                                {
                                                    bool varIsApplicableform = false;
                                                    varIsApplicableform = objWS_ProductionPlanning.fn_check_FormApplicable(Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? "0" : hdfOrganizationUnitID.Value));
                                                    if (varIsApplicableform)
                                                    {
                                                        ajxmngr.Alert("Please ask Admin to set System Configuration Details");
                                                        hdfOrganizationUnitID.Value = "";
                                                        txtOrganizationUnitCode.Text = "";
                                                        txtOrganizationUnit.Text = "";
                                                        btnGetDetail.Visible = false;
                                                        return;
                                                    }

                                                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbNumberingType, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_NumberingSystem, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
                                                    Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                                    true);
                                                    if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                                    {
                                                        txtTransactionnumber.Text = BL_Common.Form_Common_Method.Get_LastTransactionNumber(Session, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice)).ToString();

                                                    }
                                                    else
                                                    {

                                                    }
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoicesfix);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD:
                                        {

                                            if (varSearchComponent_Grid[2] == grdbulkInvoice.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdbulkInvoice_GroupTCDCode)
                                                {
                                                    varControlArrayList.Add(grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_GroupTCDID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_GroupTCDCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_GroupTCD].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                                    if ((grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_GroupTCDID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.MasterTableView.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_Remark].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_GroupTCDCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_GroupTCD].Controls[0] as TextBox));
                                                        }
                                                    }

                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdInvoiceTCD_Row"] = null;
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm:
                                        {

                                            if (varSearchComponent_Grid[2] == grdbulkInvoice.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdbulkInvoice_PaytermCode)
                                                {
                                                    varControlArrayList.Add(grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_PaytermID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_PaytermCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_Payterm].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                    if ((grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_PaytermID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_GroupTCDCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_GroupTCD].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_PaytermCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_Payterm].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdInvoiceTCD_Row"] = null;
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                        {
                                            if (varSearchComponent_Grid[2] == grdbulkInvoice.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdInvoiceTCD_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdbulkInvoice_BillBranchCode)
                                                {
                                                    varControlArrayList.Add(grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_BillBranchID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add(grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_BillBranchCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add(grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_BillBranch].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                                    if ((grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_BillBranchID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_PaytermCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_Payterm].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_BillBranchCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (grdbulkInvoice.Items[Convert.ToInt32(varSearchComponent_Grid[0])][pconst_grdbulkInvoice_BillBranch].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    hdfSearchComponent.Value = "";
                                                }
                                                Session["grdInvoiceTCD_Row"] = null;
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomerDescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                                if (hdfCustomerID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomerArea:
                                        {
                                            if (varSearchComponent[2].ToString() == txtCustomerAreacode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfCustomerAreaID);
                                                varControlArrayList.Add(txtCustomerAreacode);
                                                varControlArrayList.Add(txtCustomerAreadescription);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfCustomerAreaID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreacode);
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                        break;

                }
                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                hdfSoftwareSubComponentID.Value = "";
                hdfSearchComponent.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreacode);
            }
        }

        //#region Grid   Commented kept for safere side


        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["ItemInformationCommon"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info))
                {
                    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[3]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[3])) == Convert.ToString(pconst_grdbulkInvoice_BillBranchCode))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtBillBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdbulkInvoice_BillBranchCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtBillBranch_TextChanged(((e1.Item as GridEditableItem)[pconst_grdbulkInvoice_BillBranch].Controls[0] as TextBox), e);
                        }
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm))
                {
                    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[3]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[3])) == Convert.ToString(pconst_grdbulkInvoice_PaytermCode))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtPaytermCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdbulkInvoice_PaytermCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtPaytermCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdbulkInvoice_Payterm].Controls[0] as TextBox), e);
                        }
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MGroupTCD))
                {
                    if (Convert.ToString(HttpUtility.UrlDecode(varGridSearchComponent[3]) == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : HttpUtility.UrlDecode(varGridSearchComponent[3])) == Convert.ToString(pconst_grdbulkInvoice_GroupTCDCode))
                    {
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            txtGrouptcdCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdbulkInvoice_GroupTCDCode].Controls[0] as TextBox), e);
                        }
                        else
                        {
                            txtGrouptcdCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdbulkInvoice_GroupTCD].Controls[0] as TextBox), e);
                        }
                    }
                }

            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        private bool Update_Into_Detail_DataSet_New()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                bool varCustomerSelected = false;
                for (int i = 0; i < grdCustomerInformation.Items.Count; i++)
                {
                    (Session["BulkInvoice_Detail"] as DataSet).Tables[1].Rows[i][pconst_grdbulkInvoice_Select] = (grdCustomerInformation.Items[i]["Select"].Controls[0] as CheckBox).Checked;
                    if ((grdCustomerInformation.Items[i]["Select"].Controls[0] as CheckBox).Checked == true)
                    {
                        varCustomerSelected = true;
                    }
                }
                Session["BulkInvoice_Detail"] = (Session["BulkInvoice_Detail"] as DataSet);
                return varCustomerSelected;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return false;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }
        protected void imgbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfOrganizationUnitID.Value != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.ToString(), false, false, false, 0, 0);
                ViewState["ImageButtonClicked"] = false;
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();
                ViewState["CustomerCode"] = My_DataRow["Code"].ToString();
                if (hdfCustomerID.Value != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpStartingDate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
            }

            else
            {
                txtCustomerCode.Text = "";
                ajxmngr.Alert((ViewState["PP_TJobDispatch_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

        }


        //page Lock system
        protected void dtpInvoiceDate_SelectedDateChanged(object sender, Telerik.Web.UI.Calendar.SelectedDateChangedEventArgs e)
        {
            Page_Locking_Setup();
        }
        protected void Page_Locking_Setup()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (dtpInvoiceDate.SelectedDate != null && BL_Common.Form_Common_Method.Check_PageLockingSystem(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TBulkInvoice), Convert.ToInt32(objLogin_Information.LoginUserID), dtpInvoiceDate.SelectedDate.Value, objLogin_Information.FinancialYearClose) == true)
            {
                btnProcess.Enabled = false;
                dtpInvoiceDate.SelectedDate = null;
                ajxmngr.Alert(BL_Common.Common.Const_PageLock_Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                return;

            }
            else
            {
                if (objLogin_Information.FinancialYearClose == false)
                {
                    btnProcess.Enabled = Convert.ToBoolean((ViewState["PP_TBulkInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Insert]["Hasprivilege"]) || Convert.ToBoolean((ViewState["PP_TBulkInvoice_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Granted]["Hasprivilege"]); ;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerAreacode);
                }
            }
        }

        protected void btnProcess_New_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Page.IsValid)
            {

                if (hdfOrganizationUnitID.Value == "" || hdfOrganizationUnitID.Value == "0")
                {
                    ajxmngr.Alert("Please select OU");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    return;
                }
                if (dtpInvoiceDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please select Transaction date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    return;
                }
                if (Convert.ToDateTime(dtpInvoiceDate.SelectedDate) > (objLogin_Information.ServerDate.Date))
                {
                    ajxmngr.Alert("Transaction Date Cannot be greater than Server Date.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpInvoiceDate);
                    return;
                }
                if (Convert.ToBoolean(ViewState["btnGetinvailJobEntry"]) == false)
                {
                    ajxmngr.Alert("Please insure no Invalid JobEntry Exists !!!");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetInvalidJobEntry);
                    return;
                }

                if (Numbering_Type_Defined() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    try
                    {
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.Bulk_Invoice_Insert_New(
                            Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                            Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate),
                            Convert.ToInt32(hdfCustomerAreaID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerAreaID.Value),
                            Convert.ToDateTime(dtpStartingDate.SelectedDate == null ? objLogin_Information.NullDate.Date : dtpStartingDate.SelectedDate),
                            Convert.ToDateTime(dtpEndingDate.SelectedDate == null ? objLogin_Information.NullDate.Date : dtpEndingDate.SelectedDate),
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            chkIs3Shape.Checked,
                            Convert.ToInt32(cmbParentCustomer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbParentCustomer.SelectedValue),
                            Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue));

                        if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["IsSuccess"].ToString() == "1")
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            ajxmngr.Alert(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Message"].ToString());

                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnProcess_New);

                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            ajxmngr.Alert(SQL_MyDataSet_Detail_Information.Tables[0].Rows[0]["Message"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnProcess_New);
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
                    }
                    finally
                    {
                        objWS_ProductionPlanning.Dispose();
                    }
                }
                else
                {

                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
            }

            //}
        }

        public void CheckUsageGeleralLedgerAccountExists()
        {
            //UsageGeleralLedgerAccountExists


            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_Finance = new WS_DentaSoft.WS_Finance();
            if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                4,
                Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID)
                ) == false)
            {
                btnProcess.Enabled = false;
                btnProcess_New.Enabled = false;
                ajxmngr.Alert("Geleral Ledger Account Not Exists For Usage Finance Charge & Late Fee");

                return;
            }


            objWS_Finance = new WS_DentaSoft.WS_Finance();
            if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                5,
                 Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID)
                ) == false)
            {
                btnProcess.Enabled = false;
                btnProcess_New.Enabled = false;
                ajxmngr.Alert("Geleral Ledger Account Not Exists For Usage Convenience Charge");
                return;
            }


            objWS_Finance = new WS_DentaSoft.WS_Finance();
            if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                6,
                 Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID)
                ) == false)
            {
                btnProcess.Enabled = false;
                btnProcess_New.Enabled = false;
                ajxmngr.Alert("Geleral Ledger Account Not Exists For Usage Shipping Charge (Inbound)");
                return;
            }


            objWS_Finance = new WS_DentaSoft.WS_Finance();  //Add by rupesh For Adjustment Amount validation
            if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                2,
                 Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID)
                ) == false)
            {
                btnProcess.Enabled = false;
                btnProcess_New.Enabled = false;
                ajxmngr.Alert("Geleral Ledger Account Not Exists For Adjustment Amount");
                return;
            }


            objWS_Finance = new WS_DentaSoft.WS_Finance();   //System Adjustment Round Off Checking
            if (objWS_Finance.Check_UsageGeleralLedgerAccountExists(
                Convert.ToDateTime(dtpInvoiceDate.SelectedDate),
                7,
                 Convert.ToInt32(objLogin_Information.LoginOrganizationUnitID)
                ) == false)
            {
                btnProcess.Enabled = false;
                btnProcess_New.Enabled = false;
                ajxmngr.Alert("Geleral Ledger Account Not Exists For System Adjustment Amount");
                return;
            }

            //
        }

        
        private bool Update_Into_Detail_DataSet_NewFC()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                bool varCustomerSelected = false;
                for (int i = 0; i < grdFCCustomerInformation.Items.Count; i++)
                {
                    (Session["BulkInvoice_Detail_FC"] as DataSet).Tables[0].Rows[i][pconst_grdbulkInvoice_Select] = (grdFCCustomerInformation.Items[i]["Select"].Controls[0] as CheckBox).Checked;
                    if ((grdFCCustomerInformation.Items[i]["Select"].Controls[0] as CheckBox).Checked == true)
                    {
                        varCustomerSelected = true;
                    }
                }
                Session["BulkInvoice_Detail_FC"] = (Session["BulkInvoice_Detail_FC"] as DataSet);
                return varCustomerSelected;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return false;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }

        
        protected void btnGetDetailFC_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (Page.IsValid)
            {
                try
                {

                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    if (dtpEntryDate.SelectedDate == null)
                    {
                        ajxmngr.Alert("Please Provide Entry Date");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEntryDate);
                        return;
                    }

                    ViewState["BulkInvoice_Edit_Row_Warehouse_FC"] = true;
                    if (Search_Detail_Information_FC(false, "") == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        tltpFinanceChargeDetail.Visible = true;
                        tltpFinanceChargeDetail.Show();

                        grdFCCustomerInformation.DataSource = (Session["BulkInvoice_Detail_FC"] as DataSet).Tables[0];
                        grdFCCustomerInformation.DataBind();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    }              
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }

            }
        }

        protected void btnSaveCDI_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (Page.IsValid)
            {
                try
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    DataSet SQL_MyDataSet_Detail_Information_FC = new DataSet();
                    int varError_Number = 0;
                    if (Update_Into_Detail_DataSet_NewFC() == true)
                    {
                        

                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["BulkInvoice_Detail_FC"] as DataSet).Tables[0], pconst_grdbulkInvoice_Select) == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdbulkInvoice);
                            return;
                        }
                        else
                        {
                            varError_Number = objWS_ProductionPlanning.Bulk_CDI_Insert(Session,Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                                    Convert.ToDateTime(dtpInvoiceDate.SelectedDate == null ? objLogin_Information.NullDate : dtpInvoiceDate.SelectedDate),
                                    objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, ((DataSet)Session["BulkInvoice_Detail_FC"]), out varError_Number);
                        }


                        if (varError_Number == 0)
                        {
                            //tltpFinanceChargeDetail.Visible = false;
                            //tltpFinanceChargeDetail.HideEvent();
                            Clear_Page_Control();
                            Set_Operation_Button();
                            ajxmngr.Alert("Record Saved Successfully.");

                            ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveCDI);

                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
                            }
                        }



                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtInvoice);
                }
                finally
                {
                    objWS_ProductionPlanning.Dispose();
                }
            }
        }


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_FC(bool varFromPageLoad, string selectedEmployees)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information_FC = new DataSet();
            SqlDataAdapter SQL_MyDataSet_Detail_Adapter = new SqlDataAdapter();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_FC = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdbulkInvoice);
                    Session["BulkInvoice_Detail_FC"] = SQL_MyDataSet_Detail_Information_FC;
                    ViewState["BulkInvoice_Detail_Original_FC"] = (Session["BulkInvoice_Detail_FC"] as DataSet).Copy();

                    SQL_MyDataSet_Detail_Information_FC = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCustomerInformation);
                    grdFCCustomerInformation.DataSource = SQL_MyDataSet_Detail_Information_FC;
                    grdFCCustomerInformation.DataBind();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    if (Update_Into_Detail_DataSet_NewFC() == true)
                    {
                        SQL_MyDataSet_Detail_Information_FC = objWS_ProductionPlanning.Bulk_Invoice_Search_FC(Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginCompanyID, objLogin_Information.LoginReferenceID,
                        Convert.ToInt32(BL_Common.Common.Enum_SituationID.None), (Session["BulkInvoice_Detail_FC"] as DataSet));

                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information_FC = objWS_ProductionPlanning.Bulk_Invoice_Search_FC(Convert.ToDateTime(dtpInvoiceDate.SelectedDate), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginCompanyID, objLogin_Information.LoginReferenceID,
                        Convert.ToInt32(BL_Common.Common.Enum_SituationID.None), (Session["BulkInvoice_Detail_FC"] as DataSet));
                    }
                    Session["BulkInvoice_Detail_FC"] = SQL_MyDataSet_Detail_Information_FC;
                    if (SQL_MyDataSet_Detail_Information_FC.Tables[0].Rows.Count == 0)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                    }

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
                SQL_MyDataSet_Detail_Information_FC = null;
            }
            return returnVal;
        }

     }
} 
